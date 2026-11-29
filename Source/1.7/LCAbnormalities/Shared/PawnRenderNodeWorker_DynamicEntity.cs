using System.Collections.Generic;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>支持动态尺寸缩放与动态贴图切换的异想体渲染器。</summary>
    public class PawnRenderNodeWorker_DynamicEntity : PawnRenderNodeWorker
    {
        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            PawnRenderNode_DynamicEntity dynNode = node as PawnRenderNode_DynamicEntity;
            if (dynNode != null && parms.pawn is ILCDynamicSpritePawn dynPawn)
            {
                string texPath = dynPawn.CurrentBodyTexPath;
                if (!texPath.NullOrEmpty())
                {
                    Graphic g = dynNode.GetCachedGraphic(texPath);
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
            }

            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_DynamicEntity dynProps = node.Props as PawnRenderNodeProperties_DynamicEntity;
            Vector2 targetSize = (parms.pawn as ILCDynamicSpritePawn)?.CurrentBodyDrawSize
                ?? (dynProps != null ? dynProps.baseDrawSize : new Vector2(1.5f, 1.5f));
            if (targetSize.x <= 0f) targetSize.x = 1.5f;
            if (targetSize.y <= 0f) targetSize.y = 1.5f;
            scale.x *= targetSize.x;
            scale.z *= targetSize.y;
            return scale;
        }
    }
}
