using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class PawnRenderNodeWorker_ScarecrowPart : PawnRenderNodeWorker
    {
        // 贴图以装配前的位置保存。头像不播放动画，用收容待机首帧把帽子和双臂装回原位。
        private static KeyframeAnimationPart PortraitPart(PawnRenderNode node)
        {
            var parts = ScarecrowDefOf.Scarecrow_Contained_Idle?.keyframeParts;
            return node.Props.tagDef != null && parts != null && parts.TryGetValue(node.Props.tagDef, out var part)
                && part.keyframes?.Count > 0 ? part : null;
        }

        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms)) return false;

            PawnRenderNodeProperties_ScarecrowPart p = (node as PawnRenderNode_ScarecrowPart)?.PartProps;
            if (p == null) return false;
            CompScarecrowSearchingForWisdom comp = PawnRenderNode_ScarecrowPart.GetScarecrowComp(parms.pawn);

            if (p.role == "Scarecrow_Hat")
            {
                if (parms.Portrait || PawnRenderNode_ScarecrowPart.IsHeldOnPlatform(parms.pawn)) return true;
                return comp == null || !comp.Escaped;
            }
            if (p.role == "Scarecrow_Tongue")
            {
                return !parms.Portrait && comp != null && comp.Escaped && comp.IsDrainingBrain;
            }
            return true;
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            if (node is PawnRenderNode_ScarecrowPart sNode && sNode.PartProps != null)
            {
                Graphic g = sNode.GetCachedGraphic(sNode.PartProps.texPath);
                if (g != null)
                {
                    PawnDrawParms matParms = parms;
                    matParms.facing = Rot4.South;
                    Material mat = g.NodeGetMat(matParms);
                    if (mat != null && !parms.Portrait && parms.flags.FlagSet(PawnRenderFlags.Invisible))
                    {
                        mat = InvisibilityMatPool.GetInvisibleMat(mat);
                    }
                    if (mat != null) return mat;
                }
            }
            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            Vector3 offset = base.OffsetFor(node, parms, out pivot);
            PawnRenderNodeProperties_ScarecrowPart p = (node as PawnRenderNode_ScarecrowPart)?.PartProps;
            if (p == null) return offset;

            if (parms.Portrait && PortraitPart(node) is { } pose)
            {
                pivot = (pose.pivot - DrawData.PivotCenter).ToVector3();
                return offset + pose.keyframes[0].offset;
            }
            if (p.IsGroupRoot && !parms.Portrait && PawnRenderNode_ScarecrowPart.IsHeldOnPlatform(parms.pawn))
            {
                offset += p.containedOffset;
            }
            else if (PawnRenderNode_ScarecrowPart.ShouldFlipHorizontal(parms))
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
            if (parms.Portrait)
            {
                angle += PortraitPart(node)?.keyframes[0].angle ?? 0f;
            }
            else if (node.TryGetAnimationRotation(parms, out float animRot))
            {
                angle += animRot;
            }
            if (PawnRenderNode_ScarecrowPart.ShouldFlipHorizontal(parms))
            {
                angle = -angle;
            }
            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_ScarecrowPart p = (node as PawnRenderNode_ScarecrowPart)?.PartProps;
            if (p != null && p.IsGroupRoot)
            {
                CompScarecrowSearchingForWisdom comp = PawnRenderNode_ScarecrowPart.GetScarecrowComp(parms.pawn);
                float target;
                if (parms.Portrait) target = p.portraitScale;
                else if (!PawnRenderNode_ScarecrowPart.IsHeldOnPlatform(parms.pawn) && comp != null && comp.Escaped) target = p.breachedScale;
                else target = p.containedScale;

                if (!Mathf.Approximately(target, 1f))
                {
                    scale.x *= target;
                    scale.z *= target;
                }
            }
            return scale;
        }
    }
}
