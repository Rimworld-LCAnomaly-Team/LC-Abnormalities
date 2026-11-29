using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟与 E.G.O. 武器“目灯”专属自定义 GLSL 450 着色器与材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class BigBirdMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropRimColor = Shader.PropertyToID("_RimColor");
        public static readonly int PropEyeTint = Shader.PropertyToID("_EyeTint");
        public static readonly int PropVoidColor = Shader.PropertyToID("_VoidColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropDanger = Shader.PropertyToID("_Danger");
        public static readonly int PropSlashAmt = Shader.PropertyToID("_SlashAmt");

        public static readonly Material BlackoutAuraMat;
        public static readonly Material LanternWaveMat;
        public static readonly Material EyeMarkMat;
        public static readonly Material BiteBurstMat;
        public static readonly Material LureBeamMat;

        static BigBirdMaterials()
        {
            Shader blackoutShader = ShaderDatabase.LoadShader("Map/LC_BigBirdBlackoutAura") ?? ShaderDatabase.Transparent;
            Shader waveShader = ShaderDatabase.LoadShader("Map/LC_BigBirdLanternWave") ?? ShaderDatabase.MoteGlow;
            Shader eyeMarkShader = ShaderDatabase.LoadShader("Map/LC_BigBirdEyeMark") ?? ShaderDatabase.Transparent;
            Shader biteShader = ShaderDatabase.LoadShader("Map/LC_BigBirdBiteBurst") ?? ShaderDatabase.Transparent;

            Texture2D eyesYellowTex = ContentFinder<Texture2D>.Get("Things/VFX/BigBird/BigBird_EyesYellow", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D eyesCrimsonTex = ContentFinder<Texture2D>.Get("Things/VFX/BigBird/BigBird_EyesCrimson", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D eyeSigilTex = ContentFinder<Texture2D>.Get("Things/VFX/BigBird/BigBird_EyeSigil", reportFailure: false) ?? BaseContent.WhiteTex;

            BlackoutAuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = eyesYellowTex,
                shader = blackoutShader,
                color = new Color(0.02f, 0.015f, 0.03f, 0.62f)
            });

            LanternWaveMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = waveShader,
                color = new Color(1.0f, 0.78f, 0.18f, 1.0f)
            });

            EyeMarkMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = eyeSigilTex,
                shader = eyeMarkShader,
                color = new Color(1.0f, 0.88f, 0.22f, 1.0f)
            });

            BiteBurstMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = eyesCrimsonTex,
                shader = biteShader,
                color = new Color(0.92f, 0.10f, 0.08f, 1.0f)
            });

            LureBeamMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(1.0f, 0.80f, 0.22f, 0.35f)
            });
        }
    }
}
