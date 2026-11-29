using System.Collections.Generic;
using NothingThere.Comp;
using NothingThere.Things;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Render
{
    /// <summary>一无所有分段骨骼渲染节点的属性定义。</summary>
    public class PawnRenderNodeProperties_NothingTherePart : PawnRenderNodeProperties
    {
        public NothingThereRenderRole role = NothingThereRenderRole.DogPart;
        public float formScale = 1f;
        public bool useTransparentShader = false;
        public bool flipOnWest = true;
        public string texPathLeft;
        public Vector2 eyePivotUV = new Vector2(0.5f, 0.5f);
        public Vector2 eyeCenterOffsetUV = Vector2.zero;
        public Vector2 eyeOrbitRadius = Vector2.zero;
        public float eyeRotAmplitude = 0f;
        public int eyePeriodTicks = 97;
        public float eyePhaseOffset = 0f;

        public bool IsFormRoot =>
            role == NothingThereRenderRole.FormRoot_Dog
            || role == NothingThereRenderRole.FormRoot_Disguise
            || role == NothingThereRenderRole.FormRoot_Cocoon
            || role == NothingThereRenderRole.FormRoot_True;

        public PawnRenderNodeProperties_NothingTherePart()
        {
            nodeClass = typeof(PawnRenderNode_NothingTherePart);
            workerClass = typeof(PawnRenderNodeWorker_NothingTherePart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            // PawnRenderNode.AppendRequests skips children if useGraphic is true without any emitted request.
            if (IsFormRoot)
            {
                useGraphic = false;
            }
        }
    }
}
