using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>韦尔奇乐牌汽水口味/颜色状态：本能→樱桃红，洞察→深海蓝，沟通/压迫→暮紫。</summary>
    public enum WellCheersFlavor
    {
        Purple = 0,
        Red = 1,
        Blue = 2
    }
}
