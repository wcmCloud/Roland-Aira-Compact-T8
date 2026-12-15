#!/usr/bin/env bash
# Publishes the browser (WebAssembly) build and zips it as a static site: index.html at the zip root, plus README and licences.
# Usage: scripts/package-browser.sh [output.zip]      (needs the .NET SDK and the wasm-tools workload)
# By default the app runs on the interpreter (no AOT). AOT=1 scripts/package-browser.sh adds partial AOT (see
# T8.Editor.Browser.csproj): ~3x faster audio rendering but +10 MB, and in our test the About icon (a SkiaSharp image
# decode) failed with "Unable to load bitmap", so it is not the default.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
out="${1:-$root/artifacts/T8Editor-web.zip}"
stage="$(mktemp -d)"
trap 'rm -rf "$stage"' EXIT

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 AVALONIA_TELEMETRY_OPTOUT=1
aot=()
[ "${AOT:-0}" = "1" ] && aot=(-p:RunAOTCompilation=true)
dotnet publish "$root/src/T8.Editor.Browser" -c Release ${aot[@]+"${aot[@]}"} -o "$stage/publish"

site="$stage/site"
cp -R "$stage/publish/wwwroot" "$site"
cp "$root/src/T8.Editor.Browser/dist/README.txt" "$site/README.txt"
cp "$root/LICENSE-MIT" "$root/LICENSE-GPL-3.0" "$site/"
mkdir -p "$site/licenses/offline-samples"
cp "$root/src/T8.Audio/Samples/LICENSE" "$root/src/T8.Audio/Samples/README.md" "$root/src/T8.Audio/Samples/manifest.json" "$site/licenses/offline-samples/"

# The Roland factory patterns must never ship in the browser output.
if find "$site" -iname '*original presets*' | grep -q .; then echo "original presets found in the site" >&2; exit 1; fi

mkdir -p "$(dirname "$out")"
rm -f "$out"
(cd "$site" && zip -qr -X "$out" .)
echo "Wrote $out"
