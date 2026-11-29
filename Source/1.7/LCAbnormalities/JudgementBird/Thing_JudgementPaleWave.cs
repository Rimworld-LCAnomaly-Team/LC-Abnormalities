using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟天平落定瞬间的全范围苍白灵魂冲击波与天平强光爆发。</summary>
    public class Thing_JudgementPaleWave : Thing
    {
        private Vector3 centerPos;
        private float radius = 8.5f;
        private int ageTicks;
        private const int DurationTicks = 38;
        private bool initialized;

        private MaterialPropertyBlock waveProps;
        private MaterialPropertyBlock flashScaleProps;

        public void Initialize(Vector3 center, float waveRadius)
        {
            centerPos = center.Yto0();
            radius = Mathf.Max(2f, waveRadius);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= DurationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float ageSecs = ageTicks / 60f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;

            if (JudgementBirdMaterials.PaleFieldMat != null)
            {
                waveProps ??= new MaterialPropertyBlock();
                waveProps.SetColor(JudgementBirdMaterials.PropColor, new Color(0.62f, 0.96f, 1.0f, 1.0f));
                waveProps.SetColor(JudgementBirdMaterials.PropAccentColor, new Color(1.0f, 0.93f, 0.62f, 1.0f));
                waveProps.SetFloat(JudgementBirdMaterials.PropProgress, t);
                waveProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageSecs);
                waveProps.SetFloat(JudgementBirdMaterials.PropAlpha, 1.0f);
                waveProps.SetFloat(JudgementBirdMaterials.PropMode, 1f);

                float diameter = radius * 2.22f;
                Matrix4x4 mat = Matrix4x4.TRS(
                    new Vector3(centerPos.x, alt, centerPos.z),
                    Quaternion.identity,
                    new Vector3(diameter, 1f, diameter));
                Graphics.DrawMesh(MeshPool.plane10, mat, JudgementBirdMaterials.PaleFieldMat, 0, null, 0, waveProps);
            }

            // Blinding expanding Unbalanced Scale verdict flash at the epicentre
            if (t < 0.72f && JudgementBirdMaterials.ScaleGlowMat != null)
            {
                float ft = t / 0.72f;
                float flashAlpha = Mathf.Pow(1f - ft, 1.55f);
                float sz = Mathf.Lerp(2.2f, 4.1f, 1f - Mathf.Pow(1f - ft, 2f));

                flashScaleProps ??= new MaterialPropertyBlock();
                flashScaleProps.SetColor(JudgementBirdMaterials.PropColor, new Color(0.82f, 0.98f, 1.0f, 1.0f));
                flashScaleProps.SetColor(JudgementBirdMaterials.PropPaleColor, Color.white);
                flashScaleProps.SetFloat(JudgementBirdMaterials.PropProgress, 1f);
                flashScaleProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageSecs);
                flashScaleProps.SetFloat(JudgementBirdMaterials.PropAlpha, flashAlpha);
                flashScaleProps.SetFloat(JudgementBirdMaterials.PropPulse, 2.0f);

                Matrix4x4 smat = Matrix4x4.TRS(
                    new Vector3(centerPos.x, alt + 0.03f, centerPos.z + 1.35f),
                    Quaternion.AngleAxis(22f, Vector3.up),
                    new Vector3(sz, 1f, sz));
                Graphics.DrawMesh(MeshPool.plane10, smat, JudgementBirdMaterials.ScaleGlowMat, 0, null, 0, flashScaleProps);
            }
        }
    }
}
