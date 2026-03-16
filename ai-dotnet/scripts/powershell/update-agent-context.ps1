<#
.SYNOPSIS
    Update agent context file for multi-agent support

.DESCRIPTION
    Creates or updates the .agent/agent.md file in the feature directory
    with current branch and context information.

.EXAMPLE
    .\update-agent-context.ps1
#>

$ErrorActionPreference = "Stop"

. "$PSScriptRoot\common.ps1"

$paths = Get-FeaturePaths

$agentDir = Join-Path $paths.FEATURE_DIR ".agent"
New-Item -Path $agentDir -ItemType Directory -Force | Out-Null

$agentFile = Join-Path $agentDir "agent.md"
$template = Join-Path $paths.REPO_ROOT "ai-dotnet" "templates" "agent-file-template.md"

if (-not (Test-Path $agentFile)) {
    if (Test-Path $template) {
        Copy-Item -Path $template -Destination $agentFile
        Write-Host "Created agent file: $agentFile"
    } else {
        $defaultContent = @"
# Agent Context

## Tính năng hiện tại
- Branch: <BRANCH_NAME>
- Trạng thái: Đang thực hiện

## Tài liệu liên quan
- spec.md
- plan.md
- tasks.md

## Ghi chú cho Agent
- Tuân thủ Constitution
- Sử dụng Clean Architecture
- Viết code theo .NET conventions
"@
        Set-Content -Path $agentFile -Value $defaultContent -Encoding UTF8
        Write-Host "Created agent file from inline template: $agentFile"
    }
}

# Replace placeholder with branch name
$branchName = $paths.CURRENT_BRANCH
$content = Get-Content -Path $agentFile -Raw
$content = $content -replace '<BRANCH_NAME>', $branchName
Set-Content -Path $agentFile -Value $content -Encoding UTF8

Write-Host "Updated agent context: $agentFile"
Write-Host "Feature directory: $($paths.FEATURE_DIR)"
Write-Host "Agent directory: $agentDir"
