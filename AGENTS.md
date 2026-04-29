# AGENTS.md — USBDashboard

## Project

USBDashboard is a cross-platform desktop USB dashboard for MCU / instrument modules.

Primary stack:

- .NET 9
- C#
- Avalonia UI
- LiveCharts
- USB CDC / serial transport
- MicroPython / RP2350-class test devices

Target platforms:

- Windows
- macOS
- Linux

The goal is one shared codebase. Do not create separate Mac/Linux/Windows forks.

---

## Current project stage

This repo is at an early functional prototype / handoff checkpoint.

Known working baseline:

- Avalonia desktop app builds and launches.
- USB serial / COM ports can be enumerated.
- USB CDC serial connection can be opened.
- Serial RX loop works.
- Chunked input is reconstructed into lines.
- Numeric text lines are parsed.
- Numeric values are pushed into UI / chart pipeline.
- LiveCharts works when compatible package versions are used.
- Pico / RP2350-class MicroPython test firmware can stream usable test values.

Current high-priority work:

1. Stabilize connect/disconnect state handling.
2. Preserve cross-platform serial enumeration behavior.
3. Prepare Mac/Linux test reports.
4. Define protocol v1.
5. Improve test firmware handshake/start/stop behavior.
6. Add raw hex/debug viewing later.

---

## Architecture intent

Keep the architecture layered.

Expected solution structure:

