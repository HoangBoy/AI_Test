<#
.SYNOPSIS
    Setup implementation plan for a feature

.DESCRIPTION
    Creates the plan.md file from the plan template and returns
    relevant paths for the planning phase.

.PARAMETER Json
    Output results in JSON format

.EXAMPLE
    .\setup-plan.ps1
    .\setup-plan.ps1 -Json
#>

param(
    [switch]$Json
)

$ErrorActionPreference = "Stop"

. "$PSScriptRoot\common.ps1"

$paths = Get-FeaturePaths

if (-not (Test-FeatureBranch -BranchName $paths.CURRENT_BRANCH -HasGit $paths.HAS_GIT)) {
    exit 1
}

# Ensure feature directory exists
New-Item -Path $paths.FEATURE_DIR -ItemType Directory -Force | Out-Null

# Copy plan template
$template = Join-Path $paths.REPO_ROOT "ai-dotnet" "templates" "plan-template.md"
if (Test-Path $template) {
    Copy-Item -Path $template -Destination $paths.IMPL_PLAN
    Write-Host "Copied plan template to $($paths.IMPL_PLAN)"
} else {
    Write-Warning "Plan template not found at $template"
    New-Item -Path $paths.IMPL_PLAN -ItemType File -Force | Out-Null
}

if ($Json) {
    @{
        FEATURE_SPEC = $paths.FEATURE_SPEC
        IMPL_PLAN    = $paths.IMPL_PLAN
        SPECS_DIR    = $paths.FEATURE_DIR
        BRANCH       = $paths.CURRENT_BRANCH
        HAS_GIT      = $paths.HAS_GIT
    } | ConvertTo-Json -Compress
} else {
    Write-Host "FEATURE_SPEC: $($paths.FEATURE_SPEC)"
    Write-Host "IMPL_PLAN: $($paths.IMPL_PLAN)"
    Write-Host "SPECS_DIR: $($paths.FEATURE_DIR)"
    Write-Host "BRANCH: $($paths.CURRENT_BRANCH)"
    Write-Host "HAS_GIT: $($paths.HAS_GIT)"
}
