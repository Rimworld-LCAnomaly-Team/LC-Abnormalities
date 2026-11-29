using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class DamageWorker_ScarecrowHarvest : DamageWorker_FourColor
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Pawn attacker = dinfo.Instigator as Pawn;
            CompScarecrowSearchingForWisdom comp = attacker?.TryGetComp<CompScarecrowSearchingForWisdom>();
            if (comp != null)
            {
                dinfo.SetAmount(Rand.Range(comp.PropsScarecrow.attackMinDmg, comp.PropsScarecrow.attackMaxDmg));
                comp.TriggerAttack(victim as Pawn);
            }

            DamageResult res = base.Apply(dinfo, victim);
            if (comp != null && victim is Pawn pv && (pv.Dead || pv.Destroyed) && (pv.RaceProps?.Humanlike ?? false))
            {
                comp.StartBrainDrain(pv);
            }
            return res;
        }
    }
}
