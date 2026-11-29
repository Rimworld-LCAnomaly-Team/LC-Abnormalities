using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空之梦与 E.G.O. 武器“梦乡”专属 GLSL 450 着色器与材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class VoidDreamMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropAccentCol = Shader.PropertyToID("_AccentCol");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropDangerCol = Shader.PropertyToID("_DangerCol");
        public static readonly int PropVoidColor = Shader.PropertyToID("_VoidColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropDanger = Shader.PropertyToID("_Danger");

        public static readonly Material OrbMat;
        public static readonly Material CrowWaveMat;
        public static readonly Material SleepCloudMat;
        public static readonly Material NightmareBurstMat;
        public static readonly Material SleepZMat;

        static VoidDreamMaterials()
        {
            Shader orbShader = ShaderDatabase.LoadShader("Map/LC_VoidDreamOrb") ?? ShaderDatabase.MoteGlow;
            Shader waveShader = ShaderDatabase.LoadShader("Map/LC_VoidDreamCrowWave") ?? ShaderDatabase.MoteGlow;
            Shader cloudShader = ShaderDatabase.LoadShader("Map/LC_VoidDreamSleepCloud") ?? ShaderDatabase.Transparent;
            Shader nightmareShader = ShaderDatabase.LoadShader("Map/LC_VoidDreamNightmareBurst") ?? ShaderDatabase.Transparent;

            Texture2D cloudTex = ContentFinder<Texture2D>.Get("Things/VFX/VoidDream/VoidDream_CloudPuff", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D sleepZTex = ContentFinder<Texture2D>.Get("Things/VFX/VoidDream/VoidDream_SleepZ", reportFailure: false) ?? BaseContent.WhiteTex;

            OrbMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = orbShader,
                color = new Color(0.76f, 0.44f, 1.0f, 1.0f)
            });

            CrowWaveMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = waveShader,
                color = new Color(0.66f, 0.34f, 0.96f, 1.0f)
            });

            SleepCloudMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = cloudTex,
                shader = cloudShader,
                color = new Color(0.84f, 0.76f, 0.98f, 0.90f)
            });

            NightmareBurstMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = nightmareShader,
                color = new Color(0.84f, 0.22f, 0.72f, 1.0f)
            });

            SleepZMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = sleepZTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });
        }
    }
}
