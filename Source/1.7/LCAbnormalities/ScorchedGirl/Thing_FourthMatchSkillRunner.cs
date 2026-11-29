using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>驱动「第四根火柴之焰」第 12 tick 炮焰飞掠与第 24 tick 赤焰轰爆的纯逻辑实体。</summary>
    public class Thing_FourthMatchSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float burnRadius;
        private FloatRange explosionDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int stage;
        private bool initialized;

        private const int TotalDurationTicks = 78;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 anchor,
            float radius,
            FloatRange explosionRange,
            float ap,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = anchor;
            burnRadius = Mathf.Max(2.0f, radius);
            explosionDmgRange = explosionRange;
            armorPen = ap;
            weaponDef = weapon;
            ageTicks = 0;
            stage = 0;
            initialized = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref caster, "caster");
            Scribe_References.Look(ref primaryTarget, "primaryTarget");
            Scribe_Values.Look(ref anchorPos, "anchorPos");
            Scribe_Values.Look(ref burnRadius, "burnRadius", 3.8f);
            Scribe_Values.Look(ref explosionDmgRange, "explosionDmgRange", new FloatRange(20f, 28f));
            Scribe_Values.Look(ref armorPen, "armorPen", 0.38f);
            Scribe_Defs.Look(ref weaponDef, "weaponDef");
            Scribe_Values.Look(ref ageTicks, "ageTicks", 0);
            Scribe_Values.Look(ref stage, "stage", 0);
            Scribe_Values.Look(ref initialized, "initialized", false);
        }

        protected override void Tick()
        {
            base.Tick();
            if (!initialized || Map == null || caster == null || caster.Destroyed || caster.Dead || !caster.Spawned)
            {
                Destroy(DestroyMode.Vanish);
                return;
            }

            ageTicks++;

            if (stage == 0 && ageTicks >= 12)
            {
                stage = 1;
                FireVolleyBeam();
            }
            else if (stage == 1 && ageTicks >= 24)
            {
                stage = 2;
                ExecuteExplosion();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        private void FireVolleyBeam()
        {
            Map map = Map;
            if (map == null)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 endPos = (primaryTarget != null && primaryTarget.Spawned && primaryTarget.Map == map)
                ? primaryTarget.DrawPos.Yto0()
                : anchorPos;
            Vector3 dir = (endPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            float angle = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
            ScorchedGirlDefOf.LC_ScorchedGirl_Cannon?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            ScorchedGirlVfx.SpawnMuzzleBlast(cPos + dir * 0.7f, dir, map);

            for (int i = 1; i <= 4; i++)
            {
                Vector3 samplePos = Vector3.Lerp(cPos, endPos, i / 5f);
                ScorchedGirlVfx.SpawnProjectileTrail(samplePos, angle, map);
            }
        }

        private void ExecuteExplosion()
        {
            Map map = Map;
            if (map == null)
            {
                return;
            }

            Vector3 center = (primaryTarget != null && primaryTarget.Spawned && primaryTarget.Map == map)
                ? primaryTarget.DrawPos.Yto0()
                : anchorPos;
            IntVec3 cell = center.ToIntVec3().ClampInsideMap(map);

            ScorchedGirlDefOf.LC_ScorchedGirl_Explode?.PlayOneShot(new TargetInfo(cell, map));
            ScorchedGirlVfx.SpawnFlameExplosion(center, map, 1.85f);
            FleckMaker.ThrowMicroSparks(center, map);

            if (Find.CurrentMap == map && Find.CameraDriver != null)
            {
                Find.CameraDriver.shaker.DoShake(0.55f);
            }

            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn foe = candidates[i];
                if (foe == null || foe == caster || foe.Dead || foe.Destroyed || !foe.Spawned)
                {
                    continue;
                }
                if (foe != primaryTarget && !foe.HostileTo(caster))
                {
                    continue;
                }

                if ((foe.DrawPos.Yto0() - center).sqrMagnitude <= burnRadius * burnRadius)
                {
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, explosionDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.stances?.stunner?.StunFor(40, caster, addBattleLog: false);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
