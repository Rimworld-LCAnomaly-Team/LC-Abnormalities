using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FleshIdol
{
    /// <summary>T-09-79 血肉偶像：活体十字架蠕动着色器、神迹治愈波与过载爆裂材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class FleshIdolMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropGlowColor = Shader.PropertyToID("_GlowColor");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropPhase = Shader.PropertyToID("_Phase");
        public static readonly int PropPulseAmt = Shader.PropertyToID("_PulseAmt");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material CrossMat;
        public static readonly Material MiracleWaveMat;
        public static readonly Material PrayerBeamMat;

        static FleshIdolMaterials()
        {
            Shader crossShader = ShaderDatabase.LoadShader("Map/LC_FleshIdolCross") ?? ShaderDatabase.Transparent;
            Shader waveShader = ShaderDatabase.LoadShader("Map/LC_FleshIdolMiracleWave") ?? ShaderDatabase.MoteGlow;
            Texture2D crossTex = ContentFinder<Texture2D>.Get("Things/Building/FleshIdol/FleshIdol", reportFailure: false) ?? BaseContent.WhiteTex;

            CrossMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = crossTex,
                shader = crossShader,
                color = Color.white
            });

            MiracleWaveMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = waveShader,
                color = new Color(1.0f, 0.86f, 0.48f, 1.0f)
            });

            PrayerBeamMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(1.0f, 0.84f, 0.48f, 0.40f)
            });
        }
    }
}
