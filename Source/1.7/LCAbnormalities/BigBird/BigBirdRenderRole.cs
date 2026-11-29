using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟分段骨骼渲染节点角色分类（严格对应解包 BigBird.fbx 骨骼层级）。</summary>
    public enum BigBirdRenderRole
    {
        Root,
        Body,
        EyePupils,
        Eyelids,
        MouthInterior,
        UpperBeak,
        LowerBeak,
        BackThigh,
        BackShinFoot,
        FrontThigh,
        FrontShinFoot,
        UpperArm,
        ForearmHand,
        Lantern,
        LanternFlame
    }
}
