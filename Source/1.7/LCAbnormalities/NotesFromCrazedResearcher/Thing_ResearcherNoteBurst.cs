using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    /// <summary>
    /// 癫狂研究员的笔记冲击波视觉实体（Mode 1: 灵感翻页 / 安全就绪；Mode 2: 膨胀血肉爆炸）。
    /// </summary>
    public class Thing_ResearcherNoteBurst : Thing
    {
        private Vector3 exactPos;
        private float maxRadius = 2.5f;
        private float mode = 1f;
        private Color mainColor = new Color(0.45f, 0.95f, 0.42f, 1.0f);
        private Color coreColor = new Color(0.92f, 1.0f, 0.85f, 1.0f);
        private int ageTicks;
        private int durationTicks = 30;
        private MaterialPropertyBlock waveProps;

        public void Configure(Vector3 pos, float radius, float shaderMode, Color primary, Color core, int lifetime)
        {
            exactPos = pos;
            maxRadius = Mathf.Max(0.9f, radius);
            mode = shaderMode;
            mainColor = primary;
            coreColor = core;
            durationTicks = Mathf.Max(10, lifetime);
            ageTicks = 0;
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;
            if (ageTicks >= durationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            float progress = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, durationTicks));
            float fade = 1f - progress * progress;

            if (waveProps == null) waveProps = new MaterialPropertyBlock();
            waveProps.Clear();
            waveProps.SetColor(ResearcherNoteMaterials.PropColor, mainColor);
            waveProps.SetColor(ResearcherNoteMaterials.PropCoreColor, coreColor);
            waveProps.SetFloat(ResearcherNoteMaterials.PropProgress, progress);
            waveProps.SetFloat(ResearcherNoteMaterials.PropAgeSecs, ageTicks / 60f);
            waveProps.SetFloat(ResearcherNoteMaterials.PropAlpha, fade);
            waveProps.SetFloat(ResearcherNoteMaterials.PropIntensity, mode > 1.5f ? 1.65f : 1.35f);
            waveProps.SetFloat(ResearcherNoteMaterials.PropMode, mode);

            float size = maxRadius * 2f;
            Vector3 drawCenter = new Vector3(exactPos.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f, exactPos.z);
            Matrix4x4 waveMtx = Matrix4x4.TRS(drawCenter, Quaternion.identity, new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, waveMtx, ResearcherNoteMaterials.AuraMat, 0, null, 0, waveProps);
        }
    }
}
