using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using LCAbnormalities.Settings;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// 精灵盛宴（F-04-83）轻量级 Spine 3.6 实时骨骼蒙皮运行时与四批次零 GC 网格渲染器：
    /// 直接解析解包导出的 Fairy.json + Fairy.atlas.txt 与 PMA 原图（Fairy.png / Fairy2.png），
    /// 严格复刻 97 根骨骼、12 组加权蒙皮网格、4 片羽翼纵横拉伸、6 枚呼吸光球及 3 层叠加微光。
    /// </summary>
    public static class FairySpineAssets
    {
        private static readonly object LoadLock = new object();
        private static FairySpineData cachedData;
        private static bool loadAttempted;

        private static Material batch0PmaFairy1Mat;
        private static Material batch1PmaFairy2Mat;
        private static Material batch2PmaFairy1Mat;
        private static Material batch3AddFairy1Mat;
        private static bool materialsInitialized;

        private static FairySpineBatchRenderer portraitRenderer;

        public static FairySpineData Data
        {
            get
            {
                if (cachedData != null || loadAttempted)
                {
                    return cachedData;
                }

                lock (LoadLock)
                {
                    if (cachedData == null && !loadAttempted)
                    {
                        loadAttempted = true;
                        try
                        {
                            string jsonPath = ResolveContentFile("Spine/FairyFestival/Fairy.json");
                            string atlasPath = ResolveContentFile("Spine/FairyFestival/Fairy.atlas.txt");
                            if (!string.IsNullOrEmpty(jsonPath) && !string.IsNullOrEmpty(atlasPath))
                            {
                                FairySpineAtlas atlas = FairySpineAtlas.Load(atlasPath);
                                cachedData = FairySpineData.Load(jsonPath, atlas);
                            }
                            else
                            {
                                Log.Error("[LCAbnormalities] FairyFestival Spine assets missing (Spine/FairyFestival/Fairy.json or Fairy.atlas.txt).");
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"[LCAbnormalities] Failed to load FairyFestival Spine data: {ex}");
                        }
                    }
                }

                return cachedData;
            }
        }

        public static bool EnsureMaterialsInitialized()
        {
            if (materialsInitialized)
            {
                return batch0PmaFairy1Mat != null
                    && batch1PmaFairy2Mat != null
                    && batch2PmaFairy1Mat != null
                    && batch3AddFairy1Mat != null;
            }

            if (!UnityData.IsInMainThread)
            {
                return false;
            }

            materialsInitialized = true;

            Shader pmaShader = ShaderDatabase.LoadShader("Map/LC_FairySpinePMA") ?? ShaderDatabase.Transparent;
            Shader addShader = ShaderDatabase.LoadShader("Map/LC_FairySpineAdditive") ?? ShaderDatabase.MoteGlow;

            Texture2D fairy1Tex = ContentFinder<Texture2D>.Get("Things/Pawn/FairyFestival/Spine/Fairy", reportFailure: false);
            Texture2D fairy2Tex = ContentFinder<Texture2D>.Get("Things/Pawn/FairyFestival/Spine/Fairy2", reportFailure: false);

            if (fairy1Tex == null || fairy2Tex == null)
            {
                Log.Error("[LCAbnormalities] Failed to find FairyFestival Spine textures (Things/Pawn/FairyFestival/Spine/Fairy or Fairy2).");
                return false;
            }

            batch0PmaFairy1Mat = MaterialPool.MatFrom(new MaterialRequest(fairy1Tex, pmaShader, Color.white));
            batch1PmaFairy2Mat = MaterialPool.MatFrom(new MaterialRequest(fairy2Tex, pmaShader, Color.white));
            batch2PmaFairy1Mat = batch0PmaFairy1Mat;
            batch3AddFairy1Mat = MaterialPool.MatFrom(new MaterialRequest(fairy1Tex, addShader, Color.white));

            return batch0PmaFairy1Mat != null
                && batch1PmaFairy2Mat != null
                && batch2PmaFairy1Mat != null
                && batch3AddFairy1Mat != null;
        }

        public static Material GetBatchMaterial(int batchIndex)
        {
            switch (batchIndex)
            {
                case 0: return batch0PmaFairy1Mat;
                case 1: return batch1PmaFairy2Mat;
                case 2: return batch2PmaFairy1Mat;
                case 3: return batch3AddFairy1Mat;
                default: return null;
            }
        }

        public static FairySpineBatchRenderer GetPortraitRenderer()
        {
            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            FairySpineData data = Data;
            if (data == null || !EnsureMaterialsInitialized())
            {
                return null;
            }

            if (portraitRenderer == null)
            {
                portraitRenderer = new FairySpineBatchRenderer(data);
                // Representative full-wingspan hover pose in Default (t = 0.267s)
                portraitRenderer.EvaluateAndUpload(
                    FairySpineAnimKind.Default,
                    0.267f,
                    feastMode: false,
                    tint: Color.white,
                    includeAdditive: true,
                    frameStamp: -1);
            }

            return portraitRenderer;
        }

        private static string ResolveContentFile(string subPath)
        {
            string normalized = subPath.Replace('/', Path.DirectorySeparatorChar);
            string[] prefixes = { "Cont", "1.7", "" };

            string modRoot = LCAbnormalitiesMod.ModRootDir;
            if (!string.IsNullOrEmpty(modRoot))
            {
                for (int i = 0; i < prefixes.Length; i++)
                {
                    string candidate = string.IsNullOrEmpty(prefixes[i])
                        ? Path.Combine(modRoot, normalized)
                        : Path.Combine(modRoot, prefixes[i], normalized);
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
            }

            List<ModContentPack> mods = LoadedModManager.RunningModsListForReading;
            if (mods != null)
            {
                for (int m = 0; m < mods.Count; m++)
                {
                    ModContentPack mod = mods[m];
                    if (mod == null || !string.Equals(mod.PackageId, "darthcy.lc.abnormalities", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    for (int i = 0; i < prefixes.Length; i++)
                    {
                        string candidate = string.IsNullOrEmpty(prefixes[i])
                            ? Path.Combine(mod.RootDir, normalized)
                            : Path.Combine(mod.RootDir, prefixes[i], normalized);
                        if (File.Exists(candidate))
                        {
                            return candidate;
                        }
                    }
                }
            }

            return null;
        }
    }
}
