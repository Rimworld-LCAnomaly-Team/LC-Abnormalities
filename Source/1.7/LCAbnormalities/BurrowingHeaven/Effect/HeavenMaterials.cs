using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    /// <summary>
    /// F-04-42 穿刺乐园 E.G.O. 武器（天堂）定制 GLSL 着色器与材质缓存。
    /// </summary>
    [StaticConstructorOnStartup]
    public static class HeavenMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material ThornsMat;

        static HeavenMaterials()
        {
            Shader thornsShader = ShaderDatabase.LoadShader("Map/LC_HeavenThorns") ?? ShaderDatabase.Transparent;
            ThornsMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = thornsShader,
                color = new Color(0.88f, 0.12f, 0.16f, 1.0f)
            });
        }
    }
}
