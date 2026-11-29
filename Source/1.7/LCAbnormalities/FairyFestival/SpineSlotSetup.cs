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
    public sealed class SpineSlotSetup
    {
        public int Index;
        public string Name;
        public int BoneIndex;
        public string SetupAttachmentName;
        public Color SetupColor;
        public bool IsAdditive;
        public int BatchIndex;
        public int VertexOffset;
        public int VertexCount;
        public SpineAttachmentData Attachment;
    }
}
