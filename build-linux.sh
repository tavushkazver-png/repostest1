#!/usr/bin/env bash
# BLEND IN — Linux x86_64 client build (spec section 44).
# Requirements:
#   - Unity 6 LTS editor with the Linux Build Support module.
#   - UNITY_PATH env var pointing at the Unity editor executable
#     (e.g. /Applications/Unity/Hub/Editor/6000.0.32f1/Unity.app/Contents/MacOS/Unity
#      or ~/Unity/Hub/Editor/6000.0.32f1/Editor/Unity).
# No hardcoded Unity paths, no sudo (spec section 4).
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
: "${UNITY_PATH:?Set UNITY_PATH to the Unity editor executable, e.g. export UNITY_PATH=/path/to/Unity}"

echo "[BLEND IN] Preparing project (settings, scenes, configs)…"
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -executeMethod BlendIn.Editor.CiPipeline.Prepare \
  -logFile -

echo "[BLEND IN] Building Linux client…"
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -executeMethod BlendIn.Editor.BuildPlayerEditor.BuildLinux \
  -logFile -

echo "[BLEND IN] Done. Output: $SCRIPT_DIR/Builds/Linux/"
