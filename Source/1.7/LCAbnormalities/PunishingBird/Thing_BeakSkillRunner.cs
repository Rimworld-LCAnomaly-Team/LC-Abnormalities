using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>驱动「惩戒连射」多发点射与第 32 tick 猩红巨口噬咬终结的纯逻辑实体。</summary>
    public class Thing_BeakSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private FloatRange pelletDmgRange;
        private FloatRange mawDmgRange;
        private float mawRadius;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int shotStep;
        private bool mawExecuted;
        private bool initialized;

        private const int MawTriggerTick = 32;
        private const int TotalDurationTicks = 78;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            FloatRange pelletDmg,
            FloatRange mawDmg,
            float radius,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            pelletDmgRange = pelletDmg;
            mawDmgRange = mawDmg;
            mawRadius = Mathf.Max(1.8f, radius);
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            shotStep = 0;
            mawExecuted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != BeakWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed && primaryTarget.Spawned && primaryTarget.Map == Map)
            {
                anchorPos = primaryTarget.DrawPos.Yto0();
                EgoWeaponAnimationManager.UpdateAimAngle(caster, EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos));
            }

            if ((ageTicks == 6 && shotStep == 0)
                || (ageTicks == 12 && shotStep == 1)
                || (ageTicks == 18 && shotStep == 2)
                || (ageTicks == 24 && shotStep == 3))
            {
                shotStep++;
                Vector3 jitter = new Vector3(Rand.Range(-0.28f, 0.28f), 0f, Rand.Range(-0.22f, 0.22f));
                CompAbilityEffect_BeakBarrage.FireSinglePeckShot(Map, caster, primaryTarget, anchorPos, pelletDmgRange.RandomInRange, armorPen, weaponDef, jitter);
            }

            if (!mawExecuted && ageTicks >= MawTriggerTick)
            {
                mawExecuted = true;
                ExecutePunishingMaw();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecutePunishingMaw()
        {
            if (Map == null)
            {
                return;
            }

            IntVec3 cell = anchorPos.ToIntVec3().ClampInsideMap(Map);
            if (!cell.InBounds(Map))
            {
                return;
            }

            TargetInfo loc = new TargetInfo(cell, Map);
            PunishingBirdDefOf.LC_PunishingBird_MawBite?.PlayOneShot(loc);
            PunishingBirdDefOf.LC_PunishingBird_Open?.PlayOneShot(new TargetInfo(caster.PositionHeld, Map));

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 dir = (anchorPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            BeakVfxUtility.SpawnTracer(Map, cPos + dir * 0.58f, anchorPos, heavy: true);
            BeakVfxUtility.SpawnMawSnap(Map, anchorPos, scale: 2.95f, lifeTicks: 26);

            DamageDef redDef = LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            List<Pawn> candidates = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= mawRadius * mawRadius)
                {
                    foe.TakeDamage(new DamageInfo(redDef, mawDmgRange.RandomInRange, armorPen + 0.08f, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead)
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
