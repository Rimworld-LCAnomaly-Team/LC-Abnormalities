using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.JudgementBird
{
    [DefOf]
    public static class JudgementBirdDefOf
    {
        public static SoundDef LC_JudgementBird_On;
        public static SoundDef LC_JudgementBird_Down;
        public static SoundDef LC_JudgementBird_Stun;
        public static SoundDef LC_JudgementBird_Wave;
        public static SoundDef LC_JudgementBird_Hang;
        public static SoundDef LC_JudgementBird_Hanging;
        public static SoundDef LC_Justitia_Slash1;
        public static SoundDef LC_Justitia_Slash2;
        public static SoundDef LC_Justitia_Slash3;
        public static SoundDef LC_Justitia_Slash4;

        public static DamageDef LC_Justitia_VerdictPale;

        public static AnimationDef JudgementBird_Standing;
        public static AnimationDef JudgementBird_Seeing;
        public static AnimationDef JudgementBird_Walk;
        public static AnimationDef JudgementBird_Judgement;
        public static AnimationDef JudgementBird_VictimHangStart;
        public static AnimationDef JudgementBird_VictimHangLoop;

        public static ThingDef LC_JudgementCastAuraFX;
        public static ThingDef LC_JudgementPaleWaveFX;
        public static ThingDef LC_JudgementGallowsFX;
        public static ThingDef LC_JudgementBandageFX;
        public static ThingDef LC_JustitiaSlashFX;
        public static ThingDef LC_JustitiaComboFX;
        public static ThingDef LC_JustitiaChargeSigilFX;
        public static ThingDef LC_JustitiaVerdictRunnerFX;

        static JudgementBirdDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(JudgementBirdDefOf));
        }
    }
}
