using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>亡蝶葬仪多部件骨骼渲染节点属性。</summary>
    public class PawnRenderNodeProperties_FuneralPart : PawnRenderNodeProperties
    {
        public FuneralRenderRole role = FuneralRenderRole.FrontPart;
        public float formScale = 2.35f;
        public float portraitScale = -1f;
        public bool flipOnWest = true;
        public string texPathLeft;

        public bool IsRigRoot =>
            role == FuneralRenderRole.FrontRoot
            || role == FuneralRenderRole.SideRoot
            || role == FuneralRenderRole.OpenRoot;

        public PawnRenderNodeProperties_FuneralPart()
        {
            nodeClass = typeof(PawnRenderNode_FuneralPart);
            workerClass = typeof(PawnRenderNodeWorker_FuneralPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsRigRoot)
            {
                useGraphic = false;
            }
        }
    }
}
