using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>喙 E.G.O. 弹丸：出膛伴随纯白绯红曳光轨迹，命中爆发六芒啄击星芒。</summary>
    public class Projectile_BeakShot : Bullet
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
                BeakVfxUtility.SpawnTracer(map, origin.Yto0(), destination.Yto0(), heavy: false);
            }
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            Vector3 impactPos = ExactPosition.Yto0();
            base.Impact(hitThing, blockedByShield);

            if (map != null && impactPos.ToIntVec3().InBounds(map))
            {
                BeakVfxUtility.SpawnPeckBurst(map, impactPos, scale: 1.05f, lifeTicks: 12);
            }
        }
    }
}
