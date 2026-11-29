using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>小红帽雇佣兵分段骨骼渲染节点工作者：驱动左右镜像、武器显隐、飞镰掷出隐藏与兜帽阴影切换。</summary>
    public class PawnRenderNodeWorker_LittleRedPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_LittleRedPart p = (node as PawnRenderNode_LittleRedPart)?.PartProps;
            if (p == null)
            {
                return true;
            }

            if (parms.Portrait)
            {
                // Portrait displays her iconic contained/calm silhouette with weapons drawn cleanly or stowed:
                // show hood shadow off & weapons visible so her mercenary identity reads immediately.
                return p.role != LittleRedRenderRole.HoodShadow;
            }

            LC_LittleRedPawn lr = parms.pawn as LC_LittleRedPawn;
            CompLittleRedRidingHoodedMercenary comp = lr?.RedComp;
            bool contained = lr != null && lr.IsHeldOnPlatform && (comp == null || !comp.Escaped);

            switch (p.role)
            {
                case LittleRedRenderRole.HoodShadow:
                    // Shadow drapes over hood interior while calm/contained; lifts once hunting or enraged
                    return contained && (comp == null || !comp.IsEnragedVisual);

                case LittleRedRenderRole.Gun:
                    // Hand cannon stowed while idling on holding platform; drawn when hunting/breached
                    return !contained;

                case LittleRedRenderRole.Sickle:
                    // Hooked sickle stowed while contained AND hidden in hand while boomerang-thrown in flight!
                    if (contained)
                    {
                        return false;
                    }
                    if (comp != null && comp.IsSickleInFlight)
                    {
                        return false;
                    }
                    return true;

                default:
                    return true;
            }
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_LittleRedPart lrNode = node as PawnRenderNode_LittleRedPart;
            if (lrNode != null)
            {
                Graphic g = lrNode.ResolveGraphic(parms);
                if (g != null)
                {
                    PawnDrawParms drawParms = parms;
                    drawParms.facing = Rot4.South;
                    Material mat = g.NodeGetMat(drawParms);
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
            PawnRenderNode_LittleRedPart lrNode = node as PawnRenderNode_LittleRedPart;
            if (lrNode != null && lrNode.ShouldUseLeftFacing(parms))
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

            PawnRenderNode_LittleRedPart lrNode = node as PawnRenderNode_LittleRedPart;
            if (lrNode != null && lrNode.ShouldUseLeftFacing(parms))
            {
                angle = -angle;
            }

            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_LittleRedPart p = (node as PawnRenderNode_LittleRedPart)?.PartProps;
            if (p != null && p.role == LittleRedRenderRole.Root)
            {
                bool contained = !parms.Portrait && parms.pawn is LC_LittleRedPawn lr && lr.IsHeldOnPlatform;
                float s = contained ? p.containedScale : p.formScale;
                if (!Mathf.Approximately(s, 1f))
                {
                    scale.x *= s;
                    scale.z *= s;
                }
            }

            return scale;
        }
    }
}
