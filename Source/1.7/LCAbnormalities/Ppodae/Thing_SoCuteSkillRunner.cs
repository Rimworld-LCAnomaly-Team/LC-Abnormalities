using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Ppodae
{
    /// <summary>驱动「狂犬扑杀」二段撕抓与第 28 tick 狂暴震地重击的纯逻辑实体。</summary>
    public class Thing_SoCuteSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float maulRadius;
        private FloatRange slashDmgRange;
        private FloatRange slamDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int stage;
        private bool initialized;

        private const int TotalDurationTicks = 76;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 anchor,
            float radius,
            FloatRange slashRange,
            FloatRange slamRange,
            float ap,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = anchor;
            maulRadius = Mathf.Max(1.8f, radius);
            slashDmgRange = slashRange;
            slamDmgRange = slamRange;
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
            Scribe_Values.Look(ref maulRadius, "maulRadius", 2.8f);
            Scribe_Values.Look(ref slashDmgRange, "slashDmgRange", new FloatRange(7f, 10f));
            Scribe_Values.Look(ref slamDmgRange, "slamDmgRange", new FloatRange(18f, 24f));
            Scribe_Values.Look(ref armorPen, "armorPen", 0.34f);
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

            if (stage == 0 && ageTicks >= 14)
            {
                stage = 1;
                Vector3 center = (primaryTarget != null && primaryTarget.Spawned && primaryTarget.Map == Map)
                    ? primaryTarget.DrawPos.Yto0()
                    : anchorPos;
                PpodaeDefOf.LC_Ppodae_Atk?.PlayOneShot(new TargetInfo(center.ToIntVec3().ClampInsideMap(Map), Map));
                FleckMaker.ThrowMicroSparks(center, Map);
                if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed)
                {
                    primaryTarget.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, slashDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                }
            }
            else if (stage == 1 && ageTicks >= 28)
            {
                stage = 2;
                ExecuteGrandSlam();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        private void ExecuteGrandSlam()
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
            PpodaeDefOf.LC_Ppodae_Transform?.PlayOneShot(new TargetInfo(cell, map));
            PpodaeDefOf.LC_Ppodae_Fist?.PlayOneShot(new TargetInfo(cell, map));
            PpodaeVfxUtility.SpawnSlamBurst(map, center, 3.05f, 30);
            FleckMaker.ThrowDustPuffThick(center, map, 1.8f, new Color(0.95f, 0.22f, 0.26f));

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

                if ((foe.DrawPos.Yto0() - center).sqrMagnitude <= maulRadius * maulRadius)
                {
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, slamDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.stances?.stunner?.StunFor(55, caster, addBattleLog: false);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
