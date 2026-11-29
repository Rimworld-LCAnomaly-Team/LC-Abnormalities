using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    [DefOf]
    public static class LittleRedDefOf
    {
        public static ThingDef LittleRedRidingHoodedMercenaryEgg;
        public static ThingDef Bullet_EgoWeapon_LittleRedRidingHoodedMercenary;

        public static ThingDef LC_LittleRedSlashFX;
        public static ThingDef LC_LittleRedShotgunConeFX;
        public static ThingDef LC_LittleRedHuntMarkFX;
        public static ThingDef LC_LittleRedThrownSickleFX;
        public static ThingDef LC_LittleRedImpactFX;
        public static ThingDef LC_CrimsonScarSkillRunnerFX;

        public static DamageDef LC_CrimsonScar_SkillRed;

        public static SoundDef LC_LittleRed_Atk1;
        public static SoundDef LC_LittleRed_Atk2;
        public static SoundDef LC_LittleRed_AtkPower;
        public static SoundDef LC_LittleRed_Change;
        public static SoundDef LC_LittleRed_Gun;
        public static SoundDef LC_LittleRed_Throw;

        public static AnimationDef LittleRed_ContainedIdle;
        public static AnimationDef LittleRed_ReadyOut;
        public static AnimationDef LittleRed_CombatIdle;
        public static AnimationDef LittleRed_Dash;
        public static AnimationDef LittleRed_DashAttack;
        public static AnimationDef LittleRed_AttackAxe;
        public static AnimationDef LittleRed_AttackAxePower;
        public static AnimationDef LittleRed_AttackAxeThrow;
        public static AnimationDef LittleRed_AttackGun;
        public static AnimationDef LittleRed_AttackGunMove;

        static LittleRedDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(LittleRedDefOf));
        }
    }
}
