using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// E.G.O. 武器“振翅（Wingbeat）”吸血回复视觉特效：
    /// 命中血肉目标后，一道由猩红渐变为翠绿的荧光生命丝带与小精灵光球沿弧线飞回挥舞者体内，并绽放柔和疗愈光环。
    /// </summary>
    public class Thing_WingbeatLifesteal : Thing
    {
        private Vector3 startPos;
        private Pawn recipient;
        private Vector3 lastRecipientPos;
        private float arcSign = 1f;
        private int ageTicks;
        private const int DurationTicks = 24;
        private bool initialized;
        private MaterialPropertyBlock orbProps;
        private MaterialPropertyBlock auraProps;

        public void Initialize(Vector3 fromPos, Pawn healRecipient)
        {
            startPos = fromPos.Yto0();
            recipient = healRecipient;
            lastRecipientPos = healRecipient != null && healRecipient.Spawned ? healRecipient.DrawPos.Yto0() : startPos;
            arcSign = Rand.Bool ? 1f : -1f;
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

            if (recipient != null && recipient.Spawned && !recipient.Dead)
            {
                lastRecipientPos = recipient.DrawPos.Yto0();
            }

            ageTicks++;
            if (ageTicks >= DurationTicks)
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
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;

            Vector3 delta = lastRecipientPos - startPos;
            Vector3 perp = delta.sqrMagnitude > 0.01f
                ? new Vector3(-delta.z, 0f, delta.x).normalized * (0.55f * arcSign)
                : new Vector3(0.35f * arcSign, 0f, 0.35f);
            Vector3 ctrl = (startPos + lastRecipientPos) * 0.5f + perp;

            // 1. Multi-node luminous vitality siphon trail arcing from victim -> attacker (Crimson -> Mint Green)
            if (FairyFestivalMaterials.LightOrbMat != null && t < 0.85f)
            {
                orbProps ??= new MaterialPropertyBlock();
                for (int k = 0; k < 5; k++)
                {
                    float sampleT = Mathf.Clamp01(t * 1.25f - k * 0.09f);
                    float inv = 1f - sampleT;
                    Vector3 pt = inv * inv * startPos + 2f * inv * sampleT * ctrl + sampleT * sampleT * lastRecipientPos;
                    Color c = Color.Lerp(new Color(1.0f, 0.25f, 0.32f, 1.0f), new Color(0.32f, 1.0f, 0.74f, 1.0f), sampleT);
                    c.a = (1f - k * 0.16f) * Mathf.Clamp01(1f - Mathf.Max(0f, t - 0.65f) / 0.20f);
                    orbProps.SetColor(FairyFestivalMaterials.PropColor, c);

                    float sz = (0.42f - k * 0.055f);
                    Matrix4x4 m = Matrix4x4.TRS(
                        new Vector3(pt.x, alt + 0.01f, pt.z + 0.15f),
                        Quaternion.identity,
                        new Vector3(sz, 1f, sz));
                    Graphics.DrawMesh(MeshPool.plane10, m, FairyFestivalMaterials.LightOrbMat, 0, null, 0, orbProps);
                }
            }

            // 2. Emerald healing bloom ring around the wielder once the siphon arrives
            if (t >= 0.42f && FairyFestivalMaterials.BlessingAuraMat != null)
            {
                float bloomT = Mathf.Clamp01((t - 0.42f) / 0.58f);
                float bloomAlpha = Mathf.Pow(1f - bloomT, 1.15f) * 0.85f;
                auraProps ??= new MaterialPropertyBlock();
                auraProps.SetColor(FairyFestivalMaterials.PropColor, new Color(0.30f, 0.98f, 0.72f, 1.0f));
                auraProps.SetColor(FairyFestivalMaterials.PropCoreColor, new Color(0.90f, 1.0f, 0.95f, 1.0f));
                auraProps.SetFloat(FairyFestivalMaterials.PropProgress, bloomT);
                auraProps.SetFloat(FairyFestivalMaterials.PropAgeSecs, ageTicks / 60f);
                auraProps.SetFloat(FairyFestivalMaterials.PropAlpha, bloomAlpha);
                auraProps.SetFloat(FairyFestivalMaterials.PropMode, 1.0f);

                Matrix4x4 bloomMat = Matrix4x4.TRS(
                    new Vector3(lastRecipientPos.x, alt, lastRecipientPos.z),
                    Quaternion.identity,
                    new Vector3(1.85f, 1f, 1.85f));
                Graphics.DrawMesh(MeshPool.plane10, bloomMat, FairyFestivalMaterials.BlessingAuraMat, 0, null, 0, auraProps);
            }
        }
    }
}
