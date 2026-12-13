using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>小帮手多部件骨骼渲染节点：支持 Lv1/Lv2/Lv3 形态切换、面部红眼警报/宕机熄灭切换与高速锯盘自转。</summary>
    public class PawnRenderNode_AllAroundHelperPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_AllAroundHelperPart PartProps => Props as PawnRenderNodeProperties_AllAroundHelperPart;

        public PawnRenderNode_AllAroundHelperPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return pawn is LC_AllAroundHelperPawn hp && hp.IsHeldOnPlatform;
        }

        public static CompAllAroundHelper GetHelperComp(Pawn pawn)
        {
            return (pawn as LC_AllAroundHelperPawn)?.HelperComp ?? pawn?.TryGetComp<CompAllAroundHelper>();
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
            if (PartProps != null && PartProps.IsGroupRoot)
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
            PawnRenderNodeProperties_AllAroundHelperPart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_AllAroundHelperPart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot)
            {
                yield break;
            }

            Graphic primary = GetCachedGraphic(partProps.texPath);
            if (primary != null)
            {
                yield return primary;
            }

            if (partProps.alternateTexPaths != null)
            {
                for (int i = 0; i < partProps.alternateTexPaths.Count; i++)
                {
                    Graphic g = GetCachedGraphic(partProps.alternateTexPaths[i]);
                    if (g != null)
                    {
                        yield return g;
                    }
                }
            }
        }

        public string ResolveDynamicTexPath(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_AllAroundHelperPart partProps = PartProps;
            if (partProps == null)
            {
                return null;
            }

            if (partProps.role == AllAroundHelperRenderRole.Face && !parms.Portrait && partProps.alternateTexPaths != null)
            {
                CompAllAroundHelper comp = GetHelperComp(parms.pawn);
                if (comp != null)
                {
                    // alternateTexPaths[0] = Face_Alert (crimson glow), [1] = Face_Off (dimmed shutdown)
                    if (comp.IsShuttingDown && partProps.alternateTexPaths.Count > 1)
                    {
                        return partProps.alternateTexPaths[1];
                    }
                    if ((comp.IsCharging || comp.IsSpinning) && partProps.alternateTexPaths.Count > 0)
                    {
                        return partProps.alternateTexPaths[0];
                    }
                }
            }

            return partProps.texPath;
        }
    }
}
