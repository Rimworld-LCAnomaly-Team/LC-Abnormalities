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
    /// <summary>支持动态贴图切换与西向水平镜像的异想体渲染节点。</summary>
    public class PawnRenderNode_DynamicEntity : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_DynamicEntity DynProps => (PawnRenderNodeProperties_DynamicEntity)props;

        public PawnRenderNode_DynamicEntity(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms)
        {
            bool allowFlip = (parms.pawn as ILCDynamicSpritePawn)?.ShouldFlipWest ?? (DynProps?.flipWest ?? true);
            return allowFlip && parms.facing == Rot4.West;
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GetCachedGraphic(string texPath)
        {
            if (texPath.NullOrEmpty())
            {
                return PrimaryGraphic;
            }

            if (cachedGraphics.TryGetValue(texPath, out Graphic found) && found != null)
            {
                return found;
            }

            if (UnityData.IsInMainThread)
            {
                Graphic g = GraphicDatabase.Get<Graphic_Single>(texPath, ShaderDatabase.Cutout, Vector2.one, Color.white);
                if (g != null)
                {
                    cachedGraphics[texPath] = g;
                    return g;
                }
            }

            return PrimaryGraphic;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            string tex = (pawn as ILCDynamicSpritePawn)?.CurrentBodyTexPath ?? Props.texPath;
            if (tex.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(tex);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            Graphic primary = GraphicFor(pawn);
            if (primary != null)
            {
                yield return primary;
            }

            if (!Props.texPath.NullOrEmpty() && Props.texPath != ((pawn as ILCDynamicSpritePawn)?.CurrentBodyTexPath))
            {
                Graphic baseG = GetCachedGraphic(Props.texPath);
                if (baseG != null && baseG != primary)
                {
                    yield return baseG;
                }
            }

            List<string> alts = DynProps?.alternateTexPaths;
            if (alts != null)
            {
                for (int i = 0; i < alts.Count; i++)
                {
                    string altTex = alts[i];
                    if (altTex.NullOrEmpty())
                    {
                        continue;
                    }

                    Graphic altGraphic = GetCachedGraphic(altTex);
                    if (altGraphic != null)
                    {
                        yield return altGraphic;
                    }
                }
            }
        }
    }
}
