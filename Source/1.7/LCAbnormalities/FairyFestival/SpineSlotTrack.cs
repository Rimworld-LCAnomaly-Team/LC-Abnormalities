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
    public sealed class SpineSlotTrack
    {
        public int SlotIndex;
        public SpineAttachmentKeyframe[] Attachment;
        public SpineColorKeyframe[] Color;
    }
}
