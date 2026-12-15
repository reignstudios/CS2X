#!/bin/sh
# Fetches the pinned BoehmGC (bdwgc) source into ThirdParty/bdwgc: a stable release of the
# official repository, https://github.com/bdwgc/bdwgc, by its tag. The commit the tag names is
# pinned with it, so a tag that was moved is noticed and not used.
#
# This is fetch-bdwgc.ps1 for a system without PowerShell (Linux, macOS): the same repository,
# tag and commit, the same folder and the same ThirdParty/bdwgc/CS2X_VERSION.txt. The pin is
# in both scripts and must be the same in both (DocsTests checks that it is). Nothing outside this
# folder is touched, and nothing is installed.
#
# BoehmGC is used as it is released: CS2X does not patch it and has no fork of it (AGENTS.md).
#
#   sh ThirdParty/fetch-bdwgc.sh            fetches the pinned release, unless it is there
#   sh ThirdParty/fetch-bdwgc.sh --force    fetches it again
set -eu

repository='https://github.com/bdwgc/bdwgc'
tag='v8.2.12'
commit='4fab5386df64466b2b61fc7209bef033cad1e6cc'

force=0
if [ "${1:-}" = "--force" ]; then force=1; fi

root=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
target="$root/bdwgc"
marker="$target/CS2X_VERSION.txt"
version="$tag $commit"

if ! command -v git >/dev/null 2>&1; then
    echo 'git was not found. It is needed to fetch the BoehmGC source.' >&2
    exit 1
fi

if [ -f "$marker" ] && [ "$force" -eq 0 ] && [ "$(head -n 1 "$marker")" = "$version" ]; then
    echo "bdwgc $version is already present at $target"
    exit 0
fi

if [ -d "$target/.git" ]; then
    # A clone of anything else is not this script's to remove: it may hold work.
    origin=$(git -C "$target" remote get-url origin)
    if [ "${origin%/}" != "${repository%/}" ]; then
        echo "$target is a clone of $origin, not of $repository. Delete that folder or move it away, then run this again." >&2
        exit 1
    fi
    changes=$(git -C "$target" status --porcelain --untracked-files=no)
    if [ -n "$changes" ]; then
        echo "$target has changes that are not committed:" >&2
        echo "$changes" >&2
        echo 'CS2X uses BoehmGC as it is released. Undo them or move the folder away first.' >&2
        exit 1
    fi
    echo "Fetching $tag from $repository"
    git -C "$target" fetch --quiet --depth 1 origin "+refs/tags/$tag:refs/tags/$tag"
    git -C "$target" checkout --quiet --detach "refs/tags/$tag"
else
    # What is there is a source release that was unpacked by hand, or nothing.
    rm -rf "$target"
    echo "Cloning $repository at $tag"
    git -c advice.detachedHead=false clone --quiet --depth 1 --branch "$tag" "$repository" "$target"
fi

# The pin is the commit: a tag that names another commit now is not what CS2X was tested with.
head=$(git -C "$target" rev-parse HEAD)
if [ "$head" != "$commit" ]; then
    echo "The tag $tag of $repository is the commit $head, not $commit, which this script pins." >&2
    exit 1
fi

# The marker is not part of bdwgc: keep it out of "git status" there.
exclude="$target/.git/info/exclude"
if ! grep -qx 'CS2X_VERSION\.txt' "$exclude" 2>/dev/null; then
    echo 'CS2X_VERSION.txt' >> "$exclude"
fi
printf '%s\n%s\n' "$version" "$repository" > "$marker"
echo "bdwgc $version is at $target"
