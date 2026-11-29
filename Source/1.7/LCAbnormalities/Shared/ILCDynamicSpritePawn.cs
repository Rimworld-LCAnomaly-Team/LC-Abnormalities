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
    /// <summary>支持按战斗或收容状态动态切换身体贴图与尺寸的异想体接口。</summary>
    public interface ILCDynamicSpritePawn
    {
        string CurrentBodyTexPath { get; }
        Vector2 CurrentBodyDrawSize { get; }
        bool ShouldFlipWest { get; }
    }
}
