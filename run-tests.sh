#!/usr/bin/env bash
# BLEND IN — EditMode tests via the Unity Test Framework (spec sections 42, 51).
# Uses Unity's native batch test runner; results XML lands in TestResults/.
# Exit codes: 0 = all passed, 2 = tests failed, other = run error.
# Requirement: UNITY_PATH env var pointing at the Unity editor executable.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
: "${UNITY_PATH:?Set UNITY_PATH to the Unity editor executable, e.g. export UNITY_PATH=/path/to/Unity}"

mkdir -p "$SCRIPT_DIR/TestResults"

echo "[BLEND IN] Running EditMode tests…"
set +e
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -runTests \
  -testPlatform EditMode \
  -testResults "$SCRIPT_DIR/TestResults/editmode-results.xml" \
  -logFile -
CODE=$?
set -e

echo "[BLEND IN] Test runner exit code: $CODE"
echo "[BLEND IN] Results XML: $SCRIPT_DIR/TestResults/editmode-results.xml"

# Unity uses exit code 2 for failing tests; pass it through so CI sees the truth.
exit "$CODE"
