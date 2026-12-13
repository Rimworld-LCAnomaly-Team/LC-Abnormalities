using System.Collections.Generic;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>通用异想体死亡化蛋演出对象，通过 <see cref="EggReturnExtension"/> 驱动。</summary>
    public class DyingAbnormality : LC_FX_Standard
    {
        public override void InitWith(Pawn targetPawn)
        {
            CompAbnormality comp = targetPawn?.TryGetComp<CompAbnormality>();
            if (comp != null)
            {
                bioSignature = comp.biosignature;
                suppressEgg = comp.suppressEggOnDeath;
            }

            EggReturnExtension ext = def.GetModExtension<EggReturnExtension>();
            float scale = ext != null ? ext.burstScale : 1.6f;
            if (Map != null && Position.InBounds(Map))
            {
                AbnormalityUtility.Burst(Position, Map, scale);
            }

            completeTick = TickSpawned + 60;
            hasInited = true;
        }

        public override void Complete()
        {
            if (!hasInited)
            {
                Destroy();
                return;
            }

            EggReturnExtension ext = def.GetModExtension<EggReturnExtension>();
            if ((ext == null || ext.spawnFilth) && RimWorld.ThingDefOf.Filth_Blood != null && Map != null && PositionHeld.InBounds(Map))
            {
                FilthMaker.TryMakeFilth(PositionHeld, Map, RimWorld.ThingDefOf.Filth_Blood);
            }

            if (!suppressEgg && ext?.eggDef != null && MapHeld != null && PositionHeld.InBounds(MapHeld))
            {
                Thing egg = ThingMaker.MakeThing(ext.eggDef);
                AbnormalityUtility.TransferSignature(egg, bioSignature);
                LCAnomalyCore.Util.AbnormalityUtility.TryPlaceReturnedEgg(egg, PositionHeld, MapHeld);
            }

            Destroy();
        }
    }
}
