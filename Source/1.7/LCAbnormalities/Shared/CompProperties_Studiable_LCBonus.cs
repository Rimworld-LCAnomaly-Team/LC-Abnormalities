using System.Collections.Generic;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>按研究解锁等级配置工作速度与成功率加成的属性。</summary>
    public class CompProperties_Studiable_LCBonus : CompProperties_AbnormalityStudiable
    {
        public List<float> speedOffsetsByProgress;
        public List<float> successOffsetsByProgress;

        public CompProperties_Studiable_LCBonus()
        {
            compClass = typeof(CompStudiable_LCBonus);
        }
    }
}
