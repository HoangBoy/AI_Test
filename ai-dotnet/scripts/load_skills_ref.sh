#!/usr/bin/env bash
# Load skills references cho AI agents
# Usage: source load_skills_ref.sh [skill_name]

SCRIPT_DIR="$(CDPATH="" cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
AI_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
SKILLS_DIR="$AI_DIR/skills"

load_skill() {
    local skill_name="$1"
    local skill_dir="$SKILLS_DIR/$skill_name"
    
    if [[ ! -d "$skill_dir" ]]; then
        echo "ERROR: Skill '$skill_name' not found in $SKILLS_DIR" >&2
        return 1
    fi
    
    echo "=== Loading skill: $skill_name ==="
    
    # Load SKILL.md
    if [[ -f "$skill_dir/SKILL.md" ]]; then
        echo "--- SKILL.md ---"
        cat "$skill_dir/SKILL.md"
        echo ""
    fi
    
    # Load all references
    if [[ -d "$skill_dir/references" ]]; then
        for ref_file in "$skill_dir/references"/*.md; do
            if [[ -f "$ref_file" ]]; then
                echo "--- $(basename "$ref_file") ---"
                cat "$ref_file"
                echo ""
            fi
        done
    fi
    
    echo "=== Skill loaded: $skill_name ==="
}

list_skills() {
    echo "Available skills:"
    for skill_dir in "$SKILLS_DIR"/*/; do
        if [[ -d "$skill_dir" ]]; then
            local skill_name=$(basename "$skill_dir")
            local description=""
            if [[ -f "$skill_dir/SKILL.md" ]]; then
                description=$(head -3 "$skill_dir/SKILL.md" | grep -v '^#' | head -1)
            fi
            echo "  - $skill_name: $description"
        fi
    done
}

if [[ $# -eq 0 ]]; then
    list_skills
elif [[ "$1" == "--all" ]]; then
    for skill_dir in "$SKILLS_DIR"/*/; do
        if [[ -d "$skill_dir" ]]; then
            load_skill "$(basename "$skill_dir")"
        fi
    done
else
    load_skill "$1"
fi
