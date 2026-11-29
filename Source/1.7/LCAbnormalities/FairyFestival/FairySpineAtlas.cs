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
    public sealed class FairySpineAtlas
    {
        public readonly Dictionary<string, FairySpineAtlasRegion> Regions = new Dictionary<string, FairySpineAtlasRegion>(StringComparer.Ordinal);

        public static FairySpineAtlas Load(string path)
        {
            FairySpineAtlas atlas = new FairySpineAtlas();
            string[] lines = File.ReadAllLines(path);

            int pageIndex = -1;
            float pageW = 1024f;
            float pageH = 1024f;
            bool expectingPage = true;
            FairySpineAtlasRegion currentRegion = null;
            int rx = 0, ry = 0, rw = 1, rh = 1;

            void FlushRegion()
            {
                if (currentRegion == null)
                {
                    return;
                }

                currentRegion.U = rx / pageW;
                currentRegion.V = ry / pageH;
                if (currentRegion.Rotated)
                {
                    currentRegion.U2 = (rx + rh) / pageW;
                    currentRegion.V2 = (ry + rw) / pageH;
                }
                else
                {
                    currentRegion.U2 = (rx + rw) / pageW;
                    currentRegion.V2 = (ry + rh) / pageH;
                }

                atlas.Regions[currentRegion.Name] = currentRegion;
                currentRegion = null;
            }

            for (int i = 0; i < lines.Length; i++)
            {
                string raw = lines[i];
                string trimmed = raw.Trim();
                if (trimmed.Length == 0)
                {
                    FlushRegion();
                    expectingPage = true;
                    continue;
                }

                bool indented = char.IsWhiteSpace(raw[0]);
                int colon = trimmed.IndexOf(':');
                if (!indented && colon < 0)
                {
                    if (expectingPage)
                    {
                        FlushRegion();
                        pageIndex++;
                        pageW = 1024f;
                        pageH = 1024f;
                        expectingPage = false;
                    }
                    else
                    {
                        FlushRegion();
                        currentRegion = new FairySpineAtlasRegion
                        {
                            PageIndex = pageIndex,
                            Name = trimmed
                        };
                        rx = 0;
                        ry = 0;
                        rw = 1;
                        rh = 1;
                    }
                    continue;
                }

                if (colon <= 0)
                {
                    continue;
                }

                string key = trimmed.Substring(0, colon).Trim();
                string val = trimmed.Substring(colon + 1).Trim();

                if (currentRegion == null)
                {
                    if (key == "size")
                    {
                        ParsePair(val, out int pw, out int ph);
                        pageW = Mathf.Max(1, pw);
                        pageH = Mathf.Max(1, ph);
                    }
                }
                else
                {
                    switch (key)
                    {
                        case "rotate":
                            currentRegion.Rotated = string.Equals(val, "true", StringComparison.OrdinalIgnoreCase);
                            break;
                        case "xy":
                            ParsePair(val, out rx, out ry);
                            break;
                        case "size":
                            ParsePair(val, out rw, out rh);
                            break;
                    }
                }
            }

            FlushRegion();
            return atlas;
        }

        private static void ParsePair(string val, out int a, out int b)
        {
            int comma = val.IndexOf(',');
            if (comma < 0)
            {
                a = 0;
                b = 0;
                return;
            }

            int.TryParse(val.Substring(0, comma).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out a);
            int.TryParse(val.Substring(comma + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out b);
        }
    }
}
