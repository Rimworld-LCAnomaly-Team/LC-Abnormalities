using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    [StaticConstructorOnStartup]
    public static class ScarecrowMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropStrawColor = Shader.PropertyToID("_StrawColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");

        public static readonly Material DrainMat;

        static ScarecrowMaterials()
        {
            Shader shader = ShaderDatabase.LoadShader("Map/LC_ScarecrowDrainBeam") ?? ShaderDatabase.MoteGlow;
            DrainMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = shader,
                color = new Color(0.84f, 0.12f, 0.16f, 1.0f)
            });
        }
    }
}
