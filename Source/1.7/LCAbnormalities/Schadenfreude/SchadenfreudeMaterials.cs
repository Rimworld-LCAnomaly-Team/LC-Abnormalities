using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>O-05-76 幸灾乐祸与 E.G.O. 武器“凝视”专属自定义 GLSL 450 着色器及解包特效材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class SchadenfreudeMaterials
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

        public static readonly Material KeyholeAuraMat;
        public static readonly Material SawShredMat;
        public static readonly Material GazeSlashMat;
        public static readonly Material GazeSawDiscMat;
        public static readonly Material KeyholeEyeMat;
        public static readonly Material BloodSprayMat;

        static SchadenfreudeMaterials()
        {
            Shader keyholeShader = ShaderDatabase.LoadShader("Map/LC_SchadenfreudeKeyholeAura") ?? ShaderDatabase.MoteGlow;
            Shader sawShredShader = ShaderDatabase.LoadShader("Map/LC_SchadenfreudeSawShred") ?? ShaderDatabase.MoteGlow;
            Shader gazeSlashShader = ShaderDatabase.LoadShader("Map/LC_GazeSawSlash") ?? ShaderDatabase.MoteGlow;

            Texture2D sawDiscTex = ContentFinder<Texture2D>.Get("Things/VFX/Schadenfreude/Gaze_SawDisc", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D keyholeEyeTex = ContentFinder<Texture2D>.Get("Things/VFX/Schadenfreude/Schadenfreude_KeyholeEye", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D bloodSprayTex = ContentFinder<Texture2D>.Get("Things/VFX/Schadenfreude/Schadenfreude_BloodSpray", reportFailure: false) ?? BaseContent.WhiteTex;

            KeyholeAuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = keyholeShader,
                color = new Color(0.65f, 0.74f, 0.80f, 1.0f)
            });

            SawShredMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = sawShredShader,
                color = new Color(0.76f, 0.86f, 0.90f, 1.0f)
            });

            GazeSlashMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = gazeSlashShader,
                color = new Color(0.92f, 0.08f, 0.12f, 1.0f)
            });

            GazeSawDiscMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = sawDiscTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            KeyholeEyeMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = keyholeEyeTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            BloodSprayMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = bloodSprayTex,
                shader = ShaderDatabase.Transparent,
                color = new Color(0.86f, 0.08f, 0.10f, 1.0f)
            });
        }
    }
}
