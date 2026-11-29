using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>驱动「死蝶哀歌」交替齐射（ticks 6/12/18/24/30）与第 38 tick 亡蝶棺群终结的纯逻辑实体。</summary>
    public class Thing_SolemnLamentSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private FloatRange volleyDmgRange;
        private FloatRange finaleDmgRange;
        private float finaleRadius;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int salvoStep;
        private bool finaleExecuted;
        private bool initialized;

        private const int FinaleTick = 38;
        private const int TotalDurationTicks = 84;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            FloatRange volleyDmg,
            FloatRange finaleDmg,
            float radius,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            volleyDmgRange = volleyDmg;
            finaleDmgRange = finaleDmg;
            finaleRadius = Mathf.Max(2.0f, radius);
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            salvoStep = 0;
            finaleExecuted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != SolemnLamentWeaponAnimHandler.WeaponDefName)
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

            if ((ageTicks == 6 && salvoStep == 0)
                || (ageTicks == 12 && salvoStep == 1)
                || (ageTicks == 18 && salvoStep == 2)
                || (ageTicks == 24 && salvoStep == 3)
                || (ageTicks == 30 && salvoStep == 4))
            {
                salvoStep++;
                bool isBlack = (salvoStep % 2) == 1;
                CompAbilityEffect_SolemnLamentRequiem.FireButterflyShot(Map, caster, primaryTarget, anchorPos, isBlack, volleyDmgRange.RandomInRange, armorPen, weaponDef);
            }

            if (!finaleExecuted && ageTicks >= FinaleTick)
            {
                finaleExecuted = true;
                ExecuteCoffinFinale();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecuteCoffinFinale()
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

            FuneralDefOf.LC_Funeral_Attack?.PlayOneShot(new TargetInfo(cell, Map));
            FuneralDefOf.LC_Funeral_Close?.PlayOneShot(new TargetInfo(caster.PositionHeld, Map));

            bool facingLeft = anchorPos.x < caster.DrawPos.x;
            FuneralVfxUtility.SpawnCoffinSwarmWave(Map, caster.DrawPos.Yto0(), facingLeft, count: 6);
            FuneralVfxUtility.SpawnTargetButterflyBloom(Map, anchorPos + new Vector3(-0.35f, 0f, 0.1f), isBlack: false, scale: 1.65f, flutterCount: 4);
            FuneralVfxUtility.SpawnTargetButterflyBloom(Map, anchorPos + new Vector3(0.35f, 0f, -0.1f), isBlack: true, scale: 1.65f, flutterCount: 4);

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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= finaleRadius * finaleRadius)
                {
                    float wDmg = finaleDmgRange.RandomInRange * 0.55f;
                    float bDmg = finaleDmgRange.RandomInRange * 0.55f;
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, wDmg, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, bDmg, armorPen, -1f, caster, weapon: weaponDef));
                    }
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
