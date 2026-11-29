using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>韦尔奇乐牌汽水多部件渲染节点属性，支持口味贴图动态切换与统一比例缩放。</summary>
    public class PawnRenderNodeProperties_WellCheersPart : PawnRenderNodeProperties
    {
        public WellCheersPartRole role = WellCheersPartRole.StaticPart;
        public float formScale = 1f;
        public string texPathPurple;
        public string texPathRed;
        public string texPathBlue;

        public PawnRenderNodeProperties_WellCheersPart()
        {
            nodeClass = typeof(PawnRenderNode_WellCheersPart);
            workerClass = typeof(PawnRenderNodeWorker_WellCheersPart);
            pawnType = RenderNodePawnType.Any;
            drawSize = Vector2.one;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (role == WellCheersPartRole.Root)
            {
                useGraphic = false;
            }
        }
    }
}
