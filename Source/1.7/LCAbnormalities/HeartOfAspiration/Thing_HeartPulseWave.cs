using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.HeartOfAspiration
{
    /// <summary>渴望之心脉冲波与狂暴反噬爆发特效（Mode 1 心跳/战斗嗜血涟漪；Mode 2 狂乱猩红碎裂冲击）。</summary>
    public class Thing_HeartPulseWave : Thing
    {
        private Vector3 exactPos;
        private float maxDiameter = 3.2f;
        private int durationTicks = 28;
        private int ageTicks;
        private Color waveColor = new Color(0.96f, 0.16f, 0.26f, 1.0f);
        private Color coreColor = new Color(1.0f, 0.86f, 0.88f, 1.0f);
        private float intensity = 1.35f;
        private float shaderMode = 1.0f;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float radius, int duration, Color color, Color core, float customIntensity, float mode)
        {
            exactPos = pos.Yto0();
            maxDiameter = Mathf.Max(1.2f, radius * 2.0f);
            durationTicks = Mathf.Max(12, duration);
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
            if (!initialized || HeartOfAspirationMaterials.PulseAuraMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float easeOut = 1f - Mathf.Pow(1f - t, 2.2f);
            float alpha = Mathf.Pow(1f - t, 1.30f);
            if (alpha <= 0.01f)
            {
                return;
            }

            props ??= new MaterialPropertyBlock();
            props.SetColor(HeartOfAspirationMaterials.PropColor, waveColor);
            props.SetColor(HeartOfAspirationMaterials.PropCoreColor, coreColor);
            props.SetFloat(HeartOfAspirationMaterials.PropProgress, easeOut);
            props.SetFloat(HeartOfAspirationMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(HeartOfAspirationMaterials.PropAlpha, alpha);
            props.SetFloat(HeartOfAspirationMaterials.PropIntensity, intensity);
            props.SetFloat(HeartOfAspirationMaterials.PropMode, shaderMode);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(maxDiameter, 1f, maxDiameter));
            Graphics.DrawMesh(MeshPool.plane10, mat, HeartOfAspirationMaterials.PulseAuraMat, 0, null, 0, props);
        }
    }
}
