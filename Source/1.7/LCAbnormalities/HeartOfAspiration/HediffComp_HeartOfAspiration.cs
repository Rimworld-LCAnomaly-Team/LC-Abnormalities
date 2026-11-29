using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.HeartOfAspiration
{
    public class HediffComp_HeartOfAspiration : HediffComp, ILCPawnCombatDamageListener
    {
        public Thing toolThing;

        public void OnDealtDamage(Pawn attacker, Thing target, DamageInfo dinfo, float dealt)
        {
            if (attacker != Pawn || dealt <= 0f)
            {
                return;
            }

            (toolThing as ThingWithComps)?.TryGetComp<CompHeartOfAspiration>()?.NotifyCombatDamageDealt(attacker, target, dealt);
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_References.Look(ref toolThing, "heartToolThing");
        }
    }
}
