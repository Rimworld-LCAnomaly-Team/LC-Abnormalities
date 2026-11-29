using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class PawnRenderNodeProperties_ScarecrowPart : PawnRenderNodeProperties
    {
        public string role = "Scarecrow_Torso";
        public float containedScale = 2.10f;
        public float breachedScale = 2.35f;
        public float portraitScale = 2.15f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;
        public List<string> alternateTexPaths;

        public bool IsGroupRoot => role == "Root" || !useGraphic;

        public PawnRenderNodeProperties_ScarecrowPart()
        {
            nodeClass = typeof(PawnRenderNode_ScarecrowPart);
            workerClass = typeof(PawnRenderNodeWorker_ScarecrowPart);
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
