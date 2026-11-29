using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class PawnRenderNodeProperties_FragmentOfTheUniversePart : PawnRenderNodeProperties
    {
        public string role = "Cosmos_Body";
        public float containedScale = 3.35f;
        public float breachedScale = 3.65f;
        public float portraitScale = 2.60f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;
        public List<string> alternateTexPaths;

        public bool IsGroupRoot => role == "Root" || !useGraphic;

        public PawnRenderNodeProperties_FragmentOfTheUniversePart()
        {
            nodeClass = typeof(PawnRenderNode_FragmentOfTheUniversePart);
            workerClass = typeof(PawnRenderNodeWorker_FragmentOfTheUniversePart);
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
