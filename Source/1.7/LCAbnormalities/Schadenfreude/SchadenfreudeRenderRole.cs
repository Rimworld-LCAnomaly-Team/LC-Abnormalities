using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>O-05-76 幸灾乐祸分段骨骼渲染节点角色分类（对应解包 LookAtMe.txt 与 LookAtMe.png）。</summary>
    public enum SchadenfreudeRenderRole
    {
        Root,
        BodyBox,
        BodyMeat,
        BodyVeins,
        Eye,
        KeyholeMask,
        LensBig,
        LensSmall,
        BackLegLeftUpper,
        BackLegLeftLower,
        BackLegRightUpper,
        BackLegRightLower,
        FrontLegLeftUpper,
        FrontLegLeftLower,
        FrontLegRightUpper,
        FrontLegRightLower,
        SawArmLeft,
        SawBladeLeft,
        SawArmRight,
        SawBladeRight
    }
}
