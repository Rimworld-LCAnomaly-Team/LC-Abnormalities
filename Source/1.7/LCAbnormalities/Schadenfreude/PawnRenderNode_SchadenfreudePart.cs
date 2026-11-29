using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>幸灾乐祸多部件骨骼渲染节点：支持锁孔眼自然眨眼/血红狂暴切换，以及铁盒/蛛腿/双电锯形态显隐。</summary>
    public class PawnRenderNode_SchadenfreudePart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_SchadenfreudePart PartProps => Props as PawnRenderNodeProperties_SchadenfreudePart;

        public PawnRenderNode_SchadenfreudePart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return pawn is LC_SchadenfreudePawn sp && sp.IsHeldOnPlatform;
        }

        public static CompSchadenfreude GetSchadenComp(Pawn pawn)
        {
            return (pawn as LC_SchadenfreudePawn)?.SchadenComp ?? pawn?.TryGetComp<CompSchadenfreude>();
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
            PawnRenderNodeProperties_SchadenfreudePart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_SchadenfreudePart partProps = PartProps;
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
            PawnRenderNodeProperties_SchadenfreudePart partProps = PartProps;
            if (partProps == null)
            {
                return null;
            }

            if (partProps.role == SchadenfreudeRenderRole.Eye && !parms.Portrait && partProps.alternateTexPaths != null)
            {
                CompSchadenfreude comp = GetSchadenComp(parms.pawn);
                // alternateTexPaths[0] = Eye_Closed (blink), [1] = Eye_Alert (bloodshot crimson glare)
                if (comp != null)
                {
                    bool alertMode = comp.IsSawAttacking || comp.IsWatchedDuringStudy;
                    if (alertMode && partProps.alternateTexPaths.Count > 1)
                    {
                        return partProps.alternateTexPaths[1];
                    }
                }

                // Authentic LookAtMe periodic blink (~0.25s blink every ~2.6s)
                int ticks = (Find.TickManager?.TicksGame ?? 0) + (parms.pawn?.thingIDNumber ?? 0) * 19;
                int cycle = ticks % 156;
                if (cycle >= 134 && cycle <= 148 && partProps.alternateTexPaths.Count > 0)
                {
                    return partProps.alternateTexPaths[0];
                }
            }

            return partProps.texPath;
        }
    }
}
