using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    [StaticConstructorOnStartup]
    public static class WarmHeartedWoodsmanMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropEmberColor = Shader.PropertyToID("_EmberColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");

        public static readonly Material FurnaceMat;
        public static readonly Material ShutterMat;

        static WarmHeartedWoodsmanMaterials()
        {
            Shader furnaceShader = ShaderDatabase.LoadShader("Map/LC_WoodsmanFurnace") ?? ShaderDatabase.MoteGlow;
            FurnaceMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = furnaceShader,
                color = new Color(0.96f, 0.14f, 0.12f, 1.0f)
            });

            Texture2D shutterTex = ContentFinder<Texture2D>.Get("Things/VFX/WarmHeartedWoodsman/Woodsman_IronShutter", reportFailure: false)
                ?? BaseContent.WhiteTex;
            ShutterMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = shutterTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });
        }
    }
}
