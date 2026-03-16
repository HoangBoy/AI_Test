#!/usr/bin/env bash

set -e

JSON_MODE=false
SHORT_NAME=""
BRANCH_NUMBER=""
ARGS=()
i=1
while [ $i -le $# ]; do
    arg="${!i}"
    case "$arg" in
        --json) JSON_MODE=true ;;
        --short-name)
            i=$((i + 1)); SHORT_NAME="${!i}" ;;
        --number)
            i=$((i + 1)); BRANCH_NUMBER="${!i}" ;;
        --help|-h)
            echo "Usage: $0 [--json] [--short-name <name>] [--number N] <feature_description>"
            exit 0 ;;
        *) ARGS+=("$arg") ;;
    esac
    i=$((i + 1))
done

FEATURE_DESCRIPTION="${ARGS[*]}"
if [ -z "$FEATURE_DESCRIPTION" ]; then
    echo "Usage: $0 [--json] [--short-name <name>] [--number N] <feature_description>" >&2
    exit 1
fi

find_repo_root() {
    local dir="$1"
    while [ "$dir" != "/" ]; do
        if [ -d "$dir/.git" ] || [ -d "$dir/.specify" ]; then
            echo "$dir"
            return 0
        fi
        dir="$(dirname "$dir")"
    done
    return 1
}

SCRIPT_DIR="$(CDPATH="" cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT=$(find_repo_root "$SCRIPT_DIR") || REPO_ROOT="$(cd "$SCRIPT_DIR/../../.." && pwd)"

if [ -z "$BRANCH_NUMBER" ]; then
    highest=0
    specs_dir="$REPO_ROOT/specs"
    if [ -d "$specs_dir" ]; then
        for dir in "$specs_dir"/*; do
            [ -d "$dir" ] || continue
            dirname=$(basename "$dir")
            number=$(echo "$dirname" | grep -o '^[0-9]\+' || echo "0")
            number=$((10#$number))
            [ "$number" -gt "$highest" ] && highest=$number
        done
    fi
    
    branches=$(git branch -a 2>/dev/null || echo "")
    if [ -n "$branches" ]; then
        while IFS= read -r branch; do
            clean_branch=$(echo "$branch" | sed 's/^[* ]*//; s|^remotes/[^/]*/||')
            if echo "$clean_branch" | grep -q '^[0-9]\{3\}-'; then
                number=$(echo "$clean_branch" | grep -o '^[0-9]\{3\}' || echo "0")
                number=$((10#$number))
                [ "$number" -gt "$highest" ] && highest=$number
            fi
        done <<< "$branches"
    fi
    
    BRANCH_NUMBER=$((highest + 1))
fi

PADDED_NUMBER=$(printf "%03d" "$BRANCH_NUMBER")

if [ -z "$SHORT_NAME" ]; then
    SHORT_NAME=$(echo "$FEATURE_DESCRIPTION" | tr '[:upper:]' '[:lower:]' | \
        sed 's/[^a-z0-9 ]//g' | tr ' ' '-' | cut -c1-40)
fi

BRANCH_NAME="${PADDED_NUMBER}-${SHORT_NAME}"
SPECS_DIR="$REPO_ROOT/specs/$BRANCH_NAME"
SPEC_FILE="$SPECS_DIR/spec.md"

mkdir -p "$SPECS_DIR"

TEMPLATE="$REPO_ROOT/ai-dotnet/templates/spec-template.md"
if [ -f "$TEMPLATE" ]; then
    cp "$TEMPLATE" "$SPEC_FILE"
fi

if git rev-parse --git-dir >/dev/null 2>&1; then
    if ! git show-ref --verify --quiet "refs/heads/$BRANCH_NAME" 2>/dev/null; then
        git checkout -b "$BRANCH_NAME" 2>/dev/null || true
    fi
fi

if $JSON_MODE; then
    printf '{"BRANCH_NAME":"%s","SPEC_FILE":"%s","SPECS_DIR":"%s","NUMBER":%d,"SHORT_NAME":"%s"}\n' \
        "$BRANCH_NAME" "$SPEC_FILE" "$SPECS_DIR" "$BRANCH_NUMBER" "$SHORT_NAME"
else
    echo "BRANCH_NAME: $BRANCH_NAME"
    echo "SPEC_FILE: $SPEC_FILE"
    echo "SPECS_DIR: $SPECS_DIR"
    echo "NUMBER: $BRANCH_NUMBER"
    echo "SHORT_NAME: $SHORT_NAME"
fi
