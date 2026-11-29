using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.JudgementBird
{
    public class CompProperties_JudgementBird : CompProperties_LCAbnormality
    {
        public int judgementWindupTicks = 275;
        public int judgementTotalAnimTicks = 330;
        public int judgementCooldownTicks = 300;
        public float judgementRadius = 8.5f;
        public float judgementPaleMin = 30f;
        public float judgementPaleMax = 38f;

        public CompProperties_JudgementBird()
        {
            compClass = typeof(CompJudgementBird);
        }
    }
}
