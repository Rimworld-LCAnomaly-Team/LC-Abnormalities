using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>魔弹射手分段骨骼渲染节点属性定义（对应脑叶公司 Spine matan.txt 骨骼层级）。</summary>
    public class PawnRenderNodeProperties_DerFreischutzPart : PawnRenderNodeProperties
    {
        public bool isRoot = false;
        public float formScale = 2.75f;
        public float portraitScale = -1f;
        public string texPathLeft;

        public PawnRenderNodeProperties_DerFreischutzPart()
        {
            nodeClass = typeof(PawnRenderNode_DerFreischutzPart);
            workerClass = typeof(PawnRenderNodeWorker_DerFreischutzPart);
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
