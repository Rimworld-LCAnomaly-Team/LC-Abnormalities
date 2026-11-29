using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WeCanChangeAnything
{
    /// <summary>
    /// 我们可以改变一切多部件骨骼渲染节点：
    /// 支持开合门、四连铰链伸缩、三阶段递增摇晃、门缝递进血渍、像素笑眼/红心闪烁与处决后的染血内腔展示。
    /// </summary>
    public class PawnRenderNode_WeCanChangeAnythingPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_WeCanChangeAnythingPart PartProps => Props as PawnRenderNodeProperties_WeCanChangeAnythingPart;

        public PawnRenderNode_WeCanChangeAnythingPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static CompWeCanChangeAnything GetIronComp(Pawn pawn)
        {
            return pawn?.TryGetComp<CompWeCanChangeAnything>();
        }

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return GetIronComp(pawn)?.HeldUnit != null;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            if (meshSet == null)
            {
                return null;
            }

            return meshSet.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && PartProps.IsVirtualContainer)
            {
                return null;
            }

            if (Props.overrideMeshSize.HasValue)
            {
                return base.MeshSetFor(pawn);
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GetCachedGraphic(string path)
        {
            if (path.NullOrEmpty())
            {
                return null;
            }

            if (cachedGraphics.TryGetValue(path, out Graphic found) && found != null)
            {
                return found;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            Shader shader = (PartProps != null && PartProps.useTransparentShader)
                ? ShaderDatabase.Transparent
                : ShaderDatabase.Cutout;

            Graphic created = GraphicDatabase.Get<Graphic_Single>(path, shader, Vector2.one, Color.white);
            if (created != null)
            {
                cachedGraphics[path] = created;
            }

            return created;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_WeCanChangeAnythingPart partProps = PartProps;
            if (partProps == null || partProps.IsVirtualContainer || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_WeCanChangeAnythingPart partProps = PartProps;
            if (partProps == null || partProps.IsVirtualContainer)
            {
                yield break;
            }

            Graphic primary = GetCachedGraphic(partProps.texPath);
            if (primary != null)
            {
                yield return primary;
            }
        }
    }
}
