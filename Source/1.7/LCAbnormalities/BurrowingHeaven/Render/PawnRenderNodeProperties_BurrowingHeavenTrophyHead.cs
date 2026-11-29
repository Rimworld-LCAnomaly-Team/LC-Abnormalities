using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BurrowingHeaven.Things;
using RimWorld;
using UnityEngine;
using Verse;

namespace BurrowingHeaven.Render
{
    public class PawnRenderNodeProperties_BurrowingHeavenTrophyHead : PawnRenderNodeProperties
    {
        public int slotIndex;
        public BurrowingHeavenTrophyLayerKind layerKind = BurrowingHeavenTrophyLayerKind.Head;
        public Vector3 localOffset = Vector3.zero;
        public float defaultTiltAngle = 0f;
        public float headScale = 0.80f;

        public PawnRenderNodeProperties_BurrowingHeavenTrophyHead()
        {
            nodeClass = typeof(PawnRenderNode_BurrowingHeavenTrophyHead);
            workerClass = typeof(PawnRenderNodeWorker_BurrowingHeavenTrophyHead);
        }
    }
}
