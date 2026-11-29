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
    public static class WeCanChangeAnythingAnimDefOf
    {
        public static AnimationDef WeCanChangeAnything_Default_First;
        public static AnimationDef WeCanChangeAnything_Default_After;
        public static AnimationDef WeCanChangeAnything_Start_First;
        public static AnimationDef WeCanChangeAnything_Start_After;
        public static AnimationDef WeCanChangeAnything_Generate_01;
        public static AnimationDef WeCanChangeAnything_Generate_02;
        public static AnimationDef WeCanChangeAnything_Generate_03;
        public static AnimationDef WeCanChangeAnything_End;

        static WeCanChangeAnythingAnimDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(WeCanChangeAnythingAnimDefOf));
        }
    }
}
