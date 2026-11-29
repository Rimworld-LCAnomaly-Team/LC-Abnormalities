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
    public struct SpineMeshWeight
    {
        public int BoneIndex;
        public float X;
        public float Y;
        public float Weight;
    }
}
