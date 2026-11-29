using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>
    /// E.G.O. 武器“粉碎机 Mk4”高频旋转锯切多段演出驱动器（还原脑叶解包 HelperWeapon Attack_Spear_01）：
    /// 在命中点高速旋转原作解包带血锯齿环（Helper_Edge）与血钢气旋，并按错落节拍迸发 4 道锯齿撕裂刀光与金属火星。
    /// </summary>
    public class Thing_GrinderMk4FlurryRunner : Thing
    {
        private Vector3 targetPos;
        private float baseAngleDeg;
        private int ageTicks;
        private const int TotalTicks = 22;
        private int nextBeatIndex;
        private float spinAngleDeg;
        private bool initialized;

        private MaterialPropertyBlock vortexProps;
        private MaterialPropertyBlock ringProps;

        private static readonly int[] SlashBeatTicks = { 0, 4, 8, 12 };

        public void Initialize(Vector3 hitPos, float attackYawDeg)
        {
            targetPos = hitPos.Yto0();
            baseAngleDeg = attackYawDeg;
            ageTicks = 0;
            nextBeatIndex = 0;
            spinAngleDeg = Rand.Range(0f, 360f);
            initialized = true;
            TriggerPendingBeats();
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;
            spinAngleDeg = (spinAngleDeg + 34f) % 360f;
            TriggerPendingBeats();

            if (ageTicks >= TotalTicks)
            {
                Destroy();
            }
        }

        private void TriggerPendingBeats()
        {
            if (Map == null)
            {
                return;
            }

            while (nextBeatIndex < SlashBeatTicks.Length && ageTicks >= SlashBeatTicks[nextBeatIndex])
            {
                int idx = nextBeatIndex++;
                Vector3 jitter = new Vector3(Rand.Range(-0.22f, 0.22f), 0f, Rand.Range(-0.22f, 0.22f));
                float angle = baseAngleDeg + (idx - 1.5f) * 34f + Rand.Range(-18f, 18f);
                AllAroundHelperVfxUtility.SpawnSawSlash(
                    Map,
                    targetPos + jitter,
                    angle,
                    scale: Rand.Range(1.35f, 1.85f),
                    flipSweep: (idx % 2) == 1,
                    lifeTicks: 11,
                    spanRad: 2.55f);

                if (idx == 0 || idx == 2)
                {
                    AllAroundHelperVfxUtility.SpawnSparkBurst(Map, targetPos + jitter, scale: Rand.Range(0.55f, 0.85f), lifeTicks: 12, isCrimson: idx == 2);
                    FleckMaker.ThrowMicroSparks(targetPos + jitter, Map);
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)TotalTicks);
            float fadeIn = Mathf.Clamp01(t / 0.14f);
            float fadeOut = t > 0.55f ? Mathf.Clamp01(1f - (t - 0.55f) / 0.45f) : 1f;
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            float ageSecs = ageTicks / 60f;

            // 1. Compact spinning crimson-spark rotary vortex underneath
            if (AllAroundHelperMaterials.SawVortexMat != null)
            {
                vortexProps ??= new MaterialPropertyBlock();
                vortexProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(0.96f, 0.96f, 1.0f, 1.0f));
                vortexProps.SetColor(AllAroundHelperMaterials.PropBloodColor, new Color(0.95f, 0.10f, 0.08f, 1.0f));
                vortexProps.SetColor(AllAroundHelperMaterials.PropSparkColor, new Color(1.0f, 0.78f, 0.24f, 1.0f));
                vortexProps.SetFloat(AllAroundHelperMaterials.PropProgress, t);
                vortexProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, ageSecs);
                vortexProps.SetFloat(AllAroundHelperMaterials.PropAlpha, alpha * 0.90f);
                vortexProps.SetFloat(AllAroundHelperMaterials.PropSpinSpeed, 30f);
                vortexProps.SetFloat(AllAroundHelperMaterials.PropMode, 0f);

                float vsz = Mathf.Lerp(1.35f, 1.95f, 1f - Mathf.Pow(1f - t, 2f));
                Matrix4x4 vmat = Matrix4x4.TRS(
                    new Vector3(targetPos.x, alt, targetPos.z),
                    Quaternion.identity,
                    new Vector3(vsz, 1f, vsz));
                Graphics.DrawMesh(MeshPool.plane10, vmat, AllAroundHelperMaterials.SawVortexMat, 0, null, 0, vortexProps);
            }

            // 2. Authentic unpacked Helper_Edge bloody sawblade crown spinning at high RPM!
            if (AllAroundHelperMaterials.SawRingMat != null)
            {
                ringProps ??= new MaterialPropertyBlock();
                ringProps.SetColor(ShaderPropertyIDs.Color, new Color(1f, 1f, 1f, alpha * 0.92f));
                float rsz = Mathf.Lerp(0.95f, 1.32f, t);
                Matrix4x4 rmat = Matrix4x4.TRS(
                    new Vector3(targetPos.x, alt + 0.01f, targetPos.z),
                    Quaternion.AngleAxis(spinAngleDeg, Vector3.up),
                    new Vector3(rsz, 1f, rsz));
                Graphics.DrawMesh(MeshPool.plane10, rmat, AllAroundHelperMaterials.SawRingMat, 0, null, 0, ringProps);
            }
        }
    }
}
