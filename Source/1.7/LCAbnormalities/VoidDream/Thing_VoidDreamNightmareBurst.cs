using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>噩梦反噬 / 二次啼鸣撕裂爆发特效（暗紫黑域 + 绯红白黑双伤碎梦冲击）。</summary>
    public class Thing_VoidDreamNightmareBurst : Thing
    {
        private Vector3 exactPos;
        private float scale = 3.1f;
        private int ageTicks;
        private int durationTicks = 34;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float burstScale = 3.1f, int duration = 34)
        {
            exactPos = pos.Yto0();
            scale = Mathf.Max(1.4f, burstScale);
            durationTicks = Mathf.Max(16, duration);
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
            if (!initialized || VoidDreamMaterials.NightmareBurstMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - t, 1.25f);
            if (alpha <= 0.01f)
            {
                return;
            }

            props ??= new MaterialPropertyBlock();
            props.SetColor(VoidDreamMaterials.PropColor, new Color(0.88f, 0.24f, 0.72f, 1.0f));
            props.SetColor(VoidDreamMaterials.PropVoidColor, new Color(0.05f, 0.01f, 0.10f, 0.92f));
            props.SetFloat(VoidDreamMaterials.PropProgress, t);
            props.SetFloat(VoidDreamMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(VoidDreamMaterials.PropAlpha, alpha);

            float curSize = scale * Mathf.Lerp(0.70f, 1.38f, 1f - Mathf.Pow(1f - t, 2f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(curSize, 1f, curSize));
            Graphics.DrawMesh(MeshPool.plane10, mat, VoidDreamMaterials.NightmareBurstMat, 0, null, 0, props);
        }
    }
}
