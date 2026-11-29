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
    /// <summary>支持动态贴图切换的异想体渲染节点属性。</summary>
    public class PawnRenderNodeProperties_DynamicEntity : PawnRenderNodeProperties
    {
        public Vector2 baseDrawSize = new Vector2(1.5f, 1.5f);
        public bool flipWest = true;
        public List<string> alternateTexPaths;

        public PawnRenderNodeProperties_DynamicEntity()
        {
            nodeClass = typeof(PawnRenderNode_DynamicEntity);
            workerClass = typeof(PawnRenderNodeWorker_DynamicEntity);
            drawSize = Vector2.one;
            pawnType = RenderNodePawnType.Any;
        }
    }
}
