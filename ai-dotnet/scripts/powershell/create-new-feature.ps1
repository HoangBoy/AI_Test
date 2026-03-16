<#
.SYNOPSIS
    Create a new feature branch and spec directory for .NET Full-Stack projects

.DESCRIPTION
    Creates a new numbered feature branch and corresponding spec directory
    with the spec template pre-populated.

.PARAMETER FeatureDescription
    Description of the feature (used to generate branch name)

.PARAMETER ShortName
    Override the auto-generated short name

.PARAMETER Number
    Override the auto-detected feature number

.PARAMETER Json
    Output results in JSON format

.EXAMPLE
    .\create-new-feature.ps1 "User authentication with JWT"
    .\create-new-feature.ps1 -ShortName "auth-jwt" -Number 5 "JWT Authentication"
    .\create-new-feature.ps1 -Json "Payment processing"
#>

param(
    [Parameter(Position = 0, Mandatory = $true)]
    [string]$FeatureDescription,
    
    [string]$ShortName,
    [int]$Number = 0,
    [switch]$Json
)

$ErrorActionPreference = "Stop"

. "$PSScriptRoot\common.ps1"

$repoRoot = Get-RepoRoot

# Auto-detect next feature number
if ($Number -eq 0) {
    $highest = 0
    $specsDir = Join-Path $repoRoot "specs"
    
    if (Test-Path $specsDir) {
        Get-ChildItem -Path $specsDir -Directory | ForEach-Object {
            if ($_.Name -match '^(\d{3})-') {
                $n = [int]$Matches[1]
                if ($n -gt $highest) { $highest = $n }
            }
        }
    }
    
    # Check branches too
    try {
        $branches = git branch -a 2>$null
        if ($branches) {
            $branches | ForEach-Object {
                $cleanBranch = $_ -replace '^\*?\s*' -replace '^remotes/[^/]+/'
                if ($cleanBranch -match '^(\d{3})-') {
                    $n = [int]$Matches[1]
                    if ($n -gt $highest) { $highest = $n }
                }
            }
        }
    } catch {}
    
    $Number = $highest + 1
}

$paddedNumber = $Number.ToString("D3")

# Generate short name from description
if (-not $ShortName) {
    $ShortName = $FeatureDescription.ToLower() -replace '[^a-z0-9 ]', '' -replace '\s+', '-'
    if ($ShortName.Length -gt 40) {
        $ShortName = $ShortName.Substring(0, 40)
    }
}

$branchName = "$paddedNumber-$ShortName"
$specsDir = Join-Path $repoRoot "specs" $branchName
$specFile = Join-Path $specsDir "spec.md"

# Create specs directory
New-Item -Path $specsDir -ItemType Directory -Force | Out-Null

# Copy spec template
$template = Join-Path $repoRoot "ai-dotnet" "templates" "spec-template.md"
if (Test-Path $template) {
    Copy-Item -Path $template -Destination $specFile
} else {
    New-Item -Path $specFile -ItemType File -Force | Out-Null
}

# Create git branch
try {
    $branchExists = git show-ref --verify --quiet "refs/heads/$branchName" 2>$null
    if ($LASTEXITCODE -ne 0) {
        git checkout -b $branchName 2>$null
    }
} catch {}

if ($Json) {
    @{
        BRANCH_NAME = $branchName
        SPEC_FILE   = $specFile
        SPECS_DIR   = $specsDir
        NUMBER      = $Number
        SHORT_NAME  = $ShortName
    } | ConvertTo-Json -Compress
} else {
    Write-Host "BRANCH_NAME: $branchName"
    Write-Host "SPEC_FILE: $specFile"
    Write-Host "SPECS_DIR: $specsDir"
    Write-Host "NUMBER: $Number"
    Write-Host "SHORT_NAME: $ShortName"
}
