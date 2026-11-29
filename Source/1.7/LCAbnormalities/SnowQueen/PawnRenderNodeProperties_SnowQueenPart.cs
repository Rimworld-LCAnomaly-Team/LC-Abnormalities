using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// F-01-37 冰雪女皇多部件 Spine 骨骼渲染节点属性。
    /// </summary>
    public class PawnRenderNodeProperties_SnowQueenPart : PawnRenderNodeProperties
    {
        public bool isRoot;
        public bool isEmptyPivot;
        public float formScale = 2.15f;

        public bool NoGraphic => isRoot || isEmptyPivot;

        public PawnRenderNodeProperties_SnowQueenPart()
        {
            nodeClass = typeof(PawnRenderNode_SnowQueenPart);
            workerClass = typeof(PawnRenderNodeWorker_SnowQueenPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (NoGraphic)
            {
                useGraphic = false;
            }
        }
    }
}
