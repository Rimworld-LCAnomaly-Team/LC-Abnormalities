using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Damage;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    [DefOf]
    public static class ResearcherNoteDefOf
    {
        public static SoundDef LC_ResearcherNote_Start;
        public static SoundDef LC_ResearcherNote_Finish;
        public static SoundDef LC_ResearcherNote_PageTurn;
        public static SoundDef LC_ResearcherNote_Explode;
        public static SoundDef LC_ResearcherNote_GoreBurst;

        static ResearcherNoteDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ResearcherNoteDefOf));
        }
    }
}
