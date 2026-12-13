# Windows System Monitor

A lightweight, real-time command-line hardware monitor for Windows built with C# and **.NET 11**. It polls system sensors every second and renders live CPU, memory, storage, and thermal metrics directly in the console without flickering.

## Features

- **CPU Monitoring:** Displays overall CPU load percentage alongside individual per-core load percentages.
- **Memory Tracking:** Reports real-time system RAM utilization percentage.
- **Storage Metrics:** Tracks peak disk activity percentage across drives, available/total capacity (in GB) for all fixed drives, and storage drive temperatures (°C).
- **Thermal Zones:** Attempts to read motherboard and sub-hardware temperature sensors (°C).
- **Flicker-Free Console UI:** Uses dynamic window width padding and cursor positioning for smooth, in-place terminal updates.

## Prerequisites & Dependencies

- **Operating System:** Windows (enforced via `[SupportedOSPlatform("windows")]`)
- **SDK / Runtime:** [.NET 11](https://dotnet.microsoft.com/) (`net11.0`)
- **Privileges:** Running the terminal as **Administrator** is recommended so `LibreHardwareMonitor` can access low-level hardware drivers.

### NuGet Packages

The project relies on the following packages:

| Package | Namespace(s) Used | Purpose |
| :--- | :--- | :--- |
| `LibreHardwareMonitorLib` | `LibreHardwareMonitor.Hardware` | Hardware sensor discovery and polling |
| `Microsoft.Extensions.Logging` | `Microsoft.Extensions.Logging` | Core logging abstractions |
| `Microsoft.Extensions.Logging.Console` | `Microsoft.Extensions.Logging` | Console logger provider (`AddConsole()`) |
| `Microsoft.Extensions.Options` | `Microsoft.Extensions.Options` | Configuration and options support for logging extensions |

## Known Limitations

### Motherboard Sensor Support
**Motherboard temperature monitoring does not work on most computers.** Many consumer laptops and OEM desktops use proprietary Embedded Controllers (EC), undocumented Super I/O chips, or locked firmware interfaces that `LibreHardwareMonitor` cannot read. 

If your motherboard's sensors are unsupported or blocked, the application will gracefully fall back and display:
```text
No motherboard sensors detected.
