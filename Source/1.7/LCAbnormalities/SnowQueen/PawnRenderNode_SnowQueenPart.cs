using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 冰雪女皇 Spine 部件渲染节点：使用 1x1 标准化单位网格确保烘焙 UV 枢轴与关键帧旋转严格对齐。
    /// </summary>
    public class PawnRenderNode_SnowQueenPart : PawnRenderNode
    {
        private Graphic cachedGraphic;

        public PawnRenderNodeProperties_SnowQueenPart PartProps => Props as PawnRenderNodeProperties_SnowQueenPart;

        public PawnRenderNode_SnowQueenPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            return meshSet?.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && PartProps.NoGraphic)
            {
                return null;
            }

            if (Props.overrideMeshSize.HasValue)
            {
                return base.MeshSetFor(pawn);
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_SnowQueenPart partProps = PartProps;
            if (partProps == null || partProps.NoGraphic || partProps.texPath.NullOrEmpty())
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

            // 采用 Transparent 着色器以保留冰晶发梢与霜衣半透明边缘的抗锯齿过渡
            cachedGraphic = GraphicDatabase.Get<Graphic_Single>(
                partProps.texPath,
                ShaderDatabase.Transparent,
                Vector2.one,
                Color.white);
            return cachedGraphic;
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            Graphic g = GraphicFor(pawn);
            if (g != null)
            {
                yield return g;
            }
        }
    }
}
