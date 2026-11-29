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
    /// <summary>配置死亡演出销毁后应生成的异想体蛋定义与血污特效。</summary>
    public class EggReturnExtension : DefModExtension
    {
        public ThingDef eggDef;
        public float burstScale = 1.6f;
        public bool spawnFilth = true;
    }
}
