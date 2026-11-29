using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空之梦多部件渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_VoidDreamPart : PawnRenderNodeProperties
    {
        public VoidDreamRenderRole role = VoidDreamRenderRole.SheepBody;
        public float formScale = 1f;
        public float containedScale = 1f;
        public Vector3 containedOffset = Vector3.zero;
        public bool flipOnWest = true;
        public bool useTransparentShader = false;
        public string texPathLeft;
        public List<string> alternateTexPaths;
        public List<string> alternateTexPathsLeft;

        public bool IsGroupRoot =>
            role == VoidDreamRenderRole.SheepRoot
            || role == VoidDreamRenderRole.RoosterRoot;

        public bool IsSheepPart =>
            role >= VoidDreamRenderRole.SheepRoot && role <= VoidDreamRenderRole.SheepZ2;

        public bool IsRoosterPart =>
            role >= VoidDreamRenderRole.RoosterRoot && role <= VoidDreamRenderRole.RoosterLowerBeak;

        public PawnRenderNodeProperties_VoidDreamPart()
        {
            nodeClass = typeof(PawnRenderNode_VoidDreamPart);
            workerClass = typeof(PawnRenderNodeWorker_VoidDreamPart);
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
