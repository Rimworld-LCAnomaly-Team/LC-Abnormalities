using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FleshIdol
{
    /// <summary>血肉偶像扩散冲击波：用于神迹治愈波（Mode 0）与 90s 灾变爆裂/早停反噬（Mode 2）。</summary>
    public class Thing_FleshIdolMiracleWave : Thing
    {
        private Vector3 centerPos;
        private float maxDiameter = 12f;
        private int durationTicks = 48;
        private int ageTicks;
        private Color waveColor = new Color(1.0f, 0.86f, 0.48f, 1.0f);
        private Color coreColor = new Color(1.0f, 0.98f, 0.90f, 1.0f);
        private float intensity = 1.4f;
        private float shaderMode;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float radius, int duration, Color color, Color core, float customIntensity, float mode)
        {
            centerPos = pos.Yto0();
            maxDiameter = Mathf.Max(1.8f, radius * 2.0f);
            durationTicks = Mathf.Max(16, duration);
            waveColor = color;
            coreColor = core;
            intensity = customIntensity;
            shaderMode = mode;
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
            if (!initialized || FleshIdolMaterials.MiracleWaveMat == null)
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
            props.SetColor(FleshIdolMaterials.PropColor, waveColor);
            props.SetColor(FleshIdolMaterials.PropCoreColor, coreColor);
            props.SetFloat(FleshIdolMaterials.PropProgress, easeOut);
            props.SetFloat(FleshIdolMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(FleshIdolMaterials.PropAlpha, alpha);
            props.SetFloat(FleshIdolMaterials.PropIntensity, intensity);
            props.SetFloat(FleshIdolMaterials.PropMode, shaderMode);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(centerPos.x, alt, centerPos.z),
                Quaternion.identity,
                new Vector3(maxDiameter, 1f, maxDiameter));
            Graphics.DrawMesh(MeshPool.plane10, mat, FleshIdolMaterials.MiracleWaveMat, 0, null, 0, props);
        }
    }
}
