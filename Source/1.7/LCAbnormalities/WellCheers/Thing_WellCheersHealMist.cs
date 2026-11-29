using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打 E.G.O. 命中射手触发疗愈时的葡萄汽水舒缓雾气反馈（LC_WellCheersSodaSplash，Mode 1）。</summary>
    public class Thing_WellCheersHealMist : Thing
    {
        private const int DurationTicks = 34;

        private Pawn recipient;
        private Vector3 lastPos;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock mistProps;
        private readonly List<SodaFizzBubble> bubbles = new List<SodaFizzBubble>(5);

        public void Initialize(Pawn targetPawn)
        {
            recipient = targetPawn;
            lastPos = (targetPawn != null && targetPawn.Spawned) ? targetPawn.DrawPos.Yto0() : Position.ToVector3Shifted().Yto0();
            ageTicks = 0;
            initialized = true;

            bubbles.Clear();
            for (int i = 0; i < 5; i++)
            {
                WellCheersFlavor f = i < 2 ? WellCheersFlavor.Purple : (i < 4 ? WellCheersFlavor.Blue : WellCheersFlavor.Red);
                bubbles.Add(new SodaFizzBubble
                {
                    pos = new Vector3(Rand.Range(-0.36f, 0.36f), 0f, Rand.Range(-0.10f, 0.30f)),
                    vel = new Vector3(Rand.Range(-0.008f, 0.008f), 0f, Rand.Range(0.018f, 0.030f)),
                    baseSize = Rand.Range(0.22f, 0.34f),
                    phase = Rand.Range(0f, Mathf.PI * 2f),
                    swayAmp = 0.012f,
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

            if (recipient != null && recipient.Spawned && !recipient.Dead && recipient.Map == Map)
            {
                lastPos = recipient.DrawPos.Yto0();
                if (recipient.Position.InBounds(Map) && Position != recipient.Position)
                {
                    Position = recipient.Position;
                }
            }

            WellCheersVfxUtility.StepBubbles(bubbles, ageTicks, damping: 0.96f);
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float fadeIn = Mathf.Clamp01(ageTicks / 6f);
            float fadeOut = Mathf.Pow(1f - prog, 1.15f);
            float alpha = fadeIn * fadeOut * 0.90f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            if (alpha > 0.01f && WellCheersMaterials.SodaSplashMat != null)
            {
                mistProps ??= new MaterialPropertyBlock();
                mistProps.SetColor(WellCheersMaterials.PropColor, new Color(0.72f, 0.44f, 1.0f, 1.0f));
                mistProps.SetColor(WellCheersMaterials.PropAccentCol, new Color(0.32f, 0.88f, 0.98f, 1.0f));
                mistProps.SetColor(WellCheersMaterials.PropCoreColor, new Color(0.98f, 0.96f, 1.0f, 1.0f));
                mistProps.SetFloat(WellCheersMaterials.PropProgress, prog);
                mistProps.SetFloat(WellCheersMaterials.PropAgeSecs, ageTicks / 60f);
                mistProps.SetFloat(WellCheersMaterials.PropAlpha, alpha);
                mistProps.SetFloat(WellCheersMaterials.PropMode, 1.0f);

                const float diameter = 1.90f;
                Matrix4x4 mat = Matrix4x4.TRS(new Vector3(lastPos.x, alt, lastPos.z), Quaternion.identity, new Vector3(diameter, 1f, diameter));
                Graphics.DrawMesh(MeshPool.plane10, mat, WellCheersMaterials.SodaSplashMat, 0, null, 0, mistProps);
            }

            WellCheersVfxUtility.DrawBubbles(bubbles, prog, ageTicks, alt + 0.015f, worldOriginOffset: lastPos);
        }
    }
}
