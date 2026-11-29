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
    public sealed class FairySpineData
    {
        public const float CenterX = 0.4f;
        public const float CenterY = 275.3f;
        public const float PixelsToWorld = 0.00268f;
        public const float SlotDepthStep = 0.00025f;
        public const int EyeSlotIndex = 15;
        public const int Mouth1SlotIndex = 16;
        public const int Mouth2SlotIndex = 17;
        public const int FirstAdditiveSlotIndex = 21;

        public SpineBoneSetup[] Bones;
        public SpineSlotSetup[] Slots;
        public SpineAnimationClip DefaultAnim;
        public SpineAnimationClip GiveFairyAnim;

        public readonly int[] BatchVertexCounts = new int[4];
        public readonly List<int>[] BatchTriangleLists = new List<int>[4];
        public readonly Vector2[][] BatchUVs = new Vector2[4][];
        public readonly int[][] BatchTriangles = new int[4][];

        public int EyeGlowVertexOffset;

        public static FairySpineData Load(string jsonPath, FairySpineAtlas atlas)
        {
            using FileStream stream = File.OpenRead(jsonPath);
            using JsonDocument doc = JsonDocument.Parse(stream);
            JsonElement root = doc.RootElement;

            FairySpineData data = new FairySpineData();
            for (int b = 0; b < 4; b++)
            {
                data.BatchTriangleLists[b] = new List<int>();
            }

            // 1. Bones
            JsonElement bonesEl = root.GetProperty("bones");
            int boneCount = bonesEl.GetArrayLength();
            data.Bones = new SpineBoneSetup[boneCount];
            Dictionary<string, int> boneMap = new Dictionary<string, int>(boneCount, StringComparer.Ordinal);
            for (int i = 0; i < boneCount; i++)
            {
                JsonElement be = bonesEl[i];
                string bName = be.GetProperty("name").GetString();
                string pName = be.TryGetProperty("parent", out JsonElement pEl) ? pEl.GetString() : null;
                int parentIdx = (!string.IsNullOrEmpty(pName) && boneMap.TryGetValue(pName, out int p)) ? p : -1;

                data.Bones[i] = new SpineBoneSetup
                {
                    Name = bName,
                    ParentIndex = parentIdx,
                    X = GetFloat(be, "x", 0f),
                    Y = GetFloat(be, "y", 0f),
                    Rotation = GetFloat(be, "rotation", 0f),
                    ScaleX = GetFloat(be, "scaleX", 1f),
                    ScaleY = GetFloat(be, "scaleY", 1f),
                    ShearX = GetFloat(be, "shearX", 0f),
                    ShearY = GetFloat(be, "shearY", 0f)
                };
                boneMap[bName] = i;
            }

            // 2. Slots + Skin Attachments
            JsonElement defaultSkin = root.GetProperty("skins").GetProperty("default");
            JsonElement slotsEl = root.GetProperty("slots");
            int slotCount = slotsEl.GetArrayLength();
            data.Slots = new SpineSlotSetup[slotCount];
            Dictionary<string, int> slotMap = new Dictionary<string, int>(slotCount, StringComparer.Ordinal);

            for (int i = 0; i < slotCount; i++)
            {
                JsonElement se = slotsEl[i];
                string sName = se.GetProperty("name").GetString();
                string bName = se.GetProperty("bone").GetString();
                string setupAtt = se.TryGetProperty("attachment", out JsonElement attProp) && attProp.ValueKind == JsonValueKind.String
                    ? attProp.GetString()
                    : null;
                Color setupCol = se.TryGetProperty("color", out JsonElement colProp)
                    ? ParseHexColor(colProp.GetString())
                    : Color.white;
                bool isAdditive = se.TryGetProperty("blend", out JsonElement blendProp)
                    && string.Equals(blendProp.GetString(), "additive", StringComparison.OrdinalIgnoreCase);

                SpineAttachmentData attData = null;
                if (defaultSkin.TryGetProperty(sName, out JsonElement skinSlotEl))
                {
                    foreach (JsonProperty attEntry in skinSlotEl.EnumerateObject())
                    {
                        attData = ParseAttachment(attEntry.Name, attEntry.Value, boneMap[bName], boneMap, atlas);
                        break;
                    }
                }

                int batchIdx;
                if (isAdditive)
                {
                    batchIdx = 3;
                }
                else if (attData != null && attData.PageIndex == 1)
                {
                    batchIdx = 1;
                }
                else if (i <= 17)
                {
                    batchIdx = 0;
                }
                else
                {
                    batchIdx = 2;
                }

                int vOffset = data.BatchVertexCounts[batchIdx];
                int vCount = attData?.VertexCount ?? 0;
                data.BatchVertexCounts[batchIdx] += vCount;

                if (attData != null)
                {
                    List<int> triList = data.BatchTriangleLists[batchIdx];
                    int[] tris = attData.Triangles;
                    for (int t = 0; t < tris.Length; t++)
                    {
                        triList.Add(vOffset + tris[t]);
                    }
                }

                data.Slots[i] = new SpineSlotSetup
                {
                    Index = i,
                    Name = sName,
                    BoneIndex = boneMap[bName],
                    SetupAttachmentName = setupAtt,
                    SetupColor = setupCol,
                    IsAdditive = isAdditive,
                    BatchIndex = batchIdx,
                    VertexOffset = vOffset,
                    VertexCount = vCount,
                    Attachment = attData
                };
                slotMap[sName] = i;
            }

            // Reserve 4 extra vertices at end of Batch 3 for additive Eye glow during Give_fairy / Feast
            SpineAttachmentData eyeAtt = data.Slots[EyeSlotIndex].Attachment;
            data.EyeGlowVertexOffset = data.BatchVertexCounts[3];
            if (eyeAtt != null && eyeAtt.VertexCount == 4)
            {
                data.BatchVertexCounts[3] += 4;
                List<int> addTris = data.BatchTriangleLists[3];
                for (int t = 0; t < eyeAtt.Triangles.Length; t++)
                {
                    addTris.Add(data.EyeGlowVertexOffset + eyeAtt.Triangles[t]);
                }
            }

            // Bake fixed UVs and triangles per batch
            for (int b = 0; b < 4; b++)
            {
                data.BatchUVs[b] = new Vector2[data.BatchVertexCounts[b]];
                data.BatchTriangles[b] = data.BatchTriangleLists[b].ToArray();
            }

            for (int i = 0; i < slotCount; i++)
            {
                SpineSlotSetup s = data.Slots[i];
                if (s.Attachment == null)
                {
                    continue;
                }

                Vector2[] dst = data.BatchUVs[s.BatchIndex];
                Array.Copy(s.Attachment.UVs, 0, dst, s.VertexOffset, s.VertexCount);
            }

            if (eyeAtt != null && eyeAtt.VertexCount == 4)
            {
                Array.Copy(eyeAtt.UVs, 0, data.BatchUVs[3], data.EyeGlowVertexOffset, 4);
            }

            // 3. Animations
            JsonElement animsEl = root.GetProperty("animations");
            if (animsEl.TryGetProperty("Default", out JsonElement defAnimEl))
            {
                data.DefaultAnim = ParseAnimation("Default", defAnimEl, boneMap, slotMap);
            }
            if (animsEl.TryGetProperty("Give_fairy", out JsonElement giveAnimEl))
            {
                data.GiveFairyAnim = ParseAnimation("Give_fairy", giveAnimEl, boneMap, slotMap);
            }

            return data;
        }

        private static SpineAttachmentData ParseAttachment(
            string keyName,
            JsonElement el,
            int defaultBoneIndex,
            Dictionary<string, int> boneMap,
            FairySpineAtlas atlas)
        {
            string regionName = GetString(el, "path") ?? GetString(el, "name") ?? keyName;
            if (!atlas.Regions.TryGetValue(regionName, out FairySpineAtlasRegion region))
            {
                Log.Warning($"[LCAbnormalities] Fairy Spine atlas region not found: {regionName}");
                return null;
            }

            Color attColor = el.TryGetProperty("color", out JsonElement colEl)
                ? ParseHexColor(colEl.GetString())
                : Color.white;
            string typeStr = GetString(el, "type") ?? "region";

            if (typeStr == "mesh")
            {
                float[] uvsRaw = ReadFloatArray(el.GetProperty("uvs"));
                int[] trisRaw = ReadIntArray(el.GetProperty("triangles"));
                float[] vertsRaw = ReadFloatArray(el.GetProperty("vertices"));

                int vCount = uvsRaw.Length / 2;
                Vector2[] mappedUvs = new Vector2[vCount];
                for (int k = 0; k < vCount; k++)
                {
                    mappedUvs[k] = region.MapUV(uvsRaw[k * 2], uvsRaw[k * 2 + 1]);
                }

                // Reverse winding so +Y faces camera in XZ plane
                int[] tris = new int[trisRaw.Length];
                for (int t = 0; t < trisRaw.Length; t += 3)
                {
                    tris[t] = trisRaw[t];
                    tris[t + 1] = trisRaw[t + 2];
                    tris[t + 2] = trisRaw[t + 1];
                }

                SpineVertexSlice[] slices = new SpineVertexSlice[vCount];
                List<SpineMeshWeight> weights = new List<SpineMeshWeight>(vCount * 2);

                if (vertsRaw.Length == uvsRaw.Length)
                {
                    for (int k = 0; k < vCount; k++)
                    {
                        slices[k] = new SpineVertexSlice { Start = k, Count = 1 };
                        weights.Add(new SpineMeshWeight
                        {
                            BoneIndex = defaultBoneIndex,
                            X = vertsRaw[k * 2],
                            Y = vertsRaw[k * 2 + 1],
                            Weight = 1f
                        });
                    }
                }
                else
                {
                    int idx = 0;
                    for (int k = 0; k < vCount; k++)
                    {
                        int n = Mathf.RoundToInt(vertsRaw[idx++]);
                        slices[k] = new SpineVertexSlice { Start = weights.Count, Count = n };
                        for (int w = 0; w < n; w++)
                        {
                            int bIdx = Mathf.RoundToInt(vertsRaw[idx++]);
                            float vx = vertsRaw[idx++];
                            float vy = vertsRaw[idx++];
                            float weight = vertsRaw[idx++];
                            weights.Add(new SpineMeshWeight
                            {
                                BoneIndex = bIdx,
                                X = vx,
                                Y = vy,
                                Weight = weight
                            });
                        }
                    }
                }

                return new SpineAttachmentData
                {
                    Name = keyName,
                    IsMesh = true,
                    PageIndex = region.PageIndex,
                    Color = attColor,
                    VertexCount = vCount,
                    UVs = mappedUvs,
                    Triangles = tris,
                    WeightSlices = slices,
                    Weights = weights.ToArray()
                };
            }
            else
            {
                float ax = GetFloat(el, "x", 0f);
                float ay = GetFloat(el, "y", 0f);
                float rot = GetFloat(el, "rotation", 0f) * Mathf.Deg2Rad;
                float sx = GetFloat(el, "scaleX", 1f);
                float sy = GetFloat(el, "scaleY", 1f);
                float hw = GetFloat(el, "width", 1f) * 0.5f * sx;
                float hh = GetFloat(el, "height", 1f) * 0.5f * sy;

                float cosR = Mathf.Cos(rot);
                float sinR = Mathf.Sin(rot);

                Vector2[] localVerts = new Vector2[4];
                localVerts[0] = new Vector2(ax + (-hw * cosR - (-hh) * sinR), ay + (-hw * sinR + (-hh) * cosR)); // BL
                localVerts[1] = new Vector2(ax + (-hw * cosR - hh * sinR), ay + (-hw * sinR + hh * cosR));       // TL
                localVerts[2] = new Vector2(ax + (hw * cosR - hh * sinR), ay + (hw * sinR + hh * cosR));         // TR
                localVerts[3] = new Vector2(ax + (hw * cosR - (-hh) * sinR), ay + (hw * sinR + (-hh) * cosR));   // BR

                Vector2[] uvs = new Vector2[4];
                uvs[0] = region.MapUV(0f, 1f); // BL
                uvs[1] = region.MapUV(0f, 0f); // TL
                uvs[2] = region.MapUV(1f, 0f); // TR
                uvs[3] = region.MapUV(1f, 1f); // BR

                return new SpineAttachmentData
                {
                    Name = keyName,
                    IsMesh = false,
                    PageIndex = region.PageIndex,
                    Color = attColor,
                    VertexCount = 4,
                    LocalVerts = localVerts,
                    UVs = uvs,
                    Triangles = new[] { 0, 1, 2, 0, 2, 3 }
                };
            }
        }

        private static SpineAnimationClip ParseAnimation(
            string name,
            JsonElement animEl,
            Dictionary<string, int> boneMap,
            Dictionary<string, int> slotMap)
        {
            float maxTime = 0f;
            List<SpineBoneTrack> boneTracks = new List<SpineBoneTrack>();
            List<SpineSlotTrack> slotTracks = new List<SpineSlotTrack>();

            if (animEl.TryGetProperty("bones", out JsonElement bonesEl))
            {
                foreach (JsonProperty bProp in bonesEl.EnumerateObject())
                {
                    if (!boneMap.TryGetValue(bProp.Name, out int boneIdx))
                    {
                        continue;
                    }

                    SpineBoneTrack tr = new SpineBoneTrack { BoneIndex = boneIdx };
                    JsonElement bObj = bProp.Value;

                    if (bObj.TryGetProperty("rotate", out JsonElement rotEl))
                    {
                        tr.Rotate = ParseFloatTrack(rotEl, "angle", null, 0f, ref maxTime);
                    }
                    if (bObj.TryGetProperty("translate", out JsonElement trEl))
                    {
                        tr.Translate = ParseFloatTrack(trEl, "x", "y", 0f, ref maxTime);
                    }
                    if (bObj.TryGetProperty("scale", out JsonElement scEl))
                    {
                        tr.Scale = ParseFloatTrack(scEl, "x", "y", 1f, ref maxTime);
                    }
                    if (bObj.TryGetProperty("shear", out JsonElement shEl))
                    {
                        tr.Shear = ParseFloatTrack(shEl, "x", "y", 0f, ref maxTime);
                    }

                    boneTracks.Add(tr);
                }
            }

            if (animEl.TryGetProperty("slots", out JsonElement slotsEl))
            {
                foreach (JsonProperty sProp in slotsEl.EnumerateObject())
                {
                    if (!slotMap.TryGetValue(sProp.Name, out int slotIdx))
                    {
                        continue;
                    }

                    SpineSlotTrack tr = new SpineSlotTrack { SlotIndex = slotIdx };
                    JsonElement sObj = sProp.Value;

                    if (sObj.TryGetProperty("attachment", out JsonElement attEl))
                    {
                        int len = attEl.GetArrayLength();
                        tr.Attachment = new SpineAttachmentKeyframe[len];
                        for (int k = 0; k < len; k++)
                        {
                            JsonElement kf = attEl[k];
                            float t = GetFloat(kf, "time", 0f);
                            if (t > maxTime) maxTime = t;
                            string attName = kf.TryGetProperty("name", out JsonElement nEl) && nEl.ValueKind == JsonValueKind.String
                                ? nEl.GetString()
                                : null;
                            tr.Attachment[k] = new SpineAttachmentKeyframe { Time = t, Name = attName };
                        }
                    }

                    if (sObj.TryGetProperty("color", out JsonElement colEl))
                    {
                        int len = colEl.GetArrayLength();
                        tr.Color = new SpineColorKeyframe[len];
                        for (int k = 0; k < len; k++)
                        {
                            JsonElement kf = colEl[k];
                            float t = GetFloat(kf, "time", 0f);
                            if (t > maxTime) maxTime = t;
                            Color c = ParseHexColor(GetString(kf, "color"));
                            bool stepped = kf.TryGetProperty("curve", out JsonElement cEl)
                                && cEl.ValueKind == JsonValueKind.String
                                && cEl.GetString() == "stepped";
                            tr.Color[k] = new SpineColorKeyframe { Time = t, Color = c, Stepped = stepped };
                        }
                    }

                    slotTracks.Add(tr);
                }
            }

            return new SpineAnimationClip
            {
                Name = name,
                Duration = Mathf.Max(0.01f, maxTime),
                BoneTracks = boneTracks.ToArray(),
                SlotTracks = slotTracks.ToArray()
            };
        }

        private static SpineFloatKeyframe[] ParseFloatTrack(
            JsonElement arrEl,
            string prop0,
            string prop1,
            float defaultVal,
            ref float maxTime)
        {
            int len = arrEl.GetArrayLength();
            SpineFloatKeyframe[] arr = new SpineFloatKeyframe[len];
            for (int k = 0; k < len; k++)
            {
                JsonElement kf = arrEl[k];
                float t = GetFloat(kf, "time", 0f);
                if (t > maxTime) maxTime = t;
                bool stepped = kf.TryGetProperty("curve", out JsonElement cEl)
                    && cEl.ValueKind == JsonValueKind.String
                    && cEl.GetString() == "stepped";
                arr[k] = new SpineFloatKeyframe
                {
                    Time = t,
                    V0 = GetFloat(kf, prop0, defaultVal),
                    V1 = prop1 != null ? GetFloat(kf, prop1, defaultVal) : 0f,
                    Stepped = stepped
                };
            }
            return arr;
        }

        public static Color ParseHexColor(string hex)
        {
            if (string.IsNullOrEmpty(hex) || hex.Length < 6)
            {
                return Color.white;
            }

            byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            byte a = hex.Length >= 8
                ? byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture)
                : (byte)255;
            return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
        }

        private static float GetFloat(JsonElement el, string prop, float def)
        {
            return el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.Number
                ? (float)val.GetDouble()
                : def;
        }

        private static string GetString(JsonElement el, string prop)
        {
            return el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String
                ? val.GetString()
                : null;
        }

        private static float[] ReadFloatArray(JsonElement arr)
        {
            int len = arr.GetArrayLength();
            float[] result = new float[len];
            for (int i = 0; i < len; i++)
            {
                result[i] = (float)arr[i].GetDouble();
            }
            return result;
        }

        private static int[] ReadIntArray(JsonElement arr)
        {
            int len = arr.GetArrayLength();
            int[] result = new int[len];
            for (int i = 0; i < len; i++)
            {
                result[i] = arr[i].GetInt32();
            }
            return result;
        }
    }
}
