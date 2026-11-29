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
    public struct ResolvedTrophyLayer
    {
        public Material material;
        public Mesh mesh;
        public Matrix4x4 localXZMatrix;
        public float subAltitude;
    }
}
