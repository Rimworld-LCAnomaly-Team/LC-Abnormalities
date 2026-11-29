using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>
    /// 蕾蒂希娅 E.G.O. 心蕾步枪弹丸：
    /// 伴随玫紫绸带曳光与心芒绽放；若命中已携带「蕾蒂希娅的礼物（攻击性）」的目标，
    /// 额外触发 +25% 黑伤裂解并加速倒计时引爆「碎心黑蕾丝」。
    /// </summary>
    public class Projectile_LaetitiaShot : Bullet
    {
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
            base.Launch(launcher, origin, usedTarget, intendedTarget, hitFlags, preventFriendlyFire, equipment, targetCoverDef);
            Map map = launcher?.MapHeld ?? Map;
            if (map != null)
            {
                LaetitiaVfxUtility.SpawnRibbonTracer(map, origin.Yto0(), destination.Yto0(), empowered: false);
            }
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            Vector3 impactPos = ExactPosition.Yto0();
            Pawn targetPawn = hitThing as Pawn;
            bool hadGift = targetPawn != null && !targetPawn.Dead && !targetPawn.Destroyed && Laetitia.Def.HediffDefOf.LaetitiaGiftAggresive != null
                && (targetPawn.health?.hediffSet?.HasHediff(Laetitia.Def.HediffDefOf.LaetitiaGiftAggresive) ?? false);

            base.Impact(hitThing, blockedByShield);

            if (map != null && impactPos.ToIntVec3().InBounds(map))
            {
                LaetitiaVfxUtility.SpawnHeartBloom(map, impactPos, scale: hadGift ? 1.55f : 1.0f, lifeTicks: 14);
            }

            if (hadGift && targetPawn != null && !targetPawn.Dead && !targetPawn.Destroyed && !blockedByShield)
            {
                Hediff gift = targetPawn.health?.hediffSet?.GetFirstHediffOfDef(Laetitia.Def.HediffDefOf.LaetitiaGiftAggresive);
                float bonusDmg = Mathf.Max(3f, DamageAmount * 0.25f);
                targetPawn.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, bonusDmg, ArmorPenetration, ExactRotation.eulerAngles.y, launcher, weapon: equipmentDef));

                if (gift != null && !targetPawn.Dead && !targetPawn.Destroyed)
                {
                    gift.TryGetComp<HediffComp_LaetitiaGiftAggresive>()?.Notify_LaetitiaRifleHit();
                }
            }
        }
    }
}
