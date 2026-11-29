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
    public struct SpineFloatKeyframe
    {
        public float Time;
        public float V0;
        public float V1;
        public bool Stepped;
    }
}
