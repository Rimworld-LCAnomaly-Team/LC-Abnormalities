using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>惩戒鸟多部件渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_PunishingBirdPart : PawnRenderNodeProperties
    {
        public PunishingBirdRenderRole role = PunishingBirdRenderRole.BirdBody;
        public float formScale = 1f;
        public float containedScale = 1f;
        public Vector3 containedOffset = Vector3.zero;
        public bool flipOnWest = true;
        public bool useTransparentShader = false;
        public string texPathLeft;
        public List<string> alternateTexPaths;
        public List<string> alternateTexPathsLeft;

        public bool IsGroupRoot =>
            role == PunishingBirdRenderRole.PerchRoot
            || role == PunishingBirdRenderRole.BirdRoot
            || role == PunishingBirdRenderRole.JawRoot;

        public PawnRenderNodeProperties_PunishingBirdPart()
        {
            nodeClass = typeof(PawnRenderNode_PunishingBirdPart);
            workerClass = typeof(PawnRenderNodeWorker_PunishingBirdPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            // PawnRenderNode.AppendRequests skips children if useGraphic is true without any emitted request.
            if (IsGroupRoot)
            {
                useGraphic = false;
            }
        }
    }
}
