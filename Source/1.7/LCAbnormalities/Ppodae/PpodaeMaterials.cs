using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Util;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Ppodae
{
    [StaticConstructorOnStartup]
    public static class PpodaeMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");

        public static readonly Material SlamMat;

        static PpodaeMaterials()
        {
            Shader shader = ShaderDatabase.LoadShader("Map/LC_PpodaeSlam") ?? ShaderDatabase.MoteGlow;
            SlamMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = shader,
                color = new Color(0.95f, 0.16f, 0.22f, 1.0f)
            });
        }
    }
}
