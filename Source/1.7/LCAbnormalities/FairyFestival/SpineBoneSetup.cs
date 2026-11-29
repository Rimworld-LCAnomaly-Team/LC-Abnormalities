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
    public struct SpineBoneSetup
    {
        public string Name;
        public int ParentIndex;
        public float X;
        public float Y;
        public float Rotation;
        public float ScaleX;
        public float ScaleY;
        public float ShearX;
        public float ShearY;
    }
}
