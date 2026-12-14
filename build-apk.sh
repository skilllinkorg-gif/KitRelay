#!/usr/bin/env bash
set -Eeuo pipefail
trap 'printf "Build stopped at line %s. Read the error above.\n" "$LINENO" >&2' ERR
cd "$(dirname "$0")"
project="$PWD/KitRelay/KitRelay.csproj"
tfm=net10.0-android
out="$PWD/artifacts"
mkdir -p "$out"
rm -f "$out/KitRelay.apk" "$out/KitRelay.apk.sha256"

# Keep these outside Git and separate from the Codespaces image SDK.
export DOTNET_ROOT="$HOME/.kitrelay/dotnet10"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export PATH="$DOTNET_ROOT:$PATH"
sdk="$HOME/.kitrelay/android-sdk"
jdk="$HOME/.kitrelay/jdk"
mkdir -p "$DOTNET_ROOT" "$sdk" "$jdk"

if [[ ! -x "$DOTNET_ROOT/dotnet" ]]; then
  curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$HOME/.kitrelay/dotnet-install.sh"
  bash "$HOME/.kitrelay/dotnet-install.sh" --channel 10.0 --quality GA --install-dir "$DOTNET_ROOT"
fi
# Ignore an unrelated global.json that might exist above the repository.
cd "$HOME/.kitrelay"
dotnet --version
dotnet workload install maui-android --skip-manifest-update
# Microsoft target installs both SDKs. Paths must be absolute.
dotnet build "$project" -t:InstallAndroidDependencies -f "$tfm" \
  -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$jdk" \
  -p:AcceptAndroidSDKLicenses=True

java_bin="$(find "$jdk" -type f -path '*/bin/java' | sort | head -n 1)"
if [[ ! -x "$java_bin" ]]; then
  echo "Java executable not found under $jdk" >&2
  exit 1
fi
export JAVA_HOME="$(dirname "$(dirname "$java_bin")")"
export PATH="$JAVA_HOME/bin:$PATH"

key="$HOME/.kitrelay/classroom.p12"
# Local classroom key only. Never upload it or use it for production.
if [[ ! -f "$key" ]]; then
  (umask 077; keytool -genkeypair -noprompt -storetype PKCS12 -keystore "$key" \
    -storepass kitrelay-classroom -keypass kitrelay-classroom -alias kitrelay \
    -keyalg RSA -keysize 2048 -validity 3650 -dname 'CN=KitRelay Classroom')
fi
publish_dir="$out/.publish"
rm -rf "$publish_dir"
dotnet publish "$project" -f "$tfm" -c Release -r android-arm64 -p:RuntimeIdentifiers=android-arm64 -o "$publish_dir" \
  -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$JAVA_HOME" \
  -p:AndroidPackageFormats=apk -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore="$key" -p:AndroidSigningKeyAlias=kitrelay \
  -p:AndroidSigningKeyPass=kitrelay-classroom -p:AndroidSigningStorePass=kitrelay-classroom

shopt -s nullglob nocaseglob
signed_files=("$publish_dir"/*-signed.apk)
if [[ ${#signed_files[@]} -ne 1 ]]; then
  echo "Expected one signed APK in $publish_dir" >&2
  exit 1
fi
signed="${signed_files[0]}"
signer="$(find "$sdk/build-tools" -type f -name apksigner | sort -V | tail -n 1)"
if [[ ! -x "$signer" ]]; then
  echo 'Android apksigner not found.' >&2
  exit 1
fi
"$signer" verify --verbose "$signed"
cp "$signed" "$out/KitRelay.apk"
(cd "$out" && sha256sum KitRelay.apk > KitRelay.apk.sha256)
ls -lh "$out/KitRelay.apk"
printf 'Ready: artifacts/KitRelay.apk\n'
