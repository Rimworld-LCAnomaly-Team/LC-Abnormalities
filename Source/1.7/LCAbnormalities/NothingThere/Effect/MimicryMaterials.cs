using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Effect
{
    /// <summary>拟态 E.G.O. 武器专属 GLSL 450 裂地重劈、蓄力气旋与斩击材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class MimicryMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropBoneColor = Shader.PropertyToID("_BoneColor");
        public static readonly int PropDarkColor = Shader.PropertyToID("_DarkColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropArcSpan = Shader.PropertyToID("_ArcSpan");
        public static readonly int PropHeavy = Shader.PropertyToID("_Heavy");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material CleaveMat;
        public static readonly Material GroundRuptureMat;

        static MimicryMaterials()
        {
            Shader cleaveShader = ShaderDatabase.LoadShader("Map/LC_MimicryCleave") ?? ShaderDatabase.Transparent;
            Shader ruptureShader = ShaderDatabase.LoadShader("Map/LC_MimicryGroundRupture") ?? ShaderDatabase.MoteGlow;

            CleaveMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = cleaveShader,
                color = new Color(0.92f, 0.07f, 0.11f, 1.0f)
            });

            GroundRuptureMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ruptureShader,
                color = new Color(0.95f, 0.08f, 0.12f, 1.0f)
            });
        }
    }
}
