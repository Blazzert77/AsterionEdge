#!/bin/sh
# Builds the Android application. Debian/Ubuntu: apt install aapt apksigner zipalign dalvik-exchange libandroid-23-java default-jdk
# usage: build.sh <keystore.jks> <password file> <output.apk>     The keystore is never stored in this repository.
set -eu
here=$(cd "$(dirname "$0")" && pwd); jar=/usr/lib/android-sdk/platforms/android-23/android.jar; out=$(mktemp -d); trap 'rm -rf "$out"' EXIT
mkdir "$out/classes"
javac -nowarn -source 8 -target 8 -encoding UTF-8 -bootclasspath "$jar" -d "$out/classes" "$here"/src/fr/asterion/edge/*.java
dalvik-exchange --dex --min-sdk-version=24 --output="$out/classes.dex" "$out/classes"
# Android 11+ wants resources.arsc stored without compression.
aapt package -f -0 arsc -M "$here/AndroidManifest.xml" -S "$here/res" -I "$jar" -F "$out/raw.apk"
(cd "$out" && aapt add raw.apk classes.dex >/dev/null)
zipalign -f 4 "$out/raw.apk" "$out/aligned.apk"
apksigner sign --ks "$1" --ks-pass "file:$2" --out "$3" "$out/aligned.apk"
rm -f "$3.idsig"
