using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.HeartOfAspiration
{
    [DefOf]
    public static class HeartOfAspirationDefOf
    {
        public static SoundDef LC_HeartOfAspiration_Beat;
        public static SoundDef LC_HeartOfAspiration_Equip;

        static HeartOfAspirationDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(HeartOfAspirationDefOf));
        }
    }
}
