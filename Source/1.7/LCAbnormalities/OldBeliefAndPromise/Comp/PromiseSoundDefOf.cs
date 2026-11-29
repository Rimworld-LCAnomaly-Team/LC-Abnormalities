using System.Collections.Generic;
using LCAbnormalities.Settings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Damage;
using LCAnomalyCore.GameComponent;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.OldBeliefAndPromise
{
    [DefOf]
    public static class PromiseSoundDefOf
    {
        public static SoundDef LC_Promise_Doing;
        public static SoundDef LC_Promise_Success;
        public static SoundDef LC_Promise_Fail;
        public static SoundDef LC_Promise_Marble;
        public static SoundDef LC_Promise_Result;

        static PromiseSoundDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(PromiseSoundDefOf));
        }
    }
}
