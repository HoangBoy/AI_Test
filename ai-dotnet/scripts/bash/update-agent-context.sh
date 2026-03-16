#!/usr/bin/env bash

set -e

SCRIPT_DIR="$(CDPATH="" cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
source "$SCRIPT_DIR/common.sh"

eval $(get_feature_paths)

AGENT_DIR="$FEATURE_DIR/.agent"
mkdir -p "$AGENT_DIR"

AGENT_FILE="$AGENT_DIR/agent.md"
TEMPLATE="$(get_repo_root)/ai-dotnet/templates/agent-file-template.md"

if [[ ! -f "$AGENT_FILE" ]]; then
    if [[ -f "$TEMPLATE" ]]; then
        cp "$TEMPLATE" "$AGENT_FILE"
        echo "Created agent file: $AGENT_FILE"
    else
        cat > "$AGENT_FILE" << 'AGENT_TEMPLATE'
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
AGENT_TEMPLATE
        echo "Created agent file from inline template: $AGENT_FILE"
    fi
fi

BRANCH_NAME=$(get_current_branch)
sed -i "s/<BRANCH_NAME>/$BRANCH_NAME/g" "$AGENT_FILE" 2>/dev/null || \
    sed "s/<BRANCH_NAME>/$BRANCH_NAME/g" "$AGENT_FILE" > "$AGENT_FILE.tmp" && mv "$AGENT_FILE.tmp" "$AGENT_FILE"

echo "Updated agent context: $AGENT_FILE"
echo "Feature directory: $FEATURE_DIR"
echo "Agent directory: $AGENT_DIR"
