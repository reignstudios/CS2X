# Fetches the pinned BoehmGC (bdwgc) source into ThirdParty/bdwgc: a stable release of the
# official repository, https://github.com/bdwgc/bdwgc, by its tag. The commit the tag names is
# pinned with it, so a tag that was moved is noticed and not used.
#
# CS2X compiles the collector from source (extra/gc.c) with whichever C compiler is in use,
# so the same tree serves GCC, Clang and MSVC. Nothing outside this folder is touched.
#
# The tag and the commit are written to ThirdParty/bdwgc/CS2X_VERSION.txt, and CS2X builds a
# collector of its own for every such version (CBuilder.BuildBoehm), so moving the pin
# rebuilds it.
#
# BoehmGC is used as it is released: CS2X does not patch it and has no fork of it (AGENTS.md).
# To move to a newer stable release, put its tag and the commit of that tag in $Tag and $Commit
# below and in fetch-bdwgc.sh, which is this script for a system without PowerShell (DocsTests
# checks that both name the same), build CS2X and run the suite with CS2X_TEST_GC=boehm.
param(
    [string]$Repository = 'https://github.com/bdwgc/bdwgc',
    [string]$Tag = 'v8.2.12',
    [string]$Commit = '4fab5386df64466b2b61fc7209bef033cad1e6cc',
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$target = Join-Path $root 'bdwgc'
$marker = Join-Path $target 'CS2X_VERSION.txt'
$version = "$Tag $Commit"

function Invoke-Git {
    # git writes progress to standard error, which must not end the script; its exit code decides.
    $previous = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try { $output = & git @args 2>&1 | ForEach-Object { "$_" } } finally { $ErrorActionPreference = $previous }
    if ($LASTEXITCODE -ne 0) { throw "git $($args -join ' ') failed with exit code ${LASTEXITCODE}:`n$($output -join "`n")" }
    return $output
}

if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw 'git was not found. It is needed to fetch the BoehmGC source.' }

if ((Test-Path $marker) -and -not $Force) {
    if ((Get-Content $marker -TotalCount 1) -eq $version) {
        Write-Host "bdwgc $version is already present at $target"
        exit 0
    }
}

$isClone = Test-Path (Join-Path $target '.git')
if ($isClone) {
    # A clone of anything else is not this script's to remove: it may hold work (CS2X used a fork once).
    $origin = Invoke-Git -C $target remote get-url origin
    if ("$origin".TrimEnd('/') -ne $Repository.TrimEnd('/')) {
        throw "$target is a clone of $origin, not of $Repository. Delete that folder or move it away, then run this again."
    }
    $changes = Invoke-Git -C $target status --porcelain --untracked-files=no
    if ($changes) { throw "$target has changes that are not committed:`n$($changes -join "`n")`nCS2X uses BoehmGC as it is released. Undo them or move the folder away first." }
    Write-Host "Fetching $Tag from $Repository"
    Invoke-Git -C $target fetch --quiet --depth 1 origin "+refs/tags/${Tag}:refs/tags/$Tag" | Out-Null
    Invoke-Git -C $target checkout --quiet --detach "refs/tags/$Tag" | Out-Null
}
else {
    # What is there is a source release an earlier version of this script unpacked, or nothing.
    if (Test-Path $target) { Remove-Item -Recurse -Force $target }
    Write-Host "Cloning $Repository at $Tag"
    Invoke-Git -c advice.detachedHead=false clone --quiet --depth 1 --branch $Tag $Repository $target | Out-Null
}

# The pin is the commit: a tag that names another commit now is not what CS2X was tested with.
$head = Invoke-Git -C $target rev-parse HEAD
if ("$head".Trim() -ne $Commit) { throw "The tag $Tag of $Repository is the commit $("$head".Trim()), not $Commit, which this script pins." }

# The marker is not part of bdwgc: keep it out of "git status" there.
$exclude = Join-Path $target '.git\info\exclude'
if (-not ((Test-Path $exclude) -and (Select-String -Path $exclude -Pattern '^CS2X_VERSION\.txt$' -Quiet))) {
    Add-Content -Path $exclude -Value 'CS2X_VERSION.txt' -Encoding ascii
}
Set-Content -Path $marker -Value $version, $Repository -Encoding ascii
Write-Host "bdwgc $version is at $target"
