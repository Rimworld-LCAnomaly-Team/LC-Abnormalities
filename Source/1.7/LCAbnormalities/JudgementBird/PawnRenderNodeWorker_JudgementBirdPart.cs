using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟分段骨骼渲染节点工作者：同步左右镜像偏移、枢轴、旋转及 BigChoo 大天平显隐切换。</summary>
    public class PawnRenderNodeWorker_JudgementBirdPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_JudgementBirdPart partProps = (node as PawnRenderNode_JudgementBirdPart)?.PartProps;
            if (partProps != null)
            {
                bool showBigScale = !parms.Portrait && (parms.pawn as LC_JudgementBirdPawn)?.IsBigScaleVisible == true;
                if (partProps.onlyDuringBigScale && !showBigScale)
                {
                    return false;
                }

                if (partProps.hideDuringBigScale && showBigScale)
                {
                    return false;
                }
            }

            return true;
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_JudgementBirdPart jbNode = node as PawnRenderNode_JudgementBirdPart;
            if (jbNode != null && jbNode.ShouldUseLeftFacing(parms))
            {
                Graphic leftGraphic = jbNode.GraphicLeftFor(parms.pawn);
                if (leftGraphic != null)
                {
                    PawnDrawParms leftParms = parms;
                    leftParms.facing = Rot4.South;
                    Material leftMat = leftGraphic.NodeGetMat(leftParms);
                    if (leftMat != null && !parms.Portrait && parms.flags.FlagSet(PawnRenderFlags.Invisible))
                    {
                        leftMat = InvisibilityMatPool.GetInvisibleMat(leftMat);
                    }
                    if (leftMat != null)
                    {
                        return leftMat;
                    }
                }
            }

            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            Vector3 offset = base.OffsetFor(node, parms, out pivot);
            PawnRenderNode_JudgementBirdPart jbNode = node as PawnRenderNode_JudgementBirdPart;
            if (jbNode != null && jbNode.ShouldUseLeftFacing(parms))
            {
                offset.x = -offset.x;
                pivot.x = -pivot.x;
            }

            return offset;
        }

        public override Quaternion RotationFor(PawnRenderNode node, PawnDrawParms parms)
        {
            float angle = node.DebugAngleOffset;
            if (node.Props.drawData != null)
            {
                angle += node.Props.drawData.RotationOffsetForRot(parms.facing);
            }

            if (!parms.flags.FlagSet(PawnRenderFlags.Portrait) && node.TryGetAnimationRotation(parms, out float animRot))
            {
                angle += animRot;
            }

            PawnRenderNode_JudgementBirdPart jbNode = node as PawnRenderNode_JudgementBirdPart;
            if (jbNode != null && jbNode.ShouldUseLeftFacing(parms))
            {
                angle = -angle;
            }

            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_JudgementBirdPart partProps = (node as PawnRenderNode_JudgementBirdPart)?.PartProps;
            if (partProps != null && partProps.isRoot)
            {
                float targetScale = (parms.Portrait && partProps.portraitScale > 0f)
                    ? partProps.portraitScale
                    : partProps.formScale;
                if (!Mathf.Approximately(targetScale, 1f))
                {
                    scale.x *= targetScale;
                    scale.z *= targetScale;
                }
            }

            return scale;
        }
    }
}
