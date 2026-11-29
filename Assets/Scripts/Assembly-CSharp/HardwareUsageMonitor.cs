using UnityEngine;
using UnityEngine.Profiling;
using System.Diagnostics;
using TMPro;

public class HardwareUsage : MonoBehaviour
{
    public TextMeshProUGUI usageDisplay;
    private Process gameProcess;

    // For CPU calculation
    private long lastSampleTime;
    private long lastProcessorTime;
    private float cpuUsagePercent;

    void Start()
    {
        gameProcess = Process.GetCurrentProcess();
        lastSampleTime = System.DateTime.Now.Ticks;
        lastProcessorTime = gameProcess.TotalProcessorTime.Ticks;
    }

    void Update()
    {
        // 1. GAME RAM (Private memory allocated to just this game)
        // PrivateMemorySize64 is more accurate for "Game RAM" than WorkingSet
        long usedRAM = gameProcess.PrivateMemorySize64 / (1024 * 1024);

        // 2. GPU VRAM (Allocated by Unity's Graphics Driver)
        long usedVRAM = Profiler.GetAllocatedMemoryForGraphicsDriver() / (1024 * 1024);
        long totalVRAM = SystemInfo.graphicsMemorySize;

        // 3. GAME CPU (How much of your i5-4570 this game is using)
        UpdateCPUUsage();

        // 4. DISPLAY
        usageDisplay.text = $"<b>GAME HARDWARE USAGE</b>\n" +
                            $"CPU: <color=green>{cpuUsagePercent:F1}%</color>\n" +
                            $"RAM: <color=cyan>{usedRAM} MB</color>\n" +
                            $"VRAM: <color=yellow>{usedVRAM} / {totalVRAM} MB</color>";
    }

    void UpdateCPUUsage()
    {
        long currentSampleTime = System.DateTime.Now.Ticks;
        long currentProcessorTime = gameProcess.TotalProcessorTime.Ticks;

        long elapsedTicks = currentSampleTime - lastSampleTime;
        long cpuTicks = currentProcessorTime - lastProcessorTime;

        // Divide by processorCount because an i5-4570 has 4 cores
        if (elapsedTicks > 0)
        {
            cpuUsagePercent = (cpuTicks / (float)elapsedTicks) * 100f / SystemInfo.processorCount;
        }

        lastSampleTime = currentSampleTime;
        lastProcessorTime = currentProcessorTime;
    }
}