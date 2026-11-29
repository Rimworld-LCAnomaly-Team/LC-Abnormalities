using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 冰雪女皇 Spine 渲染节点工作者：固定南向贴图采样并仅对根节点施加整体形态缩放。
    /// </summary>
    public class PawnRenderNodeWorker_SnowQueenPart : PawnRenderNodeWorker
    {
        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_SnowQueenPart partProps = (node as PawnRenderNode_SnowQueenPart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_SnowQueenPart);
            if (partProps != null && partProps.isRoot && !Mathf.Approximately(partProps.formScale, 1f))
            {
                scale.x *= partProps.formScale;
                scale.z *= partProps.formScale;
            }

            return scale;
        }
    }
}
