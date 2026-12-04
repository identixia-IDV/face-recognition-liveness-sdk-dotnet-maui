#!/usr/bin/env bash
# Downloads com.identixia:facesdk-engine:1.3.0 from GitHub Packages into Platforms/Android/libs/
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/Platforms/Android/libs"
AAR="$OUT/facesdk-engine-1.3.0.aar"
mkdir -p "$OUT"

if [[ -f "$AAR" ]]; then
  echo "Already present: $AAR"
  exit 0
fi

USER="${GPR_USER:-}"
KEY="${GPR_KEY:-}"
if [[ -z "$USER" || -z "$KEY" ]]; then
  # Fall back to ~/.gradle/gradle.properties
  PROPS="${HOME}/.gradle/gradle.properties"
  if [[ -f "$PROPS" ]]; then
    USER="${USER:-$(grep -E '^gpr\.user=' "$PROPS" | cut -d= -f2-)}"
    KEY="${KEY:-$(grep -E '^gpr\.key=' "$PROPS" | cut -d= -f2-)}"
  fi
fi

if [[ -z "$USER" || -z "$KEY" ]]; then
  echo "Set GPR_USER and GPR_KEY (read:packages) or put gpr.user / gpr.key in ~/.gradle/gradle.properties" >&2
  exit 1
fi

URL="https://maven.pkg.github.com/identixia-IDV/facesdk-android/com/identixia/facesdk-engine/1.3.0/facesdk-engine-1.3.0.aar"
echo "Downloading facesdk-engine 1.3.0 …"
curl -fsSL -u "${USER}:${KEY}" "$URL" -o "$AAR"
ls -la "$AAR"
