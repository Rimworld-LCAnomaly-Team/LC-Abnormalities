using System.Collections.Generic;
using LCAbnormalities.Settings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Damage;
using LCAnomalyCore.GameComponent;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.OldBeliefAndPromise
{
    /// <summary>T-09-97 古老的信念与承诺组件属性。</summary>
    public class CompProperties_OldBeliefAndPromise : CompProperties_AbnormalityTool
    {
        public float tier1Multiplier = 1.25f;
        public float tier2Multiplier = 1.40f;
        public float tier1BetrayalChance = 0.20f;
        public float tier2BetrayalChance = 0.45f;
        public float betrayalWhiteDamage = 22f;
        public float protectedEgoBacklashWhite = 32f;
        public float protectedEgoBacklashBlack = 18f;

        public CompProperties_OldBeliefAndPromise()
        {
            compClass = typeof(CompOldBeliefAndPromise);
        }
    }
}
