using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class DyingWarmHeartedWoodsman : DyingAbnormality
    {
        public override void InitWith(Pawn targetPawn)
        {
            base.InitWith(targetPawn);
            LCAbnormalitiesHelper.PlaySoundAt(WarmHeartedWoodsmanDefOf.LC_Woodsman_Dead, targetPawn);
            if (Map != null && Position.InBounds(Map))
            {
                WarmHeartedWoodsmanVfxUtility.SpawnFurnaceAura(Map, targetPawn.DrawPos, 2.9f, 40);
            }
        }
    }
}
