using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using LCAbnormalities.Settings;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    public sealed class SpineAttachmentData
    {
        public string Name;
        public bool IsMesh;
        public int PageIndex;
        public Color Color;
        public int VertexCount;
        public Vector2[] LocalVerts; // Only for Region (4 verts)
        public Vector2[] UVs;
        public int[] Triangles;
        public SpineVertexSlice[] WeightSlices; // Only for Mesh
        public SpineMeshWeight[] Weights;       // Only for Mesh
    }
}
