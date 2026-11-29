using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    public class LC_DerFreischutzPawn : LC_StandardEntityPawn
    {
        public CompDerFreischutz FreischutzComp => EntityComp as CompDerFreischutz;

        public bool IsFacingLeft => FreischutzComp?.IsAimingLeft == true;

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            UpdateAnimation(force: true);
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompDerFreischutz comp = FreischutzComp;
            AnimationDef desired = DerFreischutzDefOf.DerFreischutz_Idle;
            if (comp != null)
            {
                switch (comp.CurrentPhase)
                {
                    case DerFreischutzAnimPhase.Ready:
                        desired = DerFreischutzDefOf.DerFreischutz_Ready;
                        break;
                    case DerFreischutzAnimPhase.Shoot:
                        desired = DerFreischutzDefOf.DerFreischutz_Shoot;
                        break;
                    case DerFreischutzAnimPhase.End:
                        desired = DerFreischutzDefOf.DerFreischutz_End;
                        break;
                    case DerFreischutzAnimPhase.Idle:
                    default:
                        desired = comp.IsBeingStudied
                            ? DerFreischutzDefOf.DerFreischutz_Work
                            : DerFreischutzDefOf.DerFreischutz_Idle;
                        break;
                }
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }
    }
}
