using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class PawnRenderNode_FragmentOfTheUniversePart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_FragmentOfTheUniversePart PartProps => Props as PawnRenderNodeProperties_FragmentOfTheUniversePart;

        public PawnRenderNode_FragmentOfTheUniversePart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return pawn is LC_FragmentOfTheUniversePawn p && p.IsHeldOnPlatform;
        }

        public static CompFragmentOfTheUniverse GetCosmosComp(Pawn pawn)
        {
            return (pawn as LC_FragmentOfTheUniversePawn)?.CosmosComp ?? pawn?.TryGetComp<CompFragmentOfTheUniverse>();
        }

        // 宇宙碎片的突刺原帧朝右，向西时镜像整套动作。
        public static bool ShouldFlipHorizontal(PawnDrawParms parms)
        {
            if (parms.Portrait) return false;
            return parms.pawn is LC_FragmentOfTheUniversePawn { IsHeldOnPlatform: true } held
                ? held.RoomFacingWest
                : parms.facing == Rot4.West;
        }

        public override bool FlipGraphic(PawnDrawParms parms) => ShouldFlipHorizontal(parms);

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && PartProps.IsGroupRoot) return null;
            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            if (PartProps != null && PartProps.IsGroupRoot) return null;
            if (meshSet == null) return null;
            Mesh mesh = meshSet.MeshAt(Rot4.South);
            return ShouldFlipHorizontal(parms) ? MeshPool.GridPlaneFlip(mesh) : mesh;
        }

        public Graphic GetCachedGraphic(string path)
        {
            if (path.NullOrEmpty()) return null;
            if (cachedGraphics.TryGetValue(path, out Graphic found) && found != null) return found;
            if (!UnityData.IsInMainThread) return null;

            Shader shader = (PartProps != null && PartProps.useTransparentShader)
                ? ShaderDatabase.Transparent
                : ShaderDatabase.Cutout;

            Graphic created = GraphicDatabase.Get<Graphic_Single>(path, shader, Vector2.one, Color.white);
            if (created != null) cachedGraphics[path] = created;
            return created;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            if (PartProps == null || PartProps.IsGroupRoot || PartProps.texPath.NullOrEmpty()) return null;
            return GetCachedGraphic(PartProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            if (PartProps == null || PartProps.IsGroupRoot) yield break;
            Graphic primary = GetCachedGraphic(PartProps.texPath);
            if (primary != null) yield return primary;
            if (PartProps.alternateTexPaths != null)
            {
                for (int i = 0; i < PartProps.alternateTexPaths.Count; i++)
                {
                    Graphic g = GetCachedGraphic(PartProps.alternateTexPaths[i]);
                    if (g != null) yield return g;
                }
            }
        }

        public string ResolveDynamicTexPath(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_FragmentOfTheUniversePart p = PartProps;
            if (p == null) return null;

            if (p.alternateTexPaths != null && p.alternateTexPaths.Count > 0 && !parms.Portrait)
            {
                CompFragmentOfTheUniverse comp = GetCosmosComp(parms.pawn);
                if (comp != null && comp.IsBreachedVisual && !IsHeldOnPlatform(parms.pawn))
                {
                    return p.alternateTexPaths[0];
                }
            }
            return p.texPath;
        }
    }
}
