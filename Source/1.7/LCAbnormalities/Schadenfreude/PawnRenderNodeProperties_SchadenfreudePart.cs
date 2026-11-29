using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>幸灾乐祸多部件骨骼渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_SchadenfreudePart : PawnRenderNodeProperties
    {
        public SchadenfreudeRenderRole role = SchadenfreudeRenderRole.BodyBox;
        public float activeScale = 3.35f;
        public float boxScale = 3.20f;
        public float containedScale = 3.20f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;
        public List<string> alternateTexPaths;

        public bool IsGroupRoot => role == SchadenfreudeRenderRole.Root;

        public PawnRenderNodeProperties_SchadenfreudePart()
        {
            nodeClass = typeof(PawnRenderNode_SchadenfreudePart);
            workerClass = typeof(PawnRenderNodeWorker_SchadenfreudePart);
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
