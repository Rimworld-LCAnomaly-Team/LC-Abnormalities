using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>魔弹射手专属自定义 GLSL 450 着色器与材质缓存（克制写实的贯穿魔弹拖尾、暗影尾迹与双层钢蓝符文传送门）。</summary>
    [StaticConstructorOnStartup]
    public static class MagicBulletMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropRimColor = Shader.PropertyToID("_RimColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropPulse = Shader.PropertyToID("_Pulse");

        public static readonly Material DarkRiftMat;
        public static readonly Material BeamMat;
        public static readonly Material PortalOuterMat;
        public static readonly Material PortalInnerMat;
        public static readonly Material PortalGlowMat;
        public static readonly Material BulletHeadMat;
        public static readonly Material TrailOrbMat;

        static MagicBulletMaterials()
        {
            Shader darkRiftShader = ShaderDatabase.LoadShader("Map/LC_MagicBulletDarkRift") ?? ShaderDatabase.Transparent;
            Shader beamShader = ShaderDatabase.LoadShader("Map/LC_MagicBulletBeam") ?? ShaderDatabase.MoteGlow;
            Shader portalShader = ShaderDatabase.LoadShader("Map/LC_MagicBulletPortal") ?? ShaderDatabase.Transparent;

            Texture2D trailOrbTex = ContentFinder<Texture2D>.Get("Things/VFX/DerFreischutz/MagicBullet_TrailOrb", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D portalOuterTex = ContentFinder<Texture2D>.Get("Things/VFX/DerFreischutz/MagicPortal_Outer", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D portalInnerTex = ContentFinder<Texture2D>.Get("Things/VFX/DerFreischutz/MagicPortal_Inner", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D portalGlowTex = ContentFinder<Texture2D>.Get("Things/VFX/DerFreischutz/MagicPortal_Glow", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D bulletHeadTex = ContentFinder<Texture2D>.Get("Things/VFX/DerFreischutz/MagicBullet_Head", reportFailure: false) ?? BaseContent.WhiteTex;

            DarkRiftMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = darkRiftShader,
                color = new Color(0.02f, 0.04f, 0.11f, 0.55f)
            });

            BeamMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = trailOrbTex,
                shader = beamShader,
                color = new Color(0.18f, 0.48f, 0.92f, 1.0f)
            });

            PortalOuterMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = portalOuterTex,
                shader = portalShader,
                color = new Color(0.32f, 0.56f, 0.88f, 1.0f)
            });

            PortalInnerMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = portalInnerTex,
                shader = portalShader,
                color = new Color(0.42f, 0.68f, 0.96f, 1.0f)
            });

            PortalGlowMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = portalGlowTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(0.18f, 0.44f, 0.85f, 0.35f)
            });

            // Use Transparent shader so FreischutzBullet.png preserves its iconic obsidian-black core inside its cobalt-white rim!
            BulletHeadMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = bulletHeadTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            TrailOrbMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = trailOrbTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(0.32f, 0.68f, 1.0f, 0.65f)
            });
        }
    }
}
