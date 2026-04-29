# Platform Testing

## macOS

Functional result: PASS

- Built and launched on macOS arm64 with .NET SDK 9.0.313.
- Pico 2 / RP2350 USB CDC device appeared.
- MicroPython test program streamed numeric values.
- App connected successfully.
- Numeric values parsed and graphed.
- UI/chart behavior matched Windows.

Branding/package result: OPEN

- Window title is correct.
- Running via `dotnet run` shows generic macOS executable/Dock identity.
- Proper Dock icon/menu identity should be handled later by packaging a `.app` bundle with `Info.plist` and `.icns`.

## Linux

Functional result: PASS

Environment:

- OS: Ubuntu 24.04
- RID: linux-x64
- .NET SDK: 9.0.203
- .NET runtime: 9.0.4

Result:

- App restored, built, and launched.
- Pico / RP2350 USB CDC device appeared.
- MicroPython test program streamed numeric values.
- App connected successfully.
- Numeric values parsed and graphed.
- UI/chart behavior matched Windows and macOS.

Notes:

- Linux serial device path is expected to be `/dev/ttyACM*` or `/dev/ttyUSB*`.
- If another Linux machine cannot open the port, check `dialout` group membership.
- If testing becomes flaky, check for ModemManager interference.
