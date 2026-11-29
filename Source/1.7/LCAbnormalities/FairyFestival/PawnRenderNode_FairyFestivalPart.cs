using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// 精灵盛宴 Spine 3.6 实时蒙皮渲染节点：
    /// 持有独立的四批次 Live 网格实例（与全局静态 Portrait 烘焙实例严格隔离）。
    /// </summary>
    public class PawnRenderNode_FairyFestivalPart : PawnRenderNode
    {
        private FairySpineBatchRenderer liveRenderer;

        public PawnRenderNodeProperties_FairyFestivalPart PartProps => Props as PawnRenderNodeProperties_FairyFestivalPart;

        public PawnRenderNode_FairyFestivalPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public override Mesh GetMesh(PawnDrawParms parms) => null;

        public override GraphicMeshSet MeshSetFor(Pawn pawn) => null;

        public override Graphic GraphicFor(Pawn pawn) => null;

        public FairySpineBatchRenderer GetOrCreateLiveRenderer()
        {
            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            if (liveRenderer != null)
            {
                return FairySpineAssets.EnsureMaterialsInitialized() ? liveRenderer : null;
            }

            FairySpineData data = FairySpineAssets.Data;
            if (data == null || !FairySpineAssets.EnsureMaterialsInitialized())
            {
                return null;
            }

            liveRenderer = new FairySpineBatchRenderer(data);
            return liveRenderer;
        }
    }
}
