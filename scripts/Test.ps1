[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$solutionPath = Join-Path $repoRoot 'CustomWidgets.sln'

# The solution build also proves that the test project is wired into the
# solution; dotnet test only runs the projects that carry IsTestProject.
Write-Host '==> Running the layout tests' -ForegroundColor Cyan
& dotnet test $solutionPath --configuration $Configuration --nologo

if ($LASTEXITCODE -ne 0) {
    throw 'dotnet test failed.'
}
