#!/bin/bash
# Mirror script for bidirectional sync between GitHub and GitLab
# This script mirrors changes from GitHub to GitLab and vice versa

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

GITHUB_REMOTE="github"
GITLAB_REMOTE="origin"

# Function to push to GitHub
push_github() {
    echo "🔄 Mirando cambios a GitHub..."
    if git push "$GITHUB_REMOTE" master 2>/dev/null; then
        echo "✅ Cambios enviados a GitHub"
    else
        echo "⚠️  No se pudieron enviar cambios a GitHub (puede que no haya cambios)"
    fi
}

# Function to push to GitLab
push_gitlab() {
    echo "🔄 Mirando cambios a GitLab..."
    if git push "$GITLAB_REMOTE" master 2>/dev/null; then
        echo "✅ Cambios enviados a GitLab"
    else
        echo "⚠️  No se pudieron enviar cambios a GitLab (puede que no haya cambios)"
    fi
}

# Check if there are changes to mirror
echo "=== Mirror de GitHub ↔ GitLab ==="
echo ""

# Always try to push to both (idempotent)
push_github
echo ""
push_gitlab
echo ""
echo "=== Mirror completed ==="