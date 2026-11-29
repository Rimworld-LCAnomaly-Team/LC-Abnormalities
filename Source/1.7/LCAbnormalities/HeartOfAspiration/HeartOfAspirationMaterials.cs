using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.HeartOfAspiration
{
    /// <summary>T-09-77 渴望之心：活体心脏搏动着色器、静滞容器底座与心律脉动波材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class HeartOfAspirationMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropGlowColor = Shader.PropertyToID("_GlowColor");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropBeatAmt = Shader.PropertyToID("_BeatAmt");
        public static readonly int PropRestlessAmt = Shader.PropertyToID("_RestlessAmt");
        public static readonly int PropSatisfiedAmt = Shader.PropertyToID("_SatisfiedAmt");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material HeartCoreMat;
        public static readonly Material ContainerMat;
        public static readonly Material PulseAuraMat;

        static HeartOfAspirationMaterials()
        {
            Shader heartShader = ShaderDatabase.LoadShader("Map/LC_HeartAspirationCore") ?? ShaderDatabase.Transparent;
            Shader pulseShader = ShaderDatabase.LoadShader("Map/LC_HeartPulseAura") ?? ShaderDatabase.MoteGlow;

            Texture2D heartTex = ContentFinder<Texture2D>.Get("Things/Building/HeartOfAspiration/HeartOfAspiration", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D containerTex = ContentFinder<Texture2D>.Get("Things/Building/HeartOfAspiration/HeartOfAspiration_Container", reportFailure: false) ?? BaseContent.WhiteTex;

            HeartCoreMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = heartTex,
                shader = heartShader,
                color = Color.white
            });

            ContainerMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = containerTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            PulseAuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = pulseShader,
                color = new Color(0.96f, 0.16f, 0.26f, 1.0f)
            });
        }

        /// <summary>模拟真实心脏双搏动（Lub-Dub）曲线，返回 0..1 的收缩舒张强度。</summary>
        public static float EvaluateLubDub(float timeSecs, float beatsPerSecond)
        {
            float phase = (timeSecs * Mathf.Max(0.2f, beatsPerSecond)) % 1.0f;
            if (phase < 0f)
            {
                phase += 1.0f;
            }

            float lub = Mathf.Exp(-Mathf.Pow((phase - 0.12f) / 0.055f, 2.0f));
            float dub = 0.72f * Mathf.Exp(-Mathf.Pow((phase - 0.28f) / 0.048f, 2.0f));
            return Mathf.Clamp01(Mathf.Max(lub, dub));
        }
    }
}
