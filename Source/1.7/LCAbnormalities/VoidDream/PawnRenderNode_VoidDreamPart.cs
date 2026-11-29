using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>
    /// 虚空之梦双形态骨骼渲染节点：
    /// 1) 绵羊形态：悬浮漂浮、双瞳游弋、耳尾轻颤与飘升 Zzz 催眠符；
    /// 2) 变身瞬间：5 帧手绘羊毛云爆发遮掩绵羊→公鸡切换；
    /// 3) 公鸡形态：双腿交替步态、垂落羊头与黑丝眼尾摆动、长颈四瞳游弋、主眼眨眼/警觉切换与张喙啼鸣。
    /// </summary>
    public class PawnRenderNode_VoidDreamPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();

        public PawnRenderNodeProperties_VoidDreamPart PartProps => Props as PawnRenderNodeProperties_VoidDreamPart;

        public PawnRenderNode_VoidDreamPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        /// <summary>禁用引擎默认 West 网格翻转，统一使用独立 Left 贴图与枢轴/角度镜像。</summary>
        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static bool IsHeldOnPlatform(Pawn pawn)
        {
            return pawn is LC_VoidDreamPawn vd && vd.IsHeldOnPlatform;
        }

        public static CompVoidDream GetVoidDreamComp(Pawn pawn)
        {
            return (pawn as LC_VoidDreamPawn)?.DreamComp ?? pawn?.TryGetComp<CompVoidDream>();
        }

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_VoidDreamPart partProps = PartProps;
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

            if (parms.pawn is LC_VoidDreamPawn vd && vd.DreamComp?.Escaped == true)
            {
                return vd.IsFacingLeft;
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
            PawnRenderNodeProperties_VoidDreamPart partProps = PartProps;
            if (partProps == null || partProps.IsGroupRoot || partProps.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(partProps.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_VoidDreamPart partProps = PartProps;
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

        /// <summary>公鸡主眼眨眼阶段：0=睁眼，1=半闭，2=全闭；啼鸣时圆睁不眨眼。</summary>
        public static int GetRoosterBlinkStage(Pawn pawn)
        {
            CompVoidDream comp = GetVoidDreamComp(pawn);
            if (comp != null && (comp.IsCrowing || comp.IsTransforming))
            {
                return 0;
            }

            int ticks = (Find.TickManager?.TicksGame ?? 0) + ((pawn?.thingIDNumber ?? 0) * 41);
            int cycle = Mathf.Abs(ticks) % 195;
            if (cycle >= 182 && cycle <= 184) return 1;
            if (cycle >= 185 && cycle <= 189) return 2;
            if (cycle >= 190 && cycle <= 192) return 1;
            return 0;
        }

        public string ResolveDynamicTexPath(PawnDrawParms parms, bool leftFacing)
        {
            PawnRenderNodeProperties_VoidDreamPart partProps = PartProps;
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
                case VoidDreamRenderRole.RoosterRealEye:
                    // basePath = Open, alts[0] = Alert, alts[1] = Half, alts[2] = Closed
                    if (!parms.Portrait && alts != null)
                    {
                        CompVoidDream comp = GetVoidDreamComp(parms.pawn);
                        if (comp != null && comp.IsCrowing && alts.Count > 0)
                        {
                            return alts[0];
                        }

                        int blink = GetRoosterBlinkStage(parms.pawn);
                        if (blink == 2 && alts.Count > 2) return alts[2];
                        if (blink == 1 && alts.Count > 1) return alts[1];
                    }
                    return basePath;

                case VoidDreamRenderRole.TransformCloud:
                    // basePath = Cloud1, alts[0..3] = Cloud2..5 mapped across Transform cloud window (0..1)
                    if (alts != null && alts.Count >= 4)
                    {
                        CompVoidDream comp = GetVoidDreamComp(parms.pawn);
                        float p = comp != null ? comp.TransformCloudProgress : 0f;
                        int frame = Mathf.Clamp(Mathf.FloorToInt(p * 5f), 0, 4);
                        return frame == 0 ? basePath : alts[frame - 1];
                    }
                    return basePath;

                default:
                    return basePath;
            }
        }
    }
}