```text
USBDashboard.sln
Device.Core/
Device.Transport/
USBDashboard.Desktop/
docs/

Responsibilities:

USBDashboard.Desktop
  Avalonia UI only.
  ViewModels, XAML, charts, visible state.
  Avoid transport/platform hacks here.

Device.Core
  Device sessions.
  Protocol parsing.
  Capability modeling.
  Device state.
  Cross-platform logic.

Device.Transport
  Serial port enumeration.
  Serial connection helpers.
  Platform-specific transport differences behind clean abstractions.

The system should be modeled by capabilities, not hard-coded device names.

Examples of capabilities:

VM
OM
VS
CS
PWR
I2C
CFG
EEPROM
RAW_DEBUG
Non-negotiable design rules
One codebase

Do not create platform-specific application forks.

Correct:

shared code + small platform abstraction

Incorrect:

Mac app copy
Linux app copy
Windows app copy

Classify every platform issue as one of:

shared code fix
platform adapter fix
docs/setup issue
local machine issue
Keep raw port identity separate from UI text

Never use decorated UI text as transport data.

Correct:

PortName = "COM5"
DisplayName = "COM5 (Connected)"

Incorrect:

OpenSerialPort("COM5 (Connected)")
Avoid fragile startup dependencies

Avalonia startup crashes have previously been caused by:

bad converters
invalid XAML resources
incompatible control properties
incompatible package versions
LiveCharts / Avalonia runtime mismatch

Avoid adding startup-critical converters or fragile global resources unless necessary.

Prefer simple bindings, ViewModel state, and styles/selectors that fail safely.

Do not mutate the same bound state inside reaction logic

Avoid feedback loops such as:

UI sets IsConnected
logic reacts
logic sets IsConnected again

Prefer explicit state-machine transitions:

Disconnected
Connecting
Connected
Disconnecting
Error
Avoid UI / ViewModel instance mismatch

A previous difficult bug involved the UI toggling one PortViewModel instance while connection logic observed another.

When modifying port refresh or subscriptions, verify:

AvailablePorts instances are the same instances used by the UI.
PropertyChanged subscriptions are attached to the active instances.
RefreshPorts() does not silently replace objects without reconnecting logic.
Existing connection state is preserved when refreshing ports.
Branch workflow

Use branches for OS testing and integration.

Suggested branches:

main
baseline/usb-dashboard-v0.1-working
test/macos-usb-dashboard
test/linux-usb-dashboard
integration/cross-platform-usb

Rules:

Do not make large changes directly on main.
OS test branches are for testing and minimal fixes.
Bring clean shared changes into integration/cross-platform-usb.
Preserve Windows behavior when fixing Mac/Linux issues.
Commit small logical changes.
Include test notes in commit messages or docs.
Agent roles
macOS test agent

Goal:

Build and test USBDashboard on macOS.

Tasks:

Record OS version, CPU architecture, .NET version, and repo commit.
Run dotnet --info.
Run dotnet restore.
Run dotnet build.
Launch the Avalonia desktop project from terminal.
Verify whether the app starts.
Verify serial device enumeration.
Note observed device names, especially /dev/cu.* and /dev/tty.*.
Connect to a Pico / RP2350 USB CDC device if available.
Verify RX logging.
Verify numeric parsing.
Verify chart updates.
Capture full logs and stack traces for failures.
Make only minimal fixes required for cross-platform correctness.

Do not redesign the UI.

Do not introduce Mac-only app architecture.

Linux test agent

Goal:

Build and test USBDashboard on Linux.

Tasks:

Record distro/version, desktop/session type if relevant, CPU architecture, .NET version, and repo commit.
Run dotnet --info.
Run dotnet restore.
Run dotnet build.
Launch the Avalonia desktop project from terminal.
Verify whether the app starts.
Verify serial device enumeration.
Note observed device names, especially /dev/ttyACM* and /dev/ttyUSB*.
Check serial permissions if connection fails.
Check whether the user belongs to required groups such as dialout.
Watch for ModemManager interference.
Connect to a Pico / RP2350 USB CDC device if available.
Verify RX logging.
Verify numeric parsing.
Verify chart updates.
Capture full logs and stack traces for failures.
Make only minimal fixes required for cross-platform correctness.

Do not redesign the UI.

Do not introduce Linux-only app architecture.

Reviewer / triage agent

Goal:

Review changes from OS agents and classify them.

Classify every finding as:

shared code fix
platform adapter fix
docs/setup issue
local machine issue
agent mistake

Check:

Does the fix preserve Windows behavior?
Does the fix belong in Device.Transport instead of UI?
Does the fix preserve PortName vs display text separation?
Does the fix avoid XAML startup fragility?
Does the fix avoid ViewModel instance mismatch?
Does the fix keep one codebase?
Build commands

From repo root:

dotnet --info
dotnet restore
dotnet build

Run the desktop app from terminal so logs and crashes are visible.

Use the actual desktop project path in this repo. Example:

dotnet run --project USBDashboard.Desktop

or, if the project file is nested:

dotnet run --project USBDashboard.Desktop/USBDashboard.Desktop.csproj
Cross-platform serial notes

Expected port naming patterns:

Windows:
  COM3
  COM4
  COM5

macOS:
  /dev/cu.usbmodem*
  /dev/cu.usbserial*
  /dev/tty.usbmodem*
  /dev/tty.usbserial*

Linux:
  /dev/ttyACM*
  /dev/ttyUSB*

Prefer /dev/cu.* on macOS for outgoing serial connections when both /dev/cu.* and /dev/tty.* exist.

On Linux, serial access may require:

sudo usermod -aG dialout $USER

Then log out and back in.

Linux ModemManager may grab microcontroller serial devices. If testing is unreliable, document this before changing app code.

Test device notes

Known test device type:

Pico 2 / RP2350-class MicroPython board over USB CDC

Important testing rules:

Save firmware to the device.
Close Thonny before host testing.
Thonny / REPL can interfere with USB CDC ownership.
Ignore non-numeric startup chatter safely.
Numeric lines should parse and graph.
Do not assume each serial read is exactly one line.

Input parser expectations:

Serial data arrives in chunks.
Append chunks to a buffer.
Split on newline.
Trim line endings.
Parse numeric lines with culture-invariant parsing if possible.
Ignore non-numeric lines safely.
Do not crash on debug chatter.

Example mixed input:

waking up...
start loop
3.25
3.27
3.22

Only numeric values should be graphed.

Avalonia / LiveCharts warnings

A previous crash was caused by Avalonia / LiveCharts binary incompatibility.

Known failure type:

System.MissingFieldException:
Field not found: 'Avalonia.Input.Gestures.PinchEvent'

If this appears:

Do not rewrite charting code first.
Check package versions.
Check Avalonia / LiveCharts compatibility.
Pin known-good package versions.

Avoid adding complex XAML resources during platform testing.

If the app silently exits on startup:

Run from terminal.
Capture full output.
Suspect XAML/resource/package issues before deeper logic issues.
Simplify incrementally if needed.
UI state-machine goal

The connect/disconnect UI should eventually behave like:

gray   = disconnected
yellow = connecting or disconnecting
green  = connected
red    = error, if implemented

Click behavior:

gray click   -> connect
green click  -> disconnect
yellow click -> ignored / disabled while busy

Avoid rapid connect/disconnect races.

Preferred states:

public enum PortConnectionState
{
    Disconnected,
    Connecting,
    Connected,
    Disconnecting,
    Error
}

Avoid using only a boolean if a busy/error state is needed.

Protocol direction

Do not fully implement protocol v1 unless explicitly assigned.

Planned human-readable handshake direction:

HELLO USBDASHBOARD
MODEL=USBD-VMVS
FW=1.0.0
PROTO=1
CAPS=VM,VS,PWR,I2C,CFG
END

Possible host response:

OK PROTO=1
MODE=RUN

Future command examples:

GET VM
GET OM
GET VS
SET VS 5.000
SET CS 100
PWR ON
PWR OFF
CFG READ
CFG WRITE backlight=80
EEPROM READ
EEPROM WRITE

Protocol work should go into docs first unless asked to implement.

Suggested docs:

docs/protocol-v1.md
docs/firmware-notes.md
docs/ui-state-machine.md
docs/platform-testing.md
Raw debug / hex view direction

A future raw debug pane is desired.

Purpose:

inspect binary protocol traffic
inspect EEPROM packets
debug framing
show raw RX bytes
show decoded data side-by-side later

Do not implement this during basic Mac/Linux port testing unless explicitly assigned.

Documentation expectations

When an agent tests or changes something, add notes under docs/ when useful.

Recommended files:

docs/platform-testing.md
docs/setup-macos.md
docs/setup-linux.md
docs/protocol-v1.md
docs/firmware-notes.md
docs/ui-state-machine.md

A good test report includes:

OS:
Architecture:
dotnet --info summary:
Repo commit:
Build result:
Run result:
Serial ports observed:
Device used:
Connection result:
RX result:
Chart result:
Failures:
Fixes made:
Remaining issues:
What not to do

Do not:

Fork the application per OS.
Rewrite the UI without being asked.
Replace Avalonia.
Replace LiveCharts without approval.
Replace the transport architecture without approval.
Hide platform-specific hacks in XAML/code-behind.
Use UI display text as serial port identity.
Commit generated bin/ or obj/ directories.
Delete working code to “simplify” unless explicitly directed.
Make large speculative protocol changes during OS testing.
Assume a serial read equals a full line.
Assume Thonny can remain open during host testing.
Done criteria for Mac/Linux test pass

A platform test pass is successful when:

dotnet restore succeeds
dotnet build succeeds
desktop app launches
serial ports enumerate
test USB CDC device appears
app can connect
raw RX is observed
numeric lines are parsed
chart updates
failures/workarounds are documented

If hardware is unavailable, complete build/startup/port-enumeration testing and clearly mark hardware tests as not run.

Maintainer preference

Prefer small, understandable changes.

When uncertain, report findings instead of making broad changes.

The project owner values:

one clean cross-platform codebase
clear handoff notes
minimal architecture drift
practical test results
explicit uncertainty
preserving the known-good baseline
