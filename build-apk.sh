#!/usr/bin/env bash
set -Eeuo pipefail
trap 'printf "Build stopped at line %s. See the first compiler or SDK error above.\n" "$LINENO" >&2' ERR
cd "$(dirname "$0")"
project="$PWD/KitRelay/KitRelay.csproj"
out="$PWD/artifacts"
root="$HOME/.kitrelay"
export DOTNET_ROOT="$root/dotnet10"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export PATH="$DOTNET_ROOT:$PATH"
sdk="$root/android-sdk"
jdk="$root/jdk"
mkdir -p "$out" "$DOTNET_ROOT" "$sdk" "$jdk"
if [[ ! -x "$DOTNET_ROOT/dotnet" ]]; then
  curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$root/dotnet-install.sh"
  bash "$root/dotnet-install.sh" --channel 10.0 --quality GA --install-dir "$DOTNET_ROOT"
fi
cd "$root"
dotnet --version
dotnet workload install maui-android --skip-manifest-update
dotnet build "$project" -t:InstallAndroidDependencies -f net10.0-android \
 -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$jdk" -p:AcceptAndroidSDKLicenses=True
java_bin="$(find "$jdk" -type f -path '*/bin/java' | sort | sed -n '1p')"
[[ -x "$java_bin" ]] || { echo 'Java executable not found.' >&2; exit 1; }
export JAVA_HOME="$(dirname "$(dirname "$java_bin")")"
export PATH="$JAVA_HOME/bin:$PATH"
key="$root/classroom.p12"
if [[ ! -f "$key" ]]; then
  (umask 077; keytool -genkeypair -noprompt -storetype PKCS12 -keystore "$key" \
   -storepass kitrelay-classroom -keypass kitrelay-classroom -alias kitrelay \
   -keyalg RSA -keysize 2048 -validity 3650 -dname 'CN=KitRelay Classroom')
fi
publish_dir="$(mktemp -d "$out/.kitrelay-publish.XXXXXXXX")"
trap 'rm -rf -- "$publish_dir"' EXIT
dotnet publish "$project" -f net10.0-android -c Release -r android-arm64 -p:RuntimeIdentifiers=android-arm64 -o "$publish_dir" \
 -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$JAVA_HOME" \
 -p:AndroidPackageFormats=apk -p:AndroidKeyStore=true -p:AndroidSigningKeyStore="$key" \
 -p:AndroidSigningKeyAlias=kitrelay -p:AndroidSigningKeyPass=kitrelay-classroom -p:AndroidSigningStorePass=kitrelay-classroom
shopt -s nullglob nocaseglob
signed=("$publish_dir"/*-signed.apk)
[[ ${#signed[@]} -eq 1 ]] || { echo 'Expected one signed APK.' >&2; exit 1; }
signer="$(find "$sdk/build-tools" -type f -name apksigner | sort -V | tail -n 1)"
[[ -x "$signer" ]] || { echo 'Android apksigner not found.' >&2; exit 1; }
"$signer" verify --verbose "${signed[0]}"
cp "${signed[0]}" "$out/KitRelay.apk.new"
mv -f -- "$out/KitRelay.apk.new" "$out/KitRelay.apk"
(cd "$out" && sha256sum KitRelay.apk > KitRelay.apk.sha256)
ls -lh "$out/KitRelay.apk"
printf 'Ready: artifacts/KitRelay.apk (KitRelay 4.0.0)\n'
