using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Effect
{
    /// <summary>拟态大剑血肉锯齿月牙斩击特效（自定义 GLSL LC_MimicryCleave）。</summary>
    public class Thing_MimicrySlash : Thing
    {
        private Vector3 exactPos;
        private float yawDeg;
        private float scale = 2.1f;
        private float arcSpanRad = 2.75f;
        private bool flipSweep;
        private bool isHeavy;
        private int ageTicks;
        private int durationTicks = 18;
        private bool initialized;

        private MaterialPropertyBlock slashProps;

        public void Initialize(Vector3 pos, float yawAngleDeg, float slashScale, bool flip, bool heavy = false, int lifeTicks = 18, float spanRad = 2.75f)
        {
            exactPos = pos.Yto0();
            yawDeg = yawAngleDeg;
            scale = Mathf.Max(0.9f, slashScale);
            flipSweep = flip;
            isHeavy = heavy;
            durationTicks = Mathf.Max(10, lifeTicks);
            arcSpanRad = Mathf.Clamp(spanRad, 1.6f, 3.6f);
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
            if (!initialized || MimicryMaterials.CleaveMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - prog, 0.68f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            float sz = scale * Mathf.Lerp(0.86f, 1.18f, 1f - Mathf.Pow(1f - prog, 2f));

            slashProps ??= new MaterialPropertyBlock();
            slashProps.SetColor(MimicryMaterials.PropColor, isHeavy
                ? new Color(1.0f, 0.06f, 0.12f, 1.0f)
                : new Color(0.90f, 0.08f, 0.13f, 1.0f));
            slashProps.SetColor(MimicryMaterials.PropCoreColor, new Color(0.04f, 0.004f, 0.01f, 1.0f));
            slashProps.SetColor(MimicryMaterials.PropBoneColor, isHeavy
                ? new Color(1.0f, 0.92f, 0.78f, 1.0f)
                : new Color(0.95f, 0.84f, 0.70f, 1.0f));
            slashProps.SetFloat(MimicryMaterials.PropProgress, prog);
            slashProps.SetFloat(MimicryMaterials.PropAgeSecs, ageTicks / 60f);
            slashProps.SetFloat(MimicryMaterials.PropAlpha, alpha);
            slashProps.SetFloat(MimicryMaterials.PropArcSpan, arcSpanRad);
            slashProps.SetFloat(MimicryMaterials.PropHeavy, isHeavy ? 1.0f : 0.0f);

            Quaternion rot = Quaternion.AngleAxis(yawDeg, Vector3.up);
            Mesh mesh = flipSweep ? MeshPool.plane10Flip : MeshPool.plane10;
            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(exactPos.x, alt, exactPos.z), rot, new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(mesh, matrix, MimicryMaterials.CleaveMat, 0, null, 0, slashProps);
        }
    }
}
