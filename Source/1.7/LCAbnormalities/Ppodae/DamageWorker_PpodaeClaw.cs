using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Ppodae
{
    /// <summary>D-02-107 狂暴爪击：触发冲击波与特效，并在击杀人类后使波迪满足地自我化卵。</summary>
    public class DamageWorker_PpodaeClaw : DamageWorker_FourColor
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Pawn attacker = dinfo.Instigator as Pawn;
            CompPpodae comp = attacker?.TryGetComp<CompPpodae>();
            if (comp != null)
            {
                dinfo.SetAmount(Rand.Range(comp.PropsPpodae.frenzyAttackMinDmg, comp.PropsPpodae.frenzyAttackMaxDmg));
                comp.TriggerFrenzyAttack(victim as Pawn);
            }

            DamageResult res = base.Apply(dinfo, victim);
            if (comp != null && victim is Pawn pv && (pv.Dead || pv.Destroyed))
            {
                comp.Notify_SlainHumanlike(pv);
            }
            return res;
        }
    }
}
