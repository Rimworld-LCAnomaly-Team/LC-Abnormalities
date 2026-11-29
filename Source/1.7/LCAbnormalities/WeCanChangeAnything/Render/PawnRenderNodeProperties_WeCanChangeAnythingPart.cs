using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WeCanChangeAnything
{
    /// <summary>我们可以改变一切多部件骨骼渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_WeCanChangeAnythingPart : PawnRenderNodeProperties
    {
        public WeCanChangeAnythingRenderRole role = WeCanChangeAnythingRenderRole.Body;
        public float formScale = 2.50f;
        public float containedScale = 2.50f;
        public float portraitScale = -1f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;

        public bool IsGroupRoot => role == WeCanChangeAnythingRenderRole.Root;

        public bool IsVirtualContainer => role == WeCanChangeAnythingRenderRole.Root || role == WeCanChangeAnythingRenderRole.Chassis;

        public PawnRenderNodeProperties_WeCanChangeAnythingPart()
        {
            nodeClass = typeof(PawnRenderNode_WeCanChangeAnythingPart);
            workerClass = typeof(PawnRenderNodeWorker_WeCanChangeAnythingPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsVirtualContainer)
            {
                useGraphic = false;
            }
        }
    }
}
