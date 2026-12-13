#!/usr/bin/env bash
# BLEND IN — Windows x86_64 client build (spec section 44).
# Requirements:
#   - Unity 6 LTS editor with the Windows Build Support module
#     (can run from Linux or macOS when the module is installed; otherwise run this
#     script on a Windows host — see build-windows.ps1 note in readmeai.md).
#   - UNITY_PATH env var pointing at the Unity editor executable.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
: "${UNITY_PATH:?Set UNITY_PATH to the Unity editor executable, e.g. export UNITY_PATH=/path/to/Unity}"

echo "[BLEND IN] Preparing project (settings, scenes, configs)…"
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -executeMethod BlendIn.Editor.CiPipeline.Prepare \
  -logFile -

echo "[BLEND IN] Building Windows client…"
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -executeMethod BlendIn.Editor.BuildPlayerEditor.BuildWindows \
  -logFile -

echo "[BLEND IN] Done. Output: $SCRIPT_DIR/Builds/Windows/"
