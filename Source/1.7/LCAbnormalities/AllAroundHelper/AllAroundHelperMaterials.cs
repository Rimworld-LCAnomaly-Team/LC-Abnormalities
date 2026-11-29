using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>T-05-41 小帮手与 E.G.O. 武器“粉碎机 Mk4”专属自定义 GLSL 450 着色器与解包特效材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class AllAroundHelperMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropDangerColor = Shader.PropertyToID("_DangerColor");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropBloodColor = Shader.PropertyToID("_BloodColor");
        public static readonly int PropSparkColor = Shader.PropertyToID("_SparkColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");
        public static readonly int PropSpinSpeed = Shader.PropertyToID("_SpinSpeed");
        public static readonly int PropArcSpan = Shader.PropertyToID("_ArcSpan");

        public static readonly Material ChargeTelegraphMat;
        public static readonly Material SawVortexMat;
        public static readonly Material GrinderSlashMat;
        public static readonly Material SawRingMat;
        public static readonly Material ElecArcMat;

        static AllAroundHelperMaterials()
        {
            Shader chargeShader = ShaderDatabase.LoadShader("Map/LC_HelperChargeTelegraph") ?? ShaderDatabase.MoteGlow;
            Shader vortexShader = ShaderDatabase.LoadShader("Map/LC_HelperSawVortex") ?? ShaderDatabase.MoteGlow;
            Shader slashShader = ShaderDatabase.LoadShader("Map/LC_GrinderSawSlash") ?? ShaderDatabase.MoteGlow;

            Texture2D sawRingTex = ContentFinder<Texture2D>.Get("Things/VFX/AllAroundHelper/Helper_SawRing", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D elecArcTex = ContentFinder<Texture2D>.Get("Things/VFX/AllAroundHelper/Helper_ElecArc", reportFailure: false) ?? BaseContent.WhiteTex;

            ChargeTelegraphMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = chargeShader,
                color = new Color(1.0f, 0.84f, 0.14f, 1.0f)
            });

            SawVortexMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = vortexShader,
                color = new Color(0.94f, 0.96f, 1.0f, 1.0f)
            });

            GrinderSlashMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = slashShader,
                color = new Color(0.95f, 0.12f, 0.10f, 1.0f)
            });

            SawRingMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = sawRingTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            ElecArcMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = elecArcTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(1.0f, 0.86f, 0.35f, 1.0f)
            });
        }
    }
}
