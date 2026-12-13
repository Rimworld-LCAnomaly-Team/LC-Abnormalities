using LCAbnormalities.Shared;
using System.Collections.Generic;
using NothingThere.Comp;
using NothingThere.Things;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Render
{
    /// <summary>一无所有分段骨骼渲染节点：支持状态切换、独立左向贴图与动态伪装立绘。</summary>
    public class PawnRenderNode_NothingTherePart : PawnRenderNode_CroppedPart
    {
        private Graphic cachedGraphic;
        private Graphic cachedGraphicLeft;

        public PawnRenderNodeProperties_NothingTherePart PartProps => Props as PawnRenderNodeProperties_NothingTherePart;

        public PawnRenderNode_NothingTherePart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree, (props as PawnRenderNodeProperties_NothingTherePart)?.texPathLeft)
        {
        }

        /// <summary>禁用引擎默认的 West 网格反转，避免与人形 MeshSet 的西向翻转双重抵消。</summary>
        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public override bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_NothingTherePart partProps = PartProps;
            if (partProps == null || !partProps.flipOnWest)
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

            if (!parms.Portrait && parms.pawn is LC_NothingTherePawn nt && nt.SelfEntityComp?.Escaped == true)
            {
                return nt.IsFacingLeft;
            }

            return false;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            if (meshSet == null)
            {
                return null;
            }

            // 拟态材质本身有四向。只有失去拟态对象后使用的单张犬形贴图需要翻转网格。
            Mesh mesh = meshSet.MeshAt(Rot4.South);
            if (PartProps?.role == NothingThereRenderRole.DisguiseBody && !parms.Portrait
                && parms.facing == Rot4.West && parms.pawn is LC_NothingTherePawn pawn
                && pawn.SelfEntityComp is { CurrentForm: NothingThereForm.Form1_Disguised, CachedDisguiseMaterial: null })
                return MeshPool.GridPlaneFlip(mesh);
            return base.GetMesh(parms);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && PartProps.IsFormRoot)
            {
                return null;
            }

            if (Props.overrideMeshSize.HasValue)
            {
                return base.MeshSetFor(pawn);
            }

            // 使用 1x1 单位网格，使所有 UV 枢轴 (u-0.5, v-0.5) 与眼球/骨骼偏移在本地坐标系 1:1 严格对齐
            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GraphicLeftFor(Pawn pawn)
        {
            PawnRenderNodeProperties_NothingTherePart partProps = PartProps;
            if (partProps == null || partProps.IsFormRoot || partProps.texPathLeft.NullOrEmpty())
            {
                return null;
            }

            if (cachedGraphicLeft != null)
            {
                return cachedGraphicLeft;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            Shader shader = partProps.useTransparentShader ? ShaderDatabase.Transparent : ShaderDatabase.Cutout;
            cachedGraphicLeft = GraphicDatabase.Get<Graphic_Single>(partProps.texPathLeft, shader, Vector2.one, Color.white);
            return cachedGraphicLeft;
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_NothingTherePart partProps = PartProps;
            if (partProps == null || partProps.IsFormRoot)
            {
                return null;
            }

            if (cachedGraphic != null)
            {
                return cachedGraphic;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            string tex = partProps.texPath;
            if (tex.NullOrEmpty())
            {
                return null;
            }

            Shader shader = partProps.useTransparentShader ? ShaderDatabase.Transparent : ShaderDatabase.Cutout;
            cachedGraphic = GraphicDatabase.Get<Graphic_Single>(tex, shader, Vector2.one, Color.white);
            return cachedGraphic;
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            Graphic g = GraphicFor(pawn);
            if (g != null)
            {
                yield return g;
            }

            // 预加载左向独立贴图与隐身材质变体，避免后续多线程 ParallelPreDraw 触发离主线程加载错误
            Graphic left = GraphicLeftFor(pawn);
            if (left != null)
            {
                yield return left;
            }
        }

        protected override void EnsureMaterialVariantsInitialized(Graphic g)
        {
            base.EnsureMaterialVariantsInitialized(g);
            if (UnityData.IsInMainThread && PartProps?.role == NothingThereRenderRole.DisguiseBody)
            {
                (tree?.pawn as LC_NothingTherePawn)?.SelfEntityComp?.EnsureDisguiseMaterialInitialized();
            }
        }
    }
}
