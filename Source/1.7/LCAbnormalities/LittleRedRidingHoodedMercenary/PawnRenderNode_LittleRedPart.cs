using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 小红帽雇佣兵多部件骨骼渲染节点：
    /// 支持主线程预加载左右镜像贴图、冷静黑影兜帽 / 暴走猩红疤面切换、
    /// 收容时收起双武器与兜帽阴影显隐、以及飞镰掷出期间右手弯镰动态隐藏。
    /// </summary>
    public class PawnRenderNode_LittleRedPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_LittleRedPart PartProps => Props as PawnRenderNodeProperties_LittleRedPart;

        public PawnRenderNode_LittleRedPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            if (parms.Portrait)
            {
                return false;
            }

            if (parms.pawn is LC_LittleRedPawn lr)
            {
                if (lr.IsHeldOnPlatform)
                {
                    return false;
                }

                return lr.IsFacingLeft;
            }

            return parms.facing == Rot4.West;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            return meshSet?.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && (PartProps.IsContainer || !PartProps.useGraphic))
            {
                return null;
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GetCachedGraphic(string path)
        {
            if (path.NullOrEmpty())
            {
                return null;
            }

            if (cachedGraphics.TryGetValue(path, out Graphic existing) && existing != null)
            {
                return existing;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            Graphic created = GraphicDatabase.Get<Graphic_Single>(path, ShaderDatabase.Cutout, Vector2.one, Color.white);
            if (created != null)
            {
                cachedGraphics[path] = created;
            }

            return created;
        }

        public Graphic ResolveGraphic(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_LittleRedPart p = PartProps;
            if (p == null || p.IsContainer || !p.useGraphic)
            {
                return null;
            }

            bool left = ShouldUseLeftFacing(parms);
            bool enraged = false;
            if (!parms.Portrait && p.role == LittleRedRenderRole.Head && parms.pawn is LC_LittleRedPawn lr)
            {
                enraged = lr.RedComp?.IsEnragedVisual == true;
            }

            string path;
            if (enraged && (!p.enragedTexPath.NullOrEmpty() || !p.enragedTexPathLeft.NullOrEmpty()))
            {
                path = left && !p.enragedTexPathLeft.NullOrEmpty() ? p.enragedTexPathLeft : p.enragedTexPath;
            }
            else
            {
                path = left && !p.texPathLeft.NullOrEmpty() ? p.texPathLeft : p.texPath;
            }

            return GetCachedGraphic(path);
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_LittleRedPart p = PartProps;
            if (p == null || p.IsContainer || !p.useGraphic)
            {
                return null;
            }

            return GetCachedGraphic(p.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_LittleRedPart p = PartProps;
            if (p == null || p.IsContainer || !p.useGraphic)
            {
                yield break;
            }

            Graphic g1 = GetCachedGraphic(p.texPath);
            if (g1 != null) yield return g1;

            Graphic g2 = GetCachedGraphic(p.texPathLeft);
            if (g2 != null) yield return g2;

            Graphic g3 = GetCachedGraphic(p.enragedTexPath);
            if (g3 != null) yield return g3;

            Graphic g4 = GetCachedGraphic(p.enragedTexPathLeft);
            if (g4 != null) yield return g4;
        }
    }
}
