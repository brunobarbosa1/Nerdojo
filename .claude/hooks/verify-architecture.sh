#!/usr/bin/env bash
# Stop hook (ADR 0031): when the agent finishes a task that touched code, build and run the
# architecture tests. On failure, exit 2 so Claude Code shows the errors to the agent and it keeps working.
# Gives up after 3 consecutive failed attempts in the same session to avoid infinite loops.

set -uo pipefail

project_dir="${CLAUDE_PROJECT_DIR:-$(pwd)}"
# Monorepo: the .NET solution lives in Backend/.
backend_dir="$project_dir/Backend"
cd "$backend_dir" || exit 0

input="$(cat)"
session_id="$(printf '%s' "$input" | sed -n 's/.*"session_id"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p')"
state_dir="$project_dir/.claude/.verify-state"
attempts_file="$state_dir/${session_id:-default}.attempts"
mkdir -p "$state_dir"

# Only verify when code, projects or SQL changed (works only inside a git repository).
if git rev-parse --is-inside-work-tree >/dev/null 2>&1; then
  if ! git status --porcelain | grep -Eq '\.(cs|csproj|props|sql|slnx)$'; then
    rm -f "$attempts_file"
    exit 0
  fi
fi

attempts=0
[ -f "$attempts_file" ] && attempts="$(cat "$attempts_file")"
if [ "$attempts" -ge 3 ]; then
  echo "verify-architecture: 3 failed attempts in a row; stopping automatic verification. Run /verify and report the remaining failures to the user." >&2
  rm -f "$attempts_file"
  exit 0
fi

log="$(mktemp)"

if ! dotnet build -nologo -v quiet >"$log" 2>&1; then
  echo $((attempts + 1)) >"$attempts_file"
  {
    echo "BUILD FAILED. Fix these errors before finishing (do not weaken analyzers or tests):"
    grep -E 'error [A-Z]+[0-9]+' "$log" | sort -u | head -40
  } >&2
  rm -f "$log"
  exit 2
fi

if ! dotnet test --no-build -nologo -v quiet --filter "FullyQualifiedName~ArchTests" >"$log" 2>&1; then
  echo $((attempts + 1)) >"$attempts_file"
  {
    echo "ARCHITECTURE TESTS FAILED. Each message names the violated rule and the offending types."
    echo "Fix the code to follow docs/conventions (never change the rule without an ADR):"
    grep -E 'Failed |Rule violated|Offending types|^\s{2,}[A-Za-z]+\.' "$log" | head -60
  } >&2
  rm -f "$log"
  exit 2
fi

rm -f "$log" "$attempts_file"
exit 0
