using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>亡蝶葬仪多部件骨骼渲染节点：支持正面收容态、侧面移动/攻击态、开棺爆发态及独立左向贴图。</summary>
    public class PawnRenderNode_FuneralPart : PawnRenderNode
    {
        private Graphic cachedGraphic;
        private Graphic cachedGraphicLeft;

        public PawnRenderNodeProperties_FuneralPart PartProps => Props as PawnRenderNodeProperties_FuneralPart;

        public PawnRenderNode_FuneralPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_FuneralPart partProps = PartProps;
            if (partProps == null || !partProps.flipOnWest)
            {
                return false;
            }

            if (parms.Portrait)
            {
                return false;
            }

            if (parms.pawn is LC_FuneralOfDeadButterfliesPawn fp && fp.FuneralComp?.Escaped == true)
            {
                return fp.IsFacingLeft;
            }

            return parms.facing == Rot4.West;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            return meshSet?.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && PartProps.IsRigRoot)
            {
                return null;
            }

            if (Props.overrideMeshSize.HasValue)
            {
                return base.MeshSetFor(pawn);
            }

            // 1x1 单位网格，使所有 UV 枢轴 (u-0.5, v-0.5) 与关键帧旋转/缩放严丝合缝
            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GraphicLeftFor(Pawn pawn)
        {
            PawnRenderNodeProperties_FuneralPart partProps = PartProps;
            if (partProps == null || partProps.IsRigRoot || partProps.texPathLeft.NullOrEmpty())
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
            PawnRenderNodeProperties_FuneralPart partProps = PartProps;
            if (partProps == null || partProps.IsRigRoot || partProps.texPath.NullOrEmpty())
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
            Graphic g = GraphicFor(pawn);
            if (g != null)
            {
                yield return g;
            }

            Graphic left = GraphicLeftFor(pawn);
            if (left != null)
            {
                yield return left;
            }
        }
    }
}
