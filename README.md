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
```

## Installation & Running (Pre-Built `net11.0` Folder)

### Prerequisites

* **OS:** Windows 10 / Windows 11

* **Runtime:** [.NET 11 Desktop/Console Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) installed on your system.

### 1. Download and Extract the Folder

1. Download the `net11.0` release folder (or `.zip` archive) from the repository.

2. If zipped, right-click the archive and select **Extract All...**.

3. Move the extracted folder to a permanent location on your drive, for example:

   ```
   C:\Users\user\Documents\WindowsSystemMonitor\
   
   ```

4. Verify that the folder contains **`WindowsSystemMonitor.exe`** along with all accompanying `.dll` and `.json` files (`LibreHardwareMonitorLib.dll`, `*.deps.json`, `*.runtimeconfig.json`).

> **Note:** Keep all files together in the same folder. Moving the `.exe` on its own will prevent it from loading required dependencies.

### 2. Run the `.exe` as Administrator

Administrator privileges are required so `LibreHardwareMonitor` can initialize its kernel-level hardware driver and read CPU, storage, and thermal sensors.

#### Option A: Using File Explorer

1. Open the folder where you placed the files (`C:\Tools\WindowsSystemMonitor\`).

2. Right-click **`WindowsSystemMonitor.exe`**.

3. Select **Run as administrator** and click **Yes** on the User Account Control (UAC) prompt.

#### Option B: Always Run as Administrator (Optional)

1. Right-click **`WindowsSystemMonitor.exe`** and select **Properties**.

2. Go to the **Compatibility** tab.

3. Check **Run this program as an administrator** and click **OK**.

Press `Ctrl + C` inside the console window at any time to stop monitoring, release hardware handles cleanly, and restore the console cursor.

## Installing & Running from a Local Debug Build

If you have already built the project locally (`dotnet build`), you can deploy the compiled output directly:

1. Locate the build output at:

   ```
   <ProjectRoot>\bin\Debug\net11.0\
   
   ```

2. Copy **all files** from `bin\Debug\net11.0\` (`.exe`, `.dll`, `.deps.json`, and `.runtimeconfig.json`) into your target installation directory (e.g., `C:\Tools\WindowsSystemMonitor\`).

3. Launch `WindowsSystemMonitor.exe` as Administrator using any of the options listed above.

## Building from Source

1. **Create a new .NET 11 console project:**

   ```
   dotnet new console -n WindowsSystemMonitor -f net11.0
   cd WindowsSystemMonitor
   
   ```

2. **Install the required NuGet dependencies:**

   ```
   dotnet add package LibreHardwareMonitorLib
   dotnet add package Microsoft.Extensions.Logging
   dotnet add package Microsoft.Extensions.Logging.Console
   dotnet add package Microsoft.Extensions.Options
   
   ```

3. **Add the source code:**
   Replace the contents of `Program.cs` with `MonitorProgram.cs`.

4. **Build or run directly (as Administrator):**

   ```
   dotnet build
   dotnet run
   
   ```
