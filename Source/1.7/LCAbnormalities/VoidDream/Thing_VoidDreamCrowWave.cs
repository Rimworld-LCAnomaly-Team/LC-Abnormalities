using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空之梦声波扩散环特效：用于公鸡三连啼鸣全屏催眠波、变身爆发波与 E.G.O. 武器“梦乡”声波打击。</summary>
    public class Thing_VoidDreamCrowWave : Thing
    {
        private Vector3 centerPos;
        private float maxDiameter = 18f;
        private int durationTicks = 48;
        private int ageTicks;
        private Color waveColor = new Color(0.66f, 0.34f, 0.96f, 1.0f);
        private Color accentColor = new Color(0.96f, 0.28f, 0.62f, 1.0f);
        private Color coreColor = new Color(0.98f, 0.95f, 1.0f, 1.0f);
        private float intensity = 1.45f;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(
            Vector3 pos,
            float radius,
            int duration = 48,
            Color? color = null,
            Color? accent = null,
            Color? core = null,
            float customIntensity = 1.45f)
        {
            centerPos = pos.Yto0();
            maxDiameter = Mathf.Max(1.2f, radius * 2.0f);
            durationTicks = Mathf.Max(12, duration);
            waveColor = color ?? new Color(0.66f, 0.34f, 0.96f, 1.0f);
            accentColor = accent ?? new Color(0.96f, 0.28f, 0.62f, 1.0f);
            coreColor = core ?? new Color(0.98f, 0.95f, 1.0f, 1.0f);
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
            if (!initialized || VoidDreamMaterials.CrowWaveMat == null)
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
            props.SetColor(VoidDreamMaterials.PropColor, waveColor);
            props.SetColor(VoidDreamMaterials.PropAccentCol, accentColor);
            props.SetColor(VoidDreamMaterials.PropCoreColor, coreColor);
            props.SetFloat(VoidDreamMaterials.PropProgress, easeOut);
            props.SetFloat(VoidDreamMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(VoidDreamMaterials.PropAlpha, alpha);
            props.SetFloat(VoidDreamMaterials.PropIntensity, intensity);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(centerPos.x, alt, centerPos.z),
                Quaternion.identity,
                new Vector3(maxDiameter, 1f, maxDiameter));
            Graphics.DrawMesh(MeshPool.plane10, mat, VoidDreamMaterials.CrowWaveMat, 0, null, 0, props);
        }
    }
}
