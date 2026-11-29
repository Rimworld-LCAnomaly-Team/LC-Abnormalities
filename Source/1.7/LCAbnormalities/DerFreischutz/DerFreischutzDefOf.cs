using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    [DefOf]
    public static class DerFreischutzDefOf
    {
        public static ThingDef MagicBullet_Request;
        public static ThingDef LC_MagicBulletBeamFX;
        public static ThingDef LC_MagicBulletPortalFX;
        public static ThingDef LC_MagicBulletHitFX;
        public static ThingDef LC_MagicBulletSkillRunnerFX;

        public static SoundDef LC_DerFreischutz_Reload;
        public static SoundDef LC_DerFreischutz_Cocking;
        public static SoundDef LC_DerFreischutz_Create;
        public static SoundDef LC_DerFreischutz_CursedCreate;
        public static SoundDef LC_DerFreischutz_WeaponCharge;
        public static SoundDef LC_DerFreischutz_Portal;
        public static SoundDef LC_DerFreischutz_Shoot;
        public static SoundDef LC_DerFreischutz_Shot;
        public static SoundDef LC_DerFreischutz_Bullet;
        public static SoundDef LC_DerFreischutz_PierceHit;

        public static AnimationDef DerFreischutz_Idle;
        public static AnimationDef DerFreischutz_Work;
        public static AnimationDef DerFreischutz_Ready;
        public static AnimationDef DerFreischutz_AimHold;
        public static AnimationDef DerFreischutz_Shoot;
        public static AnimationDef DerFreischutz_End;

        static DerFreischutzDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(DerFreischutzDefOf));
        }
    }
}
