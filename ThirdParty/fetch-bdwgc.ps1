# Fetches the pinned BoehmGC (bdwgc) source release into ThirdParty/bdwgc.
# CS2X compiles the collector from source (extra/gc.c) with whichever C compiler is in use,
# so the same tree serves GCC, Clang and MSVC. Nothing outside this folder is touched.
param(
    [string]$Version = '8.2.12',
    [string]$Sha256 = '42E5194AD06AB6FFB806C83EB99C03462B495D979CDA782F3C72C08AF833CD4E',
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$target = Join-Path $root 'bdwgc'
$marker = Join-Path $target 'CS2X_VERSION.txt'

if ((Test-Path $marker) -and -not $Force) {
    if ((Get-Content $marker -TotalCount 1) -eq $Version) {
        Write-Host "bdwgc $Version is already present at $target"
        exit 0
    }
}

$archive = Join-Path $root "gc-$Version.tar.gz"
$url = "https://github.com/bdwgc/bdwgc/releases/download/v$Version/gc-$Version.tar.gz"
Write-Host "Downloading $url"
Invoke-WebRequest -Uri $url -OutFile $archive -UseBasicParsing

$hash = (Get-FileHash $archive -Algorithm SHA256).Hash
if ($hash -ne $Sha256) {
    Remove-Item $archive
    throw "SHA256 mismatch for gc-$Version.tar.gz: expected $Sha256 but got $hash"
}

if (Test-Path $target) { Remove-Item -Recurse -Force $target }
tar -xzf $archive -C $root
if ($LASTEXITCODE -ne 0) { throw "tar failed with exit code $LASTEXITCODE" }
Move-Item (Join-Path $root "gc-$Version") $target
Remove-Item $archive
Set-Content -Path $marker -Value $Version -Encoding ascii
Write-Host "bdwgc $Version extracted to $target"
