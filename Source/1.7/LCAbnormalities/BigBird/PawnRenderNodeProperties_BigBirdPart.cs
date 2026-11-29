using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟多部件渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_BigBirdPart : PawnRenderNodeProperties
    {
        public BigBirdRenderRole role = BigBirdRenderRole.Body;
        public float formScale = 1f;
        public float containedScale = 1f;
        public float portraitScale = -1f;
        public Vector3 containedOffset = Vector3.zero;
        public bool flipOnWest = true;
        public bool useTransparentShader = false;
        public bool useGlowShader = false;
        public string texPathLeft;
        public List<string> alternateTexPaths;
        public List<string> alternateTexPathsLeft;

        public bool IsGroupRoot => role == BigBirdRenderRole.Root;

        public PawnRenderNodeProperties_BigBirdPart()
        {
            nodeClass = typeof(PawnRenderNode_BigBirdPart);
            workerClass = typeof(PawnRenderNodeWorker_BigBirdPart);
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
