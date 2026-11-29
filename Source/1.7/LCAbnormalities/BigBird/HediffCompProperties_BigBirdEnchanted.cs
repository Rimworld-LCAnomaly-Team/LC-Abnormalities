using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    public class HediffCompProperties_BigBirdEnchanted : HediffCompProperties
    {
        public HediffCompProperties_BigBirdEnchanted()
        {
            compClass = typeof(HediffComp_BigBirdEnchanted);
        }
    }
}
