# Platform Testing

## macOS

Tested on macOS arm64 with .NET SDK 9.0.313.

Result: PASS

- App restored, built, and launched.
- Pico 2 / RP2350 USB CDC device appeared.
- MicroPython test program streamed numeric values.
- App connected successfully.
- Numeric values were parsed and graphed.
- UI/chart behavior matched the Windows version.

Notes:
- macOS .NET RID observed: osx-arm64.
- Prefer `/dev/cu.usbmodem*` style ports for USB CDC connections.

Functionally it passed, but branding/app identity failed on macOS.

That is a different class of fail:

Core app behavior: PASS
macOS app identity / branding: FAIL

Specifically:

- Dock/taskbar icon did not use your logo
- Window icon/title did not use your logo/name
- macOS menu/title showed “Avalonia Application”

That is probably not a portability problem with the USB/dashboard code. It is likely missing app metadata/icon setup in the Avalonia desktop project.
