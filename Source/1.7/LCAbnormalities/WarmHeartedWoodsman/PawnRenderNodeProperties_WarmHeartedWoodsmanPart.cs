using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class PawnRenderNodeProperties_WarmHeartedWoodsmanPart : PawnRenderNodeProperties
    {
        public string role = "Woodsman_Torso";
        public float containedScale = 5.60f;
        public float breachedScale = 6.20f;
        public float portraitScale = 3.20f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;
        public List<string> alternateTexPaths;

        public bool IsGroupRoot => role == "Root" || !useGraphic;

        public PawnRenderNodeProperties_WarmHeartedWoodsmanPart()
        {
            nodeClass = typeof(PawnRenderNode_WarmHeartedWoodsmanPart);
            workerClass = typeof(PawnRenderNodeWorker_WarmHeartedWoodsmanPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (IsGroupRoot)
            {
                useGraphic = false;
            }
        }
    }
}
