using System.Collections.Generic;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>允许收容于平台内的异想体组件接收同地图其他异想体出逃事件。</summary>
    public interface ILCMapAbnormalityEscapeListener
    {
        void NotifyOtherAbnormalityEscaped(CompAbnormality escapedComp);
    }
}
