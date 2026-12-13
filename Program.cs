using System;
using System.Runtime.Versioning;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using LibreHardwareMonitor.Hardware;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

[SupportedOSPlatform("windows")]

class MonitorProgram
{
    private static void CollectTemperatures(IHardware hardware, List<(string Name, float Value)> target)
    {
        foreach (ISensor sensor in hardware.Sensors)
        {
            if (sensor.SensorType == SensorType.Temperature && sensor.Value.HasValue && sensor.Value.Value > 0)
            {
                target.Add(($"{hardware.Name} - {sensor.Name}", sensor.Value.Value));
            }
        }
    }


    private sealed class UpdateVisitor : IVisitor
    {
        public void VisitComputer(IComputer computer) => computer.Traverse(this);

        public void VisitHardware(IHardware hardware)
        {
            hardware.Update();
            foreach (IHardware subHardware in hardware.SubHardware)
            {
                subHardware.Accept(this);
            }
        }

        public void VisitSensor(ISensor sensor) { }
        public void VisitParameter(IParameter parameter) { }
    }

    static void Main()
    {
        // Logging.
        using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());
        ILogger logger = factory.CreateLogger("SysMon");

        try
        {


            Console.CursorVisible = false;
            Console.Clear();

            // Initialisation.
            var computer = new Computer
            {
                IsCpuEnabled = true,
                IsMemoryEnabled = true,
                IsStorageEnabled = true,
                IsMotherboardEnabled = true,
                IsControllerEnabled = true
            };

            var updateVisitor = new UpdateVisitor();
            computer.Open();


            // Initial baseline.
            computer.Accept(updateVisitor);
            Thread.Sleep(1000);


            Console.WriteLine("#--- Windows System Monitor ---#\n(Press Ctrl+C to stop monitoring.)\n\n");
            int startRow = Console.CursorTop;


            try
            {
                while (true)
                {
                    // Dynamic window width read.
                    int width = Math.Max(Console.WindowWidth - 1, 1);

                    // Hardware refresh.
                    computer.Accept(updateVisitor);
                    float cpuUsage = 0f;
                    float ramUsagePercentage = 0f;
                    float maxDiskActivity = 0f;

                    var coreLoads = new List<(string Name, float Value)>();
                    var motherboardTemps = new List<(string Name, float Value)>();
                    var driveTemps = new List<(string Name, float Value)>();



                    // CPU, RAM, and disk stats.
                    foreach(IHardware hardware in computer.Hardware)
                    {
                        switch (hardware.HardwareType)
                        {
                            case HardwareType.Cpu:
                                foreach (ISensor sensor in hardware.Sensors)
                                {
                                    if (sensor.SensorType == SensorType.Load && sensor.Value.HasValue)
                                    {
                                        if (sensor.Name == "CPU Total")
                                        {
                                            cpuUsage = sensor.Value.Value;
                                        }
                                        else if (sensor.Name.StartsWith("CPU Core"))
                                        {
                                            coreLoads.Add((sensor.Name, sensor.Value.Value));
                                        }
                                    }
                                }
                                break;
                            case HardwareType.Memory:
                                foreach(ISensor sensor in hardware.Sensors)
                                {
                                    if(sensor.SensorType == SensorType.Load && sensor.Name == "Memory" && sensor.Value.HasValue)
                                    {
                                        ramUsagePercentage = sensor.Value.Value;
                                    }
                                }
                                break;
                            case HardwareType.Motherboard:
                                CollectTemperatures(hardware, motherboardTemps);
                                foreach(IHardware sub in hardware.SubHardware)
                                {
                                    CollectTemperatures(sub, motherboardTemps);
                                }
                                break;
                            case HardwareType.Storage:
                                foreach (ISensor sensor in hardware.Sensors)
                                {
                                    if (!sensor.Value.HasValue)
                                    {
                                        continue;
                                    }

                                    if (sensor.SensorType == SensorType.Load && sensor.Name == "Total Activity")
                                    {
                                        maxDiskActivity = Math.Max(maxDiskActivity, sensor.Value.Value);
                                    }
                                    else if (sensor.SensorType == SensorType.Temperature && sensor.Value.Value > 0)
                                    {
                                        driveTemps.Add(($"{hardware.Name} ({sensor.Name})", sensor.Value.Value));
                                    }
                                }
                                break;
                        }
                    }

                    // CPU, RAM, and disk stats
                    Console.SetCursorPosition(0, startRow);
                    Console.WriteLine($"CPU Usage: {cpuUsage:F1}%".PadRight(width));
                    Console.WriteLine($"RAM Usage: {ramUsagePercentage:F1}%".PadRight(width));
                    Console.WriteLine($"Disk Activity (Peak): {Math.Min(maxDiskActivity, 100f):F1}%".PadRight(width));


                    // Drive info.
                    Console.WriteLine("\n--- Drive info:");
                    foreach (var drive in DriveInfo.GetDrives())
                    {
                        if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                        {
                            double freeGb = drive.TotalFreeSpace / 1073741824.0; // 1024^3
                            double totalGb = drive.TotalSize / 1073741824.0;
                            Console.WriteLine($"{drive.Name}, {freeGb:F1} GB free of {totalGb:F1} GB".PadRight(width));
                        }
                    }

                    // Core usage.
                    Console.WriteLine("\n#--- Cores:".PadRight(width));
                    foreach (var core in coreLoads)
                    {
                        Console.WriteLine($"{core.Name}: {core.Value:F1}".PadRight(width));
                    }

                    // Motherboard thermals.
                    Console.WriteLine("\n#--- Motherboard thermal zones:");
                    if (motherboardTemps.Count == 0)
                    {
                        Console.WriteLine("No motherboard sensors detected.");
                    }
                    else
                    {
                        foreach(var temp in motherboardTemps)
                        {
                            Console.WriteLine($"{temp.Name}: {temp.Value:F1} (Celsius)".PadRight(width));
                        }
                    }

                    // Drive temps.
                    Console.WriteLine("\n#--- Drive temps:");
                    if(driveTemps.Count == 0)
                    {
                        Console.WriteLine("No drive thermal sensors detected.");
                    }
                    else
                    {
                        foreach(var temp in driveTemps)
                        {
                            Console.WriteLine($"{temp.Name}: {temp.Value:F1} (Celsius)".PadRight(width));
                        }
                    }
                
                    Thread.Sleep(1000); 
                }
            }
        
            finally
            {
                computer.Close();
                Console.CursorVisible = true;
            }
        }
        catch(Exception e)
        {
            Console.WriteLine($"\nerr: {e}");
            logger.LogInformation($"Exception: {e}");
            Console.Write("\n\nPress any key to continue . . . ");
            Console.ReadKey(true);
        }
    }
}