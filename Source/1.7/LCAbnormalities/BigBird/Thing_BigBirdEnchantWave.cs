using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟摇灯魅惑 / 精神冲击的扩张金光脉冲波特效。</summary>
    public class Thing_BigBirdEnchantWave : Thing
    {
        private Vector3 centerPos;
        private float maxDiameter = 18f;
        private int durationTicks = 54;
        private int ageTicks;
        private Color waveColor = new Color(1.0f, 0.78f, 0.18f, 1.0f);
        private Color coreColor = new Color(1.0f, 0.96f, 0.78f, 1.0f);
        private float intensity = 1.45f;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float radius, int duration = 54, Color? customColor = null, float customIntensity = 1.45f)
        {
            centerPos = pos.Yto0();
            maxDiameter = Mathf.Max(2.2f, radius * 2.0f);
            durationTicks = Mathf.Max(16, duration);
            waveColor = customColor ?? new Color(1.0f, 0.78f, 0.18f, 1.0f);
            coreColor = new Color(1.0f, 0.96f, 0.78f, 1.0f);
            intensity = customIntensity;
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
            if (!initialized || BigBirdMaterials.LanternWaveMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float easeOut = 1f - Mathf.Pow(1f - t, 2.2f);
            float alpha = Mathf.Pow(1f - t, 1.25f);
            if (alpha <= 0.01f)
            {
                return;
            }

            props ??= new MaterialPropertyBlock();
            props.SetColor(BigBirdMaterials.PropColor, waveColor);
            props.SetColor(BigBirdMaterials.PropCoreColor, coreColor);
            props.SetFloat(BigBirdMaterials.PropProgress, easeOut);
            props.SetFloat(BigBirdMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(BigBirdMaterials.PropAlpha, alpha);
            props.SetFloat(BigBirdMaterials.PropIntensity, intensity);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor();
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(centerPos.x, alt, centerPos.z),
                Quaternion.identity,
                new Vector3(maxDiameter, 1f, maxDiameter));
            Graphics.DrawMesh(MeshPool.plane10, mat, BigBirdMaterials.LanternWaveMat, 0, null, 0, props);
        }
    }
}
