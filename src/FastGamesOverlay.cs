using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        public HudForm()
        {
            Config = ConfigStore.Load();

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(14, 14);
            this.Size = new Size(340, 38);
            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;
            this.DoubleBuffered = true;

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
            RegisterHotKey(this.Handle, HOTKEY_MENU, 0, VK_F8);
            RegisterHotKey(this.Handle, HOTKEY_HUD, 0, VK_F9);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_MENU);
            UnregisterHotKey(this.Handle, HOTKEY_HUD);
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
                using (Brush b = new SolidBrush(Color.FromArgb(0, 145, 255)))
                    g.FillEllipse(b, 1, 1, 30, 30);
                using (Font f = new Font("Segoe UI", 11, FontStyle.Bold))
                using (Brush wb = new SolidBrush(Color.White))
                    g.DrawString("FG", f, wb, 3, 6);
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
            _tray.Text = "Fast Games Overlay v2.0 (F8 Menu | F9 FPS)";
            _tray.ContextMenuStrip = cms;
            _tray.DoubleClick += delegate { ToggleMenu(); };
            _tray.Visible = true;
        }

        public void ToggleMenu()
        {
            if (_menu == null || _menu.IsDisposed)
                _menu = new MenuForm(this);

            if (_menu.Visible)
                _menu.Hide();
            else
            {
                _menu.RefreshState(_gameRunning, _detectedGameType, _detectedProcName);
                _menu.Show();
                _menu.Activate();
                _menu.BringToFront();
            }
        }

        private void OnFpsTick(object sender, EventArgs e)
        {
            _currentFps = DwmFpsMeter.SampleFps();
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
        }

        private void OnTopmostTick(object sender, EventArgs e)
        {
            if (this.Visible)
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }

        public void UpdateHudVisibility()
        {
            bool shouldShow = Config.HudVisible && (!Config.OnlyShowWhenGameRunning || _gameRunning);
            if (shouldShow && !this.Visible)
            {
                this.Show();
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            }
            else if (!shouldShow && this.Visible)
            {
                this.Hide();
            }
        }

        public string GetDetectedGameType() { return _detectedGameType; }
        public string GetDetectedProcName() { return _detectedProcName; }
        public string GetDetectedExePath() { return _detectedExePath; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            string gameLabel = _gameRunning && !string.IsNullOrEmpty(_detectedGameType)
                ? (_detectedGameType == "Generico" ? _detectedProcName : _detectedGameType)
                : Config.ActiveGame;
            if (gameLabel.Length > 14) gameLabel = gameLabel.Substring(0, 14);

            string profileLabel = Config.GetActiveProfileName();
            string fpsText = _currentFps + " FPS";

            Color fpsColor = _currentFps >= 55
                ? Color.FromArgb(65, 235, 130)
                : (_currentFps >= 30 ? Color.FromArgb(255, 200, 60) : Color.FromArgb(255, 85, 85));

            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = RoundedRect(rect, 8))
            {
                using (Brush bg = new SolidBrush(Color.FromArgb(215, 16, 20, 28)))
                    g.FillPath(bg, path);
                using (Pen border = new Pen(Color.FromArgb(180, 0, 150, 255), 1.5f))
                    g.DrawPath(border, path);
            }

            using (Font fBrand = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font fFps = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (Brush bAccent = new SolidBrush(Color.FromArgb(0, 175, 255)))
            using (Brush bFps = new SolidBrush(fpsColor))
            using (Brush bText = new SolidBrush(Color.FromArgb(220, 230, 240)))
            using (Brush bSep = new SolidBrush(Color.FromArgb(95, 110, 130)))
            {
                g.DrawString("FG", fBrand, bAccent, 10, 9);
                g.DrawString("|", fSub, bSep, 34, 10);
                g.DrawString(fpsText, fFps, bFps, 44, 8);
                g.DrawString("|", fSub, bSep, 108, 10);
                g.DrawString(gameLabel + " • " + profileLabel, fSub, bText, 118, 10);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // ==================== MENU FORM (F8) ====================
    public class MenuForm : Form
    {
        private HudForm _hud;
        private TabControl _tabs;
        private Label _lblStatus;
        private Label _lblDetected;
        private CheckBox _chkHudVisible;
        private CheckBox _chkOnlyInGame;

        // Fortnite controls
        private ComboBox _cbFnRes, _cbFnRender, _cbFnFps, _cbFnView, _cbFnTex, _cbFnShad, _cbFnEff;
        private TrackBar _tbFn3D;
        private Label _lblFn3DVal;

        // Minecraft controls
        private NumericUpDown _numMcRender, _numMcSim;
        private ComboBox _cbMcGraphics, _cbMcClouds, _cbMcParticles, _cbMcMaxFps;
        private CheckBox _chkMcSmooth, _chkMcVsync;

        // Generic controls
        private ComboBox _cbGenProc, _cbGenPrio, _cbGenPower;
        private CheckBox _chkGenTrim, _chkGenGpu;

        // PC Optimizer controls
        private CheckBox _chkOptPower, _chkOptGameMode, _chkOptDvr, _chkOptTransp, _chkOptBg, _chkOptGpu, _chkOptPrio, _chkOptTemp, _chkOptRam, _chkOptAutoBooster;
        private TextBox _txtOptLog;

        private bool _suppress = false;

        public MenuForm(HudForm hud)
        {
            _hud = hud;
            this.Text = "Fast Games Overlay v2.0 — Multi-Jogo & Otimizador de PC";
            this.Size = new Size(640, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.BackColor = Color.FromArgb(18, 22, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9f);

            BuildUI();
            LoadFromConfig();
        }

        private void BuildUI()
        {
            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 56;
            header.BackColor = Color.FromArgb(12, 16, 24);
            this.Controls.Add(header);

            Label lblTitle = new Label();
            lblTitle.Text = "FAST GAMES OVERLAY v2.0";
            lblTitle.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 175, 255);
            lblTitle.Location = new Point(14, 8);
            lblTitle.AutoSize = true;
            header.Controls.Add(lblTitle);

            _lblDetected = new Label();
            _lblDetected.Text = "Jogo detectado: Nenhum (HUD sempre pronto | F8 Menu | F9 FPS)";
            _lblDetected.Font = new Font("Segoe UI", 8.5f);
            _lblDetected.ForeColor = Color.FromArgb(170, 190, 210);
            _lblDetected.Location = new Point(15, 32);
            _lblDetected.AutoSize = true;
            header.Controls.Add(_lblDetected);

            // Tabs
            _tabs = new TabControl();
            _tabs.Location = new Point(12, 64);
            _tabs.Size = new Size(600, 390);
            this.Controls.Add(_tabs);

            TabPage tabFn = CreateTab("Fortnite");
            TabPage tabMc = CreateTab("Minecraft / TLauncher");
            TabPage tabGen = CreateTab("Qualquer Jogo");
            TabPage tabPc = CreateTab("Otimizar PC");

            BuildFortniteTab(tabFn);
            BuildMinecraftTab(tabMc);
            BuildGenericTab(tabGen);
            BuildPcOptimizerTab(tabPc);

            _tabs.TabPages.Add(tabFn);
            _tabs.TabPages.Add(tabMc);
            _tabs.TabPages.Add(tabGen);
            _tabs.TabPages.Add(tabPc);

            _tabs.SelectedIndexChanged += delegate {
                if (_suppress) return;
                if (_tabs.SelectedIndex == 0) _hud.Config.ActiveGame = "Fortnite";
                else if (_tabs.SelectedIndex == 1) _hud.Config.ActiveGame = "Minecraft";
                else if (_tabs.SelectedIndex == 2) _hud.Config.ActiveGame = "Generico";
                ConfigStore.Save(_hud.Config);
                _hud.Invalidate();
            };

            // Bottom HUD controls + status
            _chkHudVisible = new CheckBox();
            _chkHudVisible.Text = "Mostrar HUD de FPS (F9)";
            _chkHudVisible.Location = new Point(14, 462);
            _chkHudVisible.AutoSize = true;
            _chkHudVisible.CheckedChanged += delegate {
                if (_suppress) return;
                _hud.Config.HudVisible = _chkHudVisible.Checked;
                ConfigStore.Save(_hud.Config);
                _hud.UpdateHudVisibility();
            };
            this.Controls.Add(_chkHudVisible);

            _chkOnlyInGame = new CheckBox();
            _chkOnlyInGame.Text = "Mostrar só com jogo aberto";
            _chkOnlyInGame.Location = new Point(210, 462);
            _chkOnlyInGame.AutoSize = true;
            _chkOnlyInGame.CheckedChanged += delegate {
                if (_suppress) return;
                _hud.Config.OnlyShowWhenGameRunning = _chkOnlyInGame.Checked;
                ConfigStore.Save(_hud.Config);
                _hud.UpdateHudVisibility();
            };
            this.Controls.Add(_chkOnlyInGame);

            Button btnCloseMenu = MakeBtn("Fechar Menu (F8)", 475, 458, 136, 28, Color.FromArgb(55, 65, 82));
            btnCloseMenu.Click += delegate { this.Hide(); };
            this.Controls.Add(btnCloseMenu);

            _lblStatus = new Label();
            _lblStatus.Text = "Pronto. Dica: o HUD usa DWM (até a taxa do monitor, 60 Hz); no Minecraft use F3 para ver 200+ FPS internos.";
            _lblStatus.Location = new Point(14, 494);
            _lblStatus.Size = new Size(598, 22);
            _lblStatus.ForeColor = Color.FromArgb(120, 220, 160);
            this.Controls.Add(_lblStatus);
        }

        private TabPage CreateTab(string title)
        {
            TabPage tp = new TabPage(title);
            tp.BackColor = Color.FromArgb(24, 29, 39);
            tp.ForeColor = Color.White;
            return tp;
        }

        private void BuildFortniteTab(TabPage tp)
        {
            AddLbl(tp, "Perfis rápidos (sempre 1920x1080 e >60 FPS):", 14, 12);
            Button bPerf = MakeBtn("Desempenho (>60 FPS)", 14, 34, 150, 30, Color.FromArgb(0, 135, 230));
            Button bMed = MakeBtn("Médio (120 FPS)", 172, 34, 125, 30, Color.FromArgb(45, 58, 78));
            Button bHigh = MakeBtn("Alto (120 FPS)", 305, 34, 120, 30, Color.FromArgb(45, 58, 78));
            Button bCust = MakeBtn("Personalizado", 433, 34, 135, 30, Color.FromArgb(45, 58, 78));

            bPerf.Click += delegate { _hud.Config.ApplyFortnitePreset("Desempenho"); LoadFromConfig(); };
            bMed.Click += delegate { _hud.Config.ApplyFortnitePreset("Médio"); LoadFromConfig(); };
            bHigh.Click += delegate { _hud.Config.ApplyFortnitePreset("Alto"); LoadFromConfig(); };
            bCust.Click += delegate { _hud.Config.FnProfile = "Personalizado"; SetStatus("Modo Personalizado do Fortnite selecionado."); };
            tp.Controls.AddRange(new Control[] { bPerf, bMed, bHigh, bCust });

            AddLbl(tp, "Resolução:", 14, 80);
            _cbFnRes = AddCombo(tp, 140, 77, 140, new string[] { "1920x1080", "1600x900", "1280x720" });

            AddLbl(tp, "Renderização:", 300, 80);
            _cbFnRender = AddCombo(tp, 410, 77, 158, new string[] { "Desempenho", "DX11", "DX12" });

            AddLbl(tp, "Resolução 3D:", 14, 118);
            _tbFn3D = new TrackBar();
            _tbFn3D.Minimum = 50; _tbFn3D.Maximum = 100; _tbFn3D.TickFrequency = 5;
            _tbFn3D.Location = new Point(136, 112); _tbFn3D.Size = new Size(210, 34);
            _tbFn3D.ValueChanged += delegate { _lblFn3DVal.Text = _tbFn3D.Value + "%"; };
            tp.Controls.Add(_tbFn3D);
            _lblFn3DVal = AddLbl(tp, "65%", 352, 118);

            AddLbl(tp, "Limite de FPS:", 400, 118);
            _cbFnFps = AddCombo(tp, 490, 115, 78, new string[] { "Ilimitado", "144", "120", "60", "30" });

            string[] qual = new string[] { "Baixo (0)", "Médio (1)", "Alto (2)", "Épico (3)" };
            AddLbl(tp, "Distância Visão:", 14, 162); _cbFnView = AddCombo(tp, 140, 159, 140, qual);
            AddLbl(tp, "Texturas:", 300, 162); _cbFnTex = AddCombo(tp, 410, 159, 158, qual);
            AddLbl(tp, "Sombras:", 14, 198); _cbFnShad = AddCombo(tp, 140, 195, 140, qual);
            AddLbl(tp, "Efeitos:", 300, 198); _cbFnEff = AddCombo(tp, 410, 195, 158, qual);

            Button btnApplyFn = MakeBtn("Aplicar no Fortnite", 14, 255, 220, 36, Color.FromArgb(20, 165, 95));
            btnApplyFn.Click += delegate {
                ReadFortniteFromUI();
                ConfigStore.Save(_hud.Config);
                string res = ConfigStore.ApplyFortnite(_hud.Config);
                SetStatus(res);
                _hud.Invalidate();
            };
            tp.Controls.Add(btnApplyFn);

            Button btnKillFn = MakeBtn("Fechar Fortnite", 248, 255, 150, 36, Color.FromArgb(185, 55, 55));
            btnKillFn.Click += delegate {
                int killed = 0;
                foreach (Process p in Process.GetProcessesByName("FortniteClient-Win64-Shipping"))
                { try { p.Kill(); killed++; } catch { } }
                SetStatus(killed > 0 ? "Fortnite encerrado. Abra novamente para aplicar os gráficos." : "Fortnite não está aberto.");
            };
            tp.Controls.Add(btnKillFn);

            AddLbl(tp, "Nota: 1920x1080 com Resolução 3D em 65% mantém o HUD nítido e passa de 60 FPS na Radeon 610M.", 14, 310);
        }

        private void BuildMinecraftTab(TabPage tp)
        {
            AddLbl(tp, "Perfis rápidos (1920x1080, VSync OFF, foco em 200 FPS):", 14, 12);
            Button bPerf = MakeBtn("Desempenho (200 FPS)", 14, 34, 160, 30, Color.FromArgb(0, 135, 230));
            Button bMed = MakeBtn("Médio", 182, 34, 115, 30, Color.FromArgb(45, 58, 78));
            Button bHigh = MakeBtn("Alto", 305, 34, 115, 30, Color.FromArgb(45, 58, 78));
            Button bCust = MakeBtn("Personalizado", 428, 34, 140, 30, Color.FromArgb(45, 58, 78));

            bPerf.Click += delegate { _hud.Config.ApplyMinecraftPreset("Desempenho"); LoadFromConfig(); };
            bMed.Click += delegate { _hud.Config.ApplyMinecraftPreset("Médio"); LoadFromConfig(); };
            bHigh.Click += delegate { _hud.Config.ApplyMinecraftPreset("Alto"); LoadFromConfig(); };
            bCust.Click += delegate { _hud.Config.McProfile = "Personalizado"; SetStatus("Modo Personalizado do Minecraft selecionado."); };
            tp.Controls.AddRange(new Control[] { bPerf, bMed, bHigh, bCust });

            AddLbl(tp, "Render Distance (Chunks):", 14, 82);
            _numMcRender = new NumericUpDown();
            _numMcRender.Minimum = 2; _numMcRender.Maximum = 24;
            _numMcRender.Location = new Point(190, 79); _numMcRender.Size = new Size(80, 24);
            tp.Controls.Add(_numMcRender);

            AddLbl(tp, "Simulation Distance:", 300, 82);
            _numMcSim = new NumericUpDown();
            _numMcSim.Minimum = 5; _numMcSim.Maximum = 16;
            _numMcSim.Location = new Point(445, 79); _numMcSim.Size = new Size(80, 24);
            tp.Controls.Add(_numMcSim);

            AddLbl(tp, "Gráficos:", 14, 118);
            _cbMcGraphics = AddCombo(tp, 140, 115, 140, new string[] { "Rápidos (0)", "Detalhados (1)" });

            AddLbl(tp, "Nuvens:", 300, 118);
            _cbMcClouds = AddCombo(tp, 410, 115, 158, new string[] { "Desligadas", "Rápidas", "Detalhadas" });

            AddLbl(tp, "Partículas:", 14, 154);
            _cbMcParticles = AddCombo(tp, 140, 151, 140, new string[] { "Todas", "Reduzidas", "Mínimas" });

            AddLbl(tp, "Limite FPS:", 300, 154);
            _cbMcMaxFps = AddCombo(tp, 410, 151, 158, new string[] { "Ilimitado (260)", "200", "144", "120", "60" });

            _chkMcSmooth = new CheckBox();
            _chkMcSmooth.Text = "Iluminação Suave (AO)";
            _chkMcSmooth.Location = new Point(14, 192); _chkMcSmooth.AutoSize = true;
            tp.Controls.Add(_chkMcSmooth);

            _chkMcVsync = new CheckBox();
            _chkMcVsync.Text = "VSync (desligue para 200 FPS)";
            _chkMcVsync.Location = new Point(220, 192); _chkMcVsync.AutoSize = true;
            tp.Controls.Add(_chkMcVsync);

            Button btnApplyMc = MakeBtn("Aplicar no Minecraft (options.txt)", 14, 236, 255, 36, Color.FromArgb(20, 165, 95));
            btnApplyMc.Click += delegate {
                ReadMinecraftFromUI();
                ConfigStore.Save(_hud.Config);
                SetStatus(ConfigStore.ApplyMinecraft(_hud.Config));
                _hud.Invalidate();
            };
            tp.Controls.Add(btnApplyMc);

            Button btnJvm = MakeBtn("Otimizar RAM + JVM do TLauncher", 282, 236, 286, 36, Color.FromArgb(0, 130, 215));
            btnJvm.Click += delegate {
                SetStatus(ConfigStore.OptimizeTLauncherJvm());
            };
            tp.Controls.Add(btnJvm);

            AddLbl(tp, "Dica 200 FPS: No TLauncher, escolha uma versão Fabric + mods Sodium, Lithium e FerriteCore.", 14, 294);
            AddLbl(tp, "Este botão já otimiza options.txt, optionsof.txt (OptiFine) e flags G1GC (2560 MB RAM).", 14, 316);
        }

        private void BuildGenericTab(TabPage tp)
        {
            AddLbl(tp, "Funciona em QUALQUER jogo aberto (sem injetar nada no processo):", 14, 12);
            Button bPerf = MakeBtn("Desempenho", 14, 34, 125, 30, Color.FromArgb(0, 135, 230));
            Button bMed = MakeBtn("Médio", 147, 34, 115, 30, Color.FromArgb(45, 58, 78));
            Button bHigh = MakeBtn("Alto", 270, 34, 115, 30, Color.FromArgb(45, 58, 78));
            Button bCust = MakeBtn("Personalizado", 393, 34, 135, 30, Color.FromArgb(45, 58, 78));

            bPerf.Click += delegate { _hud.Config.ApplyGenericPreset("Desempenho"); LoadFromConfig(); };
            bMed.Click += delegate { _hud.Config.ApplyGenericPreset("Médio"); LoadFromConfig(); };
            bHigh.Click += delegate { _hud.Config.ApplyGenericPreset("Alto"); LoadFromConfig(); };
            bCust.Click += delegate { _hud.Config.GenProfile = "Personalizado"; SetStatus("Modo Personalizado genérico selecionado."); };
            tp.Controls.AddRange(new Control[] { bPerf, bMed, bHigh, bCust });

            AddLbl(tp, "Processo do jogo:", 14, 84);
            _cbGenProc = new ComboBox();
            _cbGenProc.Location = new Point(140, 81); _cbGenProc.Size = new Size(300, 24);
            tp.Controls.Add(_cbGenProc);

            Button btnRefresh = MakeBtn("Atualizar Lista", 448, 80, 120, 26, Color.FromArgb(55, 68, 88));
            btnRefresh.Click += delegate { RefreshProcessList(); };
            tp.Controls.Add(btnRefresh);

            AddLbl(tp, "Prioridade CPU:", 14, 124);
            _cbGenPrio = AddCombo(tp, 140, 121, 150, new string[] { "High", "AboveNormal", "Normal" });

            AddLbl(tp, "Plano de Energia:", 310, 124);
            _cbGenPower = AddCombo(tp, 430, 121, 138, new string[] { "Max", "Balanced" });

            _chkGenTrim = new CheckBox();
            _chkGenTrim.Text = "Liberar RAM de fundo ao aplicar";
            _chkGenTrim.Location = new Point(14, 164); _chkGenTrim.AutoSize = true;
            tp.Controls.Add(_chkGenTrim);

            _chkGenGpu = new CheckBox();
            _chkGenGpu.Text = "Forçar GPU Alto Desempenho para este jogo";
            _chkGenGpu.Location = new Point(260, 164); _chkGenGpu.AutoSize = true;
            tp.Controls.Add(_chkGenGpu);

            Button btnApplyGen = MakeBtn("Aplicar Otimização no Jogo Selecionado", 14, 212, 310, 38, Color.FromArgb(20, 165, 95));
            btnApplyGen.Click += delegate {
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
            };
            tp.Controls.Add(btnApplyGen);

            AddLbl(tp, "Ao abrir qualquer jogo, o Fast Games detecta automaticamente e aplica prioridade + Game Booster.", 14, 272);
        }

        private void BuildPcOptimizerTab(TabPage tp)
        {
            _chkOptPower = AddOptChk(tp, "1. Plano de Energia Máximo Desempenho", 14, 12);
            _chkOptGameMode = AddOptChk(tp, "2. Ativar Modo de Jogo do Windows", 14, 36);
            _chkOptDvr = AddOptChk(tp, "3. Desativar Xbox Game DVR / Gravação", 14, 60);
            _chkOptTransp = AddOptChk(tp, "4. Desativar Transparência e Efeitos Visuais", 14, 84);
            _chkOptBg = AddOptChk(tp, "5. Desativar Apps em Segundo Plano", 14, 108);

            _chkOptGpu = AddOptChk(tp, "6. GPU Alto Desempenho p/ Jogos", 308, 12);
            _chkOptPrio = AddOptChk(tp, "7. Prioridade Alta de CPU no Jogo", 308, 36);
            _chkOptTemp = AddOptChk(tp, "8. Limpar Arquivos Temporários (%TEMP%)", 308, 60);
            _chkOptRam = AddOptChk(tp, "9. Liberar RAM Agora (Working Set Trim)", 308, 84);
            _chkOptAutoBooster = AddOptChk(tp, "10. Encerrar apps dispensáveis auto ao jogar", 308, 108);

            Button btnOptAll = MakeBtn("Otimizar Tudo (Jogos Pesados)", 14, 144, 230, 36, Color.FromArgb(20, 165, 95));
            btnOptAll.Click += delegate {
                ReadOptimizerFromUI();
                ConfigStore.Save(_hud.Config);
                string res = PcOptimizer.OptimizeAll(_hud.Config, _hud.GetDetectedProcName(), _hud.GetDetectedExePath());
                _txtOptLog.Text = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + res;
                SetStatus("PC otimizado para jogos pesados!");
            };
            tp.Controls.Add(btnOptAll);

            Button btnKillBg = MakeBtn("Limpar Processos Agora", 252, 144, 165, 36, Color.FromArgb(210, 120, 20));
            btnKillBg.Click += delegate {
                int c; long mb;
                string res = PcOptimizer.KillDispensableProcesses(out c, out mb);
                string ram = PcOptimizer.TrimMemoryNow(_hud.GetDetectedProcName());
                _txtOptLog.Text = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + res + Environment.NewLine + ram;
                SetStatus(res);
            };
            tp.Controls.Add(btnKillBg);

            Button btnRestore = MakeBtn("Restaurar Padrão", 425, 144, 143, 36, Color.FromArgb(80, 90, 108));
            btnRestore.Click += delegate {
                string res = PcOptimizer.RestoreDefaults();
                _txtOptLog.Text = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + res;
                SetStatus("Padrão do Windows restaurado.");
            };
            tp.Controls.Add(btnRestore);

            _txtOptLog = new TextBox();
            _txtOptLog.Multiline = true;
            _txtOptLog.ReadOnly = true;
            _txtOptLog.ScrollBars = ScrollBars.Vertical;
            _txtOptLog.BackColor = Color.FromArgb(14, 18, 25);
            _txtOptLog.ForeColor = Color.FromArgb(165, 235, 185);
            _txtOptLog.Location = new Point(14, 192);
            _txtOptLog.Size = new Size(554, 148);
            _txtOptLog.Text = "Pronto. Todas as otimizações são reversíveis e seguras (sem fechar sistema, drivers ou anti-cheat).";
            tp.Controls.Add(_txtOptLog);
        }

        private CheckBox AddOptChk(TabPage tp, string text, int x, int y)
        {
            CheckBox cb = new CheckBox();
            cb.Text = text;
            cb.Location = new Point(x, y);
            cb.AutoSize = true;
            tp.Controls.Add(cb);
            return cb;
        }

        private Label AddLbl(Control parent, string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            parent.Controls.Add(l);
            return l;
        }

        private ComboBox AddCombo(Control parent, int x, int y, int w, string[] items)
        {
            ComboBox cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Location = new Point(x, y);
            cb.Size = new Size(w, 24);
            cb.Items.AddRange(items);
            parent.Controls.Add(cb);
            return cb;
        }

        private Button MakeBtn(string text, int x, int y, int w, int h, Color bg)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = bg;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            return b;
        }

        private void LoadFromConfig()
        {
            _suppress = true;
            OverlayConfig c = _hud.Config;

            _chkHudVisible.Checked = c.HudVisible;
            _chkOnlyInGame.Checked = c.OnlyShowWhenGameRunning;

            // Fortnite
            string resStr = c.FnResX + "x" + c.FnResY;
            _cbFnRes.SelectedIndex = Math.Max(0, _cbFnRes.Items.IndexOf(resStr));
            _cbFnRender.SelectedIndex = Math.Max(0, _cbFnRender.Items.IndexOf(c.FnRenderMode));
            _tbFn3D.Value = Math.Max(50, Math.Min(100, c.FnRes3D));
            _lblFn3DVal.Text = _tbFn3D.Value + "%";
            string fpsKey = c.FnFpsLimit <= 0 ? "Ilimitado" : c.FnFpsLimit.ToString();
            _cbFnFps.SelectedIndex = Math.Max(0, _cbFnFps.Items.IndexOf(fpsKey));
            _cbFnView.SelectedIndex = Clamp(c.FnViewDistance, 0, 3);
            _cbFnTex.SelectedIndex = Clamp(c.FnTextures, 0, 3);
            _cbFnShad.SelectedIndex = Clamp(c.FnShadows, 0, 3);
            _cbFnEff.SelectedIndex = Clamp(c.FnEffects, 0, 3);

            // Minecraft
            _numMcRender.Value = Clamp(c.McRenderDistance, 2, 24);
            _numMcSim.Value = Clamp(c.McSimDistance, 5, 16);
            _cbMcGraphics.SelectedIndex = Clamp(c.McGraphicsMode, 0, 1);
            _cbMcClouds.SelectedIndex = Clamp(c.McClouds, 0, 2);
            _cbMcParticles.SelectedIndex = Clamp(c.McParticles, 0, 2);
            string mcFpsStr = c.McMaxFps >= 260 ? "Ilimitado (260)" : c.McMaxFps.ToString();
            _cbMcMaxFps.SelectedIndex = Math.Max(0, _cbMcMaxFps.Items.IndexOf(mcFpsStr));
            _chkMcSmooth.Checked = c.McSmoothLighting;
            _chkMcVsync.Checked = c.McVsync;

            // Generic
            RefreshProcessList();
            if (!string.IsNullOrEmpty(c.GenTargetProcess)) _cbGenProc.Text = c.GenTargetProcess;
            _cbGenPrio.SelectedIndex = Math.Max(0, _cbGenPrio.Items.IndexOf(c.GenPriority));
            _cbGenPower.SelectedIndex = Math.Max(0, _cbGenPower.Items.IndexOf(c.GenPowerMode));
            _chkGenTrim.Checked = c.GenTrimRam;
            _chkGenGpu.Checked = c.GenGpuHighPerf;

            // Optimizer
            _chkOptPower.Checked = c.OptPowerPlan;
            _chkOptGameMode.Checked = c.OptGameMode;
            _chkOptDvr.Checked = c.OptDisableGameDvr;
            _chkOptTransp.Checked = c.OptDisableTransparency;
            _chkOptBg.Checked = c.OptDisableBgApps;
            _chkOptGpu.Checked = c.OptGpuHighPerf;
            _chkOptPrio.Checked = c.OptHighCpuPriority;
            _chkOptTemp.Checked = c.OptCleanTemp;
            _chkOptRam.Checked = c.OptTrimRam;
            _chkOptAutoBooster.Checked = c.AutoGameBooster;

            _suppress = false;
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
            c.FnRes3D = _tbFn3D.Value;
            int lim;
            c.FnFpsLimit = int.TryParse(_cbFnFps.Text, out lim) ? lim : 0;
            c.FnViewDistance = _cbFnView.SelectedIndex;
            c.FnTextures = _cbFnTex.SelectedIndex;
            c.FnShadows = _cbFnShad.SelectedIndex;
            c.FnEffects = _cbFnEff.SelectedIndex;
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
            c.McSmoothLighting = _chkMcSmooth.Checked;
            c.McVsync = _chkMcVsync.Checked;
            c.ActiveGame = "Minecraft";
        }

        private void ReadGenericFromUI()
        {
            OverlayConfig c = _hud.Config;
            c.GenTargetProcess = (_cbGenProc.Text ?? "").Trim();
            c.GenPriority = _cbGenPrio.Text;
            c.GenPowerMode = _cbGenPower.Text;
            c.GenTrimRam = _chkGenTrim.Checked;
            c.GenGpuHighPerf = _chkGenGpu.Checked;
            c.ActiveGame = "Generico";
        }

        private void ReadOptimizerFromUI()
        {
            OverlayConfig c = _hud.Config;
            c.OptPowerPlan = _chkOptPower.Checked;
            c.OptGameMode = _chkOptGameMode.Checked;
            c.OptDisableGameDvr = _chkOptDvr.Checked;
            c.OptDisableTransparency = _chkOptTransp.Checked;
            c.OptDisableBgApps = _chkOptBg.Checked;
            c.OptGpuHighPerf = _chkOptGpu.Checked;
            c.OptHighCpuPriority = _chkOptPrio.Checked;
            c.OptCleanTemp = _chkOptTemp.Checked;
            c.OptTrimRam = _chkOptRam.Checked;
            c.AutoGameBooster = _chkOptAutoBooster.Checked;
        }

        private void RefreshProcessList()
        {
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
                if (gameType == "Fortnite") _tabs.SelectedIndex = 0;
                else if (gameType == "Minecraft") _tabs.SelectedIndex = 1;
                else if (gameType == "Generico") _tabs.SelectedIndex = 2;
            }
            _suppress = false;
        }

        public void UpdateDetectedStatus(bool running, string gameType, string procName)
        {
            if (running)
                _lblDetected.Text = "Jogo ativo detectado: " + procName + " (" + gameType + ") | RAM livre: " + PcOptimizer.GetAvailRamMB() + " MB";
            else
                _lblDetected.Text = "Nenhum jogo em foco | RAM livre: " + PcOptimizer.GetAvailRamMB() + " MB | F8 Menu • F9 FPS";
        }

        private void SetStatus(string msg) { _lblStatus.Text = msg; }
        private static int Clamp(int v, int min, int max) { return v < min ? min : (v > max ? max : v); }
    }

    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            // Support CLI test/apply modes so automated verification can test real execution cleanly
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
