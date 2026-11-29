using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>小红帽雇佣兵分段骨骼渲染节点属性定义。</summary>
    public class PawnRenderNodeProperties_LittleRedPart : PawnRenderNodeProperties
    {
        public LittleRedRenderRole role = LittleRedRenderRole.Limb;
        public float formScale = 2.45f;
        public float containedScale = 2.30f;
        public string texPathLeft;
        public string enragedTexPath;
        public string enragedTexPathLeft;

        public bool IsContainer => role == LittleRedRenderRole.Root || role == LittleRedRenderRole.Pelvis;

        public PawnRenderNodeProperties_LittleRedPart()
        {
            nodeClass = typeof(PawnRenderNode_LittleRedPart);
            workerClass = typeof(PawnRenderNodeWorker_LittleRedPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsContainer)
            {
                useGraphic = false;
            }
        }
    }
}
