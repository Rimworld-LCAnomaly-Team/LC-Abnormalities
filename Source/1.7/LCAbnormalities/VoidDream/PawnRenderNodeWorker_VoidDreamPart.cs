using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空之梦多部件渲染节点工作者：管理绵羊/公鸡双形态切换、羊毛变身云显隐、左向镜像与收容缩放。</summary>
    public class PawnRenderNodeWorker_VoidDreamPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_VoidDreamPart partProps = (node as PawnRenderNode_VoidDreamPart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_VoidDreamPart);
            if (partProps == null)
            {
                return false;
            }

            if (parms.Portrait)
            {
                if (partProps.role == VoidDreamRenderRole.SheepZ1 || partProps.role == VoidDreamRenderRole.SheepZ2)
                {
                    return false;
                }
                return partProps.IsSheepPart;
            }

            CompVoidDream comp = PawnRenderNode_VoidDreamPart.GetVoidDreamComp(parms.pawn);
            bool showRooster = comp != null && comp.ShowRoosterRig;

            if (partProps.role == VoidDreamRenderRole.TransformCloud)
            {
                return comp != null && comp.IsShowingTransformCloud;
            }

            if (partProps.IsSheepPart)
            {
                if (showRooster)
                {
                    return false;
                }
                if ((partProps.role == VoidDreamRenderRole.SheepZ1 || partProps.role == VoidDreamRenderRole.SheepZ2)
                    && comp != null && comp.IsTransforming)
                {
                    return false;
                }
                return true;
            }

            if (partProps.IsRoosterPart)
            {
                return showRooster;
            }

            return true;
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_VoidDreamPart vdNode = node as PawnRenderNode_VoidDreamPart;
            if (vdNode != null)
            {
                bool left = vdNode.ShouldUseLeftFacing(parms);
                string resolvedPath = vdNode.ResolveDynamicTexPath(parms, left);
                Graphic g = vdNode.GetCachedGraphic(resolvedPath);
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
            PawnRenderNode_VoidDreamPart vdNode = node as PawnRenderNode_VoidDreamPart;
            PawnRenderNodeProperties_VoidDreamPart partProps = vdNode?.PartProps;

            if (partProps != null
                && partProps.role == VoidDreamRenderRole.SheepRoot
                && !parms.Portrait
                && PawnRenderNode_VoidDreamPart.IsHeldOnPlatform(parms.pawn))
            {
                offset += partProps.containedOffset;
            }

            if (vdNode != null && vdNode.ShouldUseLeftFacing(parms))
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

            PawnRenderNode_VoidDreamPart vdNode = node as PawnRenderNode_VoidDreamPart;
            if (vdNode != null && vdNode.ShouldUseLeftFacing(parms))
            {
                num = -num;
            }

            return Quaternion.AngleAxis(num, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_VoidDreamPart partProps = (node as PawnRenderNode_VoidDreamPart)?.PartProps;
            if (partProps == null)
            {
                return scale;
            }

            if (partProps.IsGroupRoot || partProps.role == VoidDreamRenderRole.TransformCloud)
            {
                float targetScale = partProps.formScale;
                if (!parms.Portrait
                    && PawnRenderNode_VoidDreamPart.IsHeldOnPlatform(parms.pawn)
                    && partProps.containedScale > 0f)
                {
                    targetScale = partProps.containedScale;
                }

                if (partProps.role == VoidDreamRenderRole.TransformCloud)
                {
                    CompVoidDream comp = PawnRenderNode_VoidDreamPart.GetVoidDreamComp(parms.pawn);
                    float p = comp != null ? comp.TransformCloudProgress : 0f;
                    // Swell rapidly outward then billow softly
                    float burst = 0.72f + 0.58f * Mathf.Sin(Mathf.Clamp01(p) * Mathf.PI);
                    targetScale *= burst;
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
