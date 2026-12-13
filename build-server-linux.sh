#!/usr/bin/env bash
# BLEND IN — Linux dedicated server build (spec section 44, Dedicated Server).
# Requirements:
#   - Unity 6 LTS editor with the "Linux Server" build module installed.
#     If the module is missing, Unity fails with a clear error — this script does
#     not fake a server build (spec section 45).
#   - UNITY_PATH env var pointing at the Unity editor executable.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
: "${UNITY_PATH:?Set UNITY_PATH to the Unity editor executable, e.g. export UNITY_PATH=/path/to/Unity}"

echo "[BLEND IN] Preparing project (settings, scenes, configs)…"
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -executeMethod BlendIn.Editor.CiPipeline.Prepare \
  -logFile -

echo "[BLEND IN] Building Linux dedicated server (server subtarget)…"
"$UNITY_PATH" -batchmode -nographics \
  -projectPath "$SCRIPT_DIR" \
  -executeMethod BlendIn.Editor.BuildPlayerEditor.BuildDedicatedServer \
  -logFile -

echo "[BLEND IN] Done. Output: $SCRIPT_DIR/Builds/DedicatedServer/Linux/"
echo "[BLEND IN] Headless launch flags (Phase 3 wiring): -port -maxplayers -npccount -map -duration -servername"
