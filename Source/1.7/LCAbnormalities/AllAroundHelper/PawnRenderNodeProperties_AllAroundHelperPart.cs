using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>小帮手多部件骨骼渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_AllAroundHelperPart : PawnRenderNodeProperties
    {
        public AllAroundHelperRenderRole role = AllAroundHelperRenderRole.Body;
        public float formScale = 1.95f;
        public float containedScale = 1.75f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;
        public List<string> alternateTexPaths;

        public bool IsGroupRoot => role == AllAroundHelperRenderRole.Root;

        public PawnRenderNodeProperties_AllAroundHelperPart()
        {
            nodeClass = typeof(PawnRenderNode_AllAroundHelperPart);
            workerClass = typeof(PawnRenderNodeWorker_AllAroundHelperPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsGroupRoot)
            {
                useGraphic = false;
            }
        }
    }
}
