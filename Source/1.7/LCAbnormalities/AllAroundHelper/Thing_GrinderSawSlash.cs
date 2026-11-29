using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>锯齿撕裂刀光特效（由自定义 GLSL 450 着色器 LC_GrinderSawSlash 渲染）。</summary>
    public class Thing_GrinderSawSlash : Thing
    {
        private Vector3 exactPos;
        private float angleDeg;
        private float scale = 1.65f;
        private float arcSpan = 2.65f;
        private bool mirrorSweep;
        private int ageTicks;
        private int durationTicks = 14;
        private bool initialized;
        private MaterialPropertyBlock slashProps;

        public void Initialize(Vector3 pos, float yawAngleDeg, float slashScale = 1.65f, bool flipSweep = false, int lifeTicks = 14, float spanRad = 2.65f)
        {
            exactPos = pos.Yto0();
            angleDeg = yawAngleDeg;
            scale = Mathf.Max(0.6f, slashScale);
            mirrorSweep = flipSweep;
            durationTicks = Mathf.Clamp(lifeTicks, 8, 28);
            arcSpan = Mathf.Clamp(spanRad, 1.5f, 3.6f);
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
            if (!initialized || AllAroundHelperMaterials.GrinderSlashMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;

            slashProps ??= new MaterialPropertyBlock();
            slashProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(0.95f, 0.10f, 0.08f, 1.0f));
            slashProps.SetColor(AllAroundHelperMaterials.PropCoreColor, new Color(1.0f, 0.95f, 0.84f, 1.0f));
            slashProps.SetColor(AllAroundHelperMaterials.PropSparkColor, new Color(1.0f, 0.72f, 0.18f, 1.0f));
            slashProps.SetFloat(AllAroundHelperMaterials.PropProgress, t);
            slashProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, ageTicks / 60f);
            slashProps.SetFloat(AllAroundHelperMaterials.PropAlpha, 1.0f);
            slashProps.SetFloat(AllAroundHelperMaterials.PropArcSpan, arcSpan);

            float sz = scale * Mathf.Lerp(0.86f, 1.16f, t);
            Mesh mesh = mirrorSweep ? MeshPool.plane10Flip : MeshPool.plane10;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis(angleDeg, Vector3.up),
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(mesh, mat, AllAroundHelperMaterials.GrinderSlashMat, 0, null, 0, slashProps);
        }
    }
}
