using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>驱动「气泡激浪喷射」第 18 tick 三色汽水激浪爆发与治愈水雾的纯逻辑实体。</summary>
    public class Thing_SodaSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float splashRadius;
        private FloatRange splashDmgRange;
        private float armorPen;
        private float healAmount;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool burstDone;
        private bool initialized;

        private const int TotalDurationTicks = 76;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 anchor,
            float radius,
            FloatRange splashRange,
            float ap,
            float heal,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = anchor;
            splashRadius = Mathf.Max(2.0f, radius);
            splashDmgRange = splashRange;
            armorPen = ap;
            healAmount = heal;
            weaponDef = weapon;
            ageTicks = 0;
            burstDone = false;
            initialized = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref caster, "caster");
            Scribe_References.Look(ref primaryTarget, "primaryTarget");
            Scribe_Values.Look(ref anchorPos, "anchorPos");
            Scribe_Values.Look(ref splashRadius, "splashRadius", 4.0f);
            Scribe_Values.Look(ref splashDmgRange, "splashDmgRange", new FloatRange(14f, 18f));
            Scribe_Values.Look(ref armorPen, "armorPen", 0.25f);
            Scribe_Values.Look(ref healAmount, "healAmount", 7f);
            Scribe_Defs.Look(ref weaponDef, "weaponDef");
            Scribe_Values.Look(ref ageTicks, "ageTicks", 0);
            Scribe_Values.Look(ref burstDone, "burstDone", false);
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

            if (!burstDone && ageTicks >= 18)
            {
                burstDone = true;
                ExecuteSodaWave();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        private void ExecuteSodaWave()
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
            WellCheersDefOf.LC_WellCheers_Dispense?.PlayOneShot(new TargetInfo(cell, map));
            WellCheersVfxUtility.SpawnImpactSplash(map, center, hitLiving: true);
            FleckMaker.ThrowDustPuffThick(center, map, 1.8f, new Color(0.24f, 0.88f, 0.96f));
            FleckMaker.ThrowDustPuffThick(center, map, 1.4f, new Color(0.95f, 0.34f, 0.56f));
            WellCheersVfxUtility.SpawnHealMist(caster);
            LCAbnormalitiesHelper.HealInjuries(caster, healAmount);
            LCAbnormalitiesHelper.RestoreMentalHealth(caster, 0.16f, 0.05f);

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

                if ((foe.DrawPos.Yto0() - center).sqrMagnitude <= splashRadius * splashRadius)
                {
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, splashDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.stances?.stunner?.StunFor(45, caster, addBattleLog: false);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
