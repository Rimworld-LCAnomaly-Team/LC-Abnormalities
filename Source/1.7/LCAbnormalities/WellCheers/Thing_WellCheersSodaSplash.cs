using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打 E.G.O. 碳酸弹命中飞溅波纹与四散气泡特效（LC_WellCheersSodaSplash，Mode 0）。</summary>
    public class Thing_WellCheersSodaSplash : Thing
    {
        private const int DurationTicks = 22;

        private Vector3 exactPos;
        private float maxDiameter = 1.85f;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock splashProps;
        private readonly List<SodaFizzBubble> bubbles = new List<SodaFizzBubble>(7);

        public void Initialize(Vector3 pos, bool hitLiving)
        {
            exactPos = pos.Yto0();
            maxDiameter = hitLiving ? 1.95f : 1.65f;
            ageTicks = 0;
            initialized = true;

            bubbles.Clear();
            int count = hitLiving ? 7 : 5;
            for (int i = 0; i < count; i++)
            {
                float ang = (i / (float)count) * Mathf.PI * 2f + Rand.Range(-0.35f, 0.35f);
                float spd = Rand.Range(0.042f, 0.088f);
                WellCheersFlavor f = i < 4 ? WellCheersFlavor.Purple : (i < 6 ? WellCheersFlavor.Red : WellCheersFlavor.Blue);
                bubbles.Add(new SodaFizzBubble
                {
                    pos = exactPos + new Vector3(Mathf.Cos(ang) * 0.08f, 0f, Mathf.Sin(ang) * 0.08f),
                    vel = new Vector3(Mathf.Cos(ang) * spd, 0f, Mathf.Sin(ang) * spd + 0.015f),
                    baseSize = Rand.Range(0.20f, 0.34f),
                    phase = Rand.Range(0f, Mathf.PI * 2f),
                    swayAmp = 0.010f,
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

            WellCheersVfxUtility.StepBubbles(bubbles, ageTicks, damping: 0.89f);
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float alpha = Mathf.Pow(1f - prog, 0.90f);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            if (alpha > 0.01f && WellCheersMaterials.SodaSplashMat != null)
            {
                splashProps ??= new MaterialPropertyBlock();
                splashProps.SetColor(WellCheersMaterials.PropColor, new Color(0.68f, 0.34f, 1.0f, 1.0f));
                splashProps.SetColor(WellCheersMaterials.PropAccentCol, new Color(1.0f, 0.24f, 0.48f, 1.0f));
                splashProps.SetColor(WellCheersMaterials.PropCoreColor, new Color(1.0f, 0.96f, 1.0f, 1.0f));
                splashProps.SetFloat(WellCheersMaterials.PropProgress, 1f - Mathf.Pow(1f - prog, 2.0f));
                splashProps.SetFloat(WellCheersMaterials.PropAgeSecs, ageTicks / 60f);
                splashProps.SetFloat(WellCheersMaterials.PropAlpha, alpha);
                splashProps.SetFloat(WellCheersMaterials.PropMode, 0.0f);

                Matrix4x4 mat = Matrix4x4.TRS(new Vector3(exactPos.x, alt, exactPos.z), Quaternion.identity, new Vector3(maxDiameter, 1f, maxDiameter));
                Graphics.DrawMesh(MeshPool.plane10, mat, WellCheersMaterials.SodaSplashMat, 0, null, 0, splashProps);
            }

            WellCheersVfxUtility.DrawBubbles(bubbles, prog, ageTicks, alt + 0.015f);
        }
    }
}
