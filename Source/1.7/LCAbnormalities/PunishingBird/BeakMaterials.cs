using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>O-02-56 惩戒鸟 E.G.O. 武器（喙）定制 GLSL 着色器与曳光材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class BeakMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material ImpactMat;
        public static readonly Material TracerMat;

        static BeakMaterials()
        {
            Shader impactShader = ShaderDatabase.LoadShader("Map/LC_BeakImpact") ?? ShaderDatabase.Transparent;
            ImpactMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = impactShader,
                color = new Color(0.95f, 0.16f, 0.20f, 1.0f)
            });

            TracerMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ShaderDatabase.MoteGlow,
                color = Color.white
            });
        }
    }
}
