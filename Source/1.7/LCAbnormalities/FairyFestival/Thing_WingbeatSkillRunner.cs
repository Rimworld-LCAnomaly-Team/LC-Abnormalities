using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>驱动「精灵贪飨盛宴」第 12 tick 回旋斩与第 24 tick 腥红盛宴吸血处决的纯逻辑实体。</summary>
    public class Thing_WingbeatSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float feastRadius;
        private FloatRange slashDmgRange;
        private FloatRange feastDmgRange;
        private float armorPen;
        private float healAmount;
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
            FloatRange slashRange,
            FloatRange feastRange,
            float ap,
            float heal,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = anchor;
            feastRadius = Mathf.Max(1.8f, radius);
            slashDmgRange = slashRange;
            feastDmgRange = feastRange;
            armorPen = ap;
            healAmount = heal;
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
            Scribe_Values.Look(ref feastRadius, "feastRadius", 2.8f);
            Scribe_Values.Look(ref slashDmgRange, "slashDmgRange", new FloatRange(7f, 10f));
            Scribe_Values.Look(ref feastDmgRange, "feastDmgRange", new FloatRange(14f, 18f));
            Scribe_Values.Look(ref armorPen, "armorPen", 0.26f);
            Scribe_Values.Look(ref healAmount, "healAmount", 8f);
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
                Vector3 center = (primaryTarget != null && primaryTarget.Spawned && primaryTarget.Map == Map)
                    ? primaryTarget.DrawPos.Yto0()
                    : anchorPos;
                Vector3 dir = (center - caster.DrawPos.Yto0()).Yto0();
                float yaw = dir.sqrMagnitude > 0.001f ? Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg : 0f;

                FairyFestivalDefOf.LC_Wingbeat_Hit?.PlayOneShot(new TargetInfo(center.ToIntVec3().ClampInsideMap(Map), Map));
                FairyFestivalVfxUtility.SpawnWingbeatSlash(Map, center, yaw, scale: 1.95f, flipSweep: true, crimsonFeastMode: true, durationTicks: 18);
                FairyFestivalVfxUtility.SpawnWingbeatLifesteal(Map, center, caster);

                if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed)
                {
                    primaryTarget.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, slashDmgRange.RandomInRange, armorPen, yaw, caster, weapon: weaponDef));
                }
            }
            else if (stage == 1 && ageTicks >= 24)
            {
                stage = 2;
                ExecuteFeastFinale();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        private void ExecuteFeastFinale()
        {
            Map map = Map;
            if (map == null)
            {
                return;
            }

            Vector3 center = (primaryTarget != null && primaryTarget.Spawned && primaryTarget.Map == map)
                ? primaryTarget.DrawPos.Yto0()
                : anchorPos;
            Vector3 dir = (center - caster.DrawPos.Yto0()).Yto0();
            float yaw = dir.sqrMagnitude > 0.001f ? Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg : 0f;

            IntVec3 cell = center.ToIntVec3().ClampInsideMap(map);
            FairyFestivalDefOf.LC_FairyFestival_Special?.PlayOneShot(new TargetInfo(cell, map));
            FairyFestivalVfxUtility.SpawnDevourExecution(map, center);
            FairyFestivalVfxUtility.SpawnWingbeatSlash(map, center, yaw, scale: 2.55f, flipSweep: false, crimsonFeastMode: true, durationTicks: 20);
            FairyFestivalVfxUtility.SpawnHealPulse(map, caster.DrawPos.Yto0(), 1.45f);
            LCAbnormalitiesHelper.HealInjuries(caster, healAmount);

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

                if ((foe.DrawPos.Yto0() - center).sqrMagnitude <= feastRadius * feastRadius)
                {
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, feastDmgRange.RandomInRange, armorPen, yaw, caster, weapon: weaponDef));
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
