using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// 精灵祝福脉冲与护卫小精灵派遣演出：
    /// 1) 赋予照料时从精灵盛宴本体飞出 3 只小精灵奔赴受试者，并在目标处绽放翠绿荧光波环；
    /// 2) 周期性疗愈触发时在殖民者周身泛起轻盈的翡翠疗愈光晕。
    /// </summary>
    public class Thing_FairyBlessingBurst : Thing
    {
        private Vector3 startPos;
        private Vector3 targetPos;
        private bool hasDispatchFlight;
        private float maxDiameter = 2.6f;
        private int durationTicks = 44;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock waveProps;
        private MaterialPropertyBlock fairyProps;

        public void InitializePulse(Vector3 center, float radius = 1.4f, int duration = 36)
        {
            startPos = center.Yto0();
            targetPos = center.Yto0();
            hasDispatchFlight = false;
            maxDiameter = Mathf.Max(1.6f, radius * 2.0f);
            durationTicks = Mathf.Max(18, duration);
            ageTicks = 0;
            initialized = true;
        }

        public void InitializeDispatch(Vector3 from, Vector3 to, float radius = 1.85f, int duration = 52)
        {
            startPos = from.Yto0();
            targetPos = to.Yto0();
            hasDispatchFlight = (to - from).Yto0().sqrMagnitude > 0.25f;
            maxDiameter = Mathf.Max(2.0f, radius * 2.0f);
            durationTicks = Mathf.Max(24, duration);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= durationTicks)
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

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float easeOut = 1f - Mathf.Pow(1f - t, 2.2f);
            float alpha = Mathf.Pow(1f - t, 1.15f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            // 1. Expanding bioluminescent mint-emerald blessing pulse ring
            if (FairyFestivalMaterials.BlessingAuraMat != null)
            {
                waveProps ??= new MaterialPropertyBlock();
                waveProps.SetColor(FairyFestivalMaterials.PropColor, new Color(0.28f, 0.98f, 0.70f, 1.0f));
                waveProps.SetColor(FairyFestivalMaterials.PropCoreColor, new Color(0.90f, 1.0f, 0.96f, 1.0f));
                waveProps.SetFloat(FairyFestivalMaterials.PropProgress, easeOut);
                waveProps.SetFloat(FairyFestivalMaterials.PropAgeSecs, ageSecs);
                waveProps.SetFloat(FairyFestivalMaterials.PropAlpha, alpha * 0.95f);
                waveProps.SetFloat(FairyFestivalMaterials.PropMode, 1.0f);

                Matrix4x4 mat = Matrix4x4.TRS(
                    new Vector3(targetPos.x, alt, targetPos.z),
                    Quaternion.identity,
                    new Vector3(maxDiameter, 1f, maxDiameter));
                Graphics.DrawMesh(MeshPool.plane10, mat, FairyFestivalMaterials.BlessingAuraMat, 0, null, 0, waveProps);
            }

            // 2. Three tiny glowing fairies darting along curved arcs from Fairy Festival to the blessed worker
            if (hasDispatchFlight && t < 0.85f)
            {
                float flightT = Mathf.Clamp01(t / 0.78f);
                float smoothT = Mathf.SmoothStep(0f, 1f, flightT);
                float flightAlpha = flightT < 0.75f ? 1f : Mathf.Clamp01(1f - (flightT - 0.75f) / 0.25f);
                Vector3 delta = targetPos - startPos;
                Vector3 perp = new Vector3(-delta.z, 0f, delta.x).normalized;

                fairyProps ??= new MaterialPropertyBlock();
                fairyProps.SetColor(FairyFestivalMaterials.PropColor, new Color(1f, 1f, 1f, flightAlpha));

                for (int i = 0; i < 3; i++)
                {
                    float curveOffset = (i - 1) * 0.72f * Mathf.Sin(smoothT * Mathf.PI);
                    float liftZ = 0.25f + 0.35f * Mathf.Sin(smoothT * Mathf.PI + i * 0.7f);
                    Vector3 pos = Vector3.Lerp(startPos, targetPos, smoothT) + perp * curveOffset;
                    pos.z += liftZ;

                    int frameIdx = ((ageTicks / 2) + i * 3) % 8;
                    Material spriteMat = FairyFestivalMaterials.MiniFairyMats[frameIdx];
                    float sz = 0.50f;

                    if (FairyFestivalMaterials.LightOrbMat != null)
                    {
                        Matrix4x4 orbMat = Matrix4x4.TRS(
                            new Vector3(pos.x, alt + 0.01f, pos.z),
                            Quaternion.identity,
                            new Vector3(sz * 1.7f, 1f, sz * 1.7f));
                        Graphics.DrawMesh(MeshPool.plane10, orbMat, FairyFestivalMaterials.LightOrbMat, 0, null, 0, fairyProps);
                    }

                    if (spriteMat != null)
                    {
                        Matrix4x4 fMat = Matrix4x4.TRS(
                            new Vector3(pos.x, alt + 0.02f, pos.z),
                            Quaternion.identity,
                            new Vector3(sz, 1f, sz));
                        Graphics.DrawMesh(MeshPool.plane10, fMat, spriteMat, 0, null, 0, fairyProps);
                    }
                }
            }
        }
    }
}
