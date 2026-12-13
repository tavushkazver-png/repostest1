#!/usr/bin/env bash
# BLEND IN — release packaging (spec section 45).
# Packages existing build outputs into archives with SHA-256 checksums.
# This script NEVER invents archives: a missing build is reported and skipped,
# and the script exits non-zero if nothing was packaged.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
RELEASE_DIR="$SCRIPT_DIR/Builds/Release"
VERSION="${1:-0.1.0-foundation}"

mkdir -p "$RELEASE_DIR"
cd "$SCRIPT_DIR/Builds"

packaged=0

if [ -f Linux/BLEND_IN.x86_64 ]; then
  echo "[BLEND IN] Packaging Linux client…"
  tar -czf "$RELEASE_DIR/BLEND_IN-Linux-x86_64-$VERSION.tar.gz" \
      -C Linux BLEND_IN.x86_64 BLEND_IN_Data run.sh 2>/dev/null \
    || tar -czf "$RELEASE_DIR/BLEND_IN-Linux-x86_64-$VERSION.tar.gz" -C Linux BLEND_IN.x86_64 BLEND_IN_Data
  packaged=$((packaged + 1))
else
  echo "[BLEND IN] WARNING: Linux client build not found (Builds/Linux/BLEND_IN.x86_64). Skipped."
fi

if [ -f Windows/BLEND_IN.exe ]; then
  echo "[BLEND IN] Packaging Windows client…"
  zip -r "$RELEASE_DIR/BLEND_IN-Windows-x86_64-$VERSION.zip" \
      -j Windows/BLEND_IN.exe > /dev/null
  zip -r "$RELEASE_DIR/BLEND_IN-Windows-x86_64-$VERSION.zip" Windows/BLEND_IN_Data > /dev/null
  packaged=$((packaged + 1))
else
  echo "[BLEND IN] WARNING: Windows client build not found (Builds/Windows/BLEND_IN.exe). Skipped."
fi

if [ -f DedicatedServer/Linux/BLEND_IN_Server.x86_64 ]; then
  echo "[BLEND IN] Packaging Linux dedicated server…"
  tar -czf "$RELEASE_DIR/BLEND_IN-DedicatedServer-Linux-$VERSION.tar.gz" \
      -C DedicatedServer/Linux BLEND_IN_Server.x86_64 BLEND_IN_Server_Data
  packaged=$((packaged + 1))
else
  echo "[BLEND IN] WARNING: Dedicated server build not found. Skipped."
fi

if [ "$packaged" -eq 0 ]; then
  echo "[BLEND IN] ERROR: no build outputs found — nothing packaged."
  echo "[BLEND IN] Run build-linux.sh / build-windows.sh / build-server-linux.sh first."
  exit 1
fi

# Linux archives must preserve executable permissions: tar does; note it.
echo "[BLEND IN] Computing SHA-256 checksums…"
cd "$RELEASE_DIR"
sha256sum ./*.tar.gz ./*.zip > checksums.sha256 2>/dev/null || \
  shasum -a 256 ./*.tar.gz ./*.zip > checksums.sha256

echo "[BLEND IN] Packaged $packaged archive(s) into $RELEASE_DIR:"
ls -la "$RELEASE_DIR"
