using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// E.G.O. 武器“振翅（Wingbeat）”双段交替斩击特效 &amp; 精灵盛宴啃咬弧光：
    /// 结合红伤血刃前缘与荧光薄荷绿精灵羽翼脉络弧尾，并伴随轻盈的星尘闪光。
    /// </summary>
    public class Thing_WingbeatSlash : Thing
    {
        private Vector3 exactPos;
        private float yawAngleDeg;
        private float scale = 1.65f;
        private bool flipSweep;
        private bool crimsonFeastMode;
        private int durationTicks = 16;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock slashProps;
        private MaterialPropertyBlock orbProps;

        public void Initialize(Vector3 pos, float yawDeg, float slashScale = 1.65f, bool flip = false, bool crimsonMode = false, int duration = 16)
        {
            exactPos = pos.Yto0();
            yawAngleDeg = yawDeg;
            scale = Mathf.Max(0.8f, slashScale);
            flipSweep = flip;
            crimsonFeastMode = crimsonMode;
            durationTicks = Mathf.Max(10, duration);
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
            if (!initialized || FairyFestivalMaterials.WingSlashMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - t, 0.85f);
            if (alpha <= 0.01f)
            {
                return;
            }

            Color fangCol = crimsonFeastMode
                ? new Color(0.98f, 0.08f, 0.14f, 1.0f)
                : new Color(0.96f, 0.22f, 0.30f, 1.0f);
            Color wingCol = crimsonFeastMode
                ? new Color(0.92f, 0.32f, 0.36f, 1.0f)
                : new Color(0.30f, 0.98f, 0.74f, 1.0f);
            Color coreCol = crimsonFeastMode
                ? new Color(1.0f, 0.86f, 0.86f, 1.0f)
                : new Color(0.95f, 1.0f, 0.96f, 1.0f);

            slashProps ??= new MaterialPropertyBlock();
            slashProps.SetColor(FairyFestivalMaterials.PropColor, fangCol);
            slashProps.SetColor(FairyFestivalMaterials.PropWingColor, wingCol);
            slashProps.SetColor(FairyFestivalMaterials.PropCoreColor, coreCol);
            slashProps.SetFloat(FairyFestivalMaterials.PropProgress, t);
            slashProps.SetFloat(FairyFestivalMaterials.PropAgeSecs, ageTicks / 60f);
            slashProps.SetFloat(FairyFestivalMaterials.PropAlpha, alpha);
            slashProps.SetFloat(FairyFestivalMaterials.PropArcSpan, crimsonFeastMode ? 2.05f : 2.35f);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;
            float sz = scale * Mathf.Lerp(0.88f, 1.14f, t);
            float zScale = flipSweep ? -sz : sz;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis(yawAngleDeg, Vector3.up),
                new Vector3(sz, 1f, zScale));
            Graphics.DrawMesh(MeshPool.plane10, mat, FairyFestivalMaterials.WingSlashMat, 0, null, 0, slashProps);

            // Luminous emerald wing-spark glint at impact core
            if (!crimsonFeastMode && FairyFestivalMaterials.LightOrbMat != null && t < 0.65f)
            {
                float glintA = (1f - t / 0.65f) * 0.85f;
                orbProps ??= new MaterialPropertyBlock();
                orbProps.SetColor(FairyFestivalMaterials.PropColor, new Color(0.55f, 1.0f, 0.82f, glintA));
                float orbSz = scale * Mathf.Lerp(0.45f, 0.90f, t);
                Matrix4x4 orbMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, alt + 0.01f, exactPos.z),
                    Quaternion.identity,
                    new Vector3(orbSz, 1f, orbSz));
                Graphics.DrawMesh(MeshPool.plane10, orbMat, FairyFestivalMaterials.LightOrbMat, 0, null, 0, orbProps);
            }
        }
    }
}
