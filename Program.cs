using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace LiteStrap
{
    public class AppConfig
    {
        public int TargetFps { get; set; } = 60;
        public bool DisableShadows { get; set; } = true;
        public bool LowTextures { get; set; } = true;
        public bool OptimizeDistance { get; set; } = true;
        public bool ClearSky { get; set; } = true;
        public bool AutoCleanRam { get; set; } = false;
        public bool KillBackgroundApps { get; set; } = true;
        public string GraphicsApi { get; set; } = "D3D11";
    }

    internal static partial class Program
    {
        [DllImport("psapi.dll")]
        static extern int EmptyWorkingSet(IntPtr hwProc);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        static extern uint SetThreadExecutionState(uint esFlags);
        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;

        static string ConfigFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Irokstrap");
        static string ConfigPath => Path.Combine(ConfigFolder, "config.json");

        static readonly string[] HeavyBackgroundProcesses = new[]
        {
            "Discord", "Zalo", "Telegram", "Teams", "Skype",
            "Steam", "steamwebhelper", "EpicGamesLauncher", "RiotClientServices",
            "OneDrive", "Spotify", "IDMan", "uTorrent", "BitTorrent"
        };

        [STAThread]
        static void Main(string[] args)
        {
            SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED);
            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Normal; } catch { }

            using Mutex mutex = new Mutex(true, "Global\\IrokstrapSingleInstanceMutex", out bool isNewInstance);
            if (!isNewInstance && args.Length == 0)
            {
                MessageBox.Show("Irokstrap đang chạy rồi!", "Irokstrap", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ApplicationConfiguration.Initialize();
            AppConfig config = LoadConfig();

            if (args.Length > 0 && args[0].StartsWith("roblox-player:", StringComparison.OrdinalIgnoreCase))
            {
                LaunchRoblox(args, config);
                CleanupAndExitAll();
            }
            else
            {
                Application.Run(new MainMenuForm(config));
            }
        }
        public static AppConfig LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
                }
            }
            catch { }
            return new AppConfig();
        }

        public static void SaveConfig(AppConfig config)
        {
            Directory.CreateDirectory(ConfigFolder);
            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, json);
        }

        public static string? GetLatestRobloxVersionDir()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string versionsPath = Path.Combine(localAppData, "Roblox", "Versions");

            if (!Directory.Exists(versionsPath)) return null;

            return Directory.GetDirectories(versionsPath)
                .Where(dir => File.Exists(Path.Combine(dir, "RobloxPlayerBeta.exe")))
                .OrderByDescending(dir => Directory.GetLastWriteTime(dir))
                .FirstOrDefault();
        }

        static void HandleSkybox(string versionDir, bool clearSky)
        {
            if (!clearSky) return;
            try
            {
                string[] skyDirs = new[]
                {
                    Path.Combine(versionDir, "content", "sky"),
                    Path.Combine(versionDir, "PlatformContent", "pc", "textures", "sky")
                };

                foreach (string skyDir in skyDirs)
                {
                    if (!Directory.Exists(skyDir)) continue;
                    foreach (string file in Directory.GetFiles(skyDir))
                    {
                        try { File.Delete(file); } catch { }
                    }
                }
            }
            catch { }
        }

        static void HandleFlatMaterials(string versionDir, bool lowTextures)
        {
            if (!lowTextures) return;
            try
            {
                string robloxAppData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox");

                string xmlPath = Path.Combine(robloxAppData, "GlobalBasicSettings_13.xml");
                if (File.Exists(xmlPath))
                {
                    string xml = File.ReadAllText(xmlPath);
                    xml = Regex.Replace(xml, @"<token name=""SavedQualityLevel"">\d+</token>", @"<token name=""SavedQualityLevel"">1</token>");
                    xml = Regex.Replace(xml, @"<int name=""GraphicsQualityLevel"">\d+</int>", @"<int name=""GraphicsQualityLevel"">1</int>");
                    File.WriteAllText(xmlPath, xml);
                }

                string[] cacheDirs = new[]
                {
                    Path.Combine(robloxAppData, "ShaderCache"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp", "Roblox", "http")
                };
                foreach (string cacheDir in cacheDirs)
                {
                    if (Directory.Exists(cacheDir))
                    {
                        foreach (string file in Directory.GetFiles(cacheDir, "*", SearchOption.AllDirectories))
                        {
                            try { File.Delete(file); } catch { }
                        }
                    }
                }

                string[] targetTextureDirs = new[]
                {
                    Path.Combine(versionDir, "PlatformContent", "pc", "textures"),
                    Path.Combine(versionDir, "content", "textures")
                };

                using var flatBmp = new Bitmap(1, 1);
                flatBmp.SetPixel(0, 0, Color.FromArgb(165, 165, 165));

                foreach (string rootDir in targetTextureDirs)
                {
                    if (!Directory.Exists(rootDir)) continue;

                    foreach (string file in Directory.GetFiles(rootDir, "*", SearchOption.AllDirectories))
                    {
                        // Bỏ qua con trỏ chuột (cursors) và giao diện (ui) để chuột không bị thành chấm 1x1
                        string lowerPath = file.ToLowerInvariant();
                        if (lowerPath.Contains(@"\cursors\") || lowerPath.Contains(@"\ui\")) continue;

                        if (file.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                        {
                            try { flatBmp.Save(file, ImageFormat.Png); } catch { }
                        }
                        else
                        {
                            try { File.Delete(file); } catch { }
                        }
                    }
                }
            }
            catch { }
        }
        static void CloseHeavyBackgroundApps()
        {
            foreach (string procName in HeavyBackgroundProcesses)
            {
                try
                {
                    foreach (var proc in Process.GetProcessesByName(procName))
                    {
                        try
                        {
                            if (!proc.CloseMainWindow())
                            {
                                proc.Kill();
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }

        static void ApplyFastFlags(string versionDir, AppConfig config)
        {
            string clientSettingsDir = Path.Combine(versionDir, "ClientSettings");
            Directory.CreateDirectory(clientSettingsDir);
            string settingsFile = Path.Combine(clientSettingsDir, "ClientAppSettings.json");

            var flags = new Dictionary<string, object>
            {
                ["DFIntTaskSchedulerTargetFps"] = config.TargetFps,
                ["FFlagDisablePostFx"] = true,
                ["FIntDebugForceMSAASamples"] = 0
            };

            if (config.DisableShadows)
            {
                flags["FFlagDisableShadows"] = true;
                flags["FIntRenderShadowIntensity"] = 0;
                flags["FIntFRMMinGrassDistance"] = 0;
                flags["FIntFRMMaxGrassDistance"] = 0;
                flags["FIntDebugFRMQualityLevelOverride"] = 1;
            }

            if (config.LowTextures)
            {
                flags["DFIntTextureQualityOverride"] = 1;
                flags["DFFlagTextureQualityOverrideEnabled"] = true;
                flags["DFFlagDisableDPIScale"] = true;
                flags["FIntRenderLocalLightUpdatesMax"] = 0;
                flags["FIntRenderLocalLightUpdatesMin"] = 0;
                flags["FFlagDebugDisableOTAMapGeneration"] = true;
                flags["DFIntRenderClampRoughnessMax"] = 1000;
                flags["FIntRenderEnvironmentMapUpdatesPerFrame"] = 0;
                flags["FFlagRenderNoLowQualityReflections"] = true;
                flags["DFFlagDisableReflection"] = true;
                flags["FIntFRMMaxLights"] = 0;
            }

            if (config.OptimizeDistance)
            {
                flags["DFIntCSGLevelOfDetailSwitchingDistance"] = 15;
                flags["DFIntCSGLevelOfDetailSwitchingDistanceL12"] = 30;
                flags["DFIntCSGLevelOfDetailSwitchingDistanceL23"] = 45;
                flags["DFIntCSGLevelOfDetailSwitchingDistanceL34"] = 60;
                flags["FIntTerrainOTAMaxChunks"] = 8;
                flags["FIntRenderMeshOptimizeRate"] = 1;
                flags["DFIntCullFactorPixelThresholdMainViewHighQuality"] = 2500;
                flags["DFIntCullFactorPixelThresholdMainViewLowQuality"] = 2500;
                flags["DFIntCullFactorPixelThresholdShadowMapHighQuality"] = 2500;
                flags["DFIntCullFactorPixelThresholdShadowMapLowQuality"] = 2500;
                flags["FIntRenderMaxShadowDistance"] = 0;
            }

            if (config.ClearSky)
            {
                flags["FFlagDebugSkyGray"] = true;
            }

            if (config.GraphicsApi == "Vulkan") flags["FFlagDebugGraphicsPreferVulkan"] = true;
            else if (config.GraphicsApi == "OpenGL") flags["FFlagDebugGraphicsPreferOpenGL"] = true;
            else flags["FFlagDebugGraphicsPreferD3D11"] = true;

            string jsonString = JsonSerializer.Serialize(flags, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(settingsFile, jsonString);
        }
        public static void LaunchRoblox(string[] args, AppConfig config)
        {
            string? latestVersionDir = GetLatestRobloxVersionDir();

            if (string.IsNullOrEmpty(latestVersionDir))
            {
                MessageBox.Show("Không tìm thấy thư mục Roblox! Hãy cài đặt Roblox trước.", "Irokstrap", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupAndExitAll();
                return;
            }

            if (config.KillBackgroundApps) CloseHeavyBackgroundApps();
            HandleSkybox(latestVersionDir, config.ClearSky);
            HandleFlatMaterials(latestVersionDir, config.LowTextures);
            ApplyFastFlags(latestVersionDir, config);

            string playerExe = Path.Combine(latestVersionDir, "RobloxPlayerBeta.exe");
            string arguments = args.Length > 0 ? string.Join(" ", args.Select(a => $"\"{a}\"")) : "";

            Process.Start(new ProcessStartInfo
            {
                FileName = playerExe,
                Arguments = arguments,
                WorkingDirectory = latestVersionDir,
                UseShellExecute = true
            });

            MonitorAndAutoExit(config.AutoCleanRam);
        }

        static void MonitorAndAutoExit(bool autoCleanRam)
        {
            Process? robloxProc = null;
            for (int i = 0; i < 30; i++)
            {
                Application.DoEvents();
                robloxProc = Process.GetProcessesByName("RobloxPlayerBeta")
                    .OrderByDescending(p => p.StartTime)
                    .FirstOrDefault();
                if (robloxProc != null) break;
                Thread.Sleep(500);
            }

            if (robloxProc == null)
            {
                CleanupAndExitAll();
                return;
            }

            try { robloxProc.PriorityClass = ProcessPriorityClass.AboveNormal; } catch { }

            int secondsElapsed = 0;
            while (true)
            {
                Application.DoEvents();
                Thread.Sleep(1000);
                secondsElapsed += 1;

                var activeProcs = Process.GetProcessesByName("RobloxPlayerBeta");
                if (activeProcs.Length == 0 || activeProcs.All(p => p.HasExited))
                {
                    break;
                }

                robloxProc = activeProcs[0];

                if (autoCleanRam && secondsElapsed >= 180)
                {
                    secondsElapsed = 0;
                    try
                    {
                        robloxProc.Refresh();
                        long ramUsageMb = robloxProc.WorkingSet64 / (1024 * 1024);
                        if (ramUsageMb > 1800)
                        {
                            EmptyWorkingSet(robloxProc.Handle);
                        }
                        EmptyWorkingSet(Process.GetCurrentProcess().Handle);
                    }
                    catch { }
                }
            }

            CleanupAndExitAll();
        }

        public static void CleanupAndExitAll()
        {
            try
            {
                foreach (var crashProc in Process.GetProcessesByName("RobloxCrashHandler"))
                {
                    try { crashProc.Kill(); } catch { }
                }
            }
            catch { }

            SetThreadExecutionState(ES_CONTINUOUS);
            Environment.Exit(0);
        }
    }
}
