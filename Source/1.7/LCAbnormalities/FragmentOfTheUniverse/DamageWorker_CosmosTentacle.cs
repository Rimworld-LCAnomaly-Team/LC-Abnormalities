using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class DamageWorker_CosmosTentacle : DamageWorker_FourColor
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Pawn attacker = dinfo.Instigator as Pawn;
            CompFragmentOfTheUniverse comp = attacker?.TryGetComp<CompFragmentOfTheUniverse>();
            if (comp != null)
            {
                dinfo.SetAmount(Rand.Range(11f, 15f));
                comp.TriggerTentacleAttack();
            }
            return base.Apply(dinfo, victim);
        }
    }
}
