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
    /// <summary>审判鸟与正义裁决者专属飘散绷带残片特效（使用解包 Bandage.png）。</summary>
    public class Thing_JudgementBandageWisp : Thing
    {
        private Vector3 exactPos;
        private Vector3 velocity;
        private float baseScale = 0.65f;
        private float angleDeg;
        private float spinSpeed;
        private int ageTicks;
        private int lifetimeTicks = 54;
        private float phaseSeed;
        private bool initialized;

        private readonly MaterialPropertyBlock propBlock = new MaterialPropertyBlock();

        public void Initialize(Vector3 pos, Vector3 vel, float scale, int life)
        {
            exactPos = pos.Yto0();
            velocity = vel.Yto0();
            baseScale = Mathf.Max(0.2f, scale);
            lifetimeTicks = Mathf.Max(16, life);
            angleDeg = Rand.Range(-35f, 35f);
            spinSpeed = Rand.Range(-1.8f, 1.8f);
            phaseSeed = Rand.Range(0f, 6.28f);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;
            exactPos += velocity;
            exactPos.x += Mathf.Sin(ageTicks * 0.16f + phaseSeed) * 0.012f;
            angleDeg += spinSpeed;
            velocity *= 0.975f;

            if (ageTicks >= lifetimeTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || JudgementBirdMaterials.BandageWispMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, lifetimeTicks));
            float alpha = t < 0.18f
                ? t / 0.18f
                : (t > 0.60f ? Mathf.Lerp(1f, 0f, (t - 0.60f) / 0.40f) : 1f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float sz = baseScale * Mathf.Lerp(0.85f, 1.25f, t);
            Vector3 pos = new Vector3(exactPos.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f, exactPos.z);
            propBlock.SetColor(ShaderPropertyIDs.Color, new Color(0.88f, 0.97f, 1.0f, alpha * 0.88f));
            Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.AngleAxis(angleDeg, Vector3.up), new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, JudgementBirdMaterials.BandageWispMat, 0, null, 0, propBlock);
        }
    }
}
