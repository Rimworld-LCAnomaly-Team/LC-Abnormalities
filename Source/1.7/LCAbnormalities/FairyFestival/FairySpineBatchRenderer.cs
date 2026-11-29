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
    /// <summary>
    /// 持有 4 个固定拓扑 UnityEngine.Mesh 与零分配工作缓存的 Spine 蒙皮批量渲染器。
    /// </summary>
    public sealed class FairySpineBatchRenderer
    {
        private readonly FairySpineData data;
        private readonly SpineBoneState[] boneStates;
        private readonly string[] slotAttachments;
        private readonly Color[] slotColors;

        private readonly Mesh[] meshes = new Mesh[4];
        private readonly Vector3[][] batchVerts = new Vector3[4][];
        private readonly Color32[][] batchColors = new Color32[4][];

        private int lastFrameStamp = int.MinValue;
        private FairySpineAnimKind lastAnimKind;
        private float lastAnimTime = -1f;
        private bool lastFeastMode;
        private Color lastTint;
        private bool lastIncludeAdditive;

        public FairySpineBatchRenderer(FairySpineData spineData)
        {
            data = spineData;
            boneStates = new SpineBoneState[spineData.Bones.Length];
            slotAttachments = new string[spineData.Slots.Length];
            slotColors = new Color[spineData.Slots.Length];

            Bounds fixedBounds = new Bounds(Vector3.zero, new Vector3(4.5f, 1f, 4.5f));
            for (int b = 0; b < 4; b++)
            {
                int vCount = spineData.BatchVertexCounts[b];
                batchVerts[b] = new Vector3[vCount];
                batchColors[b] = new Color32[vCount];

                Mesh mesh = new Mesh
                {
                    name = $"FairyFestival_SpineBatch{b}"
                };
                mesh.vertices = batchVerts[b];
                mesh.uv = spineData.BatchUVs[b];
                mesh.colors32 = batchColors[b];
                mesh.SetTriangles(spineData.BatchTriangles[b], 0);
                mesh.bounds = fixedBounds;
                meshes[b] = mesh;
            }
        }

        public Mesh GetMesh(int batchIndex) => meshes[batchIndex];

        public void EvaluateAndUpload(
            FairySpineAnimKind animKind,
            float animTime,
            bool feastMode,
            Color tint,
            bool includeAdditive,
            int frameStamp)
        {
            if (frameStamp >= 0
                && frameStamp == lastFrameStamp
                && animKind == lastAnimKind
                && Mathf.Abs(animTime - lastAnimTime) < 0.0001f
                && feastMode == lastFeastMode
                && tint == lastTint
                && includeAdditive == lastIncludeAdditive)
            {
                return;
            }

            lastFrameStamp = frameStamp;
            lastAnimKind = animKind;
            lastAnimTime = animTime;
            lastFeastMode = feastMode;
            lastTint = tint;
            lastIncludeAdditive = includeAdditive;

            SpineAnimationClip clip = animKind == FairySpineAnimKind.GiveFairy && data.GiveFairyAnim != null
                ? data.GiveFairyAnim
                : data.DefaultAnim;

            // 1. Reset to setup pose
            for (int i = 0; i < data.Bones.Length; i++)
            {
                ref SpineBoneSetup setup = ref data.Bones[i];
                boneStates[i].X = setup.X;
                boneStates[i].Y = setup.Y;
                boneStates[i].Rotation = setup.Rotation;
                boneStates[i].ScaleX = setup.ScaleX;
                boneStates[i].ScaleY = setup.ScaleY;
                boneStates[i].ShearX = setup.ShearX;
                boneStates[i].ShearY = setup.ShearY;
            }

            for (int i = 0; i < data.Slots.Length; i++)
            {
                SpineSlotSetup s = data.Slots[i];
                slotAttachments[i] = s.SetupAttachmentName;
                slotColors[i] = s.SetupColor;
            }

            // 2. Apply animation timelines
            float evalT = clip != null ? Mathf.Clamp(animTime, 0f, clip.Duration) : 0f;
            if (clip != null)
            {
                SpineBoneTrack[] bTracks = clip.BoneTracks;
                for (int i = 0; i < bTracks.Length; i++)
                {
                    SpineBoneTrack bt = bTracks[i];
                    ref SpineBoneSetup setup = ref data.Bones[bt.BoneIndex];
                    ref SpineBoneState state = ref boneStates[bt.BoneIndex];

                    if (bt.Rotate != null)
                    {
                        state.Rotation = setup.Rotation + SampleAngle(bt.Rotate, evalT);
                    }
                    if (bt.Translate != null)
                    {
                        SampleVec2(bt.Translate, evalT, out float tx, out float ty);
                        state.X = setup.X + tx;
                        state.Y = setup.Y + ty;
                    }
                    if (bt.Scale != null)
                    {
                        SampleVec2(bt.Scale, evalT, out float sx, out float sy);
                        state.ScaleX = setup.ScaleX * sx;
                        state.ScaleY = setup.ScaleY * sy;
                    }
                    if (bt.Shear != null)
                    {
                        SampleVec2(bt.Shear, evalT, out float shx, out float shy);
                        state.ShearX = setup.ShearX + shx;
                        state.ShearY = setup.ShearY + shy;
                    }
                }

                SpineSlotTrack[] sTracks = clip.SlotTracks;
                for (int i = 0; i < sTracks.Length; i++)
                {
                    SpineSlotTrack st = sTracks[i];
                    if (st.Attachment != null)
                    {
                        slotAttachments[st.SlotIndex] = SampleAttachment(st.Attachment, evalT);
                    }
                    if (st.Color != null)
                    {
                        slotColors[st.SlotIndex] = SampleColor(st.Color, evalT);
                    }
                }
            }

            // 3. Apply Feast predatory visual overrides (crimson eyes, gnashing mouth, crimson glow)
            if (feastMode)
            {
                slotColors[FairySpineData.EyeSlotIndex] = new Color(1.0f, 0.14f, 0.18f, 1.0f);
                bool showSmile = (((int)(animTime * 8.0f)) % 2) == 1;
                slotAttachments[FairySpineData.Mouth1SlotIndex] = showSmile ? null : "mouth1";
                slotAttachments[FairySpineData.Mouth2SlotIndex] = showSmile ? "mouth2" : null;

                for (int i = FairySpineData.FirstAdditiveSlotIndex; i < data.Slots.Length; i++)
                {
                    Color c = slotColors[i];
                    slotColors[i] = new Color(c.r * 1.0f, c.g * 0.16f, c.b * 0.20f, c.a);
                }
            }

            // 4. Compute Spine 3.6 world affine transforms (parent -> child)
            for (int i = 0; i < data.Bones.Length; i++)
            {
                ref SpineBoneSetup setup = ref data.Bones[i];
                ref SpineBoneState st = ref boneStates[i];

                float rx = (st.Rotation + st.ShearX) * Mathf.Deg2Rad;
                float ry = (st.Rotation + st.ShearY) * Mathf.Deg2Rad;
                float la = Mathf.Cos(rx) * st.ScaleX;
                float lb = -Mathf.Sin(ry) * st.ScaleY;
                float lc = Mathf.Sin(rx) * st.ScaleX;
                float ld = Mathf.Cos(ry) * st.ScaleY;

                int pIdx = setup.ParentIndex;
                if (pIdx < 0)
                {
                    st.A = la;
                    st.B = lb;
                    st.C = lc;
                    st.D = ld;
                    st.WX = st.X;
                    st.WY = st.Y;
                }
                else
                {
                    ref SpineBoneState p = ref boneStates[pIdx];
                    st.A = p.A * la + p.B * lc;
                    st.B = p.A * lb + p.B * ld;
                    st.C = p.C * la + p.D * lc;
                    st.D = p.C * lb + p.D * ld;
                    st.WX = p.A * st.X + p.B * st.Y + p.WX;
                    st.WY = p.C * st.X + p.D * st.Y + p.WY;
                }
            }

            // 5. Skin vertices & pack premultiplied colors into all 4 batches
            for (int i = 0; i < data.Slots.Length; i++)
            {
                SpineSlotSetup slot = data.Slots[i];
                SpineAttachmentData att = slot.Attachment;
                if (att == null || slot.VertexCount <= 0)
                {
                    continue;
                }

                int bIdx = slot.BatchIndex;
                if (bIdx == 3 && !includeAdditive)
                {
                    CollapseSlot(batchVerts[3], batchColors[3], slot.VertexOffset, slot.VertexCount);
                    continue;
                }

                string activeAttName = slotAttachments[i];
                Color sCol = slotColors[i];
                Color aCol = att.Color;

                float r = Mathf.Clamp01(sCol.r * aCol.r * tint.r);
                float g = Mathf.Clamp01(sCol.g * aCol.g * tint.g);
                float bl = Mathf.Clamp01(sCol.b * aCol.b * tint.b);
                float a = Mathf.Clamp01(sCol.a * aCol.a * tint.a);

                if (string.IsNullOrEmpty(activeAttName) || a <= 0.001f)
                {
                    CollapseSlot(batchVerts[bIdx], batchColors[bIdx], slot.VertexOffset, slot.VertexCount);
                    continue;
                }

                Color32 pmaColor = ToPremultipliedColor32(r, g, bl, a);
                Vector3[] dstVerts = batchVerts[bIdx];
                Color32[] dstCols = batchColors[bIdx];
                float worldY = i * FairySpineData.SlotDepthStep;

                if (att.IsMesh)
                {
                    SpineVertexSlice[] slices = att.WeightSlices;
                    SpineMeshWeight[] weights = att.Weights;
                    for (int k = 0; k < att.VertexCount; k++)
                    {
                        SpineVertexSlice slice = slices[k];
                        float sx = 0f;
                        float sy = 0f;
                        for (int w = 0; w < slice.Count; w++)
                        {
                            SpineMeshWeight mw = weights[slice.Start + w];
                            ref SpineBoneState bone = ref boneStates[mw.BoneIndex];
                            sx += (bone.A * mw.X + bone.B * mw.Y + bone.WX) * mw.Weight;
                            sy += (bone.C * mw.X + bone.D * mw.Y + bone.WY) * mw.Weight;
                        }

                        int dstIdx = slot.VertexOffset + k;
                        dstVerts[dstIdx] = new Vector3(
                            (sx - FairySpineData.CenterX) * FairySpineData.PixelsToWorld,
                            worldY,
                            (sy - FairySpineData.CenterY) * FairySpineData.PixelsToWorld);
                        dstCols[dstIdx] = pmaColor;
                    }
                }
                else
                {
                    ref SpineBoneState bone = ref boneStates[slot.BoneIndex];
                    Vector2[] locals = att.LocalVerts;
                    for (int k = 0; k < 4; k++)
                    {
                        Vector2 lv = locals[k];
                        float sx = bone.A * lv.x + bone.B * lv.y + bone.WX;
                        float sy = bone.C * lv.x + bone.D * lv.y + bone.WY;

                        int dstIdx = slot.VertexOffset + k;
                        dstVerts[dstIdx] = new Vector3(
                            (sx - FairySpineData.CenterX) * FairySpineData.PixelsToWorld,
                            worldY,
                            (sy - FairySpineData.CenterY) * FairySpineData.PixelsToWorld);
                        dstCols[dstIdx] = pmaColor;
                    }
                }
            }

            // 6. Populate or collapse the extra additive Eye glow quad at the end of Batch 3
            if (data.Slots[FairySpineData.EyeSlotIndex].VertexCount == 4)
            {
                float glowIntensity = 0f;
                Color glowTint = Color.white;
                if (includeAdditive && feastMode)
                {
                    glowIntensity = 0.85f * tint.a;
                    glowTint = new Color(1.0f, 0.14f, 0.18f, 1f);
                }
                else if (includeAdditive && animKind == FairySpineAnimKind.GiveFairy)
                {
                    Color ec = slotColors[FairySpineData.EyeSlotIndex];
                    float emeraldDelta = Mathf.Clamp01((ec.g - ec.r) * 1.15f);
                    if (emeraldDelta > 0.02f)
                    {
                        glowIntensity = emeraldDelta * 0.80f * tint.a;
                        glowTint = new Color(0.0f, 1.0f, 0.51f, 1f);
                    }
                }

                if (glowIntensity > 0.01f)
                {
                    int srcOffset = data.Slots[FairySpineData.EyeSlotIndex].VertexOffset;
                    int dstOffset = data.EyeGlowVertexOffset;
                    float glowY = data.Slots.Length * FairySpineData.SlotDepthStep;
                    Color32 glowCol = ToPremultipliedColor32(glowTint.r * tint.r, glowTint.g * tint.g, glowTint.b * tint.b, glowIntensity);
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 p = batchVerts[0][srcOffset + k];
                        batchVerts[3][dstOffset + k] = new Vector3(p.x, glowY, p.z);
                        batchColors[3][dstOffset + k] = glowCol;
                    }
                }
                else
                {
                    CollapseSlot(batchVerts[3], batchColors[3], data.EyeGlowVertexOffset, 4);
                }
            }

            // 7. Upload mutated vertices and colors to GPU meshes
            for (int b = 0; b < 4; b++)
            {
                if (b == 3 && !includeAdditive)
                {
                    continue;
                }
                meshes[b].vertices = batchVerts[b];
                meshes[b].colors32 = batchColors[b];
            }
        }

        private static void CollapseSlot(Vector3[] verts, Color32[] cols, int offset, int count)
        {
            Color32 zeroCol = new Color32(0, 0, 0, 0);
            for (int k = 0; k < count; k++)
            {
                verts[offset + k] = Vector3.zero;
                cols[offset + k] = zeroCol;
            }
        }

        private static Color32 ToPremultipliedColor32(float r, float g, float b, float a)
        {
            byte pa = (byte)Mathf.Clamp(Mathf.RoundToInt(a * 255f), 0, 255);
            byte pr = (byte)Mathf.Clamp(Mathf.RoundToInt(r * a * 255f), 0, 255);
            byte pg = (byte)Mathf.Clamp(Mathf.RoundToInt(g * a * 255f), 0, 255);
            byte pb = (byte)Mathf.Clamp(Mathf.RoundToInt(b * a * 255f), 0, 255);
            return new Color32(pr, pg, pb, pa);
        }

        private static float SampleAngle(SpineFloatKeyframe[] kfs, float t)
        {
            int len = kfs.Length;
            if (len == 0) return 0f;
            if (t <= kfs[0].Time) return kfs[0].V0;
            if (t >= kfs[len - 1].Time) return kfs[len - 1].V0;

            int idx = FindKeyframeIndex(kfs, t);
            SpineFloatKeyframe k0 = kfs[idx];
            if (k0.Stepped || idx + 1 >= len)
            {
                return k0.V0;
            }

            SpineFloatKeyframe k1 = kfs[idx + 1];
            float span = k1.Time - k0.Time;
            if (span <= 0.00001f) return k1.V0;

            float percent = (t - k0.Time) / span;
            float diff = k1.V0 - k0.V0;
            while (diff > 180f) diff -= 360f;
            while (diff < -180f) diff += 360f;
            return k0.V0 + diff * percent;
        }

        private static void SampleVec2(SpineFloatKeyframe[] kfs, float t, out float x, out float y)
        {
            int len = kfs.Length;
            if (len == 0)
            {
                x = 0f;
                y = 0f;
                return;
            }
            if (t <= kfs[0].Time)
            {
                x = kfs[0].V0;
                y = kfs[0].V1;
                return;
            }
            if (t >= kfs[len - 1].Time)
            {
                x = kfs[len - 1].V0;
                y = kfs[len - 1].V1;
                return;
            }

            int idx = FindKeyframeIndex(kfs, t);
            SpineFloatKeyframe k0 = kfs[idx];
            if (k0.Stepped || idx + 1 >= len)
            {
                x = k0.V0;
                y = k0.V1;
                return;
            }

            SpineFloatKeyframe k1 = kfs[idx + 1];
            float span = k1.Time - k0.Time;
            if (span <= 0.00001f)
            {
                x = k1.V0;
                y = k1.V1;
                return;
            }

            float percent = (t - k0.Time) / span;
            x = k0.V0 + (k1.V0 - k0.V0) * percent;
            y = k0.V1 + (k1.V1 - k0.V1) * percent;
        }

        private static int FindKeyframeIndex(SpineFloatKeyframe[] kfs, float t)
        {
            int lo = 0;
            int hi = kfs.Length - 2;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                if (t < kfs[mid].Time)
                {
                    hi = mid - 1;
                }
                else if (t >= kfs[mid + 1].Time)
                {
                    lo = mid + 1;
                }
                else
                {
                    return mid;
                }
            }
            return Mathf.Clamp(lo, 0, kfs.Length - 1);
        }

        private static string SampleAttachment(SpineAttachmentKeyframe[] kfs, float t)
        {
            int len = kfs.Length;
            if (len == 0) return null;
            if (t < kfs[0].Time) return kfs[0].Name;
            if (t >= kfs[len - 1].Time) return kfs[len - 1].Name;

            for (int i = len - 1; i >= 0; i--)
            {
                if (t >= kfs[i].Time)
                {
                    return kfs[i].Name;
                }
            }
            return kfs[0].Name;
        }

        private static Color SampleColor(SpineColorKeyframe[] kfs, float t)
        {
            int len = kfs.Length;
            if (len == 0) return Color.white;
            if (t <= kfs[0].Time) return kfs[0].Color;
            if (t >= kfs[len - 1].Time) return kfs[len - 1].Color;

            for (int i = 0; i < len - 1; i++)
            {
                if (t < kfs[i + 1].Time)
                {
                    SpineColorKeyframe k0 = kfs[i];
                    if (k0.Stepped)
                    {
                        return k0.Color;
                    }

                    SpineColorKeyframe k1 = kfs[i + 1];
                    float span = k1.Time - k0.Time;
                    float pct = span > 0.00001f ? (t - k0.Time) / span : 1f;
                    return Color.LerpUnclamped(k0.Color, k1.Color, pct);
                }
            }

            return kfs[len - 1].Color;
        }
    }
}
