using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟多部件渲染节点工作者：管理眨眼/血口显隐、动态材质切换、左向镜像、火焰呼吸脉冲与收容台缩放。</summary>
    public class PawnRenderNodeWorker_BigBirdPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_BigBirdPart partProps = (node as PawnRenderNode_BigBirdPart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_BigBirdPart);
            if (partProps == null)
            {
                return false;
            }

            switch (partProps.role)
            {
                case BigBirdRenderRole.Eyelids:
                    return !parms.Portrait && PawnRenderNode_BigBirdPart.GetBlinkStage(parms.pawn) > 0;

                case BigBirdRenderRole.MouthInterior:
                    if (parms.Portrait)
                    {
                        return false;
                    }
                    CompBigBird comp = PawnRenderNode_BigBirdPart.GetBigBirdComp(parms.pawn);
                    return comp != null && comp.IsMouthOpenForDeadshot;

                default:
                    return true;
            }
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_BigBirdPart bbNode = node as PawnRenderNode_BigBirdPart;
            if (bbNode != null)
            {
                bool left = bbNode.ShouldUseLeftFacing(parms);
                string resolvedPath = bbNode.ResolveDynamicTexPath(parms, left);
                Graphic g = bbNode.GetCachedGraphic(resolvedPath);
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
            PawnRenderNode_BigBirdPart bbNode = node as PawnRenderNode_BigBirdPart;
            PawnRenderNodeProperties_BigBirdPart partProps = bbNode?.PartProps;

            if (partProps != null
                && partProps.role == BigBirdRenderRole.Root
                && !parms.Portrait
                && PawnRenderNode_BigBirdPart.IsHeldOnPlatform(parms.pawn))
            {
                offset += partProps.containedOffset;
            }

            if (bbNode != null && bbNode.ShouldUseLeftFacing(parms))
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
            if (!parms.flags.FlagSet(PawnRenderFlags.Portrait) && node.TryGetAnimationRotation(parms, out float animRot))
            {
                num += animRot;
            }

            PawnRenderNode_BigBirdPart bbNode = node as PawnRenderNode_BigBirdPart;
            if (bbNode != null && bbNode.ShouldUseLeftFacing(parms))
            {
                num = -num;
            }

            return Quaternion.AngleAxis(num, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_BigBirdPart partProps = (node as PawnRenderNode_BigBirdPart)?.PartProps;
            if (partProps == null)
            {
                return scale;
            }

            if (partProps.IsGroupRoot)
            {
                float targetScale = partProps.formScale;
                if (parms.Portrait && partProps.portraitScale > 0f)
                {
                    targetScale = partProps.portraitScale;
                }
                else if (!parms.Portrait
                    && PawnRenderNode_BigBirdPart.IsHeldOnPlatform(parms.pawn)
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
            else if (partProps.role == BigBirdRenderRole.LanternFlame && !parms.Portrait)
            {
                // Live organic eternal lantern flame flicker (mirrors LampFlame Inner/Mid/Outter pulse)
                float t = (Find.TickManager?.TicksGame ?? 0) * 0.14f + (parms.pawn?.thingIDNumber ?? 0) * 0.37f;
                CompBigBird comp = PawnRenderNode_BigBirdPart.GetBigBirdComp(parms.pawn);
                float boost = (comp != null && (comp.IsPerformingAttract || comp.IsPerformingMindAttack)) ? 1.24f : 1.0f;
                float flicker = boost * (0.94f + 0.08f * Mathf.Sin(t * 2.1f) + 0.04f * Mathf.Sin(t * 5.3f));
                scale.x *= flicker;
                scale.z *= flicker;
            }

            return scale;
        }
    }
}
