using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FastGamesOverlay
{
    public class OverlayConfig
    {
        // Active Game Tab: "Fortnite", "Minecraft", "Generico"
        public string ActiveGame = "Fortnite";
        public bool OnlyShowWhenGameRunning = false;
        public bool HudVisible = true;
        public bool AutoGameBooster = true;
        public string HudCorner = "TopLeft";
        public int HudOpacity = 92;
        public bool HudDetailed = false;

        // Fortnite Profile (Always 1920x1080, >60 FPS)
        public string FnProfile = "Desempenho";
        public int FnResX = 1920;
        public int FnResY = 1080;
        public int FnRes3D = 65;
        public int FnViewDistance = 0;
        public int FnTextures = 0;
        public int FnShadows = 0;
        public int FnEffects = 0;
        public int FnAntiAliasing = 0;
        public int FnPostProcess = 0;
        public int FnFoliage = 0;
        public int FnMeshQuality = 0;
        public int FnFpsLimit = 0; // 0 = Ilimitado
        public string FnRenderMode = "Desempenho";

        // Minecraft / TLauncher Profile (Always 1920x1080, 200 FPS target)
        public string McProfile = "Desempenho";
        public int McRenderDistance = 5;
        public int McSimDistance = 5;
        public int McGraphicsMode = 0; // 0=Rapido, 1=Detalhado
        public int McClouds = 0;       // 0=Off, 1=Rapidas, 2=Detalhadas
        public int McParticles = 2;    // 0=Todas, 1=Reduzidas, 2=Minimas
        public bool McSmoothLighting = false;
        public bool McVsync = false;
        public int McMaxFps = 260;     // 260 = Ilimitado no Minecraft

        // Generic Game Profile
        public string GenProfile = "Desempenho";
        public string GenPriority = "High"; // High, AboveNormal, Normal
        public string GenPowerMode = "Max"; // Max, Balanced
        public bool GenTrimRam = true;
        public bool GenGpuHighPerf = true;
        public string GenTargetProcess = "";

        // PC Optimizer Checkboxes
        public bool OptPowerPlan = true;
        public bool OptGameMode = true;
        public bool OptDisableGameDvr = true;
        public bool OptDisableTransparency = true;
        public bool OptDisableBgApps = true;
        public bool OptGpuHighPerf = true;
        public bool OptHighCpuPriority = true;
        public bool OptCleanTemp = true;
        public bool OptTrimRam = true;

        public void ApplyFortnitePreset(string preset)
        {
            FnProfile = preset;
            FnResX = 1920;
            FnResY = 1080;
            if (preset == "Desempenho")
            {
                FnRes3D = 65;
                FnViewDistance = 0; FnTextures = 0; FnShadows = 0; FnEffects = 0;
                FnAntiAliasing = 0; FnPostProcess = 0; FnFoliage = 0; FnMeshQuality = 0;
                FnFpsLimit = 0;
                FnRenderMode = "Desempenho";
            }
            else if (preset == "Médio")
            {
                FnRes3D = 80;
                FnViewDistance = 1; FnTextures = 1; FnShadows = 0; FnEffects = 1;
                FnAntiAliasing = 0; FnPostProcess = 0; FnFoliage = 0; FnMeshQuality = 1;
                FnFpsLimit = 120;
                FnRenderMode = "DX11";
            }
            else if (preset == "Alto")
            {
                FnRes3D = 100;
                FnViewDistance = 2; FnTextures = 2; FnShadows = 1; FnEffects = 2;
                FnAntiAliasing = 1; FnPostProcess = 1; FnFoliage = 1; FnMeshQuality = 2;
                FnFpsLimit = 120;
                FnRenderMode = "DX12";
            }
        }

        public void ApplyMinecraftPreset(string preset)
        {
            McProfile = preset;
            McVsync = false;
            McMaxFps = 260;
            if (preset == "Desempenho")
            {
                McRenderDistance = 5;
                McSimDistance = 5;
                McGraphicsMode = 0;
                McClouds = 0;
                McParticles = 2;
                McSmoothLighting = false;
            }
            else if (preset == "Médio")
            {
                McRenderDistance = 8;
                McSimDistance = 6;
                McGraphicsMode = 0;
                McClouds = 1;
                McParticles = 1;
                McSmoothLighting = true;
            }
            else if (preset == "Alto")
            {
                McRenderDistance = 12;
                McSimDistance = 8;
                McGraphicsMode = 1;
                McClouds = 2;
                McParticles = 0;
                McSmoothLighting = true;
            }
        }

        public void ApplyGenericPreset(string preset)
        {
            GenProfile = preset;
            if (preset == "Desempenho")
            {
                GenPriority = "High";
                GenPowerMode = "Max";
                GenTrimRam = true;
                GenGpuHighPerf = true;
            }
            else if (preset == "Médio")
            {
                GenPriority = "AboveNormal";
                GenPowerMode = "Max";
                GenTrimRam = true;
                GenGpuHighPerf = true;
            }
            else if (preset == "Alto")
            {
                GenPriority = "Normal";
                GenPowerMode = "Balanced";
                GenTrimRam = false;
                GenGpuHighPerf = true;
            }
        }

        public string GetActiveProfileName()
        {
            if (ActiveGame == "Minecraft") return McProfile;
            if (ActiveGame == "Generico") return GenProfile;
            return FnProfile;
        }
    }

    public static class ConfigStore
    {
        public static readonly string AppDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "FastGamesOverlay");
        public static readonly string ConfigPath = Path.Combine(AppDir, "config.json");

        public static readonly string FortniteIniPath = Path.Combine(
            Path.Combine(
                Path.Combine(
                    Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "FortniteGame"),
                    "Saved"),
                "Config"),
            Path.Combine("WindowsClient", "GameUserSettings.ini"));

        public static readonly string MinecraftDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ".minecraft");

        public static readonly string TLauncherDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ".tlauncher");

        public static OverlayConfig Load()
        {
            OverlayConfig c = new OverlayConfig();
            try
            {
                if (!File.Exists(ConfigPath)) return c;
                string t = File.ReadAllText(ConfigPath, Encoding.UTF8);
                c.ActiveGame = ReadStr(t, "ActiveGame", c.ActiveGame);
                c.OnlyShowWhenGameRunning = ReadBool(t, "OnlyShowWhenGameRunning", c.OnlyShowWhenGameRunning);
                c.HudVisible = ReadBool(t, "HudVisible", c.HudVisible);
                c.AutoGameBooster = ReadBool(t, "AutoGameBooster", c.AutoGameBooster);
                c.HudCorner = ReadStr(t, "HudCorner", c.HudCorner);
                c.HudOpacity = ReadInt(t, "HudOpacity", c.HudOpacity);
                c.HudDetailed = ReadBool(t, "HudDetailed", c.HudDetailed);

                c.FnProfile = ReadStr(t, "FnProfile", c.FnProfile);
                c.FnResX = ReadInt(t, "FnResX", c.FnResX);
                c.FnResY = ReadInt(t, "FnResY", c.FnResY);
                c.FnRes3D = ReadInt(t, "FnRes3D", c.FnRes3D);
                c.FnViewDistance = ReadInt(t, "FnViewDistance", c.FnViewDistance);
                c.FnTextures = ReadInt(t, "FnTextures", c.FnTextures);
                c.FnShadows = ReadInt(t, "FnShadows", c.FnShadows);
                c.FnEffects = ReadInt(t, "FnEffects", c.FnEffects);
                c.FnAntiAliasing = ReadInt(t, "FnAntiAliasing", c.FnAntiAliasing);
                c.FnPostProcess = ReadInt(t, "FnPostProcess", c.FnPostProcess);
                c.FnFoliage = ReadInt(t, "FnFoliage", c.FnFoliage);
                c.FnMeshQuality = ReadInt(t, "FnMeshQuality", c.FnMeshQuality);
                c.FnFpsLimit = ReadInt(t, "FnFpsLimit", c.FnFpsLimit);
                c.FnRenderMode = ReadStr(t, "FnRenderMode", c.FnRenderMode);

                c.McProfile = ReadStr(t, "McProfile", c.McProfile);
                c.McRenderDistance = ReadInt(t, "McRenderDistance", c.McRenderDistance);
                c.McSimDistance = ReadInt(t, "McSimDistance", c.McSimDistance);
                c.McGraphicsMode = ReadInt(t, "McGraphicsMode", c.McGraphicsMode);
                c.McClouds = ReadInt(t, "McClouds", c.McClouds);
                c.McParticles = ReadInt(t, "McParticles", c.McParticles);
                c.McSmoothLighting = ReadBool(t, "McSmoothLighting", c.McSmoothLighting);
                c.McVsync = ReadBool(t, "McVsync", c.McVsync);
                c.McMaxFps = ReadInt(t, "McMaxFps", c.McMaxFps);

                c.GenProfile = ReadStr(t, "GenProfile", c.GenProfile);
                c.GenPriority = ReadStr(t, "GenPriority", c.GenPriority);
                c.GenPowerMode = ReadStr(t, "GenPowerMode", c.GenPowerMode);
                c.GenTrimRam = ReadBool(t, "GenTrimRam", c.GenTrimRam);
                c.GenGpuHighPerf = ReadBool(t, "GenGpuHighPerf", c.GenGpuHighPerf);
                c.GenTargetProcess = ReadStr(t, "GenTargetProcess", c.GenTargetProcess);

                c.OptPowerPlan = ReadBool(t, "OptPowerPlan", c.OptPowerPlan);
                c.OptGameMode = ReadBool(t, "OptGameMode", c.OptGameMode);
                c.OptDisableGameDvr = ReadBool(t, "OptDisableGameDvr", c.OptDisableGameDvr);
                c.OptDisableTransparency = ReadBool(t, "OptDisableTransparency", c.OptDisableTransparency);
                c.OptDisableBgApps = ReadBool(t, "OptDisableBgApps", c.OptDisableBgApps);
                c.OptGpuHighPerf = ReadBool(t, "OptGpuHighPerf", c.OptGpuHighPerf);
                c.OptHighCpuPriority = ReadBool(t, "OptHighCpuPriority", c.OptHighCpuPriority);
                c.OptCleanTemp = ReadBool(t, "OptCleanTemp", c.OptCleanTemp);
                c.OptTrimRam = ReadBool(t, "OptTrimRam", c.OptTrimRam);
            }
            catch { }
            return c;
        }

        public static void Save(OverlayConfig c)
        {
            try
            {
                Directory.CreateDirectory(AppDir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("{");
                AppendStr(sb, "ActiveGame", c.ActiveGame, true);
                AppendBool(sb, "OnlyShowWhenGameRunning", c.OnlyShowWhenGameRunning, true);
                AppendBool(sb, "HudVisible", c.HudVisible, true);
                AppendBool(sb, "AutoGameBooster", c.AutoGameBooster, true);
                AppendStr(sb, "HudCorner", c.HudCorner, true);
                AppendInt(sb, "HudOpacity", c.HudOpacity, true);
                AppendBool(sb, "HudDetailed", c.HudDetailed, true);

                AppendStr(sb, "FnProfile", c.FnProfile, true);
                AppendInt(sb, "FnResX", c.FnResX, true);
                AppendInt(sb, "FnResY", c.FnResY, true);
                AppendInt(sb, "FnRes3D", c.FnRes3D, true);
                AppendInt(sb, "FnViewDistance", c.FnViewDistance, true);
                AppendInt(sb, "FnTextures", c.FnTextures, true);
                AppendInt(sb, "FnShadows", c.FnShadows, true);
                AppendInt(sb, "FnEffects", c.FnEffects, true);
                AppendInt(sb, "FnAntiAliasing", c.FnAntiAliasing, true);
                AppendInt(sb, "FnPostProcess", c.FnPostProcess, true);
                AppendInt(sb, "FnFoliage", c.FnFoliage, true);
                AppendInt(sb, "FnMeshQuality", c.FnMeshQuality, true);
                AppendInt(sb, "FnFpsLimit", c.FnFpsLimit, true);
                AppendStr(sb, "FnRenderMode", c.FnRenderMode, true);

                AppendStr(sb, "McProfile", c.McProfile, true);
                AppendInt(sb, "McRenderDistance", c.McRenderDistance, true);
                AppendInt(sb, "McSimDistance", c.McSimDistance, true);
                AppendInt(sb, "McGraphicsMode", c.McGraphicsMode, true);
                AppendInt(sb, "McClouds", c.McClouds, true);
                AppendInt(sb, "McParticles", c.McParticles, true);
                AppendBool(sb, "McSmoothLighting", c.McSmoothLighting, true);
                AppendBool(sb, "McVsync", c.McVsync, true);
                AppendInt(sb, "McMaxFps", c.McMaxFps, true);

                AppendStr(sb, "GenProfile", c.GenProfile, true);
                AppendStr(sb, "GenPriority", c.GenPriority, true);
                AppendStr(sb, "GenPowerMode", c.GenPowerMode, true);
                AppendBool(sb, "GenTrimRam", c.GenTrimRam, true);
                AppendBool(sb, "GenGpuHighPerf", c.GenGpuHighPerf, true);
                AppendStr(sb, "GenTargetProcess", c.GenTargetProcess, true);

                AppendBool(sb, "OptPowerPlan", c.OptPowerPlan, true);
                AppendBool(sb, "OptGameMode", c.OptGameMode, true);
                AppendBool(sb, "OptDisableGameDvr", c.OptDisableGameDvr, true);
                AppendBool(sb, "OptDisableTransparency", c.OptDisableTransparency, true);
                AppendBool(sb, "OptDisableBgApps", c.OptDisableBgApps, true);
                AppendBool(sb, "OptGpuHighPerf", c.OptGpuHighPerf, true);
                AppendBool(sb, "OptHighCpuPriority", c.OptHighCpuPriority, true);
                AppendBool(sb, "OptCleanTemp", c.OptCleanTemp, true);
                AppendBool(sb, "OptTrimRam", c.OptTrimRam, false);
                sb.AppendLine("}");
                File.WriteAllText(ConfigPath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        private static void AppendStr(StringBuilder sb, string k, string v, bool comma)
        {
            string esc = (v ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
            sb.AppendLine("  \"" + k + "\": \"" + esc + "\"" + (comma ? "," : ""));
        }
        private static void AppendInt(StringBuilder sb, string k, int v, bool comma)
        {
            sb.AppendLine("  \"" + k + "\": " + v.ToString(CultureInfo.InvariantCulture) + (comma ? "," : ""));
        }
        private static void AppendBool(StringBuilder sb, string k, bool v, bool comma)
        {
            sb.AppendLine("  \"" + k + "\": " + (v ? "true" : "false") + (comma ? "," : ""));
        }
        private static string ReadStr(string json, string key, string def)
        {
            string m = "\"" + key + "\":";
            int i = json.IndexOf(m, StringComparison.Ordinal);
            if (i < 0) return def;
            int q1 = json.IndexOf('"', i + m.Length);
            if (q1 < 0) return def;
            int q2 = json.IndexOf('"', q1 + 1);
            if (q2 < 0) return def;
            return json.Substring(q1 + 1, q2 - q1 - 1).Replace("\\\"", "\"").Replace("\\\\", "\\");
        }
        private static int ReadInt(string json, string key, int def)
        {
            string m = "\"" + key + "\":";
            int i = json.IndexOf(m, StringComparison.Ordinal);
            if (i < 0) return def;
            int s = i + m.Length;
            while (s < json.Length && (json[s] == ' ' || json[s] == '\t')) s++;
            int e = s;
            while (e < json.Length && (char.IsDigit(json[e]) || json[e] == '-')) e++;
            int v;
            return int.TryParse(json.Substring(s, e - s), out v) ? v : def;
        }
        private static bool ReadBool(string json, string key, bool def)
        {
            string m = "\"" + key + "\":";
            int i = json.IndexOf(m, StringComparison.Ordinal);
            if (i < 0) return def;
            string r = json.Substring(i + m.Length).TrimStart();
            if (r.StartsWith("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (r.StartsWith("false", StringComparison.OrdinalIgnoreCase)) return false;
            return def;
        }

        private static void BackupFile(string path, string prefix)
        {
            try
            {
                if (!File.Exists(path)) return;
                string bak = path + ".bak-" + prefix + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                File.Copy(path, bak, true);
                string dir = Path.GetDirectoryName(path);
                string name = Path.GetFileName(path);
                string[] baks = Directory.GetFiles(dir, name + ".bak-" + prefix + "-*");
                Array.Sort(baks);
                for (int i = 0; i < baks.Length - 3; i++)
                {
                    try { File.Delete(baks[i]); } catch { }
                }
            }
            catch { }
        }

        // ==================== FORTNITE ====================
        public static string ApplyFortnite(OverlayConfig c)
        {
            if (!File.Exists(FortniteIniPath))
                return "GameUserSettings.ini do Fortnite não encontrado.";

            BackupFile(FortniteIniPath, "fastgames");
            List<string> lines = new List<string>(File.ReadAllLines(FortniteIniPath, Encoding.UTF8));

            string fpsLimitStr = c.FnFpsLimit <= 0
                ? "0.000000"
                : c.FnFpsLimit.ToString("0.000000", CultureInfo.InvariantCulture);

            string aaMethod = c.FnAntiAliasing <= 0 ? "None" : "TAA";
            string prefRhi = c.FnRenderMode == "DX11" ? "dx11" : "dx12";
            string prefFeature = c.FnRenderMode == "Desempenho" ? "es31" : "sm5";
            string prefD3d12 = c.FnRenderMode == "DX11" ? "False" : "True";

            string sFort = "[/Script/FortniteGame.FortGameUserSettings]";
            SetIniValue(lines, sFort, "FullscreenMode", "1");
            SetIniValue(lines, sFort, "LastConfirmedFullscreenMode", "1");
            SetIniValue(lines, sFort, "PreferredFullscreenMode", "1");
            SetIniValue(lines, sFort, "bShowFPS", "False");
            SetIniValue(lines, sFort, "ResolutionSizeX", c.FnResX.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sFort, "ResolutionSizeY", c.FnResY.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sFort, "LastUserConfirmedResolutionSizeX", c.FnResX.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sFort, "LastUserConfirmedResolutionSizeY", c.FnResY.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sFort, "FrameRateLimit", fpsLimitStr);
            SetIniValue(lines, sFort, "bUseVSync", "False");
            SetIniValue(lines, sFort, "bMotionBlur", "False");
            SetIniValue(lines, sFort, "bRayTracing", "False");
            SetIniValue(lines, sFort, "bUseDynamicResolution", "False");
            SetIniValue(lines, sFort, "bShowGrass", c.FnFoliage > 0 ? "True" : "False");
            SetIniValue(lines, sFort, "FortAntiAliasingMethod", aaMethod);
            SetIniValue(lines, sFort, "DesiredGlobalIlluminationQuality", "0");
            SetIniValue(lines, sFort, "DesiredReflectionQuality", "0");
            SetIniValue(lines, sFort, "PreferredRHI", prefRhi);

            string sScale = "[ScalabilityGroups]";
            SetIniValue(lines, sScale, "sg.ResolutionQuality", c.FnRes3D.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.ViewDistanceQuality", c.FnViewDistance.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.AntiAliasingQuality", c.FnAntiAliasing.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.ShadowQuality", c.FnShadows.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.PostProcessQuality", c.FnPostProcess.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.TextureQuality", c.FnTextures.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.EffectsQuality", c.FnEffects.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.FoliageQuality", c.FnFoliage.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.ShadingQuality", c.FnShadows.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sScale, "sg.GlobalIlluminationQuality", "0");
            SetIniValue(lines, sScale, "sg.ReflectionQuality", "0");

            string sD3d = "[D3DRHIPreference]";
            SetIniValue(lines, sD3d, "bPreferD3D12InGame", prefD3d12);
            SetIniValue(lines, sD3d, "bPreferFeatureLevelES31", c.FnRenderMode == "Desempenho" ? "True" : "False");

            string sPerf = "[PerformanceMode]";
            SetIniValue(lines, sPerf, "MeshQuality", c.FnMeshQuality.ToString(CultureInfo.InvariantCulture));
            SetIniValue(lines, sFort, "PreferredFeatureLevel", prefFeature);

            File.WriteAllLines(FortniteIniPath, lines.ToArray(), new UTF8Encoding(false));
            return string.Format("Fortnite salvo! {0} ({1}x{2}, 3D {3}%, {4}, {5}).",
                c.FnProfile, c.FnResX, c.FnResY, c.FnRes3D,
                c.FnFpsLimit <= 0 ? "FPS Ilimitado" : c.FnFpsLimit + " FPS",
                c.FnRenderMode);
        }

        private static void SetIniValue(List<string> lines, string section, string key, string value)
        {
            int secStart = -1;
            int secEnd = lines.Count;
            for (int i = 0; i < lines.Count; i++)
            {
                string trimmed = lines[i].Trim();
                if (trimmed.Equals(section, StringComparison.OrdinalIgnoreCase))
                {
                    secStart = i;
                    for (int j = i + 1; j < lines.Count; j++)
                    {
                        string t2 = lines[j].Trim();
                        if (t2.StartsWith("[") && t2.EndsWith("]"))
                        {
                            secEnd = j;
                            break;
                        }
                    }
                    break;
                }
            }
            if (secStart < 0)
            {
                lines.Add("");
                lines.Add(section);
                lines.Add(key + "=" + value);
                return;
            }
            for (int i = secStart + 1; i < secEnd; i++)
            {
                string line = lines[i];
                int eq = line.IndexOf('=');
                if (eq > 0 && line.Substring(0, eq).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] = key + "=" + value;
                    return;
                }
            }
            lines.Insert(secEnd, key + "=" + value);
        }

        // ==================== MINECRAFT / TLAUNCHER ====================
        public static string ApplyMinecraft(OverlayConfig c)
        {
            if (!Directory.Exists(MinecraftDir))
            {
                Directory.CreateDirectory(MinecraftDir);
            }

            string optPath = Path.Combine(MinecraftDir, "options.txt");
            BackupFile(optPath, "fastgames");

            Dictionary<string, string> kv = new Dictionary<string, string>(StringComparer.Ordinal);
            List<string> order = new List<string>();
            if (File.Exists(optPath))
            {
                string[] existing = File.ReadAllLines(optPath, Encoding.UTF8);
                foreach (string line in existing)
                {
                    int idx = line.IndexOf(':');
                    if (idx > 0)
                    {
                        string k = line.Substring(0, idx);
                        string v = line.Substring(idx + 1);
                        if (!kv.ContainsKey(k)) order.Add(k);
                        kv[k] = v;
                    }
                }
            }

            string cloudsVal = c.McClouds == 0 ? "\"false\"" : (c.McClouds == 1 ? "\"fast\"" : "\"true\"");
            SetMcKey(kv, order, "enableVsync", c.McVsync ? "true" : "false");
            SetMcKey(kv, order, "maxFps", c.McMaxFps.ToString(CultureInfo.InvariantCulture));
            SetMcKey(kv, order, "renderDistance", c.McRenderDistance.ToString(CultureInfo.InvariantCulture));
            SetMcKey(kv, order, "simulationDistance", c.McSimDistance.ToString(CultureInfo.InvariantCulture));
            SetMcKey(kv, order, "graphicsMode", c.McGraphicsMode.ToString(CultureInfo.InvariantCulture));
            SetMcKey(kv, order, "ao", c.McSmoothLighting ? "true" : "false");
            SetMcKey(kv, order, "particles", c.McParticles.ToString(CultureInfo.InvariantCulture));
            SetMcKey(kv, order, "renderClouds", cloudsVal);
            SetMcKey(kv, order, "entityShadows", c.McProfile == "Alto" ? "true" : "false");
            SetMcKey(kv, order, "mipmapLevels", c.McProfile == "Alto" ? "2" : "0");
            SetMcKey(kv, order, "biomeBlendRadius", c.McProfile == "Alto" ? "2" : "0");
            SetMcKey(kv, order, "entityDistanceScaling", c.McProfile == "Desempenho" ? "0.5" : (c.McProfile == "Médio" ? "0.75" : "1.0"));
            SetMcKey(kv, order, "fovEffectScale", "0.0");
            SetMcKey(kv, order, "distortionEffectScale", "0.0");
            SetMcKey(kv, order, "fullscreen", "false");
            SetMcKey(kv, order, "overrideWidth", "1920");
            SetMcKey(kv, order, "overrideHeight", "1080");

            List<string> outLines = new List<string>();
            foreach (string k in order) outLines.Add(k + ":" + kv[k]);
            File.WriteAllLines(optPath, outLines.ToArray(), new UTF8Encoding(false));

            // OptiFine optionsof.txt (create or update if OptiFine is used or Desempenho mode)
            string ofPath = Path.Combine(MinecraftDir, "optionsof.txt");
            if (File.Exists(ofPath) || c.McProfile == "Desempenho")
            {
                BackupFile(ofPath, "fastgames");
                Dictionary<string, string> okv = new Dictionary<string, string>(StringComparer.Ordinal);
                List<string> oOrder = new List<string>();
                if (File.Exists(ofPath))
                {
                    foreach (string line in File.ReadAllLines(ofPath, Encoding.UTF8))
                    {
                        int idx = line.IndexOf(':');
                        if (idx > 0)
                        {
                            string k = line.Substring(0, idx);
                            if (!okv.ContainsKey(k)) oOrder.Add(k);
                            okv[k] = line.Substring(idx + 1);
                        }
                    }
                }
                bool perf = (c.McProfile == "Desempenho");
                SetMcKey(okv, oOrder, "ofFastRender", "true");
                SetMcKey(okv, oOrder, "ofFastMath", "true");
                SetMcKey(okv, oOrder, "ofSmoothFps", "false");
                SetMcKey(okv, oOrder, "ofSmartAnimations", "true");
                SetMcKey(okv, oOrder, "ofRenderRegions", "true");
                SetMcKey(okv, oOrder, "ofChunkUpdates", "1");
                SetMcKey(okv, oOrder, "ofChunkUpdatesDynamic", "false");
                SetMcKey(okv, oOrder, "ofDynamicLights", "3");
                SetMcKey(okv, oOrder, "ofClouds", c.McClouds == 0 ? "3" : (c.McClouds == 1 ? "1" : "2"));
                SetMcKey(okv, oOrder, "ofFogType", perf ? "3" : "1");
                SetMcKey(okv, oOrder, "ofTrees", perf ? "1" : "0");
                SetMcKey(okv, oOrder, "ofRain", perf ? "3" : "1");
                SetMcKey(okv, oOrder, "ofAnimatedWater", perf ? "2" : "0");
                SetMcKey(okv, oOrder, "ofAnimatedLava", perf ? "2" : "0");
                SetMcKey(okv, oOrder, "ofAnimatedFire", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedPortal", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedRedstone", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedExplosion", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedFlame", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedSmoke", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofVoidParticles", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofWaterParticles", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofPortalParticles", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofPotionParticles", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofFireworkParticles", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofDrippingWaterLava", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedTerrain", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofAnimatedTextures", perf ? "false" : "true");
                SetMcKey(okv, oOrder, "ofShowFps", "false");

                List<string> oOut = new List<string>();
                foreach (string k in oOrder) oOut.Add(k + ":" + okv[k]);
                File.WriteAllLines(ofPath, oOut.ToArray(), new UTF8Encoding(false));
            }

            return string.Format("Minecraft salvo! {0} (1920x1080, Chunks {1}, Sim {2}, MaxFPS {3}, VSync {4}).",
                c.McProfile, c.McRenderDistance, c.McSimDistance,
                c.McMaxFps >= 260 ? "Ilimitado" : c.McMaxFps.ToString(),
                c.McVsync ? "ON" : "OFF");
        }

        public static string OptimizeTLauncherJvm()
        {
            string propPath = Path.Combine(TLauncherDir, "tlauncher-2.0.properties");
            if (!File.Exists(propPath))
                return "TLauncher ainda não instalado (tlauncher-2.0.properties não encontrado). Quando instalar, clique aqui novamente!";

            BackupFile(propPath, "fastgames");
            string[] lines = File.ReadAllLines(propPath, Encoding.UTF8);
            List<string> outLines = new List<string>();
            bool hasMem = false;
            bool hasArgs = false;
            string jvmArgs = "-XX:+UseG1GC -XX:+ParallelRefProcEnabled -XX:MaxGCPauseMillis=50 -XX:+UnlockExperimentalVMOptions -XX:+DisableExplicitGC -XX:G1NewSizePercent=30 -XX:G1MaxNewSizePercent=40 -XX:G1HeapRegionSize=8M -XX:G1ReservePercent=20 -XX:InitiatingHeapOccupancyPercent=15 -XX:+PerfDisableSharedMem";
            string escapedArgs = jvmArgs.Replace(":", "\\:");

            foreach (string l in lines)
            {
                if (l.StartsWith("minecraft.memory="))
                {
                    outLines.Add("minecraft.memory=2560");
                    hasMem = true;
                }
                else if (l.StartsWith("minecraft.javaargs="))
                {
                    outLines.Add("minecraft.javaargs=" + escapedArgs);
                    hasArgs = true;
                }
                else
                {
                    outLines.Add(l);
                }
            }
            if (!hasMem) outLines.Add("minecraft.memory=2560");
            if (!hasArgs) outLines.Add("minecraft.javaargs=" + escapedArgs);

            File.WriteAllLines(propPath, outLines.ToArray(), new UTF8Encoding(false));
            int gpuCount = PcOptimizer.SetGpuHighPerfForJava();
            return "TLauncher otimizado! RAM=2560 MB + Flags G1GC + GPU Alto Desempenho (" + gpuCount + " javaw.exe).";
        }

        private static void SetMcKey(Dictionary<string, string> kv, List<string> order, string k, string v)
        {
            if (!kv.ContainsKey(k)) order.Add(k);
            kv[k] = v;
        }
    }

    // ==================== PC OPTIMIZER & GAME BOOSTER ====================
    public static class PcOptimizer
    {
        [DllImport("psapi.dll")]
        private static extern bool EmptyWorkingSet(IntPtr hProcess);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        // STRICT SAFE LIST of dispensable user background apps ONLY.
        // NEVER includes Windows system processes, drivers, anti-cheat, launchers, games, Cursor, Grok Bot, or FastGamesOverlay.
        private static readonly HashSet<string> DispensableProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "OneDrive",
            "Teams",
            "ms-teams",
            "msteams",
            "Spotify",
            "Skype",
            "SkypeApp",
            "Cortana",
            "PhoneExperienceHost",
            "YourPhone",
            "Widgets",
            "WidgetService",
            "GameBar",
            "GameBarFTServer",
            "XboxPcApp",
            "XboxPcAppFT",
            "XboxAppServices",
            "Microsoft.Photos",
            "CalculatorApp",
            "AdobeUpdateService",
            "GoogleUpdate",
            "MicrosoftEdgeUpdate",
            "CCXProcess",
            "Creative Cloud",
            "AdobeIPCBroker",
            "Copilot",
            "Video.UI",
            "Music.UI",
            "Solitaire"
        };

        public static long GetAvailRamMB()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                    return (long)(mem.ullAvailPhys / (1024UL * 1024UL));
            }
            catch { }
            return 0;
        }

        public static int GetRamLoadPercent()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                    return (int)mem.dwMemoryLoad;
            }
            catch { }
            return 0;
        }

        public static long GetTotalRamMB()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                    return (long)(mem.ullTotalPhys / (1024UL * 1024UL));
            }
            catch { }
            return 0;
        }

        public static string ActivatePowerPlan(bool maxPerformance)
        {
            try
            {
                string output = RunCmd("powercfg", "/list");
                string bestMax = null;
                string bestBal = null;
                Regex rx = new Regex(@"([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})\s+\(([^)]+)\)");
                foreach (Match m in rx.Matches(output))
                {
                    string guid = m.Groups[1].Value;
                    string name = m.Groups[2].Value.ToLowerInvariant();
                    if (name.Contains("octane") || name.Contains("ultra") || name.Contains("eccellenti") || name.Contains("desempenho") || name.Contains("high performance") || name.Contains("ultimate") || name.Contains("elevate"))
                    {
                        if (bestMax == null || name.Contains("octane") || name.Contains("ultra") || name.Contains("ultimate"))
                            bestMax = guid;
                    }
                    if (name.Contains("bilanciato") || name.Contains("balanced") || name.Contains("equilibrado") || guid.Equals("381b4222-f694-41f0-9685-ff5bb260df2e", StringComparison.OrdinalIgnoreCase))
                    {
                        bestBal = guid;
                    }
                }
                string chosen = maxPerformance ? (bestMax ?? "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c") : (bestBal ?? "381b4222-f694-41f0-9685-ff5bb260df2e");
                RunCmd("powercfg", "/setactive " + chosen);
                return maxPerformance ? "Energia: Máximo Desempenho" : "Energia: Balanceado";
            }
            catch
            {
                return "Energia: não alterado";
            }
        }

        public static void SetGameMode(bool enable)
        {
            SetRegDword(@"Software\Microsoft\GameBar", "AutoGameModeEnabled", enable ? 1 : 0);
        }

        public static void SetGameDvr(bool disable)
        {
            SetRegDword(@"System\GameConfigStore", "GameDVR_Enabled", disable ? 0 : 1);
            SetRegDword(@"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", disable ? 0 : 1);
        }

        public static void SetVisualEffectsPerformance(bool optimize)
        {
            SetRegDword(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", optimize ? 0 : 1);
            SetRegDword(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", optimize ? 2 : 0);
        }

        public static void SetBackgroundAppsDisabled(bool disable)
        {
            SetRegDword(@"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", disable ? 1 : 0);
        }

        public static bool SetGpuHighPerformance(string exePath)
        {
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath)) return false;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (key != null)
                    {
                        key.SetValue(exePath, "GpuPreference=2;", RegistryValueKind.String);
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static int SetGpuHighPerfForKnownGames(string extraExePath)
        {
            int count = 0;
            string[] candidates = new string[]
            {
                @"D:\Downloads\Fortnite\FortniteGame\Binaries\Win64\FortniteClient-Win64-Shipping.exe",
                @"C:\Program Files\Epic Games\Fortnite\FortniteGame\Binaries\Win64\FortniteClient-Win64-Shipping.exe",
                extraExePath
            };
            foreach (string p in candidates)
            {
                if (SetGpuHighPerformance(p)) count++;
            }
            count += SetGpuHighPerfForJava();
            return count;
        }

        public static int SetGpuHighPerfForJava()
        {
            int count = 0;
            List<string> roots = new List<string>();
            roots.Add(Path.Combine(ConfigStore.TLauncherDir, "jvms"));
            roots.Add(@"C:\Program Files\Java");
            roots.Add(@"C:\Program Files\Eclipse Adoptium");
            foreach (string r in roots)
            {
                if (!Directory.Exists(r)) continue;
                try
                {
                    foreach (string exe in Directory.GetFiles(r, "javaw.exe", SearchOption.AllDirectories))
                    {
                        if (SetGpuHighPerformance(exe)) count++;
                    }
                }
                catch { }
            }
            return count;
        }

        public static string ApplyCpuPriority(string processName, string priorityMode)
        {
            if (string.IsNullOrEmpty(processName)) return "Nenhum jogo ativo para prioridade.";
            ProcessPriorityClass cls = ProcessPriorityClass.High;
            if (priorityMode == "AboveNormal") cls = ProcessPriorityClass.AboveNormal;
            else if (priorityMode == "Normal") cls = ProcessPriorityClass.Normal;

            int applied = 0;
            try
            {
                Process[] procs = Process.GetProcessesByName(processName);
                foreach (Process p in procs)
                {
                    try
                    {
                        p.PriorityClass = cls;
                        applied++;
                    }
                    catch { }
                }
            }
            catch { }
            return applied > 0
                ? string.Format("Prioridade {0} aplicada em {1}.", priorityMode, processName)
                : string.Format("Processo {0} não está aberto agora.", processName);
        }

        public static string CleanTempFiles()
        {
            long freedBytes = 0;
            int filesDeleted = 0;
            try
            {
                string tempDir = Path.GetTempPath();
                DirectoryInfo di = new DirectoryInfo(tempDir);
                foreach (FileInfo f in di.GetFiles())
                {
                    try
                    {
                        long len = f.Length;
                        f.Delete();
                        freedBytes += len;
                        filesDeleted++;
                    }
                    catch { }
                }
                foreach (DirectoryInfo sub in di.GetDirectories())
                {
                    try
                    {
                        long subSize = GetDirSizeSafe(sub);
                        sub.Delete(true);
                        freedBytes += subSize;
                        filesDeleted++;
                    }
                    catch { }
                }
            }
            catch { }
            double mb = freedBytes / (1024.0 * 1024.0);
            return string.Format("Temp limpo: {0} itens ({1:0.0} MB).", filesDeleted, mb);
        }

        private static long GetDirSizeSafe(DirectoryInfo d)
        {
            long sum = 0;
            try
            {
                foreach (FileInfo f in d.GetFiles()) sum += f.Length;
                foreach (DirectoryInfo sub in d.GetDirectories()) sum += GetDirSizeSafe(sub);
            }
            catch { }
            return sum;
        }

        public static string TrimMemoryNow(string excludeProcessName)
        {
            long before = GetAvailRamMB();
            int trimmed = 0;
            int myPid = Process.GetCurrentProcess().Id;
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.Id == myPid || p.Id <= 4) continue;
                        if (!string.IsNullOrEmpty(excludeProcessName) &&
                            p.ProcessName.Equals(excludeProcessName, StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (EmptyWorkingSet(p.Handle)) trimmed++;
                    }
                    catch { }
                    finally { try { p.Dispose(); } catch { } }
                }
            }
            catch { }
            long after = GetAvailRamMB();
            long diff = after - before;
            return string.Format("RAM otimizada ({0} procs): {1} MB -> {2} MB livres ({3}{4} MB).",
                trimmed, before, after, diff >= 0 ? "+" : "", diff);
        }

        public static string KillDispensableProcesses(out int closedCount, out long freedMB)
        {
            long before = GetAvailRamMB();
            closedCount = 0;
            List<string> closedNames = new List<string>();
            int myPid = Process.GetCurrentProcess().Id;
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.Id == myPid || p.Id <= 4) continue;
                        if (DispensableProcesses.Contains(p.ProcessName))
                        {
                            string pname = p.ProcessName;
                            p.Kill();
                            closedCount++;
                            if (!closedNames.Contains(pname)) closedNames.Add(pname);
                        }
                    }
                    catch { }
                    finally { try { p.Dispose(); } catch { } }
                }
            }
            catch { }
            long after = GetAvailRamMB();
            freedMB = Math.Max(0, after - before);
            if (closedCount == 0)
                return "Nenhum app dispensável aberto agora (RAM livre: " + after + " MB).";
            return string.Format("{0} processos encerrados ({1}) | +{2} MB RAM livre ({3} MB).",
                closedCount, string.Join(", ", closedNames.ToArray()), freedMB, after);
        }

        public static string OptimizeAll(OverlayConfig c, string activeGameProc, string activeGameExe)
        {
            List<string> msgs = new List<string>();
            if (c.OptPowerPlan) msgs.Add(ActivatePowerPlan(true));
            if (c.OptGameMode) { SetGameMode(true); msgs.Add("Modo Jogo ON"); }
            if (c.OptDisableGameDvr) { SetGameDvr(true); msgs.Add("Game DVR OFF"); }
            if (c.OptDisableTransparency) { SetVisualEffectsPerformance(true); msgs.Add("Efeitos Visuais OFF"); }
            if (c.OptDisableBgApps) { SetBackgroundAppsDisabled(true); msgs.Add("Apps 2º Plano OFF"); }
            if (c.OptGpuHighPerf)
            {
                int g = SetGpuHighPerfForKnownGames(activeGameExe);
                msgs.Add("GPU Alto Desemp. (" + g + ")");
            }
            if (c.OptHighCpuPriority && !string.IsNullOrEmpty(activeGameProc))
                msgs.Add(ApplyCpuPriority(activeGameProc, "High"));
            if (c.AutoGameBooster)
            {
                int closed; long freed;
                msgs.Add(KillDispensableProcesses(out closed, out freed));
            }
            if (c.OptCleanTemp) msgs.Add(CleanTempFiles());
            if (c.OptTrimRam) msgs.Add(TrimMemoryNow(activeGameProc));
            return string.Join(" | ", msgs.ToArray());
        }

        public static string RestoreDefaults()
        {
            ActivatePowerPlan(false);
            SetGameMode(true);
            SetGameDvr(false);
            SetVisualEffectsPerformance(false);
            SetBackgroundAppsDisabled(false);
            return "Configurações do Windows restauradas ao padrão (Balanceado, Transparência/Efeitos e Game DVR restaurados).";
        }

        private static void SetRegDword(string subKey, string valueName, int val)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(subKey))
                {
                    if (key != null) key.SetValue(valueName, val, RegistryValueKind.DWord);
                }
            }
            catch { }
        }

        private static string RunCmd(string file, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo(file, args);
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            using (Process p = Process.Start(psi))
            {
                string s = p.StandardOutput.ReadToEnd();
                p.WaitForExit(4000);
                return s;
            }
        }
    }

    // ==================== GAME DETECTOR ====================
    public static class GameDetector
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        private static readonly HashSet<string> KnownGames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "FortniteClient-Win64-Shipping",
            "javaw",
            "Minecraft.Windows",
            "GTA5",
            "RDR",
            "RDR2",
            "eurotrucks2",
            "ForzaHorizon5",
            "RobloxPlayerBeta",
            "Spider-Man",
            "MilesMorales",
            "WatchDogs2",
            "SonsOfTheForest",
            "tlou-i",
            "FlightSimulator2024",
            "TheCrewMotorfest",
            "171",
            "HD-Player",
            "VALORANT-Win64-Shipping",
            "cs2",
            "RocketLeague",
            "r5apex"
        };

        private static readonly HashSet<string> NonGameProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "explorer", "FastGamesOverlay", "Grok Bot", "Cursor", "chrome", "msedge", "firefox",
            "Taskmgr", "TextInputHost", "ShellExperienceHost", "StartMenuExperienceHost",
            "SearchHost", "SearchApp", "ApplicationFrameHost", "SystemSettings", "cmd", "powershell",
            "WindowsTerminal", "notepad", "Code", "EpicGamesLauncher", "Steam", "steamwebhelper"
        };

        public static bool DetectRunningGame(out string gameType, out string procName, out string exePath)
        {
            gameType = "";
            procName = "";
            exePath = "";

            // 1. Check Fortnite first
            Process[] fn = Process.GetProcessesByName("FortniteClient-Win64-Shipping");
            if (fn.Length > 0)
            {
                gameType = "Fortnite";
                procName = fn[0].ProcessName;
                exePath = TryGetPath(fn[0]);
                return true;
            }

            // 2. Check Minecraft Java (javaw with Minecraft window) or Bedrock
            Process[] javas = Process.GetProcessesByName("javaw");
            foreach (Process j in javas)
            {
                try
                {
                    if (!string.IsNullOrEmpty(j.MainWindowTitle) &&
                        (j.MainWindowTitle.IndexOf("Minecraft", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         j.MainWindowTitle.IndexOf("TLauncher", StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        gameType = "Minecraft";
                        procName = j.ProcessName;
                        exePath = TryGetPath(j);
                        return true;
                    }
                }
                catch { }
            }
            Process[] mcBedrock = Process.GetProcessesByName("Minecraft.Windows");
            if (mcBedrock.Length > 0)
            {
                gameType = "Minecraft";
                procName = mcBedrock[0].ProcessName;
                exePath = TryGetPath(mcBedrock[0]);
                return true;
            }

            // 3. Check foreground window for any known or fullscreen game
            try
            {
                IntPtr fg = GetForegroundWindow();
                if (fg != IntPtr.Zero)
                {
                    uint pid;
                    GetWindowThreadProcessId(fg, out pid);
                    if (pid > 4)
                    {
                        Process p = Process.GetProcessById((int)pid);
                        if (KnownGames.Contains(p.ProcessName))
                        {
                            gameType = "Generico";
                            procName = p.ProcessName;
                            exePath = TryGetPath(p);
                            return true;
                        }
                    }
                }
            }
            catch { }

            // 4. Check any known game running in background
            foreach (string g in KnownGames)
            {
                if (g.Equals("javaw", StringComparison.OrdinalIgnoreCase)) continue;
                Process[] ps = Process.GetProcessesByName(g);
                if (ps.Length > 0)
                {
                    gameType = "Generico";
                    procName = ps[0].ProcessName;
                    exePath = TryGetPath(ps[0]);
                    return true;
                }
            }

            return false;
        }

        public static List<string> ListSelectableProcesses()
        {
            List<string> list = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.MainWindowHandle != IntPtr.Zero && !string.IsNullOrEmpty(p.MainWindowTitle))
                        {
                            if (!NonGameProcesses.Contains(p.ProcessName) && seen.Add(p.ProcessName))
                                list.Add(p.ProcessName);
                        }
                    }
                    catch { }
                    finally { try { p.Dispose(); } catch { } }
                }
            }
            catch { }
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        public static string GetProcessExePath(string processName)
        {
            if (string.IsNullOrEmpty(processName)) return "";
            try
            {
                Process[] ps = Process.GetProcessesByName(processName);
                if (ps.Length > 0) return TryGetPath(ps[0]);
            }
            catch { }
            return "";
        }

        private static string TryGetPath(Process p)
        {
            try { return p.MainModule.FileName; } catch { return ""; }
        }
    }

    // ==================== DWM FPS METER ====================
    public static class DwmFpsMeter
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct UNSIGNED_RATIO
        {
            public uint uiNumerator;
            public uint uiDenominator;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DWM_TIMING_INFO
        {
            public uint cbSize;
            public UNSIGNED_RATIO rateRefresh;
            public ulong qpcRefreshPeriod;
            public UNSIGNED_RATIO rateCompose;
            public ulong qpcVBlank;
            public ulong cRefresh;
            public uint cDXRefresh;
            public ulong qpcCompose;
            public ulong cFrame;
            public uint cDXPresent;
            public ulong cRefreshFrame;
            public ulong cFrameSubmitted;
            public uint cDXPresentSubmitted;
            public ulong cFrameConfirmed;
            public uint cDXPresentConfirmed;
            public ulong cRefreshConfirmed;
            public uint cDXRefreshConfirmed;
            public ulong cFramesLate;
            public uint cFramesOutstanding;
            public ulong cFrameDisplayed;
            public ulong qpcFrameDisplayed;
            public ulong cRefreshFrameDisplayed;
            public ulong cFrameComplete;
            public ulong qpcFrameComplete;
            public ulong cFramePending;
            public ulong qpcFramePending;
            public ulong cFramesDisplayed;
            public ulong cFramesComplete;
            public ulong cFramesPending;
            public ulong cFramesAvailable;
            public ulong cFramesDropped;
            public ulong cFramesMissed;
            public ulong cRefreshNextDisplayed;
            public ulong cRefreshNextPresented;
            public ulong cRefreshesDisplayed;
            public ulong cRefreshesPresented;
            public ulong cRefreshStarted;
            public ulong cPixelsReceived;
            public ulong cPixelsDrawn;
            public ulong cBuffersEmpty;
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetCompositionTimingInfo(IntPtr hwnd, ref DWM_TIMING_INFO pTimingInfo);

        [DllImport("kernel32.dll")]
        private static extern bool QueryPerformanceCounter(out long lpPerformanceCount);

        [DllImport("kernel32.dll")]
        private static extern bool QueryPerformanceFrequency(out long lpFrequency);

        private static bool _initialized = false;
        private static ulong _lastCFrame = 0;
        private static ulong _lastCFrameConfirmed = 0;
        private static long _lastQpc = 0;
        private static double _smoothedFps = 0;
        public static int MonitorRefreshHz = 60;

        public static int SampleFps()
        {
            try
            {
            DWM_TIMING_INFO info = new DWM_TIMING_INFO();
            info.cbSize = (uint)Marshal.SizeOf(typeof(DWM_TIMING_INFO));
            if (DwmGetCompositionTimingInfo(IntPtr.Zero, ref info) != 0)
                return (int)Math.Round(_smoothedFps);

            if (info.rateRefresh.uiDenominator > 0)
            {
                int hz = (int)Math.Round((double)info.rateRefresh.uiNumerator / info.rateRefresh.uiDenominator);
                if (hz >= 24 && hz <= 360) MonitorRefreshHz = hz;
            }

            long nowQpc, freq;
            QueryPerformanceCounter(out nowQpc);
            QueryPerformanceFrequency(out freq);

            if (!_initialized)
            {
                _initialized = true;
                _lastCFrame = info.cFrame;
                _lastCFrameConfirmed = info.cFrameConfirmed;
                _lastQpc = nowQpc;
                _smoothedFps = MonitorRefreshHz;
                return MonitorRefreshHz;
            }

            double dt = (double)(nowQpc - _lastQpc) / freq;
            if (dt < 0.05) return (int)Math.Round(_smoothedFps);

            ulong dFrame = info.cFrame >= _lastCFrame ? info.cFrame - _lastCFrame : 0;
            ulong dConf = info.cFrameConfirmed >= _lastCFrameConfirmed ? info.cFrameConfirmed - _lastCFrameConfirmed : 0;
            _lastCFrame = info.cFrame;
            _lastCFrameConfirmed = info.cFrameConfirmed;
            _lastQpc = nowQpc;

            ulong chosen = Math.Max(dConf, dFrame);
            double instant = chosen / dt;
            if (instant > 999) instant = 999;

            if (_smoothedFps <= 0) _smoothedFps = instant;
            else _smoothedFps = _smoothedFps * 0.45 + instant * 0.55;

            return (int)Math.Round(_smoothedFps);
            }
            catch
            {
                if (_smoothedFps <= 0) _smoothedFps = 60;
                return (int)Math.Round(_smoothedFps);
            }
        }
    }

    // ==================== THEME & DRAW HELPERS ====================
    public static class Ui
    {
        public static readonly Color Bg = Color.FromArgb(11, 14, 20);
        public static readonly Color Surface = Color.FromArgb(18, 23, 34);
        public static readonly Color Card = Color.FromArgb(24, 32, 48);
        public static readonly Color Border = Color.FromArgb(35, 46, 69);
        public static readonly Color Cyan = Color.FromArgb(0, 229, 255);
        public static readonly Color Emerald = Color.FromArgb(0, 230, 118);
        public static readonly Color Amber = Color.FromArgb(255, 179, 0);
        public static readonly Color Coral = Color.FromArgb(255, 82, 82);
        public static readonly Color Text = Color.FromArgb(236, 242, 250);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Hover = Color.FromArgb(28, 38, 56);
        public static readonly Color Dim = Color.FromArgb(90, 104, 128);

        public static readonly Font F8 = new Font("Segoe UI", 8f);
        public static readonly Font F8B = new Font("Segoe UI", 8f, FontStyle.Bold);
        public static readonly Font F9 = new Font("Segoe UI", 9f);
        public static readonly Font F9B = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font F10B = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font F11B = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font F13B = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font F22B = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font F28B = new Font("Segoe UI", 28f, FontStyle.Bold);

        public static GraphicsPath RoundRect(Rectangle b, int r)
        {
            GraphicsPath p = new GraphicsPath();
            int d = r * 2;
            if (b.Width <= 0 || b.Height <= 0)
            {
                p.AddRectangle(b);
                return p;
            }
            if (d > b.Width) d = b.Width;
            if (d > b.Height) d = b.Height;
            if (d < 2)
            {
                p.AddRectangle(b);
                return p;
            }
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Prep(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }

        public static Color FpsColor(int fps)
        {
            if (fps >= 60) return Emerald;
            if (fps >= 35) return Amber;
            return Coral;
        }

        public static int Clamp(int v, int min, int max)
        {
            return v < min ? min : (v > max ? max : v);
        }

        public static void StyleCombo(ComboBox cb)
        {
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = Card;
            cb.ForeColor = Text;
            cb.Font = F9;
        }

        public static void StyleNumeric(NumericUpDown n)
        {
            n.BackColor = Card;
            n.ForeColor = Text;
            n.Font = F9;
            n.BorderStyle = BorderStyle.FixedSingle;
        }

        public static Label MakeLabel(string text, int x, int y, Font font, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            return l;
        }
    }

    public class FgCard : Panel
    {
        public string Title = "";
        public Color Accent = Ui.Cyan;

        public FgCard()
        {
            this.DoubleBuffered = true;
            this.BackColor = Ui.Card;
            this.Padding = new Padding(14);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = Ui.RoundRect(r, 12))
            using (Brush b = new SolidBrush(Ui.Card))
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
            if (!string.IsNullOrEmpty(Title))
            {
                using (Brush tb = new SolidBrush(Ui.Muted))
                    g.DrawString(Title, Ui.F8B, tb, 14, 10);
            }
        }
    }

    public class FgButton : Control
    {
        public string Caption = "";
        public Color Fill = Ui.Emerald;
        public Color Fill2 = Color.Empty;
        public Color TextColor = Color.FromArgb(8, 16, 20);
        public bool Ghost = false;
        public int Radius = 10;
        private bool _hover;
        private bool _down;

        public FgButton()
        {
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(140, 36);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            Color fill = Fill;
            if (_down) fill = ControlPaint.Dark(fill, 0.08f);
            else if (_hover) fill = ControlPaint.Light(fill, 0.12f);

            using (GraphicsPath path = Ui.RoundRect(r, Radius))
            {
                if (Ghost)
                {
                    using (Brush b = new SolidBrush(_hover ? Ui.Hover : Ui.Card))
                        g.FillPath(b, path);
                    using (Pen p = new Pen(_hover ? Ui.Cyan : Ui.Border, 1f))
                        g.DrawPath(p, path);
                }
                else if (Fill2.A > 0)
                {
                    using (LinearGradientBrush lg = new LinearGradientBrush(r, fill, Fill2, 0f))
                        g.FillPath(lg, path);
                }
                else
                {
                    using (Brush b = new SolidBrush(fill))
                        g.FillPath(b, path);
                }
            }

            Color tc = Ghost ? Ui.Text : TextColor;
            SizeF sz = g.MeasureString(Caption, Ui.F9B);
            using (Brush tb = new SolidBrush(tc))
                g.DrawString(Caption, Ui.F9B, tb, (this.Width - sz.Width) / 2f, (this.Height - sz.Height) / 2f);
        }
    }

    public class FgToggle : Control
    {
        private bool _checked;
        private bool _hover;
        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        public FgToggle()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(46, 24);
            this.Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 1, this.Width - 1, this.Height - 3);
            Color track = _checked ? Ui.Emerald : Color.FromArgb(42, 52, 72);
            if (_hover) track = ControlPaint.Light(track, 0.08f);
            using (GraphicsPath path = Ui.RoundRect(r, 11))
            using (Brush b = new SolidBrush(track))
                g.FillPath(b, path);

            int knob = 16;
            int x = _checked ? this.Width - knob - 5 : 4;
            using (Brush kb = new SolidBrush(Color.White))
                g.FillEllipse(kb, x, 4, knob, knob);
        }
    }

    public class FgSlider : Control
    {
        public int Minimum = 0;
        public int Maximum = 100;
        private int _value = 50;
        public event EventHandler ValueChanged;
        private bool _drag;

        public int Value
        {
            get { return _value; }
            set
            {
                int v = Ui.Clamp(value, Minimum, Maximum);
                if (_value == v) return;
                _value = v;
                Invalidate();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }

        public FgSlider()
        {
            this.DoubleBuffered = true;
            this.Height = 28;
            this.Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _drag = true;
            SetFromX(e.X);
            base.OnMouseDown(e);
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_drag) SetFromX(e.X);
            base.OnMouseMove(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            _drag = false;
            base.OnMouseUp(e);
        }

        private void SetFromX(int x)
        {
            int pad = 8;
            int w = Math.Max(1, this.Width - pad * 2);
            double t = (double)(x - pad) / w;
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            Value = Minimum + (int)Math.Round(t * (Maximum - Minimum));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            int pad = 8;
            int y = this.Height / 2;
            int w = this.Width - pad * 2;
            using (Pen track = new Pen(Color.FromArgb(42, 52, 72), 4f))
            {
                track.StartCap = LineCap.Round;
                track.EndCap = LineCap.Round;
                g.DrawLine(track, pad, y, pad + w, y);
            }
            double t = Maximum == Minimum ? 0 : (double)(_value - Minimum) / (Maximum - Minimum);
            int fx = pad + (int)Math.Round(t * w);
            using (Pen fill = new Pen(Ui.Cyan, 4f))
            {
                fill.StartCap = LineCap.Round;
                fill.EndCap = LineCap.Round;
                g.DrawLine(fill, pad, y, fx, y);
            }
            using (Brush kb = new SolidBrush(Color.White))
            using (Pen kp = new Pen(Ui.Cyan, 2f))
            {
                g.FillEllipse(kb, fx - 7, y - 7, 14, 14);
                g.DrawEllipse(kp, fx - 7, y - 7, 14, 14);
            }
        }
    }

    public class FgSparkline : Control
    {
        private int[] _samples = new int[0];
        public Color LineColor = Ui.Cyan;

        public FgSparkline()
        {
            this.DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
        }

        public void SetSamples(int[] samples)
        {
            _samples = samples ?? new int[0];
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            if (_samples == null || _samples.Length < 2) return;
            int max = 60;
            for (int i = 0; i < _samples.Length; i++)
                if (_samples[i] > max) max = _samples[i];
            PointF[] pts = new PointF[_samples.Length];
            for (int i = 0; i < _samples.Length; i++)
            {
                float x = (float)i * (this.Width - 2) / (_samples.Length - 1);
                float y = this.Height - 3 - ((float)_samples[i] / max) * (this.Height - 8);
                pts[i] = new PointF(x + 1, y);
            }
            using (GraphicsPath fill = new GraphicsPath())
            {
                fill.AddLines(pts);
                fill.AddLine(pts[pts.Length - 1].X, this.Height, pts[0].X, this.Height);
                fill.CloseFigure();
                using (Brush b = new SolidBrush(Color.FromArgb(40, LineColor)))
                    g.FillPath(b, fill);
            }
            using (Pen p = new Pen(LineColor, 2f))
                g.DrawLines(p, pts);
        }
    }

    public class FgMeter : Control
    {
        public int Percent = 0;
        public Color Fill = Ui.Cyan;

        public FgMeter()
        {
            this.DoubleBuffered = true;
            this.Height = 10;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = Ui.RoundRect(r, this.Height / 2))
            using (Brush b = new SolidBrush(Color.FromArgb(42, 52, 72)))
                g.FillPath(b, path);
            int w = (int)Math.Round((this.Width - 1) * (Ui.Clamp(Percent, 0, 100) / 100.0));
            if (w > 4)
            {
                Rectangle fr = new Rectangle(0, 0, w, this.Height - 1);
                using (GraphicsPath path = Ui.RoundRect(fr, this.Height / 2))
                using (Brush b = new SolidBrush(Fill))
                    g.FillPath(b, path);
            }
        }
    }

    public class FgPresetCard : Control
    {
        public string Title = "";
        public string Subtitle = "";
        public string Badge = "";
        public bool Selected = false;
        public event EventHandler Picked;
        private bool _hover;

        public FgPresetCard()
        {
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(188, 112);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            if (Picked != null) Picked(this, EventArgs.Empty);
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            Color border = Selected ? Ui.Cyan : (_hover ? Color.FromArgb(70, 90, 120) : Ui.Border);
            using (GraphicsPath path = Ui.RoundRect(r, 12))
            using (Brush b = new SolidBrush(Selected ? Color.FromArgb(22, 40, 56) : Ui.Card))
            using (Pen p = new Pen(border, Selected ? 2f : 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
            if (Selected)
            {
                using (Brush glow = new SolidBrush(Color.FromArgb(28, Ui.Cyan)))
                    g.FillEllipse(glow, this.Width - 46, -10, 56, 56);
            }
            using (Brush tb = new SolidBrush(Ui.Text))
                g.DrawString(Title, Ui.F11B, tb, 14, 16);
            using (Brush sb = new SolidBrush(Ui.Muted))
                g.DrawString(Subtitle, Ui.F8, sb, 14, 42);
            if (!string.IsNullOrEmpty(Badge))
            {
                SizeF sz = g.MeasureString(Badge, Ui.F8B);
                Rectangle br = new Rectangle(14, this.Height - 34, (int)sz.Width + 14, 20);
                using (GraphicsPath bp = Ui.RoundRect(br, 8))
                using (Brush bb = new SolidBrush(Color.FromArgb(28, 48, 42)))
                    g.FillPath(bb, bp);
                using (Brush bt = new SolidBrush(Ui.Emerald))
                    g.DrawString(Badge, Ui.F8B, bt, br.X + 7, br.Y + 2);
            }
        }
    }

    public class FgNavButton : Control
    {
        public string Caption = "";
        public string IconKind = "home";
        public bool Active = false;
        public event EventHandler Activated;
        private bool _hover;

        public FgNavButton()
        {
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(176, 44);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            if (Activated != null) Activated(this, EventArgs.Empty);
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(6, 2, this.Width - 12, this.Height - 4);
            if (Active || _hover)
            {
                using (GraphicsPath path = Ui.RoundRect(r, 10))
                using (Brush b = new SolidBrush(Active ? Color.FromArgb(22, 40, 56) : Ui.Hover))
                    g.FillPath(b, path);
            }
            if (Active)
            {
                using (Brush ab = new SolidBrush(Ui.Cyan))
                    g.FillRectangle(ab, 6, 10, 3, this.Height - 20);
            }
            DrawIcon(g, 22, 12, Active ? Ui.Cyan : Ui.Muted);
            using (Brush tb = new SolidBrush(Active ? Ui.Text : Ui.Muted))
                g.DrawString(Caption, Active ? Ui.F9B : Ui.F9, tb, 50, 12);
        }

        private void DrawIcon(Graphics g, int x, int y, Color c)
        {
            using (Pen p = new Pen(c, 1.7f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                if (IconKind == "home")
                {
                    g.DrawLines(p, new Point[] { new Point(x, y + 10), new Point(x + 9, y + 2), new Point(x + 18, y + 10) });
                    g.DrawRectangle(p, x + 3, y + 10, 12, 9);
                }
                else if (IconKind == "fn")
                {
                    g.DrawRectangle(p, x + 2, y + 3, 14, 16);
                    g.DrawLine(p, x + 6, y + 8, x + 12, y + 8);
                    g.DrawLine(p, x + 6, y + 12, x + 11, y + 12);
                }
                else if (IconKind == "mc")
                {
                    g.DrawRectangle(p, x + 2, y + 6, 14, 12);
                    g.DrawLine(p, x + 2, y + 6, x + 9, y + 1);
                    g.DrawLine(p, x + 16, y + 6, x + 9, y + 1);
                    g.DrawLine(p, x + 16, y + 18, x + 16, y + 6);
                }
                else if (IconKind == "any")
                {
                    g.DrawEllipse(p, x + 1, y + 4, 16, 14);
                    g.DrawLine(p, x + 6, y + 11, x + 12, y + 11);
                    g.DrawLine(p, x + 9, y + 8, x + 9, y + 14);
                }
                else if (IconKind == "pc")
                {
                    g.DrawRectangle(p, x + 1, y + 3, 16, 11);
                    g.DrawLine(p, x + 6, y + 16, x + 12, y + 16);
                    g.DrawLine(p, x + 9, y + 14, x + 9, y + 16);
                }
                else
                {
                    g.DrawRectangle(p, x + 1, y + 4, 16, 12);
                    g.DrawLine(p, x + 4, y + 8, x + 14, y + 8);
                    g.FillEllipse(new SolidBrush(c), x + 13, y + 12, 3, 3);
                }
            }
        }
    }

    public class FgWinButton : Control
    {
        public bool IsClose = false;
        private bool _hover;

        public FgWinButton()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(36, 28);
            this.Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            if (_hover)
            {
                Color bg = IsClose ? Color.FromArgb(180, Ui.Coral) : Ui.Hover;
                using (GraphicsPath path = Ui.RoundRect(new Rectangle(0, 0, this.Width - 1, this.Height - 1), 8))
                using (Brush b = new SolidBrush(bg))
                    g.FillPath(b, path);
            }
            using (Pen p = new Pen(_hover && IsClose ? Color.White : Ui.Muted, 1.6f))
            {
                if (IsClose)
                {
                    g.DrawLine(p, 12, 9, 24, 19);
                    g.DrawLine(p, 24, 9, 12, 19);
                }
                else
                {
                    g.DrawLine(p, 11, 14, 25, 14);
                }
            }
        }
    }

    // ==================== HUD FORM ====================
    public class HudForm : Form
    {
        private const int WS_EX_LAYERED = 0x80000;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_TOOLWINDOW = 0x80;
        private const int WS_EX_TOPMOST = 0x8;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_MENU = 9001;
        private const int HOTKEY_HUD = 9002;
        private const uint VK_F8 = 0x77;
        private const uint VK_F9 = 0x78;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;

        public OverlayConfig Config;
        private MenuForm _menu;
        private NotifyIcon _tray;
        private Timer _fpsTimer;
        private Timer _topmostTimer;

        private int _currentFps = 60;
        private bool _gameRunning = false;
        private string _detectedGameType = "";
        private string _detectedProcName = "";
        private string _detectedExePath = "";
        private string _lastBoostedProc = "";
        private int _tickCount = 0;
        private readonly int[] _fpsHist = new int[60];
        private int _fpsHistCount = 0;
        private int _fpsHistIndex = 0;

        public HudForm()
        {
            Config = ConfigStore.Load();

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;
            this.DoubleBuffered = true;
            ApplyHudLayout();

            SetupTray();

            _fpsTimer = new Timer();
            _fpsTimer.Interval = 500;
            _fpsTimer.Tick += OnFpsTick;
            _fpsTimer.Start();

            _topmostTimer = new Timer();
            _topmostTimer.Interval = 1500;
            _topmostTimer.Tick += OnTopmostTick;
            _topmostTimer.Start();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_TOPMOST | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                RegisterHotKey(this.Handle, HOTKEY_MENU, 0, VK_F8);
                RegisterHotKey(this.Handle, HOTKEY_HUD, 0, VK_F9);
            }
            catch { }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                UnregisterHotKey(this.Handle, HOTKEY_MENU);
                UnregisterHotKey(this.Handle, HOTKEY_HUD);
            }
            catch { }
            if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
            base.OnFormClosing(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == HOTKEY_MENU) ToggleMenu();
                else if (id == HOTKEY_HUD)
                {
                    Config.HudVisible = !Config.HudVisible;
                    ConfigStore.Save(Config);
                    UpdateHudVisibility();
                }
            }
            base.WndProc(ref m);
        }

        private void SetupTray()
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = Ui.RoundRect(new Rectangle(1, 1, 30, 30), 8))
                using (Brush b = new SolidBrush(Ui.Bg))
                    g.FillPath(b, path);
                using (Pen p = new Pen(Ui.Cyan, 1.5f))
                using (GraphicsPath path = Ui.RoundRect(new Rectangle(1, 1, 29, 29), 8))
                    g.DrawPath(p, path);
                using (Brush wb = new SolidBrush(Ui.Cyan))
                    g.DrawString("FG", Ui.F8B, wb, 4, 8);
            }
            Icon icon = Icon.FromHandle(bmp.GetHicon());

            ContextMenuStrip cms = new ContextMenuStrip();
            cms.Items.Add("Abrir Menu Fast Games (F8)", null, delegate { ToggleMenu(); });
            cms.Items.Add("Mostrar / Esconder FPS (F9)", null, delegate {
                Config.HudVisible = !Config.HudVisible;
                ConfigStore.Save(Config);
                UpdateHudVisibility();
            });
            cms.Items.Add(new ToolStripSeparator());
            cms.Items.Add("Otimizar PC Agora (Jogos Pesados)", null, delegate {
                string msg = PcOptimizer.OptimizeAll(Config, _detectedProcName, _detectedExePath);
                _tray.ShowBalloonTip(3500, "Fast Games Booster", msg, ToolTipIcon.Info);
            });
            cms.Items.Add("Encerrar Apps Dispensáveis Agora", null, delegate {
                int c; long mb;
                string msg = PcOptimizer.KillDispensableProcesses(out c, out mb);
                _tray.ShowBalloonTip(3000, "Fast Games Booster", msg, ToolTipIcon.Info);
            });
            cms.Items.Add(new ToolStripSeparator());
            cms.Items.Add("Sair", null, delegate { Application.Exit(); });

            _tray = new NotifyIcon();
            _tray.Icon = icon;
            _tray.Text = "Fast Games Overlay v2.1 (F8 Menu | F9 FPS)";
            _tray.ContextMenuStrip = cms;
            _tray.DoubleClick += delegate { ToggleMenu(); };
            _tray.Visible = true;
        }

        public void ToggleMenu()
        {
            if (_menu == null || _menu.IsDisposed)
                _menu = new MenuForm(this);

            if (_menu.Visible && _menu.WindowState != FormWindowState.Minimized)
                _menu.Hide();
            else
            {
                if (_menu.WindowState == FormWindowState.Minimized)
                    _menu.WindowState = FormWindowState.Normal;
                _menu.RefreshState(_gameRunning, _detectedGameType, _detectedProcName);
                _menu.Show();
                _menu.Activate();
                _menu.BringToFront();
            }
        }

        private void OnFpsTick(object sender, EventArgs e)
        {
            _currentFps = DwmFpsMeter.SampleFps();
            PushHistory(_currentFps);
            _tickCount++;

            if (_tickCount % 3 == 0)
            {
                string gt, pn, ep;
                bool running = GameDetector.DetectRunningGame(out gt, out pn, out ep);
                _gameRunning = running;
                _detectedGameType = gt;
                _detectedProcName = pn;
                _detectedExePath = ep;

                if (running && !string.IsNullOrEmpty(pn))
                {
                    if (!_lastBoostedProc.Equals(pn, StringComparison.OrdinalIgnoreCase))
                    {
                        _lastBoostedProc = pn;
                        if (Config.AutoGameBooster)
                        {
                            int closed; long freed;
                            PcOptimizer.KillDispensableProcesses(out closed, out freed);
                        }
                        if (Config.OptHighCpuPriority)
                            PcOptimizer.ApplyCpuPriority(pn, Config.GenPriority);
                        if (Config.OptGpuHighPerf && !string.IsNullOrEmpty(ep))
                            PcOptimizer.SetGpuHighPerformance(ep);
                    }
                }
                else
                {
                    _lastBoostedProc = "";
                }

                UpdateHudVisibility();
                if (_menu != null && !_menu.IsDisposed && _menu.Visible)
                    _menu.UpdateDetectedStatus(running, gt, pn);
            }

            if (this.Visible) this.Invalidate();
            if (_menu != null && !_menu.IsDisposed && _menu.Visible)
                _menu.PulseLiveStats();
        }

        private void PushHistory(int fps)
        {
            _fpsHist[_fpsHistIndex] = fps;
            _fpsHistIndex = (_fpsHistIndex + 1) % _fpsHist.Length;
            if (_fpsHistCount < _fpsHist.Length) _fpsHistCount++;
        }

        public int[] GetFpsHistory()
        {
            int[] copy = new int[_fpsHistCount];
            int start = _fpsHistCount < _fpsHist.Length ? 0 : _fpsHistIndex;
            for (int i = 0; i < _fpsHistCount; i++)
                copy[i] = _fpsHist[(start + i) % _fpsHist.Length];
            return copy;
        }

        public int GetCurrentFps() { return _currentFps; }
        public bool IsGameRunning() { return _gameRunning; }

        private void OnTopmostTick(object sender, EventArgs e)
        {
            if (this.Visible)
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }

        public void ApplyHudLayout()
        {
            bool detailed = Config.HudDetailed;
            this.Size = detailed ? new Size(332, 62) : new Size(214, 46);
            PlaceHud();
            this.Invalidate();
        }

        public void PlaceHud()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int m = 14;
            string corner = Config.HudCorner ?? "TopLeft";
            int x = wa.Left + m;
            int y = wa.Top + m;
            if (corner == "TopRight")
            {
                x = wa.Right - this.Width - m;
                y = wa.Top + m;
            }
            else if (corner == "BottomLeft")
            {
                x = wa.Left + m;
                y = wa.Bottom - this.Height - m;
            }
            else if (corner == "BottomRight")
            {
                x = wa.Right - this.Width - m;
                y = wa.Bottom - this.Height - m;
            }
            this.Location = new Point(x, y);
        }

        public void UpdateHudVisibility()
        {
            bool shouldShow = Config.HudVisible && (!Config.OnlyShowWhenGameRunning || _gameRunning);
            if (shouldShow && !this.Visible)
            {
                PlaceHud();
                this.Show();
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            }
            else if (!shouldShow && this.Visible)
            {
                this.Hide();
            }
            else if (shouldShow)
            {
                PlaceHud();
            }
        }

        public string GetDetectedGameType() { return _detectedGameType; }
        public string GetDetectedProcName() { return _detectedProcName; }
        public string GetDetectedExePath() { return _detectedExePath; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);

            int opacity = Ui.Clamp(Config.HudOpacity, 40, 100);
            int alpha = 90 + (opacity * 150 / 100);
            if (alpha > 245) alpha = 245;

            Color fpsColor = Ui.FpsColor(_currentFps);
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = Ui.RoundRect(rect, 14))
            {
                using (Brush bg = new SolidBrush(Color.FromArgb(alpha, 11, 14, 20)))
                    g.FillPath(bg, path);
                using (Pen border = new Pen(Color.FromArgb(180, 35, 46, 69), 1.2f))
                    g.DrawPath(border, path);
            }

            using (Brush accent = new SolidBrush(fpsColor))
                g.FillRectangle(accent, 8, 10, 4, this.Height - 20);

            using (Brush bFps = new SolidBrush(fpsColor))
            using (Brush bText = new SolidBrush(Color.FromArgb(230, 236, 242, 250)))
            using (Brush bMuted = new SolidBrush(Ui.Muted))
            using (Brush bMark = new SolidBrush(Ui.Cyan))
            {
                g.DrawString("FG", Ui.F8B, bMark, 18, Config.HudDetailed ? 8 : 6);
                string fpsText = _currentFps.ToString(CultureInfo.InvariantCulture);
                g.DrawString(fpsText, Config.HudDetailed ? Ui.F22B : Ui.F13B, bFps, 42, Config.HudDetailed ? 4 : 8);
                SizeF fpsSz = g.MeasureString(fpsText, Config.HudDetailed ? Ui.F22B : Ui.F13B);
                g.DrawString("FPS", Ui.F8B, bMuted, 44 + fpsSz.Width, Config.HudDetailed ? 16 : 14);

                if (Config.HudDetailed)
                {
                    double ms = _currentFps > 0 ? 1000.0 / _currentFps : 0;
                    int ram = PcOptimizer.GetRamLoadPercent();
                    string meta = string.Format(CultureInfo.InvariantCulture, "{0:0.0} ms  •  RAM {1}%", ms, ram);
                    g.DrawString(meta, Ui.F8, bText, 18, 40);

                    int[] hist = GetFpsHistory();
                    if (hist.Length >= 2)
                    {
                        int sx = this.Width - 118;
                        int sy = 14;
                        int sw = 104;
                        int sh = 34;
                        int max = 60;
                        for (int i = 0; i < hist.Length; i++) if (hist[i] > max) max = hist[i];
                        PointF[] pts = new PointF[hist.Length];
                        for (int i = 0; i < hist.Length; i++)
                        {
                            float x = sx + (float)i * sw / (hist.Length - 1);
                            float y = sy + sh - ((float)hist[i] / max) * sh;
                            pts[i] = new PointF(x, y);
                        }
                        using (Pen sp = new Pen(fpsColor, 1.6f))
                            g.DrawLines(sp, pts);
                    }
                }
            }
        }
    }

    // ==================== MENU FORM (F8) ====================
    public class MenuForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        private HudForm _hud;
        private Panel _title;
        private Panel _sidebar;
        private Panel _content;
        private Panel _statusBar;
        private Label _lblStatus;
        private Label _lblLive;
        private Timer _toastTimer;
        private Timer _dashTimer;
        private FgNavButton[] _nav;
        private Panel[] _pages;
        private bool _gameRunning;
        private string _gameType = "";
        private string _procName = "";

        private Label _lblFpsBig;
        private Label _lblFpsHint;
        private FgSparkline _spark;
        private FgMeter _ramMeter;
        private Label _lblRam;
        private Label _lblGamePill;
        private FgButton _btnTurbo;
        private FgPresetCard[] _dashPresets;

        private FgPresetCard[] _fnCards;
        private ComboBox _cbFnRes, _cbFnRender, _cbFnFps, _cbFnView, _cbFnTex, _cbFnShad, _cbFnEff, _cbFnAa, _cbFnPost, _cbFnFol, _cbFnMesh;
        private FgSlider _slFn3D;
        private Label _lblFn3DVal;
        private Panel _fnCustom;

        private FgPresetCard[] _mcCards;
        private NumericUpDown _numMcRender, _numMcSim;
        private ComboBox _cbMcGraphics, _cbMcClouds, _cbMcParticles, _cbMcMaxFps;
        private FgToggle _tgMcSmooth, _tgMcVsync;
        private Panel _mcCustom;

        private ComboBox _cbGenProc, _cbGenPrio, _cbGenPower;
        private FgToggle _tgGenTrim, _tgGenGpu;
        private Label _lblGenDetect;
        private FgPresetCard[] _genCards;

        private FgToggle _tgOptPower, _tgOptGameMode, _tgOptDvr, _tgOptTransp, _tgOptBg, _tgOptGpu, _tgOptPrio, _tgOptTemp, _tgOptRam, _tgOptAuto;
        private Label _lblOptLog;

        private FgToggle _tgHudVisible, _tgOnlyInGame, _tgHudDetailed;
        private ComboBox _cbHudCorner;
        private FgSlider _slHudOpacity;
        private Label _lblHudOpacity;

        private bool _suppress = false;

        public MenuForm(HudForm hud)
        {
            _hud = hud;
            this.Text = "Fast Games Overlay v2.1";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.ShowInTaskbar = true;
            this.BackColor = Ui.Bg;
            this.ForeColor = Ui.Text;
            this.Font = Ui.F9;
            this.DoubleBuffered = true;
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 720);
            this.MinimumSize = new Size(1040, 720);
            this.MaximumSize = new Size(1040, 720);

            BuildUI();
            LoadFromConfig();
            ShowPage(0);

            _toastTimer = new Timer();
            _toastTimer.Interval = 4200;
            _toastTimer.Tick += delegate { _toastTimer.Stop(); };

            _dashTimer = new Timer();
            _dashTimer.Interval = 500;
            _dashTimer.Tick += delegate { PulseLiveStats(); };
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (_dashTimer == null) return;
            if (this.Visible) { _dashTimer.Start(); PulseLiveStats(); }
            else _dashTimer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Ui.Prep(g);
            using (Pen p = new Pen(Ui.Border, 1f))
                g.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyRoundRegion();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyRoundRegion();
        }

        private void ApplyRoundRegion()
        {
            using (GraphicsPath path = Ui.RoundRect(new Rectangle(0, 0, this.Width, this.Height), 14))
                this.Region = new Region(path);
        }

        private void BuildUI()
        {
            _title = new Panel();
            _title.Dock = DockStyle.Top;
            _title.Height = 54;
            _title.BackColor = Ui.Surface;
            _title.MouseDown += DragWindow;
            this.Controls.Add(_title);

            _title.Paint += PaintTitle;
            FgWinButton btnMin = new FgWinButton();
            btnMin.Location = new Point(this.ClientSize.Width - 84, 13);
            btnMin.Click += delegate { this.WindowState = FormWindowState.Minimized; };
            _title.Controls.Add(btnMin);

            FgWinButton btnClose = new FgWinButton();
            btnClose.IsClose = true;
            btnClose.Location = new Point(this.ClientSize.Width - 44, 13);
            btnClose.Click += delegate { this.Hide(); };
            _title.Controls.Add(btnClose);

            _sidebar = new Panel();
            _sidebar.Location = new Point(0, 54);
            _sidebar.Size = new Size(196, 630);
            _sidebar.BackColor = Ui.Surface;
            this.Controls.Add(_sidebar);

            string[] caps = new string[] { "Início", "Fortnite", "Minecraft", "Qualquer Jogo", "Otimizar PC", "HUD e Atalhos" };
            string[] icons = new string[] { "home", "fn", "mc", "any", "pc", "hud" };
            _nav = new FgNavButton[caps.Length];
            for (int i = 0; i < caps.Length; i++)
            {
                FgNavButton nb = new FgNavButton();
                nb.Caption = caps[i];
                nb.IconKind = icons[i];
                nb.Location = new Point(10, 16 + i * 50);
                int idx = i;
                nb.Activated += delegate { ShowPage(idx); };
                _sidebar.Controls.Add(nb);
                _nav[i] = nb;
            }

            Label hint = Ui.MakeLabel("F8 Menu   •   F9 FPS", 22, 590, Ui.F8, Ui.Dim);
            _sidebar.Controls.Add(hint);

            _content = new Panel();
            _content.Location = new Point(196, 54);
            _content.Size = new Size(844, 630);
            _content.BackColor = Ui.Bg;
            this.Controls.Add(_content);

            _pages = new Panel[6];
            for (int i = 0; i < 6; i++)
            {
                Panel p = new Panel();
                p.Dock = DockStyle.Fill;
                p.BackColor = Ui.Bg;
                p.Visible = false;
                _content.Controls.Add(p);
                _pages[i] = p;
            }

            BuildDashboard(_pages[0]);
            BuildFortnite(_pages[1]);
            BuildMinecraft(_pages[2]);
            BuildGeneric(_pages[3]);
            BuildOptimizer(_pages[4]);
            BuildHudPage(_pages[5]);

            _statusBar = new Panel();
            _statusBar.Dock = DockStyle.Bottom;
            _statusBar.Height = 36;
            _statusBar.BackColor = Ui.Surface;
            this.Controls.Add(_statusBar);

            _lblStatus = Ui.MakeLabel("Pronto. HUD externo via DWM, sem injeção no jogo.", 16, 9, Ui.F8, Ui.Emerald);
            _statusBar.Controls.Add(_lblStatus);

            _lblLive = Ui.MakeLabel("", 620, 9, Ui.F8, Ui.Muted);
            _statusBar.Controls.Add(_lblLive);
        }

        private void PaintTitle(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            using (GraphicsPath badge = Ui.RoundRect(new Rectangle(16, 12, 32, 30), 8))
            using (Brush bb = new SolidBrush(Color.FromArgb(16, 28, 40)))
            using (Pen bp = new Pen(Ui.Cyan, 1.4f))
            {
                g.FillPath(bb, badge);
                g.DrawPath(bp, badge);
            }
            using (Brush fb = new SolidBrush(Ui.Cyan))
                g.DrawString("FG", Ui.F9B, fb, 21, 18);

            using (Brush tb = new SolidBrush(Ui.Text))
                g.DrawString("FAST GAMES OVERLAY", Ui.F11B, tb, 58, 16);

            Rectangle pill = new Rectangle(268, 16, 46, 20);
            using (GraphicsPath pp = Ui.RoundRect(pill, 8))
            using (Brush pb = new SolidBrush(Color.FromArgb(20, 48, 58)))
                g.FillPath(pb, pp);
            using (Brush pt = new SolidBrush(Ui.Cyan))
                g.DrawString("v2.1", Ui.F8B, pt, 276, 18);

            Color dot = _gameRunning ? Ui.Emerald : Ui.Amber;
            using (Brush db = new SolidBrush(dot))
                g.FillEllipse(db, 328, 22, 8, 8);
            string live = _gameRunning
                ? ("Ao vivo  •  " + (string.IsNullOrEmpty(_procName) ? _gameType : _procName))
                : "Aguardando jogo";
            using (Brush lb = new SolidBrush(Ui.Muted))
                g.DrawString(live, Ui.F8, lb, 342, 18);

            using (Pen line = new Pen(Ui.Border, 1f))
                g.DrawLine(line, 0, _title.Height - 1, _title.Width, _title.Height - 1);
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void ShowPage(int index)
        {
            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i].Visible = i == index;
                _nav[i].Active = i == index;
                _nav[i].Invalidate();
            }
            if (!_suppress)
            {
                if (index == 1) _hud.Config.ActiveGame = "Fortnite";
                else if (index == 2) _hud.Config.ActiveGame = "Minecraft";
                else if (index == 3) _hud.Config.ActiveGame = "Generico";
                if (index >= 1 && index <= 3)
                {
                    ConfigStore.Save(_hud.Config);
                    _hud.Invalidate();
                }
            }
            if (index == 3) RefreshProcessList();
            PulseLiveStats();
        }

        private void BuildDashboard(Panel page)
        {
            FgCard fpsCard = new FgCard();
            fpsCard.Location = new Point(20, 18);
            fpsCard.Size = new Size(500, 168);
            page.Controls.Add(fpsCard);

            Label cap = Ui.MakeLabel("FPS AO VIVO", 18, 14, Ui.F8B, Ui.Muted);
            fpsCard.Controls.Add(cap);
            _lblFpsBig = Ui.MakeLabel("60", 18, 36, Ui.F28B, Ui.Emerald);
            fpsCard.Controls.Add(_lblFpsBig);
            _lblFpsHint = Ui.MakeLabel("DWM  •  até a taxa do monitor", 18, 86, Ui.F8, Ui.Muted);
            fpsCard.Controls.Add(_lblFpsHint);
            _spark = new FgSparkline();
            _spark.Location = new Point(160, 40);
            _spark.Size = new Size(318, 100);
            fpsCard.Controls.Add(_spark);

            FgCard ramCard = new FgCard();
            ramCard.Location = new Point(536, 18);
            ramCard.Size = new Size(288, 168);
            page.Controls.Add(ramCard);
            ramCard.Controls.Add(Ui.MakeLabel("MEMÓRIA", 18, 14, Ui.F8B, Ui.Muted));
            _lblRam = Ui.MakeLabel("RAM 0%", 18, 40, Ui.F13B, Ui.Text);
            ramCard.Controls.Add(_lblRam);
            _ramMeter = new FgMeter();
            _ramMeter.Location = new Point(18, 82);
            _ramMeter.Size = new Size(252, 12);
            ramCard.Controls.Add(_ramMeter);
            _lblGamePill = Ui.MakeLabel("Nenhum jogo detectado", 18, 112, Ui.F9, Ui.Muted);
            ramCard.Controls.Add(_lblGamePill);

            _btnTurbo = new FgButton();
            _btnTurbo.Caption = "TURBO BOOST";
            _btnTurbo.Fill = Ui.Cyan;
            _btnTurbo.Fill2 = Ui.Emerald;
            _btnTurbo.TextColor = Color.FromArgb(6, 14, 18);
            _btnTurbo.Radius = 14;
            _btnTurbo.Location = new Point(20, 204);
            _btnTurbo.Size = new Size(804, 62);
            _btnTurbo.Font = Ui.F13B;
            _btnTurbo.Click += delegate { DoTurboBoost(); };
            page.Controls.Add(_btnTurbo);

            page.Controls.Add(Ui.MakeLabel("Presets rápidos do jogo ativo", 22, 284, Ui.F8B, Ui.Muted));
            _dashPresets = new FgPresetCard[4];
            string[] titles = new string[] { "Desempenho", "Médio", "Alto", "Personalizado" };
            string[] subs = new string[] { "Máximo FPS", "Equilíbrio", "Visual alto", "Ajuste fino" };
            string[] badges = new string[] { "1080p • 60+ FPS", "1080p • 60+ FPS", "1080p • 60+ FPS", "Manual" };
            for (int i = 0; i < 4; i++)
            {
                FgPresetCard card = new FgPresetCard();
                card.Title = titles[i];
                card.Subtitle = subs[i];
                card.Badge = badges[i];
                card.Location = new Point(20 + i * 204, 310);
                card.Size = new Size(192, 112);
                int idx = i;
                card.Picked += delegate { ApplyDashPreset(idx); };
                page.Controls.Add(card);
                _dashPresets[i] = card;
            }

            FgButton bFn = MakeGhost("Aplicar Fortnite", 20, 444, 190, 40);
            bFn.Click += delegate { ShowPage(1); ApplyFortniteNow(); };
            page.Controls.Add(bFn);
            FgButton bMc = MakeGhost("Aplicar Minecraft", 222, 444, 190, 40);
            bMc.Click += delegate { ShowPage(2); ApplyMinecraftNow(); };
            page.Controls.Add(bMc);
            FgButton bPc = MakeGhost("Otimizar PC", 424, 444, 190, 40);
            bPc.Click += delegate { ShowPage(4); OptimizePcNow(); };
            page.Controls.Add(bPc);
            FgButton bHud = MakeGhost("Configurar HUD", 626, 444, 198, 40);
            bHud.Click += delegate { ShowPage(5); };
            page.Controls.Add(bHud);

            page.Controls.Add(Ui.MakeLabel("O HUD mede a composição do Windows. No Minecraft, use F3 para ver o FPS interno do jogo.", 22, 504, Ui.F8, Ui.Dim));
            page.Controls.Add(Ui.MakeLabel("Nada é injetado no processo: seguro para anti-cheat e leve em PCs fracos.", 22, 526, Ui.F8, Ui.Dim));
        }

        private void BuildFortnite(Panel page)
        {
            page.Controls.Add(Ui.MakeLabel("Perfis Fortnite  •  sempre 1920x1080", 22, 16, Ui.F13B, Ui.Text));
            page.Controls.Add(Ui.MakeLabel("Escolha um cartão e aplique no GameUserSettings.ini. O jogo precisa ser reaberto.", 22, 44, Ui.F8, Ui.Muted));

            _fnCards = MakePresetRow(page, 20, 74,
                new string[] { "Desempenho", "Médio", "Alto", "Personalizado" },
                new string[] { "Modo Performance", "DX11 equilibrado", "DX12 visual", "Ajuste fino" },
                new string[] { "1080p • 60+ FPS", "1080p • 120 FPS", "1080p • 120 FPS", "Manual" },
                true);

            _fnCustom = new Panel();
            _fnCustom.Location = new Point(20, 200);
            _fnCustom.Size = new Size(804, 300);
            _fnCustom.BackColor = Ui.Bg;
            page.Controls.Add(_fnCustom);

            _fnCustom.Controls.Add(Ui.MakeLabel("Resolução", 0, 8, Ui.F8, Ui.Muted));
            _cbFnRes = AddCombo(_fnCustom, 0, 28, 150, new string[] { "1920x1080", "1600x900", "1280x720" });
            _fnCustom.Controls.Add(Ui.MakeLabel("Renderização", 170, 8, Ui.F8, Ui.Muted));
            _cbFnRender = AddCombo(_fnCustom, 170, 28, 150, new string[] { "Desempenho", "DX11", "DX12" });
            _fnCustom.Controls.Add(Ui.MakeLabel("Limite de FPS", 340, 8, Ui.F8, Ui.Muted));
            _cbFnFps = AddCombo(_fnCustom, 340, 28, 140, new string[] { "Ilimitado", "144", "120", "60", "30" });
            _fnCustom.Controls.Add(Ui.MakeLabel("Resolução 3D", 500, 8, Ui.F8, Ui.Muted));
            _slFn3D = new FgSlider();
            _slFn3D.Minimum = 50; _slFn3D.Maximum = 100;
            _slFn3D.Location = new Point(500, 28);
            _slFn3D.Size = new Size(230, 28);
            _slFn3D.ValueChanged += delegate { _lblFn3DVal.Text = _slFn3D.Value + "%"; MarkFnCustom(); };
            _fnCustom.Controls.Add(_slFn3D);
            _lblFn3DVal = Ui.MakeLabel("65%", 740, 32, Ui.F9B, Ui.Cyan);
            _fnCustom.Controls.Add(_lblFn3DVal);

            string[] qual = new string[] { "Baixo (0)", "Médio (1)", "Alto (2)", "Épico (3)" };
            _fnCustom.Controls.Add(Ui.MakeLabel("Distância de visão", 0, 72, Ui.F8, Ui.Muted));
            _cbFnView = AddCombo(_fnCustom, 0, 92, 190, qual);
            _fnCustom.Controls.Add(Ui.MakeLabel("Texturas", 210, 72, Ui.F8, Ui.Muted));
            _cbFnTex = AddCombo(_fnCustom, 210, 92, 190, qual);
            _fnCustom.Controls.Add(Ui.MakeLabel("Sombras", 420, 72, Ui.F8, Ui.Muted));
            _cbFnShad = AddCombo(_fnCustom, 420, 92, 180, qual);
            _fnCustom.Controls.Add(Ui.MakeLabel("Efeitos", 620, 72, Ui.F8, Ui.Muted));
            _cbFnEff = AddCombo(_fnCustom, 620, 92, 184, qual);

            _fnCustom.Controls.Add(Ui.MakeLabel("Anti-aliasing", 0, 132, Ui.F8, Ui.Muted));
            _cbFnAa = AddCombo(_fnCustom, 0, 152, 190, qual);
            _fnCustom.Controls.Add(Ui.MakeLabel("Pós-processo", 210, 132, Ui.F8, Ui.Muted));
            _cbFnPost = AddCombo(_fnCustom, 210, 152, 190, qual);
            _fnCustom.Controls.Add(Ui.MakeLabel("Folhagem", 420, 132, Ui.F8, Ui.Muted));
            _cbFnFol = AddCombo(_fnCustom, 420, 152, 180, qual);
            _fnCustom.Controls.Add(Ui.MakeLabel("Malha", 620, 132, Ui.F8, Ui.Muted));
            _cbFnMesh = AddCombo(_fnCustom, 620, 152, 184, qual);

            HookFnCustom();

            FgButton apply = new FgButton();
            apply.Caption = "Aplicar no Fortnite";
            apply.Fill = Ui.Emerald;
            apply.Location = new Point(0, 210);
            apply.Size = new Size(220, 42);
            apply.Click += delegate { ApplyFortniteNow(); };
            _fnCustom.Controls.Add(apply);

            FgButton kill = new FgButton();
            kill.Caption = "Fechar Fortnite";
            kill.Fill = Ui.Coral;
            kill.TextColor = Color.White;
            kill.Location = new Point(236, 210);
            kill.Size = new Size(180, 42);
            kill.Click += delegate {
                int killed = 0;
                foreach (Process p in Process.GetProcessesByName("FortniteClient-Win64-Shipping"))
                { try { p.Kill(); killed++; } catch { } }
                SetStatus(killed > 0 ? "Fortnite encerrado. Abra novamente para aplicar os gráficos." : "Fortnite não está aberto.");
            };
            _fnCustom.Controls.Add(kill);

            _fnCustom.Controls.Add(Ui.MakeLabel("1920x1080 com Resolução 3D em 65% mantém o HUD nítido e passa de 60 FPS em PCs fracos.", 0, 266, Ui.F8, Ui.Dim));
        }

        private void BuildMinecraft(Panel page)
        {
            page.Controls.Add(Ui.MakeLabel("Minecraft / TLauncher  •  1920x1080 e foco em 200 FPS", 22, 16, Ui.F13B, Ui.Text));
            page.Controls.Add(Ui.MakeLabel("Grava options.txt, OptiFine e, no cartão abaixo, RAM + JVM + GPU do TLauncher.", 22, 44, Ui.F8, Ui.Muted));

            _mcCards = MakePresetRow(page, 20, 74,
                new string[] { "Desempenho", "Médio", "Alto", "Personalizado" },
                new string[] { "Foco em 200 FPS", "Visual médio", "Mundo detalhado", "Ajuste fino" },
                new string[] { "200 FPS", "1080p • 60+ FPS", "1080p • 60+ FPS", "Manual" },
                false);

            _mcCustom = new Panel();
            _mcCustom.Location = new Point(20, 200);
            _mcCustom.Size = new Size(804, 250);
            _mcCustom.BackColor = Ui.Bg;
            page.Controls.Add(_mcCustom);

            _mcCustom.Controls.Add(Ui.MakeLabel("Render Distance", 0, 8, Ui.F8, Ui.Muted));
            _numMcRender = new NumericUpDown();
            _numMcRender.Minimum = 2; _numMcRender.Maximum = 24;
            _numMcRender.Location = new Point(0, 28); _numMcRender.Size = new Size(120, 26);
            Ui.StyleNumeric(_numMcRender);
            _numMcRender.ValueChanged += delegate { MarkMcCustom(); };
            _mcCustom.Controls.Add(_numMcRender);

            _mcCustom.Controls.Add(Ui.MakeLabel("Simulation Distance", 150, 8, Ui.F8, Ui.Muted));
            _numMcSim = new NumericUpDown();
            _numMcSim.Minimum = 5; _numMcSim.Maximum = 16;
            _numMcSim.Location = new Point(150, 28); _numMcSim.Size = new Size(120, 26);
            Ui.StyleNumeric(_numMcSim);
            _numMcSim.ValueChanged += delegate { MarkMcCustom(); };
            _mcCustom.Controls.Add(_numMcSim);

            _mcCustom.Controls.Add(Ui.MakeLabel("Gráficos", 300, 8, Ui.F8, Ui.Muted));
            _cbMcGraphics = AddCombo(_mcCustom, 300, 28, 150, new string[] { "Rápidos (0)", "Detalhados (1)" });
            _mcCustom.Controls.Add(Ui.MakeLabel("Nuvens", 470, 8, Ui.F8, Ui.Muted));
            _cbMcClouds = AddCombo(_mcCustom, 470, 28, 150, new string[] { "Desligadas", "Rápidas", "Detalhadas" });
            _mcCustom.Controls.Add(Ui.MakeLabel("Partículas", 640, 8, Ui.F8, Ui.Muted));
            _cbMcParticles = AddCombo(_mcCustom, 640, 28, 164, new string[] { "Todas", "Reduzidas", "Mínimas" });

            _mcCustom.Controls.Add(Ui.MakeLabel("Limite de FPS", 0, 72, Ui.F8, Ui.Muted));
            _cbMcMaxFps = AddCombo(_mcCustom, 0, 92, 160, new string[] { "Ilimitado (260)", "200", "144", "120", "60" });

            _mcCustom.Controls.Add(Ui.MakeLabel("Iluminação suave (AO)", 190, 90, Ui.F9, Ui.Text));
            _tgMcSmooth = new FgToggle();
            _tgMcSmooth.Location = new Point(360, 88);
            _mcCustom.Controls.Add(_tgMcSmooth);
            _mcCustom.Controls.Add(Ui.MakeLabel("VSync (desligue para 200 FPS)", 430, 90, Ui.F9, Ui.Text));
            _tgMcVsync = new FgToggle();
            _tgMcVsync.Location = new Point(680, 88);
            _mcCustom.Controls.Add(_tgMcVsync);
            _tgMcSmooth.CheckedChanged += delegate { MarkMcCustom(); };
            _tgMcVsync.CheckedChanged += delegate { MarkMcCustom(); };
            _cbMcGraphics.SelectedIndexChanged += delegate { MarkMcCustom(); };
            _cbMcClouds.SelectedIndexChanged += delegate { MarkMcCustom(); };
            _cbMcParticles.SelectedIndexChanged += delegate { MarkMcCustom(); };
            _cbMcMaxFps.SelectedIndexChanged += delegate { MarkMcCustom(); };

            FgButton apply = new FgButton();
            apply.Caption = "Aplicar no Minecraft";
            apply.Fill = Ui.Emerald;
            apply.Location = new Point(0, 140);
            apply.Size = new Size(220, 42);
            apply.Click += delegate { ApplyMinecraftNow(); };
            _mcCustom.Controls.Add(apply);

            FgCard jvm = new FgCard();
            jvm.Location = new Point(20, 460);
            jvm.Size = new Size(804, 148);
            page.Controls.Add(jvm);
            jvm.Controls.Add(Ui.MakeLabel("OTIMIZADOR TLAUNCHER  •  1 CLIQUE", 18, 14, Ui.F8B, Ui.Cyan));
            jvm.Controls.Add(Ui.MakeLabel("Define 2560 MB de RAM, flags JVM G1GC e GPU em alto desempenho para javaw.exe.", 18, 40, Ui.F9, Ui.Text));
            jvm.Controls.Add(Ui.MakeLabel("Dica 200 FPS: no TLauncher, use Fabric + Sodium, Lithium e FerriteCore.", 18, 64, Ui.F8, Ui.Muted));
            FgButton btnJvm = new FgButton();
            btnJvm.Caption = "Otimizar RAM + JVM + GPU";
            btnJvm.Fill = Ui.Cyan;
            btnJvm.TextColor = Color.FromArgb(6, 14, 18);
            btnJvm.Location = new Point(18, 94);
            btnJvm.Size = new Size(260, 38);
            btnJvm.Click += delegate { SetStatus(ConfigStore.OptimizeTLauncherJvm()); };
            jvm.Controls.Add(btnJvm);
        }

        private void BuildGeneric(Panel page)
        {
            page.Controls.Add(Ui.MakeLabel("Qualquer jogo  •  sem injetar nada no processo", 22, 16, Ui.F13B, Ui.Text));
            page.Controls.Add(Ui.MakeLabel("Prioridade de CPU, plano de energia, GPU e liberação de RAM para o processo escolhido.", 22, 44, Ui.F8, Ui.Muted));

            FgCard detect = new FgCard();
            detect.Location = new Point(20, 74);
            detect.Size = new Size(804, 78);
            page.Controls.Add(detect);
            detect.Controls.Add(Ui.MakeLabel("JOGO DETECTADO", 18, 12, Ui.F8B, Ui.Muted));
            _lblGenDetect = Ui.MakeLabel("Nenhum jogo em execução agora.", 18, 36, Ui.F11B, Ui.Text);
            detect.Controls.Add(_lblGenDetect);

            _genCards = MakePresetRow(page, 20, 168,
                new string[] { "Desempenho", "Médio", "Alto", "Personalizado" },
                new string[] { "Prioridade alta", "Equilíbrio", "Mais estável", "Ajuste fino" },
                new string[] { "CPU High", "AboveNormal", "Normal", "Manual" },
                false);
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                _genCards[i].Picked += delegate { ApplyGenericPresetByIndex(idx); };
            }

            page.Controls.Add(Ui.MakeLabel("Processo do jogo", 22, 300, Ui.F8, Ui.Muted));
            _cbGenProc = new ComboBox();
            _cbGenProc.DropDownStyle = ComboBoxStyle.DropDown;
            _cbGenProc.Location = new Point(22, 320);
            _cbGenProc.Size = new Size(420, 26);
            _cbGenProc.BackColor = Ui.Card;
            _cbGenProc.ForeColor = Ui.Text;
            _cbGenProc.FlatStyle = FlatStyle.Flat;
            _cbGenProc.Font = Ui.F9;
            page.Controls.Add(_cbGenProc);

            FgButton refresh = MakeGhost("Atualizar lista", 456, 318, 150, 30);
            refresh.Click += delegate { RefreshProcessList(); };
            page.Controls.Add(refresh);

            page.Controls.Add(Ui.MakeLabel("Prioridade da CPU", 22, 364, Ui.F8, Ui.Muted));
            _cbGenPrio = AddCombo(page, 22, 384, 180, new string[] { "High", "AboveNormal", "Normal" });
            page.Controls.Add(Ui.MakeLabel("Plano de energia", 222, 364, Ui.F8, Ui.Muted));
            _cbGenPower = AddCombo(page, 222, 384, 180, new string[] { "Max", "Balanced" });

            page.Controls.Add(Ui.MakeLabel("Liberar RAM de fundo ao aplicar", 22, 430, Ui.F9, Ui.Text));
            _tgGenTrim = new FgToggle();
            _tgGenTrim.Location = new Point(280, 428);
            page.Controls.Add(_tgGenTrim);
            page.Controls.Add(Ui.MakeLabel("Forçar GPU em alto desempenho", 360, 430, Ui.F9, Ui.Text));
            _tgGenGpu = new FgToggle();
            _tgGenGpu.Location = new Point(620, 428);
            page.Controls.Add(_tgGenGpu);

            FgButton apply = new FgButton();
            apply.Caption = "Aplicar otimização no jogo";
            apply.Fill = Ui.Emerald;
            apply.Location = new Point(22, 478);
            apply.Size = new Size(280, 42);
            apply.Click += delegate { ApplyGenericNow(); };
            page.Controls.Add(apply);

            page.Controls.Add(Ui.MakeLabel("Ao abrir um jogo, o Fast Games detecta o processo e aplica prioridade + Game Booster automaticamente.", 22, 536, Ui.F8, Ui.Dim));
        }

        private void BuildOptimizer(Panel page)
        {
            page.Controls.Add(Ui.MakeLabel("Otimizar PC para jogos pesados", 22, 16, Ui.F13B, Ui.Text));
            page.Controls.Add(Ui.MakeLabel("Tudo é reversível. Sistema, drivers e anti-cheat nunca são encerrados.", 22, 44, Ui.F8, Ui.Muted));

            _tgOptAuto = AddOptCard(page, 20, 76, "Game Booster automático", "Ao detectar um jogo, encerra só apps da lista segura.");
            _tgOptPower = AddOptCard(page, 422, 76, "Plano de energia", "Ativa Máximo Desempenho enquanto você joga.");
            _tgOptGameMode = AddOptCard(page, 20, 156, "Modo de Jogo", "Liga o Game Mode do Windows.");
            _tgOptDvr = AddOptCard(page, 422, 156, "Game DVR / gravação", "Desliga a captura em segundo plano do Xbox.");
            _tgOptTransp = AddOptCard(page, 20, 236, "Efeitos visuais", "Reduz transparência e efeitos para ganhar FPS.");
            _tgOptBg = AddOptCard(page, 422, 236, "Apps em segundo plano", "Impede apps de usuário de rodarem atrás do jogo.");
            _tgOptGpu = AddOptCard(page, 20, 316, "GPU alto desempenho", "Marca Fortnite, Java e o jogo ativo.");
            _tgOptPrio = AddOptCard(page, 422, 316, "Prioridade alta de CPU", "Sobe a prioridade do processo do jogo.");
            _tgOptTemp = AddOptCard(page, 20, 396, "Limpar %TEMP%", "Apaga temporários que não estão em uso.");
            _tgOptRam = AddOptCard(page, 422, 396, "Liberar RAM agora", "Faz trim do working set, sem fechar o jogo.");

            FgButton all = new FgButton();
            all.Caption = "Otimizar tudo";
            all.Fill = Ui.Emerald;
            all.Location = new Point(20, 488);
            all.Size = new Size(200, 42);
            all.Click += delegate { OptimizePcNow(); };
            page.Controls.Add(all);

            FgButton clean = new FgButton();
            clean.Caption = "Limpar processos";
            clean.Fill = Ui.Amber;
            clean.TextColor = Color.FromArgb(20, 14, 4);
            clean.Location = new Point(232, 488);
            clean.Size = new Size(190, 42);
            clean.Click += delegate {
                int c; long mb;
                string res = PcOptimizer.KillDispensableProcesses(out c, out mb);
                string ram = PcOptimizer.TrimMemoryNow(_hud.GetDetectedProcName());
                _lblOptLog.Text = res + "  |  " + ram;
                SetStatus(res);
            };
            page.Controls.Add(clean);

            FgButton restore = MakeGhost("Restaurar padrão", 434, 488, 180, 42);
            restore.Click += delegate {
                string res = PcOptimizer.RestoreDefaults();
                _lblOptLog.Text = res;
                SetStatus("Padrão do Windows restaurado.");
            };
            page.Controls.Add(restore);

            _lblOptLog = Ui.MakeLabel("Pronto. As otimizações alteram só o usuário atual (HKCU, energia e arquivos dos jogos).", 22, 546, Ui.F8, Ui.Muted);
            _lblOptLog.MaximumSize = new Size(800, 40);
            _lblOptLog.AutoSize = true;
            page.Controls.Add(_lblOptLog);
        }

        private void BuildHudPage(Panel page)
        {
            page.Controls.Add(Ui.MakeLabel("HUD e atalhos", 22, 16, Ui.F13B, Ui.Text));
            page.Controls.Add(Ui.MakeLabel("O contador continua 100% externo, no topo e clicável através dele.", 22, 44, Ui.F8, Ui.Muted));

            FgCard vis = new FgCard();
            vis.Location = new Point(20, 76);
            vis.Size = new Size(804, 150);
            page.Controls.Add(vis);
            vis.Controls.Add(Ui.MakeLabel("VISIBILIDADE", 18, 14, Ui.F8B, Ui.Muted));
            vis.Controls.Add(Ui.MakeLabel("Mostrar HUD de FPS (F9)", 18, 48, Ui.F9, Ui.Text));
            _tgHudVisible = new FgToggle();
            _tgHudVisible.Location = new Point(730, 46);
            _tgHudVisible.CheckedChanged += delegate {
                if (_suppress) return;
                _hud.Config.HudVisible = _tgHudVisible.Checked;
                ConfigStore.Save(_hud.Config);
                _hud.UpdateHudVisibility();
            };
            vis.Controls.Add(_tgHudVisible);

            vis.Controls.Add(Ui.MakeLabel("Mostrar só com jogo aberto", 18, 96, Ui.F9, Ui.Text));
            _tgOnlyInGame = new FgToggle();
            _tgOnlyInGame.Location = new Point(730, 94);
            _tgOnlyInGame.CheckedChanged += delegate {
                if (_suppress) return;
                _hud.Config.OnlyShowWhenGameRunning = _tgOnlyInGame.Checked;
                ConfigStore.Save(_hud.Config);
                _hud.UpdateHudVisibility();
            };
            vis.Controls.Add(_tgOnlyInGame);

            FgCard look = new FgCard();
            look.Location = new Point(20, 242);
            look.Size = new Size(804, 230);
            page.Controls.Add(look);
            look.Controls.Add(Ui.MakeLabel("APARÊNCIA", 18, 14, Ui.F8B, Ui.Muted));
            look.Controls.Add(Ui.MakeLabel("Posição na tela", 18, 48, Ui.F9, Ui.Text));
            _cbHudCorner = AddCombo(look, 520, 44, 256, new string[] {
                "Canto Superior Esquerdo", "Canto Superior Direito", "Canto Inferior Esquerdo", "Canto Inferior Direito"
            });
            _cbHudCorner.SelectedIndexChanged += delegate {
                if (_suppress) return;
                _hud.Config.HudCorner = CornerFromIndex(_cbHudCorner.SelectedIndex);
                ConfigStore.Save(_hud.Config);
                _hud.ApplyHudLayout();
                _hud.UpdateHudVisibility();
            };

            look.Controls.Add(Ui.MakeLabel("Opacidade", 18, 100, Ui.F9, Ui.Text));
            _slHudOpacity = new FgSlider();
            _slHudOpacity.Minimum = 40;
            _slHudOpacity.Maximum = 100;
            _slHudOpacity.Location = new Point(500, 96);
            _slHudOpacity.Size = new Size(230, 28);
            _slHudOpacity.ValueChanged += delegate {
                _lblHudOpacity.Text = _slHudOpacity.Value + "%";
                if (_suppress) return;
                _hud.Config.HudOpacity = _slHudOpacity.Value;
                ConfigStore.Save(_hud.Config);
                _hud.Invalidate();
            };
            look.Controls.Add(_slHudOpacity);
            _lblHudOpacity = Ui.MakeLabel("92%", 740, 100, Ui.F9B, Ui.Cyan);
            look.Controls.Add(_lblHudOpacity);

            look.Controls.Add(Ui.MakeLabel("Modo detalhado (FPS + ms + RAM + sparkline)", 18, 152, Ui.F9, Ui.Text));
            _tgHudDetailed = new FgToggle();
            _tgHudDetailed.Location = new Point(730, 150);
            _tgHudDetailed.CheckedChanged += delegate {
                if (_suppress) return;
                _hud.Config.HudDetailed = _tgHudDetailed.Checked;
                ConfigStore.Save(_hud.Config);
                _hud.ApplyHudLayout();
                _hud.UpdateHudVisibility();
            };
            look.Controls.Add(_tgHudDetailed);
            look.Controls.Add(Ui.MakeLabel("Compacto mostra só o FPS. Detalhado acrescenta frametime, RAM e o mini gráfico.", 18, 190, Ui.F8, Ui.Muted));

            FgCard keys = new FgCard();
            keys.Location = new Point(20, 488);
            keys.Size = new Size(804, 118);
            page.Controls.Add(keys);
            keys.Controls.Add(Ui.MakeLabel("ATALHOS", 18, 14, Ui.F8B, Ui.Muted));
            keys.Controls.Add(Ui.MakeLabel("F8  abre ou fecha este menu", 18, 46, Ui.F11B, Ui.Text));
            keys.Controls.Add(Ui.MakeLabel("F9  mostra ou esconde o contador de FPS", 18, 74, Ui.F11B, Ui.Text));
        }

        private FgPresetCard[] MakePresetRow(Panel page, int x, int y, string[] titles, string[] subs, string[] badges, bool fortnite)
        {
            FgPresetCard[] cards = new FgPresetCard[4];
            for (int i = 0; i < 4; i++)
            {
                FgPresetCard card = new FgPresetCard();
                card.Title = titles[i];
                card.Subtitle = subs[i];
                card.Badge = badges[i];
                card.Location = new Point(x + i * 204, y);
                card.Size = new Size(192, 112);
                int idx = i;
                if (fortnite)
                    card.Picked += delegate { ApplyFortnitePresetByIndex(idx); };
                else if (page == _pages[2])
                    card.Picked += delegate { ApplyMinecraftPresetByIndex(idx); };
                page.Controls.Add(card);
                cards[i] = card;
            }
            return cards;
        }

        private FgToggle AddOptCard(Panel page, int x, int y, string title, string sub)
        {
            FgCard card = new FgCard();
            card.Location = new Point(x, y);
            card.Size = new Size(398, 70);
            page.Controls.Add(card);
            card.Controls.Add(Ui.MakeLabel(title, 16, 12, Ui.F9B, Ui.Text));
            card.Controls.Add(Ui.MakeLabel(sub, 16, 36, Ui.F8, Ui.Muted));
            FgToggle tg = new FgToggle();
            tg.Location = new Point(336, 22);
            tg.CheckedChanged += delegate {
                if (_suppress) return;
                ReadOptimizerFromUI();
                ConfigStore.Save(_hud.Config);
            };
            card.Controls.Add(tg);
            return tg;
        }

        private FgToggle AddToggleRow(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(Ui.MakeLabel(text, x, y, Ui.F9, Ui.Text));
            FgToggle tg = new FgToggle();
            int tx = x + 250;
            if (tx + 50 > parent.Width) tx = parent.Width - 56;
            tg.Location = new Point(tx, y - 2);
            parent.Controls.Add(tg);
            return tg;
        }

        private ComboBox AddCombo(Control parent, int x, int y, int w, string[] items)
        {
            ComboBox cb = new ComboBox();
            Ui.StyleCombo(cb);
            cb.Location = new Point(x, y);
            cb.Size = new Size(w, 26);
            cb.Items.AddRange(items);
            parent.Controls.Add(cb);
            return cb;
        }

        private FgButton MakeGhost(string text, int x, int y, int w, int h)
        {
            FgButton b = new FgButton();
            b.Caption = text;
            b.Ghost = true;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            return b;
        }

        private void HookFnCustom()
        {
            EventHandler mark = delegate { MarkFnCustom(); };
            _cbFnRes.SelectedIndexChanged += mark;
            _cbFnRender.SelectedIndexChanged += mark;
            _cbFnFps.SelectedIndexChanged += mark;
            _cbFnView.SelectedIndexChanged += mark;
            _cbFnTex.SelectedIndexChanged += mark;
            _cbFnShad.SelectedIndexChanged += mark;
            _cbFnEff.SelectedIndexChanged += mark;
            _cbFnAa.SelectedIndexChanged += mark;
            _cbFnPost.SelectedIndexChanged += mark;
            _cbFnFol.SelectedIndexChanged += mark;
            _cbFnMesh.SelectedIndexChanged += mark;
        }

        private void MarkFnCustom()
        {
            if (_suppress) return;
            _hud.Config.FnProfile = "Personalizado";
            HighlightCards(_fnCards, "Personalizado");
        }

        private void MarkMcCustom()
        {
            if (_suppress) return;
            _hud.Config.McProfile = "Personalizado";
            HighlightCards(_mcCards, "Personalizado");
        }

        private void ApplyFortnitePresetByIndex(int idx)
        {
            string[] names = new string[] { "Desempenho", "Médio", "Alto", "Personalizado" };
            if (idx == 3)
            {
                _hud.Config.FnProfile = "Personalizado";
                SetStatus("Modo Personalizado do Fortnite selecionado.");
            }
            else
            {
                _hud.Config.ApplyFortnitePreset(names[idx]);
                SetStatus("Preset Fortnite: " + names[idx]);
            }
            LoadFromConfig();
        }

        private void ApplyMinecraftPresetByIndex(int idx)
        {
            string[] names = new string[] { "Desempenho", "Médio", "Alto", "Personalizado" };
            if (idx == 3)
            {
                _hud.Config.McProfile = "Personalizado";
                SetStatus("Modo Personalizado do Minecraft selecionado.");
            }
            else
            {
                _hud.Config.ApplyMinecraftPreset(names[idx]);
                SetStatus("Preset Minecraft: " + names[idx]);
            }
            LoadFromConfig();
        }

        private void ApplyGenericPresetByIndex(int idx)
        {
            string[] names = new string[] { "Desempenho", "Médio", "Alto", "Personalizado" };
            if (idx == 3)
            {
                _hud.Config.GenProfile = "Personalizado";
                SetStatus("Modo Personalizado genérico selecionado.");
            }
            else
            {
                _hud.Config.ApplyGenericPreset(names[idx]);
                SetStatus("Preset genérico: " + names[idx]);
            }
            LoadFromConfig();
        }

        private void ApplyDashPreset(int idx)
        {
            string game = _hud.Config.ActiveGame;
            if (_gameRunning && !string.IsNullOrEmpty(_gameType)) game = _gameType;
            if (game == "Minecraft") ApplyMinecraftPresetByIndex(idx);
            else if (game == "Generico") ApplyGenericPresetByIndex(idx);
            else ApplyFortnitePresetByIndex(idx);
        }

        private void ApplyFortniteNow()
        {
            ReadFortniteFromUI();
            ConfigStore.Save(_hud.Config);
            SetStatus(ConfigStore.ApplyFortnite(_hud.Config));
            _hud.Invalidate();
        }

        private void ApplyMinecraftNow()
        {
            ReadMinecraftFromUI();
            ConfigStore.Save(_hud.Config);
            SetStatus(ConfigStore.ApplyMinecraft(_hud.Config));
            _hud.Invalidate();
        }

        private void ApplyGenericNow()
        {
            ReadGenericFromUI();
            ConfigStore.Save(_hud.Config);
            string target = _hud.Config.GenTargetProcess;
            if (string.IsNullOrEmpty(target)) target = _hud.GetDetectedProcName();
            List<string> msgs = new List<string>();
            msgs.Add(PcOptimizer.ActivatePowerPlan(_hud.Config.GenPowerMode == "Max"));
            if (!string.IsNullOrEmpty(target))
            {
                msgs.Add(PcOptimizer.ApplyCpuPriority(target, _hud.Config.GenPriority));
                if (_hud.Config.GenGpuHighPerf)
                {
                    string exe = GameDetector.GetProcessExePath(target);
                    if (PcOptimizer.SetGpuHighPerformance(exe)) msgs.Add("GPU Alto Desemp. OK");
                }
            }
            if (_hud.Config.GenTrimRam) msgs.Add(PcOptimizer.TrimMemoryNow(target));
            SetStatus(string.Join(" | ", msgs.ToArray()));
            _hud.Invalidate();
        }

        private void OptimizePcNow()
        {
            ReadOptimizerFromUI();
            ConfigStore.Save(_hud.Config);
            string res = PcOptimizer.OptimizeAll(_hud.Config, _hud.GetDetectedProcName(), _hud.GetDetectedExePath());
            _lblOptLog.Text = res;
            SetStatus("PC otimizado para jogos pesados.");
        }

        private void DoTurboBoost()
        {
            string game = _gameRunning && !string.IsNullOrEmpty(_gameType) ? _gameType : _hud.Config.ActiveGame;
            List<string> msgs = new List<string>();
            if (game == "Minecraft")
            {
                _hud.Config.ApplyMinecraftPreset("Desempenho");
                ConfigStore.Save(_hud.Config);
                msgs.Add(ConfigStore.ApplyMinecraft(_hud.Config));
                msgs.Add(ConfigStore.OptimizeTLauncherJvm());
            }
            else if (game == "Generico")
            {
                _hud.Config.ApplyGenericPreset("Desempenho");
                ConfigStore.Save(_hud.Config);
                ApplyGenericNow();
            }
            else
            {
                _hud.Config.ApplyFortnitePreset("Desempenho");
                ConfigStore.Save(_hud.Config);
                msgs.Add(ConfigStore.ApplyFortnite(_hud.Config));
            }
            msgs.Add(PcOptimizer.OptimizeAll(_hud.Config, _hud.GetDetectedProcName(), _hud.GetDetectedExePath()));
            LoadFromConfig();
            SetStatus("TURBO BOOST aplicado. " + string.Join(" | ", msgs.ToArray()));
            _hud.Invalidate();
        }

        private void LoadFromConfig()
        {
            _suppress = true;
            OverlayConfig c = _hud.Config;

            _tgHudVisible.Checked = c.HudVisible;
            _tgOnlyInGame.Checked = c.OnlyShowWhenGameRunning;
            _tgHudDetailed.Checked = c.HudDetailed;
            _cbHudCorner.SelectedIndex = CornerToIndex(c.HudCorner);
            _slHudOpacity.Value = Ui.Clamp(c.HudOpacity, 40, 100);
            _lblHudOpacity.Text = _slHudOpacity.Value + "%";

            string resStr = c.FnResX + "x" + c.FnResY;
            _cbFnRes.SelectedIndex = Math.Max(0, _cbFnRes.Items.IndexOf(resStr));
            _cbFnRender.SelectedIndex = Math.Max(0, _cbFnRender.Items.IndexOf(c.FnRenderMode));
            _slFn3D.Value = Ui.Clamp(c.FnRes3D, 50, 100);
            _lblFn3DVal.Text = _slFn3D.Value + "%";
            string fpsKey = c.FnFpsLimit <= 0 ? "Ilimitado" : c.FnFpsLimit.ToString();
            _cbFnFps.SelectedIndex = Math.Max(0, _cbFnFps.Items.IndexOf(fpsKey));
            _cbFnView.SelectedIndex = Ui.Clamp(c.FnViewDistance, 0, 3);
            _cbFnTex.SelectedIndex = Ui.Clamp(c.FnTextures, 0, 3);
            _cbFnShad.SelectedIndex = Ui.Clamp(c.FnShadows, 0, 3);
            _cbFnEff.SelectedIndex = Ui.Clamp(c.FnEffects, 0, 3);
            _cbFnAa.SelectedIndex = Ui.Clamp(c.FnAntiAliasing, 0, 3);
            _cbFnPost.SelectedIndex = Ui.Clamp(c.FnPostProcess, 0, 3);
            _cbFnFol.SelectedIndex = Ui.Clamp(c.FnFoliage, 0, 3);
            _cbFnMesh.SelectedIndex = Ui.Clamp(c.FnMeshQuality, 0, 3);
            HighlightCards(_fnCards, c.FnProfile);

            _numMcRender.Value = Ui.Clamp(c.McRenderDistance, 2, 24);
            _numMcSim.Value = Ui.Clamp(c.McSimDistance, 5, 16);
            _cbMcGraphics.SelectedIndex = Ui.Clamp(c.McGraphicsMode, 0, 1);
            _cbMcClouds.SelectedIndex = Ui.Clamp(c.McClouds, 0, 2);
            _cbMcParticles.SelectedIndex = Ui.Clamp(c.McParticles, 0, 2);
            string mcFpsStr = c.McMaxFps >= 260 ? "Ilimitado (260)" : c.McMaxFps.ToString();
            _cbMcMaxFps.SelectedIndex = Math.Max(0, _cbMcMaxFps.Items.IndexOf(mcFpsStr));
            _tgMcSmooth.Checked = c.McSmoothLighting;
            _tgMcVsync.Checked = c.McVsync;
            HighlightCards(_mcCards, c.McProfile);

            RefreshProcessList();
            if (!string.IsNullOrEmpty(c.GenTargetProcess)) _cbGenProc.Text = c.GenTargetProcess;
            _cbGenPrio.SelectedIndex = Math.Max(0, _cbGenPrio.Items.IndexOf(c.GenPriority));
            _cbGenPower.SelectedIndex = Math.Max(0, _cbGenPower.Items.IndexOf(c.GenPowerMode));
            _tgGenTrim.Checked = c.GenTrimRam;
            _tgGenGpu.Checked = c.GenGpuHighPerf;
            HighlightCards(_genCards, c.GenProfile);
            HighlightCards(_dashPresets, c.GetActiveProfileName());

            _tgOptPower.Checked = c.OptPowerPlan;
            _tgOptGameMode.Checked = c.OptGameMode;
            _tgOptDvr.Checked = c.OptDisableGameDvr;
            _tgOptTransp.Checked = c.OptDisableTransparency;
            _tgOptBg.Checked = c.OptDisableBgApps;
            _tgOptGpu.Checked = c.OptGpuHighPerf;
            _tgOptPrio.Checked = c.OptHighCpuPriority;
            _tgOptTemp.Checked = c.OptCleanTemp;
            _tgOptRam.Checked = c.OptTrimRam;
            _tgOptAuto.Checked = c.AutoGameBooster;

            _suppress = false;
        }

        private void HighlightCards(FgPresetCard[] cards, string profile)
        {
            if (cards == null) return;
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Selected = string.Equals(cards[i].Title, profile, StringComparison.OrdinalIgnoreCase);
                cards[i].Invalidate();
            }
        }

        private void ReadFortniteFromUI()
        {
            OverlayConfig c = _hud.Config;
            string[] wh = (_cbFnRes.Text ?? "1920x1080").Split('x');
            if (wh.Length == 2)
            {
                int w, h;
                if (int.TryParse(wh[0], out w) && int.TryParse(wh[1], out h)) { c.FnResX = w; c.FnResY = h; }
            }
            c.FnRenderMode = _cbFnRender.Text;
            c.FnRes3D = _slFn3D.Value;
            int lim;
            c.FnFpsLimit = int.TryParse(_cbFnFps.Text, out lim) ? lim : 0;
            c.FnViewDistance = _cbFnView.SelectedIndex;
            c.FnTextures = _cbFnTex.SelectedIndex;
            c.FnShadows = _cbFnShad.SelectedIndex;
            c.FnEffects = _cbFnEff.SelectedIndex;
            c.FnAntiAliasing = _cbFnAa.SelectedIndex;
            c.FnPostProcess = _cbFnPost.SelectedIndex;
            c.FnFoliage = _cbFnFol.SelectedIndex;
            c.FnMeshQuality = _cbFnMesh.SelectedIndex;
            c.ActiveGame = "Fortnite";
        }

        private void ReadMinecraftFromUI()
        {
            OverlayConfig c = _hud.Config;
            c.McRenderDistance = (int)_numMcRender.Value;
            c.McSimDistance = (int)_numMcSim.Value;
            c.McGraphicsMode = _cbMcGraphics.SelectedIndex;
            c.McClouds = _cbMcClouds.SelectedIndex;
            c.McParticles = _cbMcParticles.SelectedIndex;
            int lim;
            c.McMaxFps = int.TryParse(_cbMcMaxFps.Text, out lim) ? lim : 260;
            c.McSmoothLighting = _tgMcSmooth.Checked;
            c.McVsync = _tgMcVsync.Checked;
            c.ActiveGame = "Minecraft";
        }

        private void ReadGenericFromUI()
        {
            OverlayConfig c = _hud.Config;
            c.GenTargetProcess = (_cbGenProc.Text ?? "").Trim();
            c.GenPriority = _cbGenPrio.Text;
            c.GenPowerMode = _cbGenPower.Text;
            c.GenTrimRam = _tgGenTrim.Checked;
            c.GenGpuHighPerf = _tgGenGpu.Checked;
            c.ActiveGame = "Generico";
        }

        private void ReadOptimizerFromUI()
        {
            OverlayConfig c = _hud.Config;
            c.OptPowerPlan = _tgOptPower.Checked;
            c.OptGameMode = _tgOptGameMode.Checked;
            c.OptDisableGameDvr = _tgOptDvr.Checked;
            c.OptDisableTransparency = _tgOptTransp.Checked;
            c.OptDisableBgApps = _tgOptBg.Checked;
            c.OptGpuHighPerf = _tgOptGpu.Checked;
            c.OptHighCpuPriority = _tgOptPrio.Checked;
            c.OptCleanTemp = _tgOptTemp.Checked;
            c.OptTrimRam = _tgOptRam.Checked;
            c.AutoGameBooster = _tgOptAuto.Checked;
        }

        private void RefreshProcessList()
        {
            if (_cbGenProc == null) return;
            string prev = _cbGenProc.Text;
            _cbGenProc.Items.Clear();
            foreach (string p in GameDetector.ListSelectableProcesses())
                _cbGenProc.Items.Add(p);
            if (!string.IsNullOrEmpty(prev)) _cbGenProc.Text = prev;
        }

        public void RefreshState(bool running, string gameType, string procName)
        {
            LoadFromConfig();
            UpdateDetectedStatus(running, gameType, procName);
            _suppress = true;
            if (running)
            {
                if (gameType == "Fortnite") ShowPage(1);
                else if (gameType == "Minecraft") ShowPage(2);
                else if (gameType == "Generico") ShowPage(3);
                else ShowPage(0);
            }
            else ShowPage(0);
            _suppress = false;
        }

        public void UpdateDetectedStatus(bool running, string gameType, string procName)
        {
            _gameRunning = running;
            _gameType = gameType ?? "";
            _procName = procName ?? "";
            if (_title != null) _title.Invalidate();
            if (_lblGenDetect != null)
            {
                _lblGenDetect.Text = running
                    ? (procName + "  •  " + gameType)
                    : "Nenhum jogo em execução agora.";
            }
            if (_lblGamePill != null)
            {
                _lblGamePill.Text = running
                    ? ("Jogo ativo: " + (string.IsNullOrEmpty(procName) ? gameType : procName))
                    : "Nenhum jogo detectado";
            }
            PulseLiveStats();
        }

        public void PulseLiveStats()
        {
            if (_lblFpsBig == null) return;
            int fps = _hud.GetCurrentFps();
            _lblFpsBig.Text = fps.ToString(CultureInfo.InvariantCulture);
            _lblFpsBig.ForeColor = Ui.FpsColor(fps);
            _spark.LineColor = Ui.FpsColor(fps);
            _spark.SetSamples(_hud.GetFpsHistory());
            int ram = PcOptimizer.GetRamLoadPercent();
            long avail = PcOptimizer.GetAvailRamMB();
            _ramMeter.Percent = ram;
            _ramMeter.Fill = ram >= 85 ? Ui.Coral : (ram >= 70 ? Ui.Amber : Ui.Cyan);
            _ramMeter.Invalidate();
            _lblRam.Text = string.Format("RAM {0}%  •  {1} MB livres", ram, avail);
            double ms = fps > 0 ? 1000.0 / fps : 0;
            _lblFpsHint.Text = string.Format(CultureInfo.InvariantCulture, "{0:0.0} ms  •  DWM até {1} Hz", ms, DwmFpsMeter.MonitorRefreshHz);
            _lblLive.Text = string.Format("FPS {0}   RAM {1}%", fps, ram);
            HighlightCards(_dashPresets, _hud.Config.GetActiveProfileName());
        }

        private void SetStatus(string msg)
        {
            _lblStatus.Text = msg;
            _lblStatus.ForeColor = Ui.Emerald;
            if (_toastTimer != null)
            {
                _toastTimer.Stop();
                _toastTimer.Start();
            }
        }

        private static int CornerToIndex(string corner)
        {
            if (corner == "TopRight") return 1;
            if (corner == "BottomLeft") return 2;
            if (corner == "BottomRight") return 3;
            return 0;
        }

        private static string CornerFromIndex(int i)
        {
            if (i == 1) return "TopRight";
            if (i == 2) return "BottomLeft";
            if (i == 3) return "BottomRight";
            return "TopLeft";
        }
    }

    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                string cmd = args[0].ToLowerInvariant();
                if (cmd == "--apply-fortnite")
                {
                    OverlayConfig c = ConfigStore.Load();
                    c.ApplyFortnitePreset("Desempenho");
                    ConfigStore.Save(c);
                    Console.WriteLine(ConfigStore.ApplyFortnite(c));
                    return;
                }
                if (cmd == "--optimize-pc")
                {
                    OverlayConfig c = ConfigStore.Load();
                    Console.WriteLine(PcOptimizer.OptimizeAll(c, "", ""));
                    return;
                }
                if (cmd == "--self-test")
                {
                    int fps = DwmFpsMeter.SampleFps();
                    System.Threading.Thread.Sleep(250);
                    fps = DwmFpsMeter.SampleFps();
                    Console.WriteLine("SELF_TEST_OK | FPS=" + fps + " | RefreshHz=" + DwmFpsMeter.MonitorRefreshHz + " | AvailRAM_MB=" + PcOptimizer.GetAvailRamMB());
                    return;
                }
            }

            bool createdNew;
            using (System.Threading.Mutex mutex = new System.Threading.Mutex(true, "FastGamesOverlaySingleInstanceMutex", out createdNew))
            {
                if (!createdNew) return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                HudForm hud = new HudForm();
                hud.UpdateHudVisibility();
                Application.Run(hud);
            }
        }
    }
}
