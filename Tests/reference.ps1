<#
.SYNOPSIS
    Runs the test applications on the real .NET runtime and compares their output with expected.txt.

.DESCRIPTION
    The applications under Tests\Apps and Tests\Threads use only APIs that also exist in .NET, so
    .NET itself is the reference for what they must print. This script builds each application against the .NET base
    class library (instead of CS2X.CoreLib.C), runs it and reports differences from expected.txt.

    Use -Write to create or replace expected.txt (and exitcode.txt when the exit code is not 0)
    from the .NET output. Review the result before keeping it: applications that end with an
    unhandled exception print runtime-specific text to standard error, which is not compared.

.EXAMPLE
    .\Tests\reference.ps1                 # check every application
    .\Tests\reference.ps1 Arithmetic      # check one
    .\Tests\reference.ps1 Arithmetic -Write
#>
param(
    [string[]] $App,
    [switch] $Write
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
# The applications are under Tests\Apps and, those for threads, under Tests\Threads.
$sets = @((Join-Path $PSScriptRoot 'Apps'), (Join-Path $PSScriptRoot 'Threads'))
# A program under Tests\C is for what the C target has in native code of its own (two of them, Stopwatch and
# Processors, run on the other targets as well) and is checked only when it is named: some of them call native
# code, which .NET does not have.
$named = $sets + @((Join-Path $PSScriptRoot 'C'))
$work = Join-Path $root 'artifacts\reference'

if ($App) { $App = @($App | ForEach-Object { $_ -split ',' } | Where-Object { $_ }) }
if (-not $App) {
    $App = $sets | ForEach-Object { Get-ChildItem $_ -Directory } | Where-Object { Test-Path (Join-Path $_.FullName '*.csproj') } | ForEach-Object { $_.Name }
}

$failed = 0
foreach ($name in $App) {
    $source = $named | ForEach-Object { Join-Path $_ $name } | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $source) { Write-Host "$name : no such application"; $failed++; continue }

    $project = Join-Path $work $name
    New-Item -ItemType Directory -Force $project | Out-Null
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <AssemblyName>$name</AssemblyName>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <InvariantGlobalization>true</InvariantGlobalization>
    <NoWarn>`$(NoWarn);CS0649;CS0169;CS0414;CS1718</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$source\**\*.cs" Exclude="$source\obj\**;$source\bin\**" />
    <Compile Include="ReferenceSetup.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content (Join-Path $project "$name.Reference.csproj") -Encoding UTF8

    # CS2X programs write UTF-8; make .NET do the same when its output is redirected.
    @"
internal static class ReferenceSetup
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Initialize()
    {
        System.Console.OutputEncoding = new System.Text.UTF8Encoding(false);
    }
}
"@ | Set-Content (Join-Path $project 'ReferenceSetup.cs') -Encoding UTF8

    $log = Join-Path $project 'build.log'
    cmd /c "dotnet build `"$project`" -nologo -v q -c Release -o `"$project\out`" > `"$log`" 2>&1"
    if ($LASTEXITCODE -ne 0) {
        Write-Host "$name : does not build on .NET, see $log"
        $failed++
        continue
    }

    $actualFile = Join-Path $project 'actual.txt'
    cmd /c "dotnet `"$project\out\$name.dll`" > `"$actualFile`" 2> `"$project\stderr.txt`""
    $exitCode = $LASTEXITCODE
    $actual = ([System.IO.File]::ReadAllText($actualFile)) -replace "`r`n", "`n"

    # .NET ends with 0xE0434352 (Windows) or 134 (SIGABRT) on an unhandled exception; a CS2X program ends with 1.
    if ($exitCode -eq -532462766 -or $exitCode -eq 134) { $exitCode = 1 }

    $expectedFile = Join-Path $source 'expected.txt'
    $exitCodeFile = Join-Path $source 'exitcode.txt'
    if ($Write) {
        [System.IO.File]::WriteAllText($expectedFile, $actual)
        if ($exitCode -ne 0) { [System.IO.File]::WriteAllText($exitCodeFile, "$exitCode`n") }
        elseif (Test-Path $exitCodeFile) { Remove-Item $exitCodeFile }
        Write-Host "$name : wrote expected.txt (exit code $exitCode)"
        continue
    }

    $expected = if (Test-Path $expectedFile) { ([System.IO.File]::ReadAllText($expectedFile)) -replace "`r`n", "`n" } else { $null }
    $expectedExit = if (Test-Path $exitCodeFile) { [int](Get-Content $exitCodeFile -Raw).Trim() } else { 0 }
    if ($null -eq $expected) {
        Write-Host "$name : expected.txt is missing"
        $failed++
    }
    elseif ($expected -ne $actual) {
        Write-Host "$name : output differs from .NET (see $actualFile)"
        Compare-Object ($expected -split "`n") ($actual -split "`n") | Select-Object -First 20 | Format-Table -AutoSize | Out-String | Write-Host
        $failed++
    }
    elseif ($expectedExit -ne $exitCode) {
        Write-Host "$name : .NET exit code $exitCode, expected $expectedExit"
        $failed++
    }
    else {
        Write-Host "$name : matches .NET"
    }
}

if ($failed -gt 0) { exit 1 }
