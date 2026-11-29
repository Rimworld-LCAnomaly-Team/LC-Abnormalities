using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    /// <summary>驱动「星辉回响」第 20 tick 宇宙歌咏音浪爆裂的纯逻辑实体。</summary>
    public class Thing_CosmosSpearSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float echoRadius;
        private FloatRange echoDmgRange;
        private float armorPen;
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
            FloatRange echoRange,
            float ap,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = anchor;
            echoRadius = Mathf.Max(2.0f, radius);
            echoDmgRange = echoRange;
            armorPen = ap;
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
            Scribe_Values.Look(ref echoRadius, "echoRadius", 3.2f);
            Scribe_Values.Look(ref echoDmgRange, "echoDmgRange", new FloatRange(18f, 24f));
            Scribe_Values.Look(ref armorPen, "armorPen", 0.35f);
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
                ExecuteSongWave();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        private void ExecuteSongWave()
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
            FragmentOfTheUniverseDefOf.LC_Cosmos_Hit?.PlayOneShot(new TargetInfo(cell, map));
            FragmentOfTheUniverseVfxUtility.SpawnSongWave(map, center, 5.4f, 40);
            FleckMaker.ThrowMicroSparks(center, map);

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

                if ((foe.DrawPos.Yto0() - center).sqrMagnitude <= echoRadius * echoRadius)
                {
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, echoDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.stances?.stunner?.StunFor(50, caster, addBattleLog: false);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
