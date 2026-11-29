using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace MeatLantern.Effect
{
    [StaticConstructorOnStartup]
    public static class MeatLanternWeaponMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly Material MouthMat;

        static MeatLanternWeaponMaterials()
        {
            MouthMat = MaterialPool.MatFrom("Fleck/MeatLantern_Escaped_Mouth_Eat", ShaderDatabase.Transparent, Color.white);
        }
    }
}
