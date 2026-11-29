using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>惩戒鸟多部件渲染节点工作者：处理栖木显隐、多帧振翅贴图切换、左向镜像及暴怒巨口层级缩放。</summary>
    public class PawnRenderNodeWorker_PunishingBirdPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_PunishingBirdPart partProps = (node as PawnRenderNode_PunishingBirdPart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_PunishingBirdPart);
            if (partProps == null)
            {
                return false;
            }

            bool held = !parms.Portrait && PawnRenderNode_PunishingBirdPart.IsHeldOnPlatform(parms.pawn);
            bool enraged = !parms.Portrait && PawnRenderNode_PunishingBirdPart.IsEnraged(parms.pawn);

            switch (partProps.role)
            {
                case PunishingBirdRenderRole.PerchRoot:
                case PunishingBirdRenderRole.PerchTrunk:
                case PunishingBirdRenderRole.PerchChain:
                case PunishingBirdRenderRole.PerchChainBack:
                case PunishingBirdRenderRole.PerchBlade:
                    return held;

                case PunishingBirdRenderRole.BirdFoldedWing:
                    return parms.Portrait || held;

                case PunishingBirdRenderRole.BirdFlyWingFront:
                case PunishingBirdRenderRole.BirdFlyWingBack:
                    return !parms.Portrait && !held;

                case PunishingBirdRenderRole.JawRoot:
                case PunishingBirdRenderRole.JawPart:
                    return enraged;

                case PunishingBirdRenderRole.BirdRoot:
                case PunishingBirdRenderRole.BirdBody:
                case PunishingBirdRenderRole.BirdFeet:
                case PunishingBirdRenderRole.BirdFace:
                    return true;

                default:
                    return false;
            }
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_PunishingBirdPart pbNode = node as PawnRenderNode_PunishingBirdPart;
            if (pbNode != null)
            {
                bool left = pbNode.ShouldUseLeftFacing(parms);
                string resolvedPath = pbNode.ResolveDynamicTexPath(parms, left);
                Graphic g = pbNode.GetCachedGraphic(resolvedPath);
                if (g != null)
                {
                    PawnDrawParms matParms = parms;
                    matParms.facing = Rot4.South;
                    Material mat = g.NodeGetMat(matParms);
                    if (mat != null && !parms.Portrait && parms.flags.FlagSet(PawnRenderFlags.Invisible))
                    {
                        mat = InvisibilityMatPool.GetInvisibleMat(mat);
                    }
                    if (mat != null)
                    {
                        return mat;
                    }
                }
            }

            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            Vector3 offset = base.OffsetFor(node, parms, out pivot);
            PawnRenderNode_PunishingBirdPart pbNode = node as PawnRenderNode_PunishingBirdPart;
            PawnRenderNodeProperties_PunishingBirdPart partProps = pbNode?.PartProps;

            if (partProps != null
                && partProps.role == PunishingBirdRenderRole.BirdRoot
                && !parms.Portrait
                && PawnRenderNode_PunishingBirdPart.IsHeldOnPlatform(parms.pawn))
            {
                offset += partProps.containedOffset;
            }

            if (pbNode != null && pbNode.ShouldUseLeftFacing(parms))
            {
                offset.x = -offset.x;
                pivot.x = -pivot.x;
            }

            return offset;
        }

        public override Quaternion RotationFor(PawnRenderNode node, PawnDrawParms parms)
        {
            float num = node.DebugAngleOffset;
            if (node.Props.drawData != null)
            {
                num += node.Props.drawData.RotationOffsetForRot(parms.facing);
            }
            if (!parms.flags.FlagSet(PawnRenderFlags.Portrait) && node.TryGetAnimationRotation(parms, out var offset))
            {
                num += offset;
            }

            PawnRenderNode_PunishingBirdPart pbNode = node as PawnRenderNode_PunishingBirdPart;
            if (pbNode != null && pbNode.ShouldUseLeftFacing(parms))
            {
                num = -num;
            }

            return Quaternion.AngleAxis(num, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_PunishingBirdPart partProps = (node as PawnRenderNode_PunishingBirdPart)?.PartProps;
            if (partProps != null && partProps.IsGroupRoot)
            {
                float targetScale = partProps.formScale;
                if (partProps.role == PunishingBirdRenderRole.BirdRoot
                    && !parms.Portrait
                    && PawnRenderNode_PunishingBirdPart.IsHeldOnPlatform(parms.pawn)
                    && partProps.containedScale > 0f)
                {
                    targetScale = partProps.containedScale;
                }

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
