# Fetches the pinned libatomic_ops source release into ThirdParty/libatomic_ops.
# Only its headers are used, and only for one thing: a BoehmGC (bdwgc) with thread support built
# by Visual C++ takes its atomic operations from them. GCC and Clang build that collector with
# their own atomic intrinsics (GC_BUILTIN_ATOMIC) and do not need this folder, and a program
# that cannot start a thread needs it with no compiler. Nothing outside this folder is touched.
param(
    [string]$Version = '7.8.4',
    [string]$Sha256 = '2356E002E80EF695875E971D6A4FD8C61CA5C6FA4FD1BF31CCE54A269C8BFCD5',
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$target = Join-Path $root 'libatomic_ops'
$marker = Join-Path $target 'CS2X_VERSION.txt'

if ((Test-Path $marker) -and -not $Force) {
    if ((Get-Content $marker -TotalCount 1) -eq $Version) {
        Write-Host "libatomic_ops $Version is already present at $target"
        exit 0
    }
}

$archive = Join-Path $root "libatomic_ops-$Version.tar.gz"
$url = "https://github.com/bdwgc/libatomic_ops/releases/download/v$Version/libatomic_ops-$Version.tar.gz"
if (-not (Test-Path $archive)) {
    Write-Host "Downloading $url"
    Invoke-WebRequest -Uri $url -OutFile $archive -UseBasicParsing
}

$hash = (Get-FileHash $archive -Algorithm SHA256).Hash
if ($hash -ne $Sha256) {
    Remove-Item $archive
    throw "SHA256 mismatch for libatomic_ops-$Version.tar.gz: expected $Sha256 but got $hash"
}

if (Test-Path $target) { Remove-Item -Recurse -Force $target }
tar -xzf $archive -C $root
if ($LASTEXITCODE -ne 0) { throw "tar failed with exit code $LASTEXITCODE" }
Move-Item (Join-Path $root "libatomic_ops-$Version") $target
Remove-Item $archive
Set-Content -Path $marker -Value $Version -Encoding ascii
Write-Host "libatomic_ops $Version extracted to $target"
