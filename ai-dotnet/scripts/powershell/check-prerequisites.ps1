<#
.SYNOPSIS
    Consolidated prerequisite checking script for .NET Full-Stack projects

.DESCRIPTION
    Validates the development environment and feature structure before
    running spec-driven development commands.

.PARAMETER Json
    Output results in JSON format

.PARAMETER RequireTasks
    Require tasks.md to exist (for implementation phase)

.PARAMETER IncludeTasks
    Include tasks.md in AVAILABLE_DOCS list

.PARAMETER PathsOnly
    Only output path variables (no validation)

.EXAMPLE
    .\check-prerequisites.ps1
    .\check-prerequisites.ps1 -Json
    .\check-prerequisites.ps1 -RequireTasks -IncludeTasks
#>

param(
    [switch]$Json,
    [switch]$RequireTasks,
    [switch]$IncludeTasks,
    [switch]$PathsOnly
)

$ErrorActionPreference = "Stop"

. "$PSScriptRoot\common.ps1"

$paths = Get-FeaturePaths

if (-not (Test-FeatureBranch -BranchName $paths.CURRENT_BRANCH -HasGit $paths.HAS_GIT)) {
    exit 1
}

if ($PathsOnly) {
    if ($Json) {
        @{
            REPO_ROOT    = $paths.REPO_ROOT
            BRANCH       = $paths.CURRENT_BRANCH
            FEATURE_DIR  = $paths.FEATURE_DIR
            FEATURE_SPEC = $paths.FEATURE_SPEC
            IMPL_PLAN    = $paths.IMPL_PLAN
            TASKS        = $paths.TASKS
        } | ConvertTo-Json -Compress
    } else {
        Write-Host "REPO_ROOT: $($paths.REPO_ROOT)"
        Write-Host "BRANCH: $($paths.CURRENT_BRANCH)"
        Write-Host "FEATURE_DIR: $($paths.FEATURE_DIR)"
        Write-Host "FEATURE_SPEC: $($paths.FEATURE_SPEC)"
        Write-Host "IMPL_PLAN: $($paths.IMPL_PLAN)"
        Write-Host "TASKS: $($paths.TASKS)"
    }
    exit 0
}

if (-not (Test-Path $paths.FEATURE_DIR)) {
    Write-Error "Feature directory not found: $($paths.FEATURE_DIR)`nRun /speckit.specify first to create the feature structure."
    exit 1
}

if (-not (Test-Path $paths.IMPL_PLAN)) {
    Write-Error "plan.md not found in $($paths.FEATURE_DIR)`nRun /speckit.plan first to create the implementation plan."
    exit 1
}

if ($RequireTasks -and -not (Test-Path $paths.TASKS)) {
    Write-Error "tasks.md not found in $($paths.FEATURE_DIR)`nRun /speckit.tasks first to create the task list."
    exit 1
}

$docs = @()
if (Test-Path $paths.RESEARCH) { $docs += "research.md" }
if (Test-Path $paths.DATA_MODEL) { $docs += "data-model.md" }
if ((Test-Path $paths.CONTRACTS_DIR) -and (Get-ChildItem $paths.CONTRACTS_DIR -ErrorAction SilentlyContinue | Select-Object -First 1)) {
    $docs += "contracts/"
}
if (Test-Path $paths.QUICKSTART) { $docs += "quickstart.md" }
if ($IncludeTasks -and (Test-Path $paths.TASKS)) { $docs += "tasks.md" }

if ($Json) {
    @{
        FEATURE_DIR    = $paths.FEATURE_DIR
        AVAILABLE_DOCS = $docs
    } | ConvertTo-Json -Compress
} else {
    Write-Host "FEATURE_DIR: $($paths.FEATURE_DIR)"
    Write-Host "AVAILABLE_DOCS:"
    Test-FileExists -Path $paths.RESEARCH -Label "research.md" | Out-Null
    Test-FileExists -Path $paths.DATA_MODEL -Label "data-model.md" | Out-Null
    Test-DirHasContent -Path $paths.CONTRACTS_DIR -Label "contracts/" | Out-Null
    Test-FileExists -Path $paths.QUICKSTART -Label "quickstart.md" | Out-Null
    if ($IncludeTasks) {
        Test-FileExists -Path $paths.TASKS -Label "tasks.md" | Out-Null
    }
}
