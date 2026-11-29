using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>韦尔奇乐牌汽水多部件渲染节点：使用 1x1 归一化网格以与 512x512 UV 枢轴严格对齐，并在主线程预热三色贴图。</summary>
    public class PawnRenderNode_WellCheersPart : PawnRenderNode
    {
        private Graphic cachedStatic;
        private Graphic cachedPurple;
        private Graphic cachedRed;
        private Graphic cachedBlue;

        public PawnRenderNodeProperties_WellCheersPart PartProps => Props as PawnRenderNodeProperties_WellCheersPart;

        public PawnRenderNode_WellCheersPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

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
            if (PartProps != null && PartProps.role == WellCheersPartRole.Root)
            {
                return null;
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GetFlavorGraphic(WellCheersFlavor flavor)
        {
            PawnRenderNodeProperties_WellCheersPart p = PartProps;
            if (p == null || p.role == WellCheersPartRole.Root)
            {
                return null;
            }

            switch (flavor)
            {
                case WellCheersFlavor.Red:
                    return GetOrLoad(ref cachedRed, p.texPathRed ?? p.texPath);
                case WellCheersFlavor.Blue:
                    return GetOrLoad(ref cachedBlue, p.texPathBlue ?? p.texPath);
                default:
                    return GetOrLoad(ref cachedPurple, p.texPathPurple ?? p.texPath);
            }
        }

        private static Graphic GetOrLoad(ref Graphic slot, string path)
        {
            if (slot != null)
            {
                return slot;
            }

            if (path.NullOrEmpty() || !UnityData.IsInMainThread)
            {
                return null;
            }

            slot = GraphicDatabase.Get<Graphic_Single>(path, ShaderDatabase.Cutout, Vector2.one, Color.white);
            return slot;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_WellCheersPart p = PartProps;
            if (p == null || p.role == WellCheersPartRole.Root)
            {
                return null;
            }

            if (p.role == WellCheersPartRole.VendingMachine || p.role == WellCheersPartRole.DispensedCan)
            {
                CompWellCheers comp = (pawn as LC_WellCheersPawn)?.WellCheersComp ?? pawn?.TryGetComp<CompWellCheers>();
                return GetFlavorGraphic(comp?.CurrentFlavor ?? WellCheersFlavor.Purple);
            }

            return GetOrLoad(ref cachedStatic, p.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_WellCheersPart p = PartProps;
            if (p == null || p.role == WellCheersPartRole.Root)
            {
                yield break;
            }

            if (p.role == WellCheersPartRole.VendingMachine || p.role == WellCheersPartRole.DispensedCan)
            {
                Graphic gp = GetFlavorGraphic(WellCheersFlavor.Purple);
                if (gp != null) yield return gp;
                Graphic gr = GetFlavorGraphic(WellCheersFlavor.Red);
                if (gr != null) yield return gr;
                Graphic gb = GetFlavorGraphic(WellCheersFlavor.Blue);
                if (gb != null) yield return gb;
            }
            else
            {
                Graphic g = GetOrLoad(ref cachedStatic, p.texPath);
                if (g != null) yield return g;
            }
        }
    }
}
