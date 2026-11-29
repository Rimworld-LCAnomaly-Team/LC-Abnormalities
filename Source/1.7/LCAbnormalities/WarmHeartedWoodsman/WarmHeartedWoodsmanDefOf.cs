using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    [DefOf]
    public static class WarmHeartedWoodsmanDefOf
    {
        public static ThingDef WarmHeartedWoodsmanEgg;
        public static ThingDef LC_WoodsmanShutterFX;
        public static ThingDef LC_WoodsmanFurnaceAuraFX;
        public static ThingDef LC_LoggingSkillRunnerFX;

        public static SoundDef LC_Woodsman_Default;
        public static SoundDef LC_Woodsman_Escape;
        public static SoundDef LC_Woodsman_Atk;
        public static SoundDef LC_Woodsman_Special;
        public static SoundDef LC_Woodsman_Dead;
        public static SoundDef LC_Woodsman_AxeHit;

        public static AnimationDef Woodsman_Room_Idle;
        public static AnimationDef Woodsman_Room_Awaken;
        public static AnimationDef Woodsman_Escape_Idle;
        public static AnimationDef Woodsman_Escape_Walk;
        public static AnimationDef Woodsman_Attack_Chop;
        public static AnimationDef Woodsman_Attack_Frenzy;
        public static AnimationDef Woodsman_EatHeart;
        public static AnimationDef Woodsman_Dead;

        static WarmHeartedWoodsmanDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(WarmHeartedWoodsmanDefOf));
        }
    }
}
