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
    public sealed class SpineBoneTrack
    {
        public int BoneIndex;
        public SpineFloatKeyframe[] Rotate;
        public SpineFloatKeyframe[] Translate;
        public SpineFloatKeyframe[] Scale;
        public SpineFloatKeyframe[] Shear;
    }
}
