# Changelog

All notable changes to **SpawnDev.BlazorJS.TangoADB** are documented here.

## 1.0.1 - unreleased

### Fixed

- `ScrcpyInjectTouchControlMessage.PointerId` and `ScrcpySetClipboardControlMessage.Sequence` are `BigInt<long>`
  (were `long`). Tango writes them with `setUint64`, which needs a JS `BigInt`; a `long` serialized as a JS number and
  `InjectTouch` threw `TypeError: Cannot mix BigInt and other types`. A `long` still converts implicitly.
- XML docs: 12 doc warnings per target (ambiguous / unresolved crefs, undocumented enum members).
- Demo: Install APK streams the picked `File` straight to the device (it copied the APK into .NET and back); the
  Files page releases the JS handles of each listing it replaces; nullable warnings.

### Tests

- The Verification page also serializes an InjectTouch message and checks its 32 bytes (red-checked: with
  `PointerId` as `long` it reports 19/20).

## 1.0.0

First release. A SpawnDev.BlazorJS wrapper around [Tango](https://github.com/yume-chan/ya-webadb)
(`@yume-chan/ya-webadb`) - ADB over WebUSB, from Blazor WebAssembly.

### Features

- **Connect & authenticate** Android devices over WebUSB (`AdbDaemonWebUsbDeviceManager`,
  `AdbDaemonTransport.Authenticate`, `AdbWebCredentialStore`) - hardware-verified on a Quest 3S.
- **Shell / subprocess** - `Adb.Subprocess` (none + shell v2 protocols, `SpawnWaitText`, streaming stdio).
- **File transfer (sync)** - `Adb.Sync()` push/pull/list/stat (`AdbSync`, `AdbSyncEntry`).
- **Package manager** - install (incl. `PushAndInstallStream` for browser files), uninstall, sessions.
- **Power** - reboot / recovery / bootloader / sideload / power off.
- **scrcpy screen mirroring** - `AdbScrcpyClient`, `WebCodecsVideoDecoder` / `TinyH264Decoder`,
  control-message writer + Android input enums.
- **Android utilities** (`TangoADB.AndroidBin.*`) - PackageManager, Settings, ActivityManager, Cmd,
  DumpSys, Logcat, DemoMode, OverlayDisplay, IntentBuilder, AdbBackup, BugReport.
- `TangoService` + `AddTangoADB()` for a managed connect/authenticate/disconnect lifecycle.
- `Tango.Init()` loads a single committed ESM bundle (`wwwroot/tango-adb.js`) produced by
  `bundle/rebundle.cs`; `Tango.BundledLibraryVersion` reports the bundled `@yume-chan/adb` version.

### Bundled @yume-chan versions

`@yume-chan/adb` 2.6.0, `adb-daemon-webusb` 2.3.2, `adb-credential-web` 2.1.0, `android-bin` 2.1.0,
`scrcpy` 2.3.0, `adb-scrcpy` 2.3.2, `scrcpy-decoder-webcodecs` 2.5.3, `scrcpy-decoder-tinyh264` 2.1.0,
`stream-extra` 2.6.1, `struct` 2.3.2, `event` 2.0.0. scrcpy server: 3.3.1.

### Requirements

- A Chromium-based browser (Chrome / Edge / Opera) over a **secure context** (HTTPS, or `localhost`).
- SpawnDev.BlazorJS 3.5.13; target frameworks net8.0 / net9.0 / net10.0.
