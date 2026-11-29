using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// E.G.O. 武器“凝视（Gaze）”多段电锯研磨演出驱动器（还原脑叶 LookAtMeWeapon 高频 10 连切割）：
    /// 在命中点高速旋转原作解包带血锯盘（Gaze_SawDisc.png）与猩红锯齿气旋（LC_GazeSawSlash _Mode=1），
    /// 并按错落节拍迸发 4 道黑铁猩红锯齿斩击、血雾飞溅与摩擦火星！
    /// </summary>
    public class Thing_GazeSawFlurryRunner : Thing
    {
        private Vector3 targetPos;
        private float baseAngleDeg;
        private bool empoweredByCameraGaze;
        private int ageTicks;
        private const int TotalTicks = 24;
        private int nextBeatIndex;
        private float spinAngleDeg;
        private bool initialized;

        private MaterialPropertyBlock haloProps;
        private MaterialPropertyBlock discProps;

        private static readonly int[] SlashBeatTicks = { 0, 5, 10, 15 };

        public void Initialize(Vector3 hitPos, float attackYawDeg, bool watchedBoost)
        {
            targetPos = hitPos.Yto0();
            baseAngleDeg = attackYawDeg;
            empoweredByCameraGaze = watchedBoost;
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
            spinAngleDeg = (spinAngleDeg + (empoweredByCameraGaze ? 42f : 34f)) % 360f;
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
                Vector3 jitter = new Vector3(Rand.Range(-0.20f, 0.20f), 0f, Rand.Range(-0.20f, 0.20f));
                float angle = baseAngleDeg + (idx - 1.5f) * 38f + Rand.Range(-16f, 16f);
                SchadenfreudeVfxUtility.SpawnGazeSlash(
                    Map,
                    targetPos + jitter,
                    angle,
                    scale: Rand.Range(1.30f, 1.80f) * (empoweredByCameraGaze ? 1.12f : 1.0f),
                    flipSweep: (idx % 2) == 1,
                    lifeTicks: 11,
                    spanRad: 2.65f);

                if (idx == 0 || idx == 2)
                {
                    SchadenfreudeVfxUtility.SpawnBloodBurst(Map, targetPos + jitter, angle, scale: Rand.Range(0.75f, 1.10f), lifeTicks: 16);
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
            float fadeOut = t > 0.56f ? Mathf.Clamp01(1f - (t - 0.56f) / 0.44f) : 1f;
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            float ageSecs = ageTicks / 60f;

            // 1. Compact high-RPM crimson-steel grinding halo underneath
            if (SchadenfreudeMaterials.GazeSlashMat != null)
            {
                haloProps ??= new MaterialPropertyBlock();
                haloProps.SetColor(SchadenfreudeMaterials.PropColor, new Color(0.95f, 0.07f, 0.11f, 1.0f));
                haloProps.SetColor(SchadenfreudeMaterials.PropCoreColor, new Color(0.86f, 0.94f, 0.98f, 1.0f));
                haloProps.SetColor(SchadenfreudeMaterials.PropSparkColor, new Color(1.0f, 0.66f, 0.24f, 1.0f));
                haloProps.SetFloat(SchadenfreudeMaterials.PropProgress, t);
                haloProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, ageSecs);
                haloProps.SetFloat(SchadenfreudeMaterials.PropAlpha, alpha * 0.92f);
                haloProps.SetFloat(SchadenfreudeMaterials.PropArcSpan, 2.65f);
                haloProps.SetFloat(SchadenfreudeMaterials.PropMode, 1f);

                float hsz = Mathf.Lerp(1.30f, 1.92f, 1f - Mathf.Pow(1f - t, 2f)) * (empoweredByCameraGaze ? 1.12f : 1.0f);
                Matrix4x4 hmat = Matrix4x4.TRS(
                    new Vector3(targetPos.x, alt, targetPos.z),
                    Quaternion.identity,
                    new Vector3(hsz, 1f, hsz));
                Graphics.DrawMesh(MeshPool.plane10, hmat, SchadenfreudeMaterials.GazeSlashMat, 0, null, 0, haloProps);
            }

            // 2. Authentic unpacked Gaze circular bloody sawblade grinding into the victim at high RPM!
            if (SchadenfreudeMaterials.GazeSawDiscMat != null)
            {
                discProps ??= new MaterialPropertyBlock();
                discProps.SetColor(ShaderPropertyIDs.Color, new Color(1f, 1f, 1f, alpha * 0.95f));
                float dsz = Mathf.Lerp(0.88f, 1.24f, t) * (empoweredByCameraGaze ? 1.10f : 1.0f);
                Matrix4x4 dmat = Matrix4x4.TRS(
                    new Vector3(targetPos.x, alt + 0.01f, targetPos.z),
                    Quaternion.AngleAxis(spinAngleDeg, Vector3.up),
                    new Vector3(dsz, 1f, dsz));
                Graphics.DrawMesh(MeshPool.plane10, dmat, SchadenfreudeMaterials.GazeSawDiscMat, 0, null, 0, discProps);
            }
        }
    }
}
