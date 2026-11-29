using System.Collections.Generic;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>允许通过静态路由器接收宿主造成有效伤害事件的状态接口。</summary>
    public interface ILCPawnCombatDamageListener
    {
        void OnDealtDamage(Pawn attacker, Thing target, DamageInfo dinfo, float dealt);
    }
}
