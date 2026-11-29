using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    /// <summary>驱动「赎罪圣辉」第 20 tick 圣域净罪光环与友军治愈的纯逻辑实体。</summary>
    public class Thing_PenitenceSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float absolutionRadius;
        private FloatRange sanctumDmgRange;
        private float armorPen;
        private float healAmount;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool burstDone;
        private bool initialized;

        private const int TotalDurationTicks = 80;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 anchor,
            float radius,
            FloatRange sanctumRange,
            float ap,
            float heal,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = anchor;
            absolutionRadius = Mathf.Max(2.0f, radius);
            sanctumDmgRange = sanctumRange;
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
            Scribe_Values.Look(ref absolutionRadius, "absolutionRadius", 3.8f);
            Scribe_Values.Look(ref sanctumDmgRange, "sanctumDmgRange", new FloatRange(14f, 18f));
            Scribe_Values.Look(ref armorPen, "armorPen", 0.28f);
            Scribe_Values.Look(ref healAmount, "healAmount", 10f);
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

            if (!burstDone && ageTicks >= 20)
            {
                burstDone = true;
                ExecuteAbsolutionWave();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        private void ExecuteAbsolutionWave()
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
            DefDatabase<SoundDef>.GetNamedSilentFail("LC_Sound_BulletHeal")?.PlayOneShot(new TargetInfo(cell, map));

            if (OneSin.Def.ThingDefOf.LC_PenitenceHaloFX != null && cell.InBounds(map))
            {
                if (GenSpawn.Spawn(OneSin.Def.ThingDefOf.LC_PenitenceHaloFX, cell, map) is Thing_PenitenceHaloFX wave)
                {
                    wave.Initialize(center, haloScale: 6.2f, duration: 42, haloMode: 1f);
                }
            }

            FleckMaker.ThrowMicroSparks(center, map);

            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn other = candidates[i];
                if (other == null || other.Dead || other.Destroyed || !other.Spawned)
                {
                    continue;
                }

                if (other == caster || (caster.Faction != null && other.Faction == caster.Faction))
                {
                    if (other == caster || (other.DrawPos.Yto0() - center).sqrMagnitude <= absolutionRadius * absolutionRadius)
                    {
                        LCAbnormalitiesHelper.HealInjuries(other, healAmount);
                        LCAbnormalitiesHelper.RestoreMentalHealth(other, 0.28f, 0.08f);
                    }
                    continue;
                }

                if (other != primaryTarget && !other.HostileTo(caster))
                {
                    continue;
                }

                if ((other.DrawPos.Yto0() - center).sqrMagnitude <= absolutionRadius * absolutionRadius)
                {
                    other.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, sanctumDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!other.Dead && !other.Destroyed)
                    {
                        other.stances?.stunner?.StunFor(55, caster, addBattleLog: false);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
