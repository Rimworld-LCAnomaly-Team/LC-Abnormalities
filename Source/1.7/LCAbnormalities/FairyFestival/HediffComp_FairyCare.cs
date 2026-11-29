using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>精灵的照料：周期性回复伤口与精神并维持护卫小精灵环绕特效；一旦持有者开始研究任何其他异想体，立刻惨遭猩红群精灵分食。</summary>
    public class HediffComp_FairyCare : HediffComp, ILCPawnStudyStartListener
    {
        private bool triggered;
        private Thing_FairyCareSwarm activeSwarm;

        public HediffCompProperties_FairyCare Props => (HediffCompProperties_FairyCare)props;

        public void EnsureSwarmActive()
        {
            if (triggered || Pawn == null || Pawn.Dead || Pawn.Destroyed || !Pawn.Spawned || Pawn.Map == null)
            {
                return;
            }

            if (activeSwarm == null || activeSwarm.Destroyed || !activeSwarm.Spawned || activeSwarm.Map != Pawn.Map)
            {
                activeSwarm = FairyFestivalVfxUtility.SpawnCareSwarm(Pawn);
            }
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (Pawn == null || Pawn.Dead || Pawn.Destroyed)
            {
                CleanupSwarm();
                return;
            }

            if (!triggered && Pawn.Spawned && Pawn.IsHashIntervalTick(30))
            {
                EnsureSwarmActive();
            }

            int interval = Mathf.Max(60, Props.pulseIntervalTicks);
            if (Pawn.IsHashIntervalTick(interval))
            {
                LCAbnormalitiesHelper.HealInjuries(Pawn, Props.healPerPulse);
                LCAbnormalitiesHelper.RestoreMentalHealth(Pawn, Props.mentalRestorePerPulse);

                if (Pawn.Spawned && Pawn.Map != null)
                {
                    FairyFestivalVfxUtility.SpawnHealPulse(Pawn.Map, Pawn.DrawPos.Yto0(), radius: 1.15f);
                }
            }
        }

        public override void CompPostPostRemoved()
        {
            base.CompPostPostRemoved();
            CleanupSwarm();
        }

        private void CleanupSwarm()
        {
            if (activeSwarm != null && !activeSwarm.Destroyed)
            {
                activeSwarm.Destroy();
            }
            activeSwarm = null;
        }

        public void OnStudyStarted(Pawn studier, CompAbnormality abnormality)
        {
            if (triggered || studier == null || studier != Pawn || studier.Dead || abnormality?.parent == null)
            {
                return;
            }

            if (abnormality.parent.def?.defName == "FairyFestival")
            {
                return;
            }

            triggered = true;
            CleanupSwarm();

            Map map = studier.MapHeld;
            IntVec3 pos = studier.PositionHeld;
            Vector3 exactPos = studier.Spawned ? studier.DrawPos.Yto0() : pos.ToVector3Shifted().Yto0();

            LCAbnormalitiesHelper.PlaySoundAt(FairyFestivalDefOf.LC_FairyFestival_Dead, studier);
            if (map != null && pos.InBounds(map))
            {
                // Authentic Lobotomy Corp jealous devouring VFX (crimson swarm + GLSL blood vortex + gore orbs)
                FairyFestivalVfxUtility.SpawnDevourExecution(map, exactPos);
                AbnormalityUtility.Burst(pos, map, 1.5f);

                // Echo the predatory feast animation on any Fairy Festival held on this map
                NotifyFairyFestivalsOnMap(map);

                Find.LetterStack.ReceiveLetter(
                    "LC_FairyFestival_DevouredLetterLabel".Translate(),
                    "LC_FairyFestival_DevouredLetterText".Translate(studier.LabelShortCap, abnormality.parent.LabelCap),
                    LetterDefOf.ThreatBig,
                    new LookTargets(pos, map));
            }

            DamageInfo dinfo = new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, 200f, 999f, instigator: abnormality.parent);
            studier.TakeDamage(dinfo);
            if (!studier.Dead)
            {
                studier.Kill(dinfo);
            }

            if (!studier.Dead && studier.health?.hediffSet != null && parent != null)
            {
                studier.health.RemoveHediff(parent);
            }
        }

        private static void NotifyFairyFestivalsOnMap(Map map)
        {
            if (map == null)
            {
                return;
            }

            IReadOnlyList<Pawn> allPawns = map.mapPawns.AllPawns;
            for (int i = 0; i < allPawns.Count; i++)
            {
                if (allPawns[i] is LC_FairyFestivalPawn fairy && !fairy.Destroyed && !fairy.Dead)
                {
                    fairy.PlayFeastAnimation();
                }
            }

            List<Building> buildings = map.listerBuildings?.allBuildingsColonist;
            if (buildings != null)
            {
                for (int i = 0; i < buildings.Count; i++)
                {
                    if (buildings[i] is IAbnormalityContainmentUnit unit
                        && !unit.IsRoomContainment
                        && unit.HeldPawn is LC_FairyFestivalPawn heldFairy
                        && !heldFairy.Destroyed
                        && !heldFairy.Dead)
                    {
                        heldFairy.PlayFeastAnimation();
                    }
                }
            }
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref triggered, "fairyCareTriggered", false);
        }
    }
}
