using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    [StaticConstructorOnStartup]
    public static class FragmentOfTheUniverseMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropAccentColor = Shader.PropertyToID("_AccentColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");

        public static readonly Material SongWaveMat;

        static FragmentOfTheUniverseMaterials()
        {
            Shader shader = ShaderDatabase.LoadShader("Map/LC_CosmosSongWave") ?? ShaderDatabase.MoteGlow;
            SongWaveMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = shader,
                color = new Color(0.66f, 0.24f, 0.98f, 1.0f)
            });
        }
    }
}
