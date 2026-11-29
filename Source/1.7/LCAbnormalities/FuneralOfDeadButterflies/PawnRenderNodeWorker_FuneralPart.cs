using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>亡蝶葬仪渲染节点工作者：执行形态门控、左向贴图/枢轴/旋转镜像与根缩放。</summary>
    public class PawnRenderNodeWorker_FuneralPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_FuneralPart partProps = (node as PawnRenderNode_FuneralPart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_FuneralPart);
            if (partProps == null)
            {
                return false;
            }

            CompFuneralOfDeadButterflies comp = (parms.pawn as LC_FuneralOfDeadButterfliesPawn)?.FuneralComp
                ?? parms.pawn?.TryGetComp<CompFuneralOfDeadButterflies>();

            bool useFront = parms.Portrait || comp == null || !comp.Escaped;
            bool useOpen = !useFront && comp.IsCoffinOpen;
            bool useSide = !useFront && !useOpen;
            bool isAttacking = useSide && comp.IsPlayingAttackAnim;

            switch (partProps.role)
            {
                case FuneralRenderRole.FrontRoot:
                case FuneralRenderRole.FrontPart:
                    return useFront;

                case FuneralRenderRole.SideRoot:
                case FuneralRenderRole.SidePart:
                    return useSide;

                case FuneralRenderRole.SideArmRest:
                    return useSide && !isAttacking;

                case FuneralRenderRole.SideArmGun:
                    return useSide && isAttacking;

                case FuneralRenderRole.OpenRoot:
                case FuneralRenderRole.OpenPart:
                    return useOpen;

                default:
                    return false;
            }
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_FuneralPart fNode = node as PawnRenderNode_FuneralPart;
            if (fNode != null && fNode.ShouldUseLeftFacing(parms))
            {
                Graphic leftGraphic = fNode.GraphicLeftFor(parms.pawn);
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
            PawnRenderNode_FuneralPart fNode = node as PawnRenderNode_FuneralPart;
            if (fNode != null && fNode.ShouldUseLeftFacing(parms))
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
            if (!parms.flags.FlagSet(PawnRenderFlags.Portrait) && node.TryGetAnimationRotation(parms, out float animAngle))
            {
                angle += animAngle;
            }
            PawnRenderNode_FuneralPart fNode = node as PawnRenderNode_FuneralPart;
            if (fNode != null && fNode.ShouldUseLeftFacing(parms))
            {
                angle = -angle;
            }
            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_FuneralPart partProps = (node as PawnRenderNode_FuneralPart)?.PartProps;
            if (partProps != null && partProps.IsRigRoot)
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
