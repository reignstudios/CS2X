# Fetches the pinned BoehmGC (bdwgc) source into ThirdParty/bdwgc: one commit of the branch
# "reignstudios_patches" of https://github.com/reignstudios/bdwgc, a fork that is the master of
# bdwgc/bdwgc plus the patches CS2X needs. ThirdParty/bdwgc is a git clone of the fork, so a
# patch is made and tested right there.
#
# CS2X compiles the collector from source (extra/gc.c) with whichever C compiler is in use,
# so the same tree serves GCC, Clang and MSVC. Nothing outside this folder is touched.
#
# The commit is written to ThirdParty/bdwgc/CS2X_VERSION.txt, and CS2X builds a collector of
# its own for every such version (CBuilder.BuildBoehm), so moving the pin rebuilds it.
#
# BoehmGC is patched only for a bug that blocks something (AGENTS.md). To patch it then:
# commit on the branch reignstudios_patches in ThirdParty/bdwgc, build and
# test CS2X against it (CS2X_TEST_GC=boehm), fetch and merge before pushing, never rebase or
# force-push, push to the fork only (no pull request to bdwgc/bdwgc), then put the new commit
# in $Commit below.
#
# The branch is kept current with the master of https://github.com/bdwgc/bdwgc the same way:
# merge upstream master into it, build CS2X and run the suite under --gc boehm, push, then
# put the new commit in $Commit below.
param(
    [string]$Repository = 'https://github.com/reignstudios/bdwgc',
    [string]$Branch = 'reignstudios_patches',
    [string]$Commit = 'f92af3a3d6de644e0adb7fa9f8705337120b4962',
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$target = Join-Path $root 'bdwgc'
$marker = Join-Path $target 'CS2X_VERSION.txt'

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
    if ((Get-Content $marker -TotalCount 1) -eq $Commit) {
        Write-Host "bdwgc $Commit is already present at $target"
        exit 0
    }
}

$isClone = Test-Path (Join-Path $target '.git')
if ($isClone) {
    $origin = Invoke-Git -C $target remote get-url origin
    if ("$origin".TrimEnd('/') -ne $Repository.TrimEnd('/')) {
        throw "$target is a clone of $origin, not of $Repository. Move it away, or give -Repository."
    }
    # Work in progress is the developer's: a checkout must not take it along or lose it.
    $changes = Invoke-Git -C $target status --porcelain --untracked-files=no
    if ($changes) { throw "$target has changes that are not committed:`n$($changes -join "`n")`nCommit them or put them aside first." }
    Write-Host "Fetching $Branch from $Repository"
    Invoke-Git -C $target fetch --quiet origin "+refs/heads/${Branch}:refs/remotes/origin/$Branch" | Out-Null
}
else {
    # What is there is a source release an earlier version of this script unpacked, or nothing.
    if (Test-Path $target) { Remove-Item -Recurse -Force $target }
    Write-Host "Cloning $Repository ($Branch)"
    Invoke-Git clone --quiet --branch $Branch --single-branch $Repository $target | Out-Null
}

# The pin must be a commit of that branch: a commit of anything else is not what CS2X was tested with.
$previous = $ErrorActionPreference
$ErrorActionPreference = 'Continue'
& git -C $target merge-base --is-ancestor $Commit "refs/remotes/origin/$Branch" 2>&1 | Out-Null
$onBranch = $LASTEXITCODE -eq 0
$ErrorActionPreference = $previous
if (-not $onBranch) { throw "Commit $Commit is not on the branch $Branch of $Repository." }

Invoke-Git -C $target checkout --quiet --detach $Commit | Out-Null
$head = Invoke-Git -C $target rev-parse HEAD
if ("$head".Trim() -ne $Commit) { throw "The checkout is at $head, not at $Commit." }

# The marker is not part of the fork: keep it out of "git status" there.
$exclude = Join-Path $target '.git\info\exclude'
if (-not ((Test-Path $exclude) -and (Select-String -Path $exclude -Pattern '^CS2X_VERSION\.txt$' -Quiet))) {
    Add-Content -Path $exclude -Value 'CS2X_VERSION.txt' -Encoding ascii
}
Set-Content -Path $marker -Value $Commit, "$Repository $Branch" -Encoding ascii
Write-Host "bdwgc $Commit ($Branch) is at $target"
