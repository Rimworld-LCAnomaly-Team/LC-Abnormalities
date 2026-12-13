using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟多部件骨骼渲染节点：支持主线程预加载、金瞳/赤瞳变体切换、周期性眨眼、巨喙张开血口显隐与独立左向镜像。</summary>
    public class PawnRenderNode_BigBirdPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_BigBirdPart PartProps => Props as PawnRenderNodeProperties_BigBirdPart;

        public PawnRenderNode_BigBirdPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        /// <summary>禁用引擎默认 West 翻转，统一使用独立 Left 贴图与枢轴/角度镜像。</summary>
        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return pawn is LC_BigBirdPawn bb && bb.IsHeldOnPlatform;
        }

        public static CompBigBird GetBigBirdComp(Pawn pawn)
        {
            return (pawn as LC_BigBirdPawn)?.BigBirdComp ?? pawn?.TryGetComp<CompBigBird>();
        }

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_BigBirdPart partProps = PartProps;
            if (partProps == null || !partProps.flipOnWest)
            {
                return false;
            }

            if (parms.Portrait)
            {
                return false;
            }

            if (parms.pawn is LC_BigBirdPawn { IsHeldOnPlatform: true } held)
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

            if (parms.pawn is LC_BigBirdPawn bb && bb.BigBirdComp?.Escaped == true)
            {
                return bb.IsFacingLeft;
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

            Shader shader = ShaderDatabase.Cutout;
            if (PartProps != null)
            {
                if (PartProps.useGlowShader)
                {
                    shader = ShaderDatabase.MoteGlow;
                }
                else if (PartProps.useTransparentShader)
                {
                    shader = ShaderDatabase.Transparent;
                }
            }

            Graphic created = GraphicDatabase.Get<Graphic_Single>(path, shader, Vector2.one, Color.white);
            if (created != null)
            {
                cachedGraphics[path] = created;
            }

            return created;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_BigBirdPart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_BigBirdPart partProps = PartProps;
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

        /// <summary>返回当前眨眼阶段：0 = 睁眼，1 = 半闭，2 = 全闭。</summary>
        public static int GetBlinkStage(Pawn pawn)
        {
            CompBigBird comp = GetBigBirdComp(pawn);
            // 咬头处决与摇灯魅惑时众目圆睁，不眨眼
            if (comp != null && (comp.IsPerformingDeadshot || comp.IsPerformingAttract || comp.IsPerformingMindAttack))
            {
                return 0;
            }

            int ticks = (Find.TickManager?.TicksGame ?? 0) + ((pawn?.thingIDNumber ?? 0) * 37);
            int cycle = Mathf.Abs(ticks) % 210;
            if (cycle >= 196 && cycle <= 198) return 1;
            if (cycle >= 199 && cycle <= 203) return 2;
            if (cycle >= 204 && cycle <= 206) return 1;
            return 0;
        }

        public string ResolveDynamicTexPath(PawnDrawParms parms, bool leftFacing)
        {
            PawnRenderNodeProperties_BigBirdPart partProps = PartProps;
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
                case BigBirdRenderRole.Body:
                    // alts[0] = Body_Attract (bright golden), alts[1] = Body_Deadshot (crimson eyes)
                    if (!parms.Portrait && alts != null)
                    {
                        CompBigBird comp = GetBigBirdComp(parms.pawn);
                        if (comp != null)
                        {
                            if (comp.IsPerformingDeadshot && alts.Count > 1)
                            {
                                return alts[1];
                            }
                            if ((comp.IsPerformingAttract || comp.IsPerformingMindAttack) && alts.Count > 0)
                            {
                                return alts[0];
                            }
                        }
                    }
                    return basePath;

                case BigBirdRenderRole.Eyelids:
                    // basePath = Eyelids_Half, alts[0] = Eyelids_Closed
                    if (alts != null && alts.Count > 0 && GetBlinkStage(parms.pawn) == 2)
                    {
                        return alts[0];
                    }
                    return basePath;

                default:
                    return basePath;
            }
        }
    }
}
