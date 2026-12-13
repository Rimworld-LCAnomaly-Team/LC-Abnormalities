using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>焦化少女分段骨骼渲染节点：预加载全部蜡笔帧、表情贴图及左向镜像变体，确保多线程渲染安全。</summary>
    public class PawnRenderNode_ScorchedGirlPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_ScorchedGirlPart PartProps =>
            Props as PawnRenderNodeProperties_ScorchedGirlPart;

        public PawnRenderNode_ScorchedGirlPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        /// <summary>禁用引擎默认的 West 网格反转，由独立左向镜像贴图与枢轴/旋转镜像统一处理。</summary>
        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_ScorchedGirlPart partProps = PartProps;
            if (partProps == null || !partProps.flipOnWest)
            {
                return false;
            }

            if (!parms.Portrait && parms.pawn is LC_ScorchedGirlPawn { IsContainedInRoom: true } held)
            {
                return held.RoomFacingWest;
            }

            if (parms.facing == Rot4.West)
            {
                return true;
            }

            if (parms.facing == Rot4.East)
            {
                return false;
            }

            if (!parms.Portrait && parms.pawn is LC_ScorchedGirlPawn sg && sg.ScorchedComp?.Escaped == true)
            {
                return sg.IsFacingLeft;
            }

            return false;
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
            if (PartProps != null && PartProps.IsContainerOnly)
            {
                return null;
            }

            if (Props.overrideMeshSize.HasValue)
            {
                return base.MeshSetFor(pawn);
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GetOrLoadGraphic(string path)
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
            Graphic g = GraphicDatabase.Get<Graphic_Single>(path, shader, Vector2.one, Color.white);
            if (g != null)
            {
                cachedGraphics[path] = g;
            }

            return g;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_ScorchedGirlPart partProps = PartProps;
            if (partProps == null || partProps.IsContainerOnly)
            {
                return null;
            }

            return GetOrLoadGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_ScorchedGirlPart partProps = PartProps;
            if (partProps == null || partProps.IsContainerOnly)
            {
                yield break;
            }

            HashSet<string> yielded = new HashSet<string>();

            IEnumerable<string> AllPaths()
            {
                yield return partProps.texPath;
                yield return partProps.texPathLeft;
                yield return partProps.closingEyeTexPath;
                yield return partProps.closingEyeTexPathLeft;
                yield return partProps.attackEyeTexPath;
                yield return partProps.attackEyeTexPathLeft;

                if (partProps.frameTexPaths != null)
                {
                    for (int i = 0; i < partProps.frameTexPaths.Count; i++)
                    {
                        yield return partProps.frameTexPaths[i];
                    }
                }

                if (partProps.frameTexPathsLeft != null)
                {
                    for (int i = 0; i < partProps.frameTexPathsLeft.Count; i++)
                    {
                        yield return partProps.frameTexPathsLeft[i];
                    }
                }
            }

            foreach (string p in AllPaths())
            {
                if (p.NullOrEmpty() || !yielded.Add(p))
                {
                    continue;
                }

                Graphic g = GetOrLoadGraphic(p);
                if (g != null)
                {
                    yield return g;
                }
            }
        }
    }
}
