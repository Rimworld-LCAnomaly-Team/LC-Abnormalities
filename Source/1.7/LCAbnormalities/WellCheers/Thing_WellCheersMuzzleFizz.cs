using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打手枪枪口碳酸雾气与葡萄香气气泡特效（LC_WellCheersMuzzleFizz）。</summary>
    public class Thing_WellCheersMuzzleFizz : Thing
    {
        private const int DurationTicks = 14;

        private Vector3 muzzlePos;
        private Vector3 dir = Vector3.right;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock coneProps;
        private readonly List<SodaFizzBubble> bubbles = new List<SodaFizzBubble>(4);

        public void Initialize(Vector3 start, Vector3 aimDir)
        {
            muzzlePos = start.Yto0();
            dir = aimDir.Yto0().sqrMagnitude > 0.001f ? aimDir.Yto0().normalized : Vector3.right;
            ageTicks = 0;
            initialized = true;

            bubbles.Clear();
            Vector3 perp = new Vector3(-dir.z, 0f, dir.x);
            for (int i = 0; i < 4; i++)
            {
                WellCheersFlavor f = i < 2 ? WellCheersFlavor.Purple : (i == 2 ? WellCheersFlavor.Red : WellCheersFlavor.Blue);
                float lat = Rand.Range(-0.22f, 0.22f);
                float fwd = Rand.Range(0.035f, 0.085f);
                bubbles.Add(new SodaFizzBubble
                {
                    pos = muzzlePos + dir * Rand.Range(0.04f, 0.16f) + perp * lat,
                    vel = dir * fwd + perp * Rand.Range(-0.015f, 0.015f) + new Vector3(0f, 0f, Rand.Range(0.010f, 0.024f)),
                    baseSize = Rand.Range(0.16f, 0.26f),
                    phase = Rand.Range(0f, Mathf.PI * 2f),
                    swayAmp = 0.008f,
                    flavor = f
                });
            }
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= DurationTicks)
            {
                Destroy();
                return;
            }

            WellCheersVfxUtility.StepBubbles(bubbles, ageTicks, damping: 0.90f);
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float coneAlpha = Mathf.Clamp01(1f - ageTicks / 11f);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            if (coneAlpha > 0.01f && WellCheersMaterials.MuzzleFizzMat != null)
            {
                const float coneLength = 1.55f;
                const float coneWidth = 0.95f;
                Vector3 center = muzzlePos + dir * (coneLength * 0.5f);
                Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

                coneProps ??= new MaterialPropertyBlock();
                coneProps.SetColor(WellCheersMaterials.PropColor, new Color(0.68f, 0.34f, 1.0f, 1.0f));
                coneProps.SetColor(WellCheersMaterials.PropAccentCol, new Color(1.0f, 0.26f, 0.52f, 1.0f));
                coneProps.SetColor(WellCheersMaterials.PropCoreColor, new Color(1.0f, 0.94f, 1.0f, 1.0f));
                coneProps.SetFloat(WellCheersMaterials.PropProgress, prog);
                coneProps.SetFloat(WellCheersMaterials.PropAgeSecs, ageTicks / 60f);
                coneProps.SetFloat(WellCheersMaterials.PropAlpha, coneAlpha);

                Matrix4x4 mat = Matrix4x4.TRS(new Vector3(center.x, alt, center.z), rot, new Vector3(coneWidth, 1f, coneLength));
                Graphics.DrawMesh(MeshPool.plane10, mat, WellCheersMaterials.MuzzleFizzMat, 0, null, 0, coneProps);
            }

            WellCheersVfxUtility.DrawBubbles(bubbles, prog, ageTicks, alt + 0.01f);
        }
    }
}
