using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>精灵盛宴与 E.G.O. 武器“振翅”专属自定义 GLSL 450 着色器与解包精灵贴图缓存。</summary>
    [StaticConstructorOnStartup]
    public static class FairyFestivalMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropMintColor = Shader.PropertyToID("_MintColor");
        public static readonly int PropVoidColor = Shader.PropertyToID("_VoidColor");
        public static readonly int PropWingColor = Shader.PropertyToID("_WingColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");
        public static readonly int PropFrenzy = Shader.PropertyToID("_Frenzy");
        public static readonly int PropArcSpan = Shader.PropertyToID("_ArcSpan");

        public static readonly Material BlessingAuraMat;
        public static readonly Material DevourFeastMat;
        public static readonly Material WingSlashMat;

        public static readonly Material LightOrbMat;
        public static readonly Material RedOrbMat;
        public static readonly Material SiphonBeamMat;

        public static readonly Material[] MiniFairyMats;
        public static readonly Material[] MiniFairyCrimsonMats;

        static FairyFestivalMaterials()
        {
            Shader blessingShader = ShaderDatabase.LoadShader("Map/LC_FairyBlessingAura") ?? ShaderDatabase.MoteGlow;
            Shader devourShader = ShaderDatabase.LoadShader("Map/LC_FairyDevourFeast") ?? ShaderDatabase.Transparent;
            Shader slashShader = ShaderDatabase.LoadShader("Map/LC_FairyWingSlash") ?? ShaderDatabase.MoteGlow;

            Texture2D goreMarkTex = ContentFinder<Texture2D>.Get("Things/VFX/FairyFestival/FairyEat_GoreMark", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D lightOrbTex = ContentFinder<Texture2D>.Get("Things/VFX/FairyFestival/FairyLightOrb", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D redOrbTex = ContentFinder<Texture2D>.Get("Things/VFX/FairyFestival/FairyEat_RedOrb", reportFailure: false) ?? BaseContent.WhiteTex;

            BlessingAuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = blessingShader,
                color = new Color(0.32f, 0.98f, 0.72f, 1.0f)
            });

            DevourFeastMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = goreMarkTex,
                shader = devourShader,
                color = new Color(0.92f, 0.08f, 0.12f, 1.0f)
            });

            WingSlashMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = slashShader,
                color = new Color(0.96f, 0.20f, 0.28f, 1.0f)
            });

            LightOrbMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = lightOrbTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(0.55f, 1.0f, 0.82f, 0.85f)
            });

            RedOrbMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = redOrbTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(1.0f, 0.24f, 0.22f, 0.95f)
            });

            SiphonBeamMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(0.45f, 1.0f, 0.78f, 0.75f)
            });

            MiniFairyMats = new Material[8];
            MiniFairyCrimsonMats = new Material[8];
            for (int i = 0; i < 8; i++)
            {
                Texture2D frameTex = ContentFinder<Texture2D>.Get($"Things/VFX/FairyFestival/FairyMini_{i}", reportFailure: false) ?? BaseContent.WhiteTex;
                MiniFairyMats[i] = MaterialPool.MatFrom(new MaterialRequest
                {
                    mainTex = frameTex,
                    shader = ShaderDatabase.Transparent,
                    color = Color.white
                });
                MiniFairyCrimsonMats[i] = MaterialPool.MatFrom(new MaterialRequest
                {
                    mainTex = frameTex,
                    shader = ShaderDatabase.Transparent,
                    color = new Color(1.0f, 0.30f, 0.28f, 1.0f)
                });
            }
        }
    }
}
