using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>精灵盛宴 Spine 骨骼渲染节点属性。</summary>
    public class PawnRenderNodeProperties_FairyFestivalPart : PawnRenderNodeProperties
    {
        public FairyFestivalPartRole role = FairyFestivalPartRole.SpineRoot;
        public float formScale = 1f;
        public bool useTransparentShader = false;
        public bool useGlowShader = false;
        public string texPathAlt;

        public bool IsNonGraphicGroup =>
            role == FairyFestivalPartRole.SpineRoot
            || role == FairyFestivalPartRole.Root
            || role == FairyFestivalPartRole.BodyGroup;

        public PawnRenderNodeProperties_FairyFestivalPart()
        {
            nodeClass = typeof(PawnRenderNode_FairyFestivalPart);
            workerClass = typeof(PawnRenderNodeWorker_FairyFestivalPart);
            pawnType = RenderNodePawnType.Any;
            drawSize = Vector2.one;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsNonGraphicGroup)
            {
                useGraphic = false;
            }
        }
    }
}
