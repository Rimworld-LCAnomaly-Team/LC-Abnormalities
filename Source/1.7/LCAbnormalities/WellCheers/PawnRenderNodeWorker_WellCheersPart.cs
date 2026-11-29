using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>韦尔奇乐牌汽水多部件渲染工作者：按状态控制出货汽水罐显隐与三色贴图切换。</summary>
    public class PawnRenderNodeWorker_WellCheersPart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
            {
                return false;
            }

            PawnRenderNodeProperties_WellCheersPart p = (node as PawnRenderNode_WellCheersPart)?.PartProps
                ?? (node.Props as PawnRenderNodeProperties_WellCheersPart);
            if (p == null)
            {
                return false;
            }

            if (p.role == WellCheersPartRole.DispensedCan && !parms.Portrait)
            {
                CompWellCheers comp = (parms.pawn as LC_WellCheersPawn)?.WellCheersComp
                    ?? parms.pawn?.TryGetComp<CompWellCheers>();
                if (comp != null && !comp.ShouldShowDispensedCan)
                {
                    return false;
                }
            }

            return true;
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_WellCheersPart wcNode = node as PawnRenderNode_WellCheersPart;
            PawnRenderNodeProperties_WellCheersPart p = wcNode?.PartProps;
            if (wcNode != null && p != null && (p.role == WellCheersPartRole.VendingMachine || p.role == WellCheersPartRole.DispensedCan))
            {
                CompWellCheers comp = (parms.pawn as LC_WellCheersPawn)?.WellCheersComp
                    ?? parms.pawn?.TryGetComp<CompWellCheers>();
                WellCheersFlavor flavor = comp?.CurrentFlavor ?? WellCheersFlavor.Purple;
                Graphic g = wcNode.GetFlavorGraphic(flavor);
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

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_WellCheersPart p = (node as PawnRenderNode_WellCheersPart)?.PartProps;
            if (p != null && p.role == WellCheersPartRole.Root && !Mathf.Approximately(p.formScale, 1f))
            {
                scale.x *= p.formScale;
                scale.z *= p.formScale;
            }
            return scale;
        }
    }
}
