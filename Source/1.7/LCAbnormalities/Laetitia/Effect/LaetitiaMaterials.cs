using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>O-01-67 蕾蒂希娅 E.G.O. 武器专属定制 GLSL 着色器与绸带曳光材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class LaetitiaMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material HeartBurstMat;
        public static readonly Material RibbonMat;

        static LaetitiaMaterials()
        {
            Shader heartShader = ShaderDatabase.LoadShader("Map/LC_LaetitiaHeartBurst") ?? ShaderDatabase.Transparent;
            HeartBurstMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = heartShader,
                color = new Color(0.95f, 0.24f, 0.58f, 1.0f)
            });

            RibbonMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ShaderDatabase.MoteGlow,
                color = Color.white
            });
        }
    }
}
