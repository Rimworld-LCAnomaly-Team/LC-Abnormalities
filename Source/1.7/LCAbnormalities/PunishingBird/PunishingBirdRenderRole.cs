using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>惩戒鸟分段骨骼渲染节点角色分类，用于控制收容栖木、振翅、表情切换与暴怒巨口显隐。</summary>
    public enum PunishingBirdRenderRole
    {
        PerchRoot,
        PerchTrunk,
        PerchChain,
        PerchChainBack,
        PerchBlade,
        BirdRoot,
        BirdBody,
        BirdFeet,
        BirdFoldedWing,
        BirdFace,
        BirdFlyWingFront,
        BirdFlyWingBack,
        JawRoot,
        JawPart
    }
}
