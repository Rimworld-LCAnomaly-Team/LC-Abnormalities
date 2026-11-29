using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Ppodae
{
    public class PawnRenderNodeProperties_PpodaePart : PawnRenderNodeProperties
    {
        public string role = "Ppodae_Puppy_Body";
        public string formGroup = "Puppy";
        public float containedScale = 1.45f;
        public float frenzyScale = 2.10f;
        public float portraitScale = 1.55f;
        public Vector3 containedOffset = Vector3.zero;
        public bool useTransparentShader = false;
        public List<string> alternateTexPaths;

        public bool IsGroupRoot => role == "Root" || !useGraphic;

        public PawnRenderNodeProperties_PpodaePart()
        {
            nodeClass = typeof(PawnRenderNode_PpodaePart);
            workerClass = typeof(PawnRenderNodeWorker_PpodaePart);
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
