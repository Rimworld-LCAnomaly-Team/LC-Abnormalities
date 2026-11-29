using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class DyingScarecrowSearchingForWisdom : DyingAbnormality
    {
        public override void InitWith(Pawn targetPawn)
        {
            base.InitWith(targetPawn);
            LCAbnormalitiesHelper.PlaySoundAt(ScarecrowDefOf.LC_Scarecrow_Dead, targetPawn);
            if (Map != null && Position.InBounds(Map))
            {
                ScarecrowVfxUtility.SpawnDrainAura(Map, targetPawn.DrawPos, 2.8f, 40);
            }
        }
    }
}
