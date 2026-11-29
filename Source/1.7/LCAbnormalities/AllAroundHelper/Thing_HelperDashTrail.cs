using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>小帮手冲刺沿途留下的猩红钢刃残影尾流（LC_HelperSawVortex _Mode=1）。</summary>
    public class Thing_HelperDashTrail : Thing
    {
        private Vector3 startPos;
        private Vector3 endPos;
        private int ageTicks;
        private int durationTicks = 24;
        private float width = 1.85f;
        private bool initialized;
        private MaterialPropertyBlock trailProps;

        public void Initialize(Vector3 fromPos, Vector3 toPos, float trailWidth = 1.85f, int lifeTicks = 24)
        {
            startPos = fromPos.Yto0();
            endPos = toPos.Yto0();
            width = Mathf.Max(0.8f, trailWidth);
            durationTicks = Mathf.Clamp(lifeTicks, 10, 48);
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
            if (!initialized || AllAroundHelperMaterials.SawVortexMat == null)
            {
                return;
            }

            Vector3 delta = endPos - startPos;
            delta.y = 0f;
            float len = delta.magnitude;
            if (len < 0.1f)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            Vector3 mid = (startPos + endPos) * 0.5f;
            Quaternion rot = Quaternion.LookRotation(delta / len, Vector3.up);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.01f;

            trailProps ??= new MaterialPropertyBlock();
            trailProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(0.95f, 0.97f, 1.0f, 1.0f));
            trailProps.SetColor(AllAroundHelperMaterials.PropBloodColor, new Color(0.92f, 0.08f, 0.08f, 1.0f));
            trailProps.SetColor(AllAroundHelperMaterials.PropSparkColor, new Color(1.0f, 0.78f, 0.24f, 1.0f));
            trailProps.SetFloat(AllAroundHelperMaterials.PropProgress, t);
            trailProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, ageTicks / 60f);
            trailProps.SetFloat(AllAroundHelperMaterials.PropAlpha, 0.90f);
            trailProps.SetFloat(AllAroundHelperMaterials.PropSpinSpeed, 18f);
            trailProps.SetFloat(AllAroundHelperMaterials.PropMode, 1f);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(mid.x, alt, mid.z),
                rot,
                new Vector3(width * Mathf.Lerp(1.05f, 0.65f, t), 1f, len + 0.55f));
            Graphics.DrawMesh(MeshPool.plane10, mat, AllAroundHelperMaterials.SawVortexMat, 0, null, 0, trailProps);
        }
    }
}
