using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    /// <summary>驱动「智慧收割」第 16 与 32 tick 脑智虹吸脉动的纯逻辑实体。</summary>
    public class Thing_HarvestSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float drainRadius;
        private FloatRange siphonDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int siphonStep;
        private bool initialized;

        private const int TotalDurationTicks = 84;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float radius,
            FloatRange siphonDmg,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            drainRadius = Mathf.Max(1.8f, radius);
            siphonDmgRange = siphonDmg;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            siphonStep = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != HarvestWeaponAnimHandler.WeaponDefName)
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

            if ((ageTicks == 16 && siphonStep == 0) || (ageTicks == 32 && siphonStep == 1))
            {
                siphonStep++;
                ExecuteSiphonPulse(siphonStep == 2);
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecuteSiphonPulse(bool isSecond)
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

            SoundDef sfx = isSecond ? ScarecrowDefOf.LC_Scarecrow_Drink : ScarecrowDefOf.LC_Scarecrow_Atk;
            sfx?.PlayOneShot(new TargetInfo(cell, Map));

            bool anySiphoned = false;
            DamageDef blackDef = LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage;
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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= drainRadius * drainRadius)
                {
                    anySiphoned = true;
                    foe.TakeDamage(new DamageInfo(blackDef, siphonDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                }
            }

            if (anySiphoned)
            {
                LCAbnormalitiesHelper.HealInjuries(caster, 6f);
                LCAbnormalitiesHelper.RestoreMentalHealth(caster, 0.12f, 0.04f);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
