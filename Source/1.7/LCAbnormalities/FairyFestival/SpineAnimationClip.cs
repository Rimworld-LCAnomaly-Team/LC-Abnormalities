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
    public sealed class SpineAnimationClip
    {
        public string Name;
        public float Duration;
        public SpineBoneTrack[] BoneTracks;
        public SpineSlotTrack[] SlotTracks;
    }
}
