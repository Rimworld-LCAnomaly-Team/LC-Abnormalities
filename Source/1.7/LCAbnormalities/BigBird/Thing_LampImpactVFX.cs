using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>E.G.O. 武器“目灯”重击特效（BigBirdWeaponEffect）：黑金侵蚀裂隙 + 2 格黄金冲击波环。</summary>
    public class Thing_LampImpactVFX : Thing
    {
        private Vector3 exactPos;
        private float splashRadius = 2.2f;
        private bool vulnerabilityProc;
        private int ageTicks;
        private const int DurationTicks = 30;
        private bool initialized;
        private MaterialPropertyBlock waveProps;
        private MaterialPropertyBlock riftProps;

        public void Initialize(Vector3 pos, float radius = 2.2f, bool proc = false)
        {
            exactPos = pos.Yto0();
            splashRadius = Mathf.Max(1.4f, radius);
            vulnerabilityProc = proc;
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
            float easeOut = 1f - Mathf.Pow(1f - t, 2.3f);
            float alpha = Mathf.Pow(1f - t, 1.35f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;

            // Pass 1: Obsidian Black-damage dark-gold impact burst underneath
            if (BigBirdMaterials.BiteBurstMat != null)
            {
                riftProps ??= new MaterialPropertyBlock();
                riftProps.SetColor(BigBirdMaterials.PropColor, vulnerabilityProc
                    ? new Color(1.0f, 0.72f, 0.16f, 1.0f)
                    : new Color(0.72f, 0.45f, 0.95f, 1.0f));
                riftProps.SetColor(BigBirdMaterials.PropVoidColor, new Color(0.05f, 0.02f, 0.08f, 0.84f));
                riftProps.SetFloat(BigBirdMaterials.PropProgress, easeOut);
                riftProps.SetFloat(BigBirdMaterials.PropAgeSecs, ageSecs);
                riftProps.SetFloat(BigBirdMaterials.PropAlpha, alpha * 0.85f);
                riftProps.SetFloat(BigBirdMaterials.PropSlashAmt, vulnerabilityProc ? 1.1f : 0.75f);

                float darkSz = splashRadius * 1.45f * Mathf.Lerp(0.55f, 1.15f, easeOut);
                Matrix4x4 darkMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, alt - 0.01f, exactPos.z),
                    Quaternion.identity,
                    new Vector3(darkSz, 1f, darkSz));
                Graphics.DrawMesh(MeshPool.plane10, darkMat, BigBirdMaterials.BiteBurstMat, 0, null, 0, riftProps);
            }

            // Pass 2: Blazing golden-amber 2-cell lantern shockwave ring
            if (BigBirdMaterials.LanternWaveMat != null)
            {
                waveProps ??= new MaterialPropertyBlock();
                waveProps.SetColor(BigBirdMaterials.PropColor, vulnerabilityProc
                    ? new Color(1.0f, 0.84f, 0.20f, 1.0f)
                    : new Color(0.98f, 0.72f, 0.22f, 1.0f));
                waveProps.SetColor(BigBirdMaterials.PropCoreColor, new Color(1.0f, 0.97f, 0.82f, 1.0f));
                waveProps.SetFloat(BigBirdMaterials.PropProgress, easeOut);
                waveProps.SetFloat(BigBirdMaterials.PropAgeSecs, ageSecs);
                waveProps.SetFloat(BigBirdMaterials.PropAlpha, alpha);
                waveProps.SetFloat(BigBirdMaterials.PropIntensity, vulnerabilityProc ? 1.75f : 1.35f);

                float waveSz = splashRadius * 2.15f;
                Matrix4x4 waveMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, alt + 0.01f, exactPos.z),
                    Quaternion.identity,
                    new Vector3(waveSz, 1f, waveSz));
                Graphics.DrawMesh(MeshPool.plane10, waveMat, BigBirdMaterials.LanternWaveMat, 0, null, 0, waveProps);
            }
        }
    }
}
