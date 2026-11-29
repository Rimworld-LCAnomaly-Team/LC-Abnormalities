using System.Collections.Generic;
using LCAbnormalities.Settings;
using LCAnomalyCore.Comp;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WeCanChangeAnything
{
    /// <summary>T-09-85 我们可以改变一切组件属性。</summary>
    public class CompProperties_WeCanChangeAnything : CompProperties_AbnormalityTool
    {
        public float stage1Damage = 5f;
        public float stage2Damage = 9f;
        public float stage3Damage = 14f;
        public int stage2StartSeconds = 10;
        public int stage3StartSeconds = 25;
        public int deathBurstBoxes = 10;
        public float lethalExecuteHealthThreshold = 0.2f;

        public CompProperties_WeCanChangeAnything()
        {
            compClass = typeof(CompWeCanChangeAnything);
        }
    }
}
