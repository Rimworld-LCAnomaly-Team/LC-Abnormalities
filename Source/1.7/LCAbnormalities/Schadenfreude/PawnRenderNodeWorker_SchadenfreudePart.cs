using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// 幸灾乐祸渲染节点工作者：
    /// 1) 收容期 / 突破但移出镜头（Dormant Box）：仅显示铁盒本体、双镜头、锁孔遮罩与窥视之眼；
    /// 2) 突破且处于玩家视野（Watched Active）：展开底部血肉、血管脉络与四条二段关节钻腿；
    /// 3) 双电锯必杀阶段（SawWindup / SawSpin / SawRetract）：展开左右二段机械臂与血腥电锯，并在锯切期施加高频锯齿抖动。
    /// </summary>
    public class PawnRenderNodeWorker_SchadenfreudePart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_SchadenfreudePart partProps = (node as PawnRenderNode_SchadenfreudePart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_SchadenfreudePart);
            if (partProps == null)
            {
                return false;
            }

            CompSchadenfreude comp = PawnRenderNode_SchadenfreudePart.GetSchadenComp(parms.pawn);
            bool activeSpider = !parms.Portrait && comp != null && comp.Escaped && comp.IsWatchedActive;
            bool sawsDeployed = activeSpider && comp.AreSawsVisible;

            switch (partProps.role)
            {
                case SchadenfreudeRenderRole.Root:
                case SchadenfreudeRenderRole.BodyBox:
                case SchadenfreudeRenderRole.Eye:
                case SchadenfreudeRenderRole.KeyholeMask:
                case SchadenfreudeRenderRole.LensBig:
                case SchadenfreudeRenderRole.LensSmall:
                    return true;

                case SchadenfreudeRenderRole.BodyMeat:
                case SchadenfreudeRenderRole.BodyVeins:
                case SchadenfreudeRenderRole.BackLegLeftUpper:
                case SchadenfreudeRenderRole.BackLegLeftLower:
                case SchadenfreudeRenderRole.BackLegRightUpper:
                case SchadenfreudeRenderRole.BackLegRightLower:
                case SchadenfreudeRenderRole.FrontLegLeftUpper:
                case SchadenfreudeRenderRole.FrontLegLeftLower:
                case SchadenfreudeRenderRole.FrontLegRightUpper:
                case SchadenfreudeRenderRole.FrontLegRightLower:
                    return activeSpider;

                case SchadenfreudeRenderRole.SawArmLeft:
                case SchadenfreudeRenderRole.SawBladeLeft:
                case SchadenfreudeRenderRole.SawArmRight:
                case SchadenfreudeRenderRole.SawBladeRight:
                    return sawsDeployed;

                default:
                    return true;
            }
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_SchadenfreudePart sNode = node as PawnRenderNode_SchadenfreudePart;
            if (sNode != null)
            {
                string resolvedPath = sNode.ResolveDynamicTexPath(parms);
                Graphic g = sNode.GetCachedGraphic(resolvedPath);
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
            PawnRenderNodeProperties_SchadenfreudePart partProps = (node as PawnRenderNode_SchadenfreudePart)?.PartProps;
            if (partProps == null)
            {
                return offset;
            }

            if (partProps.role == SchadenfreudeRenderRole.Root
                && !parms.Portrait
                && PawnRenderNode_SchadenfreudePart.IsHeldOnPlatform(parms.pawn))
            {
                offset += partProps.containedOffset;
            }
            else if (!parms.Portrait && (partProps.role == SchadenfreudeRenderRole.SawBladeLeft || partProps.role == SchadenfreudeRenderRole.SawBladeRight))
            {
                CompSchadenfreude comp = PawnRenderNode_SchadenfreudePart.GetSchadenComp(parms.pawn);
                if (comp != null && comp.IsSawSpinning)
                {
                    int t = Find.TickManager?.TicksGame ?? 0;
                    float jitterX = Mathf.Sin(t * 2.3f + (partProps.role == SchadenfreudeRenderRole.SawBladeLeft ? 0f : 1.7f)) * 0.018f;
                    float jitterZ = Mathf.Cos(t * 2.9f) * 0.018f;
                    offset += new Vector3(jitterX, 0f, jitterZ);
                }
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

            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_SchadenfreudePart partProps = (node as PawnRenderNode_SchadenfreudePart)?.PartProps;
            if (partProps == null)
            {
                return scale;
            }

            if (partProps.IsGroupRoot)
            {
                CompSchadenfreude comp = PawnRenderNode_SchadenfreudePart.GetSchadenComp(parms.pawn);
                float targetScale;
                if (parms.Portrait)
                {
                    targetScale = partProps.boxScale;
                }
                else if (PawnRenderNode_SchadenfreudePart.IsHeldOnPlatform(parms.pawn))
                {
                    targetScale = partProps.containedScale;
                }
                else if (comp != null && comp.Escaped && comp.IsWatchedActive)
                {
                    targetScale = partProps.activeScale;
                }
                else
                {
                    targetScale = partProps.boxScale;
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
