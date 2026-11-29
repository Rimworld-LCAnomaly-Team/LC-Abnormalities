using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空催眠：陷入深度昏睡并托举于梦境云上；超过 60 秒未被同事拍醒将承受致命白/黑双伤噩梦反噬。</summary>
    public class HediffComp_VoidDreamSleep : HediffComp
    {
        private int sleepTicks;

        public HediffCompProperties_VoidDreamSleep Props => (HediffCompProperties_VoidDreamSleep)props;

        public float DangerFraction => Mathf.Clamp01(sleepTicks / (float)Mathf.Max(1, Props.nightmareTimeoutTicks));

        public override string CompTipStringExtra =>
            "LC_VoidDream_SleepCountdownTip".Translate(Mathf.Max(0, (Props.nightmareTimeoutTicks - sleepTicks) / 60));

        public override void CompPostPostAdd(DamageInfo? dinfo)
        {
            base.CompPostPostAdd(dinfo);
            VoidDreamVfxUtility.EnsureSleepAura(Pawn);
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (Pawn == null || Pawn.Dead || Pawn.Destroyed)
            {
                return;
            }

            if (sleepTicks % 60 == 0 && Pawn.Spawned)
            {
                VoidDreamVfxUtility.EnsureSleepAura(Pawn);
            }

            sleepTicks++;
            if (sleepTicks >= Props.nightmareTimeoutTicks)
            {
                Messages.Message("LC_VoidDream_NightmareMsg".Translate(Pawn.LabelShortCap), Pawn, MessageTypeDefOf.ThreatBig, historical: false);
                if (Pawn.MapHeld != null)
                {
                    VoidDreamVfxUtility.SpawnNightmareBurst(Pawn.MapHeld, Pawn.DrawPos, 3.2f);
                }
                Pawn.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, 40f));
                Pawn.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, 35f));
                if (!Pawn.Dead && Pawn.health?.hediffSet != null && parent != null)
                {
                    Pawn.health.RemoveHediff(parent);
                }
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmos()
        {
            if (Pawn == null || Pawn.Dead || !Pawn.Spawned || Pawn.MapHeld == null)
            {
                yield break;
            }

            yield return new Command_Action
            {
                defaultLabel = "LC_VoidDream_WakeGizmoLabel".Translate(),
                defaultDesc = "LC_VoidDream_WakeGizmoDesc".Translate(Pawn.LabelShortCap),
                icon = ContentFinder<Texture2D>.Get("UI/CodexEntries/VoidDream", reportFailure: false) ?? BaseContent.BadTex,
                action = OpenWakeMenu
            };
        }

        private void OpenWakeMenu()
        {
            Map map = Pawn?.MapHeld;
            if (map?.mapPawns?.FreeColonistsSpawned == null)
            {
                return;
            }

            List<FloatMenuOption> opts = new List<FloatMenuOption>();
            List<Pawn> colonists = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < colonists.Count; i++)
            {
                Pawn c = colonists[i];
                if (c == null || c == Pawn || c.Dead || c.Downed || !c.CanReach(Pawn, PathEndMode.Touch, Danger.Deadly))
                {
                    continue;
                }

                opts.Add(new FloatMenuOption(c.LabelShortCap, () =>
                {
                    Verse.AI.Job job = JobMaker.MakeJob(VoidDreamDefOf.LC_WakeVoidDreamSleeper, Pawn);
                    c.jobs?.TryTakeOrderedJob(job, JobTag.Misc);
                }));
            }

            if (opts.Count == 0)
            {
                opts.Add(new FloatMenuOption("NoColonistAbleToReachTarget".Translate(), null));
            }

            Find.WindowStack.Add(new FloatMenu(opts));
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref sleepTicks, "vdSleepTicks", 0);
        }
    }
}
