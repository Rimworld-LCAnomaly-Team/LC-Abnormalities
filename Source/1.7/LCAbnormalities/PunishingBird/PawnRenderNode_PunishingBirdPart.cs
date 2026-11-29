using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>惩戒鸟多部件渲染节点：支持主线程预加载多帧翅膀、表情、红体暴怒态与独立左向贴图。</summary>
    public class PawnRenderNode_PunishingBirdPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_PunishingBirdPart PartProps => Props as PawnRenderNodeProperties_PunishingBirdPart;

        public PawnRenderNode_PunishingBirdPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        /// <summary>禁用引擎默认 West 网格翻转，统一使用独立左向贴图与枢轴/角度镜像。</summary>
        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return pawn is LC_PunishingBirdPawn pb && pb.IsHeldOnPlatform;
        }

        public static bool IsEnraged(Pawn pawn)
        {
            return (pawn as LC_PunishingBirdPawn)?.BirdComp?.IsEnraged == true;
        }

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_PunishingBirdPart partProps = PartProps;
            if (partProps == null || !partProps.flipOnWest)
            {
                return false;
            }

            if (parms.Portrait || IsHeldOnPlatform(parms.pawn))
            {
                return false;
            }

            if (parms.facing == Rot4.West)
            {
                return true;
            }

            if (parms.facing == Rot4.East)
            {
                return false;
            }

            if (parms.pawn is LC_PunishingBirdPawn pb && pb.BirdComp?.Escaped == true)
            {
                return pb.IsFacingLeft;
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
            PawnRenderNodeProperties_PunishingBirdPart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_PunishingBirdPart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot)
            {
                yield break;
            }

            Graphic primary = GetCachedGraphic(partProps.texPath);
            if (primary != null)
            {
                yield return primary;
            }

            if (!partProps.texPathLeft.NullOrEmpty())
            {
                Graphic left = GetCachedGraphic(partProps.texPathLeft);
                if (left != null)
                {
                    yield return left;
                }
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

            if (partProps.alternateTexPathsLeft != null)
            {
                for (int i = 0; i < partProps.alternateTexPathsLeft.Count; i++)
                {
                    Graphic g = GetCachedGraphic(partProps.alternateTexPathsLeft[i]);
                    if (g != null)
                    {
                        yield return g;
                    }
                }
            }
        }

        public string ResolveDynamicTexPath(PawnDrawParms parms, bool leftFacing)
        {
            PawnRenderNodeProperties_PunishingBirdPart partProps = PartProps;
            if (partProps == null)
            {
                return null;
            }

            List<string> alts = leftFacing ? partProps.alternateTexPathsLeft : partProps.alternateTexPaths;
            string basePath = leftFacing && !partProps.texPathLeft.NullOrEmpty()
                ? partProps.texPathLeft
                : partProps.texPath;

            switch (partProps.role)
            {
                case PunishingBirdRenderRole.BirdBody:
                    // alternateTexPaths[0] = Body_Attack
                    if (!parms.Portrait && IsEnraged(parms.pawn) && alts != null && alts.Count > 0)
                    {
                        return alts[0];
                    }
                    return basePath;

                case PunishingBirdRenderRole.BirdFace:
                    // basePath = Face_Idle, alts[0] = Face_Look, alts[1] = Face_Fly
                    if (parms.Portrait)
                    {
                        return basePath;
                    }

                    if (!IsHeldOnPlatform(parms.pawn))
                    {
                        if (alts != null && alts.Count > 1)
                        {
                            return alts[1];
                        }
                        return basePath;
                    }

                    if (alts != null && alts.Count > 0)
                    {
                        int tick = tree?.AnimationTick ?? (Find.TickManager?.TicksGame ?? 0);
                        bool isWork = (parms.pawn as LC_PunishingBirdPawn)?.BirdComp?.IsBeingStudiedNow == true;
                        bool showLook = isWork
                            ? (tick >= 18 && tick <= 40)
                            : (tick >= 40 && tick <= 78);
                        if (showLook)
                        {
                            return alts[0];
                        }
                    }
                    return basePath;

                case PunishingBirdRenderRole.BirdFlyWingFront:
                case PunishingBirdRenderRole.BirdFlyWingBack:
                    // basePath = frame 1, alts[0..3] = frames 2..5
                    if (alts == null || alts.Count == 0)
                    {
                        return basePath;
                    }

                    int totalFrames = 1 + alts.Count;
                    int animTick = tree?.AnimationTick ?? (Find.TickManager?.TicksGame ?? 0);
                    LC_PunishingBirdPawn pb = parms.pawn as LC_PunishingBirdPawn;
                    int ticksPerFrame = 4;
                    if (pb?.BirdComp?.IsEnraged == true)
                    {
                        ticksPerFrame = 3;
                    }
                    else if (pb != null && pb.Spawned && pb.pather?.Moving != true && pb.BirdComp?.IsPecking != true)
                    {
                        ticksPerFrame = 6;
                    }

                    int frameIdx = (Mathf.Abs(animTick) / ticksPerFrame) % totalFrames;
                    return frameIdx == 0 ? basePath : alts[frameIdx - 1];

                default:
                    return basePath;
            }
        }
    }
}
