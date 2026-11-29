using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>韦尔奇乐牌汽水“苏打（Soda）”E.G.O. 武器专属 GLSL 450 着色器与解包气泡贴图缓存。</summary>
    [StaticConstructorOnStartup]
    public static class WellCheersMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropAccentCol = Shader.PropertyToID("_AccentCol");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material MuzzleFizzMat;
        public static readonly Material SodaBoltMat;
        public static readonly Material SodaSplashMat;

        public static readonly Material BubblePurpleMat;
        public static readonly Material BubbleRedMat;
        public static readonly Material BubbleBlueMat;

        private const int AlphaBucketCount = 24;
        private static readonly MaterialPropertyBlock[] AlphaPropBlocks;

        static WellCheersMaterials()
        {
            Shader muzzleShader = ShaderDatabase.LoadShader("Map/LC_WellCheersMuzzleFizz") ?? ShaderDatabase.MoteGlow;
            Shader boltShader = ShaderDatabase.LoadShader("Map/LC_WellCheersSodaBolt") ?? ShaderDatabase.MoteGlow;
            Shader splashShader = ShaderDatabase.LoadShader("Map/LC_WellCheersSodaSplash") ?? ShaderDatabase.MoteGlow;

            MuzzleFizzMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = muzzleShader,
                color = new Color(0.68f, 0.34f, 1.0f, 1.0f)
            });

            SodaBoltMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = boltShader,
                color = new Color(0.68f, 0.34f, 1.0f, 1.0f)
            });

            SodaSplashMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = splashShader,
                color = new Color(0.68f, 0.34f, 1.0f, 1.0f)
            });

            BubblePurpleMat = MaterialPool.MatFrom("Things/VFX/WellCheers/WellCheers_Bubble_Purple", ShaderDatabase.Transparent);
            BubbleRedMat = MaterialPool.MatFrom("Things/VFX/WellCheers/WellCheers_Bubble_Red", ShaderDatabase.Transparent);
            BubbleBlueMat = MaterialPool.MatFrom("Things/VFX/WellCheers/WellCheers_Bubble_Blue", ShaderDatabase.Transparent);

            AlphaPropBlocks = new MaterialPropertyBlock[AlphaBucketCount];
            for (int i = 0; i < AlphaBucketCount; i++)
            {
                float a = i / (float)(AlphaBucketCount - 1);
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                block.SetColor(ShaderPropertyIDs.Color, new Color(1f, 1f, 1f, a));
                AlphaPropBlocks[i] = block;
            }
        }

        public static Material GetBubbleMaterial(WellCheersFlavor flavor)
        {
            switch (flavor)
            {
                case WellCheersFlavor.Red:
                    return BubbleRedMat;
                case WellCheersFlavor.Blue:
                    return BubbleBlueMat;
                default:
                    return BubblePurpleMat;
            }
        }

        /// <summary>返回预分配的量化透明度 PropertyBlock，避免单帧多气泡互相覆盖且零 GC 分配。</summary>
        public static MaterialPropertyBlock GetAlphaPropBlock(float alpha)
        {
            int idx = Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(alpha) * (AlphaBucketCount - 1)), 0, AlphaBucketCount - 1);
            return AlphaPropBlocks[idx];
        }
    }
}
