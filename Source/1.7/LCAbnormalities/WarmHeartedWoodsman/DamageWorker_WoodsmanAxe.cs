using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class DamageWorker_WoodsmanAxe : DamageWorker_FourColor
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Pawn attacker = dinfo.Instigator as Pawn;
            CompWarmHeartedWoodsman comp = attacker?.TryGetComp<CompWarmHeartedWoodsman>();
            if (comp != null)
            {
                dinfo.SetAmount(Rand.Range(comp.PropsWoodsman.chopMinDmg, comp.PropsWoodsman.chopMaxDmg));
                comp.TriggerAxeChop(victim as Pawn);
            }
            return base.Apply(dinfo, victim);
        }
    }
}
