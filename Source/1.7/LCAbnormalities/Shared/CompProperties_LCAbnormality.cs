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
    /// <summary>可配置研究工作概率、NE-Box 伤害与死亡化蛋信息的异想体组件属性。</summary>
    public class CompProperties_LCAbnormality : CompProperties_Abnormality
    {
        public ThingDef dyingFxDef;
        public DamageDef workDamageDef;
        public IntRange workDamageRange = new IntRange(1, 2);
        public List<float> instinctProbs;
        public List<float> insightProbs;
        public List<float> attachmentProbs;
        public List<float> repressionProbs;
        public string escapedLetterLabelKey;
        public string escapedLetterTextKey;
        public string killedLetterLabelKey;
        public string killedLetterTextKey;
        public bool allowRoamingOutsideContainment = false;

        public CompProperties_LCAbnormality()
        {
            compClass = typeof(CompLCAbnormality);
        }

        public override bool TryGetWorkPreferenceRates(EAnomalyWorkType workType, out float[] ratesByLevel)
        {
            List<float> table;
            switch (workType)
            {
                case EAnomalyWorkType.Instinct: table = instinctProbs; break;
                case EAnomalyWorkType.Insight: table = insightProbs; break;
                case EAnomalyWorkType.Attachment: table = attachmentProbs; break;
                case EAnomalyWorkType.Repression: table = repressionProbs; break;
                default:
                    ratesByLevel = null;
                    return false;
            }

            ratesByLevel = new float[5];
            if (table == null || table.Count == 0)
            {
                for (int i = 0; i < 5; i++)
                {
                    ratesByLevel[i] = 0.5f;
                }
            }
            else
            {
                float fallback = table[table.Count - 1];
                for (int i = 0; i < 5; i++)
                {
                    ratesByLevel[i] = i < table.Count ? table[i] : fallback;
                }
            }

            return true;
        }

        public override bool TryGetWorkDamageInfo(out DamageDef damageDef, out FloatRange damageRange)
        {
            if (workDamageDef != null && workDamageRange.max > 0)
            {
                damageDef = workDamageDef;
                damageRange = new FloatRange(workDamageRange.min, workDamageRange.max);
                return true;
            }

            damageDef = null;
            damageRange = FloatRange.Zero;
            return false;
        }
    }
}
