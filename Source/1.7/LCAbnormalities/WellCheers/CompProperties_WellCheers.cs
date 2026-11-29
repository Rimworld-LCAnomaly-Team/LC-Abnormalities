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
    public class CompProperties_WellCheers : CompProperties_LCAbnormality
    {
        /// <summary>右键直接饮用汽水的独立冷却时长（Tick，默认 15000 = 6 游戏小时）。</summary>
        public int directDrinkCooldownTicks = 15000;

        /// <summary>右键直接饮用汽水的交互持续时长（Tick）。</summary>
        public int directDrinkDurationTicks = 150;

        /// <summary>未启用四维属性的普通殖民者直接饮用时的基础成功率。</summary>
        public float directDrinkBaseSuccessChance = 0.82f;

        public CompProperties_WellCheers()
        {
            compClass = typeof(CompWellCheers);
        }
    }
}
