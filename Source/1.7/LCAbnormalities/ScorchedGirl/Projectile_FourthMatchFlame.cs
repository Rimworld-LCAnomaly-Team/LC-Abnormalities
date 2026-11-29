using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>第四把火 E.G.O 火炮投射物：发射喷射原版炮口烈焰、飞行拖曳火星火尾、落点引爆 2.4 格红伤与原版烈焰爆炸动画。</summary>
    public class Projectile_FourthMatchFlame : Projectile
    {
        private int trailTickCounter;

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
            trailTickCounter = 0;

            Map map = Map ?? launcher?.MapHeld;
            if (map != null)
            {
                Vector3 dir = (destination - origin).Yto0();
                ScorchedGirlVfx.SpawnMuzzleBlast(origin, dir, map);
            }
        }

        protected override void TickInterval(int delta)
        {
            base.TickInterval(delta);
            if (Destroyed || Map == null)
            {
                return;
            }

            trailTickCounter += delta;
            if (trailTickCounter >= 2)
            {
                trailTickCounter = 0;
                Vector3 dir = (destination - origin).Yto0();
                float angle = dir.sqrMagnitude > 0.0001f ? dir.AngleFlat() : ExactRotation.eulerAngles.y;
                ScorchedGirlVfx.SpawnProjectileTrail(ExactPosition, angle, Map);
            }
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            IntVec3 pos = Position;
            Vector3 exactPos = ExactPosition;
            Thing inst = launcher;

            if (map != null && pos.InBounds(map) && !blockedByShield)
            {
                if (ScorchedGirlDefOf.LC_ScorchedGirl_SmallExplode != null)
                {
                    ScorchedGirlDefOf.LC_ScorchedGirl_SmallExplode.PlayOneShot(new TargetInfo(pos, map));
                }

                ScorchedGirlVfx.SpawnFlameExplosion(exactPos, map, scale: 1.05f);

                GenExplosion.DoExplosion(
                    pos,
                    map,
                    2.4f,
                    LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                    inst,
                    damAmount: 32,
                    armorPenetration: 0.35f,
                    explosionSound: ScorchedGirlDefOf.LC_ScorchedGirl_SmallExplode,
                    chanceToStartFire: 0.25f,
                    doSoundEffects: false);
            }

            base.Impact(hitThing, blockedByShield);
        }
    }
}
