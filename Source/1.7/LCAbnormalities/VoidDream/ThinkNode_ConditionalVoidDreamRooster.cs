using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.VoidDream
{
    /// <summary>行为树条件节点：仅当虚空之梦已变身为公鸡且未处于变身/啼鸣僵直时，才主动近战索敌追击。</summary>
    public class ThinkNode_ConditionalVoidDreamRooster : ThinkNode_Conditional
    {
        protected override bool Satisfied(Pawn pawn)
        {
            CompVoidDream comp = (pawn as LC_VoidDreamPawn)?.DreamComp ?? pawn?.TryGetComp<CompVoidDream>();
            return comp != null && comp.Escaped && comp.IsRoosterForm && !comp.IsTransforming && !comp.IsCrowing;
        }
    }
}
