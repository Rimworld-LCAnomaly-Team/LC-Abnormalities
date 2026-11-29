using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>
    /// 圣宣（Solemn Lament）E.G.O. 专属弹射体：
    /// 不绘制任何原版实弹贴图与扬尘火花，开火时在枪口释放一缕黑白蝶影，抵达目标点后交替绽放白/黑蝴蝶特效并结算双色伤害。
    /// </summary>
    public class Projectile_SolemnLament : Bullet
    {
        private bool isBlackShot;

        public override void Launch(
            Thing launcher,
            Vector3 origin,
            LocalTargetInfo usedTarget,
            LocalTargetInfo intendedTarget,
            ProjectileHitFlags hitFlags,
            bool preventFriendlyFire = false,
            Thing equipment = null,
            ThingDef targetCoverDef = null)
        {
            isBlackShot = FuneralVfxUtility.NextShotIsBlack(launcher);
            base.Launch(launcher, origin, usedTarget, intendedTarget, hitFlags, preventFriendlyFire, equipment, targetCoverDef);

            if (Map != null)
            {
                Vector3 dir = (destination - origin).Yto0();
                FuneralVfxUtility.SpawnMuzzleFlutter(Map, origin, dir, isBlackShot);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            // 故意不渲染原版飞弹：圣宣的核心视觉表现为目标点蝴蝶绽放
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            IntVec3 pos = Position;
            Vector3 impactPos = hitThing != null && hitThing.Spawned ? hitThing.DrawPos : ExactPosition;

            if (map != null && pos.InBounds(map))
            {
                FuneralVfxUtility.SpawnTargetButterflyBloom(map, impactPos, isBlackShot, scale: 1.05f, flutterCount: 3);
                SoundDef bloomSound = isBlackShot ? FuneralDefOf.LC_SolemnLament_BloomBlack : FuneralDefOf.LC_SolemnLament_BloomWhite;
                if (bloomSound != null)
                {
                    bloomSound.PlayOneShot(new TargetInfo(pos, map));
                }
            }

            GenClamor.DoClamor(this, 12f, ClamorDefOf.Impact);
            if (!blockedByShield && def.projectile.landedEffecter != null && map != null)
            {
                def.projectile.landedEffecter.Spawn(ExactPosition.ToIntVec3(), map).Cleanup();
            }

            BattleLogEntry_RangedImpact battleLog = new BattleLogEntry_RangedImpact(
                launcher,
                hitThing,
                intendedTarget.Thing,
                equipmentDef,
                def,
                targetCoverDef);
            Find.BattleLog.Add(battleLog);

            if (hitThing != null && !blockedByShield)
            {
                bool instigatorGuilty = !(launcher is Pawn p) || !p.Drafted;
                DamageInfo dinfo = new DamageInfo(
                    DamageDef,
                    DamageAmount,
                    ArmorPenetration,
                    ExactRotation.eulerAngles.y,
                    launcher,
                    null,
                    equipmentDef,
                    DamageInfo.SourceCategory.ThingOrUnknown,
                    intendedTarget.Thing,
                    instigatorGuilty);
                dinfo.SetWeaponQuality(equipmentQuality);
                hitThing.TakeDamage(dinfo).AssociateWithLog(battleLog);
                (hitThing as Pawn)?.stances?.stagger?.Notify_BulletImpact(this);
            }

            Destroy();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref isBlackShot, "slIsBlackShot", false);
        }
    }
}
