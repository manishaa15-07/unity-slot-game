#!/bin/bash
# macOS setup: installs what the project needs, then opens it. Safe to run again.
set -e
PROJECT="$(cd "$(dirname "$0")" && pwd)"
EDITORS="/Applications/Unity/Hub/Editor"

find_editor() {
  ls "$EDITORS" 2>/dev/null | grep '^6000\.' | sort -t. -k2,2n -k3,3n |
    while read -r v; do [ -x "$EDITORS/$v/Unity.app/Contents/MacOS/Unity" ] && echo "$v"; done | tail -1
}

# Homebrew is often not on PATH when a script is double-clicked.
export PATH="/opt/homebrew/bin:/usr/local/bin:$PATH"
if ! command -v brew >/dev/null; then
  echo "Install Homebrew from https://brew.sh, then run this again."; exit 1
fi

echo "1/4 Unity Hub";  [ -d "/Applications/Unity Hub.app" ] || brew install --cask unity-hub
echo "2/4 Unity CLI";  command -v unity >/dev/null || brew install --cask unity-cli

echo "3/4 Unity 6 LTS with Web build support (large download)"
VERSION="$(find_editor || true)"
if [ -z "$VERSION" ]; then
  unity install lts -m webgl
elif [ ! -d "$EDITORS/$VERSION/PlaybackEngines/WebGLSupport" ]; then
  unity install-modules -e "$VERSION" -m webgl
fi
VERSION="$(find_editor || true)"
[ -n "$VERSION" ] || { echo "Unity 6 not found. Install it from Unity Hub, then run this again."; exit 1; }

echo "4/4 Python (to serve the WebGL build)"
command -v python3 >/dev/null || brew install python

open -a "Unity Hub"
read -r -p "Sign in to Unity Hub and activate a free Personal licence, then press Enter "
open -n "$EDITORS/$VERSION/Unity.app" --args -projectPath "$PROJECT"
