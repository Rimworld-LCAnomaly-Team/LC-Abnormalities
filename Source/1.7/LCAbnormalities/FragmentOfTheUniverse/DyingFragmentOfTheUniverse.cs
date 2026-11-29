using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class DyingFragmentOfTheUniverse : DyingAbnormality
    {
        public override void InitWith(Pawn targetPawn)
        {
            base.InitWith(targetPawn);
            LCAbnormalitiesHelper.PlaySoundAt(FragmentOfTheUniverseDefOf.LC_Cosmos_Default, targetPawn);
            if (Map != null && Position.InBounds(Map))
            {
                FragmentOfTheUniverseVfxUtility.SpawnSongWave(Map, targetPawn.DrawPos, 3.2f, 44);
            }
        }
    }
}
