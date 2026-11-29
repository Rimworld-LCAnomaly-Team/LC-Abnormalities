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
    /// <summary>基于研究进度提供工作速度与成功率加成的通用 Studiable 组件。</summary>
    public class CompStudiable_LCBonus : CompAbnormalityStudiable
    {
        public new CompProperties_Studiable_LCBonus Props => (CompProperties_Studiable_LCBonus)props;

        public override float GetWorkSpeedOffset()
        {
            return ResolveOffset(Props.speedOffsetsByProgress);
        }

        public override float GetWorkSuccessRateOffset()
        {
            return ResolveOffset(Props.successOffsetsByProgress);
        }

        private float ResolveOffset(List<float> offsets)
        {
            if (CompStudyUnlocks == null || offsets == null || offsets.Count == 0)
            {
                return 0f;
            }

            int idx = Mathf.Clamp(CompStudyUnlocks.Progress, 0, offsets.Count - 1);
            return offsets[idx];
        }
    }
}
