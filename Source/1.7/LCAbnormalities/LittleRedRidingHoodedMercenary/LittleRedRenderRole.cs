using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>小红帽雇佣兵分段骨骼渲染节点角色分类（严格对应解包 RedHood / skeleton #223196.txt 骨骼层级）。</summary>
    public enum LittleRedRenderRole
    {
        Root,
        Pelvis,
        Limb,
        Torso,
        Cape,
        Head,
        HoodShadow,
        Gun,
        Sickle
    }
}
