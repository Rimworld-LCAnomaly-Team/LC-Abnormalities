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
    public sealed class FairySpineAtlasRegion
    {
        public int PageIndex;
        public string Name;
        public bool Rotated;
        public float U;
        public float V;
        public float U2;
        public float V2;

        public Vector2 MapUV(float ru, float rv)
        {
            if (Rotated)
            {
                return new Vector2(U + rv * (U2 - U), V2 - ru * (V2 - V));
            }

            return new Vector2(U + ru * (U2 - U), V + rv * (V2 - V));
        }
    }
}
