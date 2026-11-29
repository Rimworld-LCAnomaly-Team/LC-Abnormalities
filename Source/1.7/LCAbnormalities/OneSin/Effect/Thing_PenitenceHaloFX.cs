using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    /// <summary>「忏悔」圣光十字与赎罪光轮视觉特效（Mode 0 = 十字闪耀，Mode 1 = 净罪圣域光环）。</summary>
    public class Thing_PenitenceHaloFX : Thing
    {
        private Vector3 exactPos;
        private float scale = 2.0f;
        private int ageTicks;
        private int durationTicks = 24;
        private float mode;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float haloScale = 2.0f, int duration = 24, float haloMode = 0f)
        {
            exactPos = pos.Yto0();
            scale = Mathf.Max(1.0f, haloScale);
            durationTicks = Mathf.Max(10, duration);
            mode = haloMode;
            ageTicks = 0;
            initialized = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref exactPos, "exactPos");
            Scribe_Values.Look(ref scale, "scale", 2.0f);
            Scribe_Values.Look(ref ageTicks, "ageTicks", 0);
            Scribe_Values.Look(ref durationTicks, "durationTicks", 24);
            Scribe_Values.Look(ref mode, "mode", 0f);
            Scribe_Values.Look(ref initialized, "initialized", false);
        }

        protected override void Tick()
        {
            base.Tick();
            if (!initialized || ++ageTicks >= durationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || PenitenceMaterials.HaloMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - t, 0.85f);
            if (alpha <= 0.01f)
            {
                return;
            }

            props ??= new MaterialPropertyBlock();
            props.SetColor(PenitenceMaterials.PropColor, mode < 0.5f ? new Color(0.92f, 0.96f, 1.0f, 1.0f) : new Color(0.86f, 0.98f, 1.0f, 1.0f));
            props.SetColor(PenitenceMaterials.PropCoreColor, new Color(1.0f, 0.94f, 0.68f, 1.0f));
            props.SetFloat(PenitenceMaterials.PropProgress, t);
            props.SetFloat(PenitenceMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(PenitenceMaterials.PropAlpha, alpha);
            props.SetFloat(PenitenceMaterials.PropMode, mode);

            float curSize = mode < 0.5f ? scale * Mathf.Lerp(0.8f, 1.25f, t) : scale * Mathf.Lerp(0.45f, 1.25f, 1f - Mathf.Pow(1f - t, 2f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(curSize, 1f, curSize));
            Graphics.DrawMesh(MeshPool.plane10, mat, PenitenceMaterials.HaloMat, 0, null, 0, props);
        }
    }
}
