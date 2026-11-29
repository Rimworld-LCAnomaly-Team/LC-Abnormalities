using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟分段骨骼渲染节点属性（对应脑叶公司 Spine 긴새.json.txt 骨骼层级）。</summary>
    public class PawnRenderNodeProperties_JudgementBirdPart : PawnRenderNodeProperties
    {
        public bool isRoot = false;
        public float formScale = 3.40f;
        public float portraitScale = -1f;
        public string texPathLeft;
        public bool onlyDuringBigScale = false;
        public bool hideDuringBigScale = false;

        public PawnRenderNodeProperties_JudgementBirdPart()
        {
            nodeClass = typeof(PawnRenderNode_JudgementBirdPart);
            workerClass = typeof(PawnRenderNodeWorker_JudgementBirdPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (isRoot)
            {
                useGraphic = false;
            }
        }
    }
}
