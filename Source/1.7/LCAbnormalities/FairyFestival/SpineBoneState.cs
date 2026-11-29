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
    public struct SpineBoneState
    {
        public float X;
        public float Y;
        public float Rotation;
        public float ScaleX;
        public float ScaleY;
        public float ShearX;
        public float ShearY;
        // 2x3 world affine matrix
        public float A;
        public float B;
        public float C;
        public float D;
        public float WX;
        public float WY;
    }
}
