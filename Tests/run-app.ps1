<#
.SYNOPSIS
    Transpiles one test application with CS2X, builds it with a C compiler, runs it and shows how its
    output differs from expected.txt. A quick loop for working on a single application; the full
    run is "dotnet test --project Tests\CS2X.Tests\CS2X.Tests.csproj".

.EXAMPLE
    .\Tests\run-app.ps1 Arithmetic
    .\Tests\run-app.ps1 Arithmetic -Compiler msvc
    .\Tests\run-app.ps1 Arithmetic -Compiler all -NoBuild
#>
param(
    [Parameter(Mandatory = $true)] [string] $App,
    [string] $Compiler = 'gcc',
    [switch] $NoBuild,
    [int] $Lines = 40
)

$root = Split-Path -Parent $PSScriptRoot
$source = Join-Path $PSScriptRoot "Apps\$App"
$cli = Join-Path $root 'CS2X.CLI\bin\Debug\net10.0\CS2X.CLI.dll'
$output = Join-Path $root "artifacts\run\$App"
New-Item -ItemType Directory -Force $output | Out-Null

if (-not $NoBuild) {
    $buildLog = Join-Path $output 'dotnet-build.log'
    cmd /c "dotnet build `"$root\CS2X.CLI\CS2X.CLI.csproj`" -nologo -v q > `"$buildLog`" 2>&1"
    if ($LASTEXITCODE -ne 0) {
        Get-Content $buildLog | Select-String ' error ' | ForEach-Object { $_.Line -replace '\s*\[[^\]]*\]$', '' } | Sort-Object -Unique | Select-Object -First $Lines
        exit 1
    }
}

$compilers = if ($Compiler -eq 'all') { 'gcc', 'clang', 'msvc' } else { $Compiler -split ',' }
$failed = 0
foreach ($name in $compilers) {
    $stdout = Join-Path $output "$name.out.txt"
    $stderr = Join-Path $output "$name.err.txt"
    cmd /c "dotnet `"$cli`" `"$source`" -o `"$output`" -c $name --run -q > `"$stdout`" 2> `"$stderr`""
    $exitCode = $LASTEXITCODE

    $expectedFile = Join-Path $source 'expected.txt'
    $exitCodeFile = Join-Path $source 'exitcode.txt'
    $expected = if (Test-Path $expectedFile) { ([System.IO.File]::ReadAllText($expectedFile)) -replace "`r`n", "`n" } else { '' }
    $expectedExit = if (Test-Path $exitCodeFile) { [int](Get-Content $exitCodeFile -Raw).Trim() } else { 0 }
    $actual = ([System.IO.File]::ReadAllText($stdout)) -replace "`r`n", "`n"

    if ($actual -eq $expected -and $exitCode -eq $expectedExit) {
        Write-Host "$App [$name]: ok"
        continue
    }

    $failed++
    Write-Host "$App [$name]: FAILED (exit code $exitCode, expected $expectedExit)"
    Get-Content $stderr | Select-Object -First $Lines | ForEach-Object { Write-Host "  $_" }
    if ($actual -ne $expected) {
        $expectedLines = $expected -split "`n"
        $actualLines = $actual -split "`n"
        $shown = 0
        for ($i = 0; $i -lt [Math]::Max($expectedLines.Length, $actualLines.Length) -and $shown -lt 10; $i++) {
            $e = if ($i -lt $expectedLines.Length) { $expectedLines[$i] } else { '<end>' }
            $a = if ($i -lt $actualLines.Length) { $actualLines[$i] } else { '<end>' }
            if ($e -cne $a) {
                Write-Host "  line $($i + 1): expected [$e] actual [$a]"
                $shown++
            }
        }
    }
}

if ($failed -gt 0) { exit 1 }
