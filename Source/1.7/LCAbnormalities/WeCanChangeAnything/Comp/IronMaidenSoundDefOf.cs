using System.Collections.Generic;
using LCAbnormalities.Settings;
using LCAnomalyCore.Comp;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WeCanChangeAnything
{
    [DefOf]
    public static class IronMaidenSoundDefOf
    {
        public static SoundDef LC_IronMaiden_Start;
        public static SoundDef LC_IronMaiden_Generate;
        public static SoundDef LC_IronMaiden_End;

        static IronMaidenSoundDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(IronMaidenSoundDefOf));
        }
    }
}
