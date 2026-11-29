using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class PawnRenderNodeWorker_WarmHeartedWoodsmanPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms)) return false;

            PawnRenderNodeProperties_WarmHeartedWoodsmanPart p = (node as PawnRenderNode_WarmHeartedWoodsmanPart)?.PartProps;
            if (p == null) return false;
            CompWarmHeartedWoodsman comp = PawnRenderNode_WarmHeartedWoodsmanPart.GetWoodsmanComp(parms.pawn);

            if (p.role == "Woodsman_Guts")
            {
                return !parms.Portrait && comp != null && comp.Escaped && comp.IsEatingHeart;
            }
            if (p.role == "Woodsman_Heart")
            {
                if (parms.Portrait) return true;
                return comp != null && (comp.HasFreshHeart || comp.Escaped || comp.IsHeartTrapArmed);
            }
            return true;
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            if (node is PawnRenderNode_WarmHeartedWoodsmanPart wNode && wNode.PartProps != null)
            {
                Graphic g = wNode.GetCachedGraphic(wNode.PartProps.texPath);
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
            PawnRenderNodeProperties_WarmHeartedWoodsmanPart p = (node as PawnRenderNode_WarmHeartedWoodsmanPart)?.PartProps;
            if (p == null) return offset;

            if (p.IsGroupRoot && !parms.Portrait && PawnRenderNode_WarmHeartedWoodsmanPart.IsHeldOnPlatform(parms.pawn))
            {
                offset += p.containedOffset;
            }
            else if (PawnRenderNode_WarmHeartedWoodsmanPart.ShouldFlipHorizontal(parms))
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
            if (PawnRenderNode_WarmHeartedWoodsmanPart.ShouldFlipHorizontal(parms))
            {
                angle = -angle;
            }
            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_WarmHeartedWoodsmanPart p = (node as PawnRenderNode_WarmHeartedWoodsmanPart)?.PartProps;
            if (p != null && p.IsGroupRoot)
            {
                CompWarmHeartedWoodsman comp = PawnRenderNode_WarmHeartedWoodsmanPart.GetWoodsmanComp(parms.pawn);
                float target;
                if (parms.Portrait) target = p.portraitScale;
                else if (!PawnRenderNode_WarmHeartedWoodsmanPart.IsHeldOnPlatform(parms.pawn) && comp != null && comp.Escaped) target = p.breachedScale;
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
