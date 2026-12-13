using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>在原始骨架坐标内绘制裁剪贴图。支持独立左向贴图、整套动作镜像和固定正面。</summary>
    public abstract class PawnRenderNode_CroppedPart : PawnRenderNode
    {
        private readonly AbnormalityPartMesh normal;
        private readonly AbnormalityPartMesh left;
        private readonly bool mirror;

        // 朝南、朝北或在收容室里也能左右转身。原版只按 Rot4 等参数刷新网格，
        // 动态材质却会逐帧更新。由同一套骨架的根节点检查一次实际的左右状态。
        private PawnRenderNode_CroppedPart directionSource;
        private Rot4 lastFacing;
        private bool wasLeft;

        protected PawnRenderNode_CroppedPart(Pawn pawn, PawnRenderNodeProperties props,
            PawnRenderTree tree, string leftPath = null, bool mirror = false)
            : base(pawn, props, tree)
        {
            normal = AbnormalityPartMesh.Bind(meshSet, props.texPath);
            left = AbnormalityPartMesh.Bind(meshSet, leftPath);
            this.mirror = mirror;
        }

        public virtual bool ShouldUseLeftFacing(PawnDrawParms parms) => false;

        private bool UseLeft(PawnDrawParms parms) => mirror ? FlipGraphic(parms) : ShouldUseLeftFacing(parms);

        public override bool RecacheRequested
        {
            get
            {
                if (base.RecacheRequested) return true;
                if (directionSource == null) return false;

                PawnDrawParms parms = new PawnDrawParms { pawn = tree.pawn, facing = lastFacing };
                return wasLeft != directionSource.UseLeft(parms);
            }
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            if (meshSet == null) return null;
            bool useLeft = false;
            if (left != null || mirror)
            {
                useLeft = UseLeft(parms);
                var root = this;
                while (root.parent is PawnRenderNode_CroppedPart ancestor)
                    root = ancestor;

                root.directionSource = parms.Portrait ? null : this;
                root.wasLeft = useLeft;
                root.lastFacing = parms.facing;
            }

            var region = useLeft && left != null ? left : normal;
            if (region != null) return region.Select(mirror && useLeft);
            Mesh original = meshSet.MeshAt(Rot4.South);
            return mirror && useLeft ? MeshPool.GridPlaneFlip(original) : original;
        }
    }
}
