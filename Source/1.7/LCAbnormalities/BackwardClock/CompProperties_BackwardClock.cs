using System;
using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BackwardClock
{
    public class CompProperties_BackwardClock : CompProperties_AbnormalityTool
    {
        public int maxCharges = 4;
        public int minChargeEmployeeLevel = 3;
        public int minActivateEmployeeLevel = 5;

        public CompProperties_BackwardClock()
        {
            compClass = typeof(CompBackwardClock);
        }
    }
}
