using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    [StaticConstructorOnStartup]
    public static class PenitenceMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material HaloMat;

        static PenitenceMaterials()
        {
            Shader shader = ShaderDatabase.LoadShader("Map/LC_PenitenceHalo") ?? ShaderDatabase.MoteGlow;
            HaloMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = shader,
                color = new Color(0.95f, 0.96f, 1.0f, 1.0f)
            });
        }
    }
}
