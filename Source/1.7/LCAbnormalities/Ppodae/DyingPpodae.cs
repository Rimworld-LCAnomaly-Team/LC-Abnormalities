using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Util;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Ppodae
{
    public class DyingPpodae : DyingAbnormality
    {
        public override void InitWith(Pawn targetPawn)
        {
            base.InitWith(targetPawn);
            LCAbnormalitiesHelper.PlaySoundAt(PpodaeDefOf.LC_Ppodae_Dead, targetPawn);
            if (Map != null && Position.InBounds(Map))
            {
                PpodaeVfxUtility.SpawnSlamBurst(Map, targetPawn.DrawPos, 2.6f, 34);
            }
        }
    }
}
