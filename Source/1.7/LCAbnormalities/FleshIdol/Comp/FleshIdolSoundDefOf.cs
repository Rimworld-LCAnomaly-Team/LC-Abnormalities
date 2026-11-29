using System.Collections.Generic;
using System.Linq;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Hediffs;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FleshIdol
{
    [DefOf]
    public static class FleshIdolSoundDefOf
    {
        public static SoundDef LC_FleshIdol_Heal;
        public static SoundDef LC_FleshIdol_Explode;
        public static SoundDef LC_FleshIdol_Choir;

        static FleshIdolSoundDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FleshIdolSoundDefOf));
        }
    }
}
