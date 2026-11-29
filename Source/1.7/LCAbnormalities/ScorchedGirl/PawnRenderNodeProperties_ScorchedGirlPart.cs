using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>焦化少女分段骨骼渲染节点属性定义（支持蜡笔沸腾帧、攻防眼部切换与动态火苗缩放）。</summary>
    public class PawnRenderNodeProperties_ScorchedGirlPart : PawnRenderNodeProperties
    {
        public ScorchedGirlRenderRole role = ScorchedGirlRenderRole.StaticPart;
        public float formScale = 1f;
        public bool useTransparentShader = false;
        public bool flipOnWest = true;
        public string texPathLeft;
        public List<string> frameTexPaths;
        public List<string> frameTexPathsLeft;
        public string closingEyeTexPath;
        public string closingEyeTexPathLeft;
        public string attackEyeTexPath;
        public string attackEyeTexPathLeft;
        public int boilFrameTicks = 7;
        public Vector2 flamePivotUV = new Vector2(0.320f, 0.524f);

        public bool IsContainerOnly =>
            role == ScorchedGirlRenderRole.Root || role == ScorchedGirlRenderRole.GroupRoot;

        public PawnRenderNodeProperties_ScorchedGirlPart()
        {
            nodeClass = typeof(PawnRenderNode_ScorchedGirlPart);
            workerClass = typeof(PawnRenderNodeWorker_ScorchedGirlPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsContainerOnly)
            {
                useGraphic = false;
            }
        }
    }
}
