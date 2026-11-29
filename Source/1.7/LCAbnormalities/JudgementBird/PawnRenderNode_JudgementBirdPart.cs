using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟分段骨骼渲染节点：提供 1x1 单位网格、精确枢轴对齐与独立左向贴图预加载。</summary>
    public class PawnRenderNode_JudgementBirdPart : PawnRenderNode
    {
        private Graphic cachedGraphic;
        private Graphic cachedGraphicLeft;

        public PawnRenderNodeProperties_JudgementBirdPart PartProps => Props as PawnRenderNodeProperties_JudgementBirdPart;

        public PawnRenderNode_JudgementBirdPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            if (parms.Portrait)
            {
                return false;
            }

            if (parms.pawn is LC_JudgementBirdPawn jb)
            {
                return jb.IsFacingLeft;
            }

            return parms.facing == Rot4.West;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            return meshSet?.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && (PartProps.isRoot || !PartProps.useGraphic))
            {
                return null;
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GraphicLeftFor(Pawn pawn)
        {
            PawnRenderNodeProperties_JudgementBirdPart partProps = PartProps;
            if (partProps == null || partProps.isRoot || !partProps.useGraphic || partProps.texPathLeft.NullOrEmpty())
            {
                return null;
            }

            if (cachedGraphicLeft != null)
            {
                return cachedGraphicLeft;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            cachedGraphicLeft = GraphicDatabase.Get<Graphic_Single>(partProps.texPathLeft, ShaderDatabase.Cutout, Vector2.one, Color.white);
            return cachedGraphicLeft;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_JudgementBirdPart partProps = PartProps;
            if (partProps == null || partProps.isRoot || !partProps.useGraphic || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            if (cachedGraphic != null)
            {
                return cachedGraphic;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            cachedGraphic = GraphicDatabase.Get<Graphic_Single>(partProps.texPath, ShaderDatabase.Cutout, Vector2.one, Color.white);
            return cachedGraphic;
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            Graphic right = GraphicFor(pawn);
            if (right != null)
            {
                yield return right;
            }

            Graphic left = GraphicLeftFor(pawn);
            if (left != null)
            {
                yield return left;
            }
        }
    }
}
