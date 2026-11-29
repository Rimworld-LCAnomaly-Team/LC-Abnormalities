using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Effect
{
    /// <summary>拟态「再见。」重劈砸地瞬间迸发的血红裂地冲击波与向前延伸裂隙（LC_MimicryGroundRupture _Mode=0）。</summary>
    public class Thing_MimicryGroundRupture : Thing
    {
        private Vector3 exactPos;
        private float yawDeg;
        private float scale = 3.2f;
        private int ageTicks;
        private int durationTicks = 28;
        private bool initialized;

        private MaterialPropertyBlock ruptureProps;

        public void Initialize(Vector3 pos, float yawAngleDeg, float ruptureScale = 3.2f, int lifeTicks = 28)
        {
            exactPos = pos.Yto0();
            yawDeg = yawAngleDeg;
            scale = Mathf.Max(1.4f, ruptureScale);
            durationTicks = Mathf.Max(14, lifeTicks);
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
            if (!initialized || MimicryMaterials.GroundRuptureMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - prog, 0.85f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;
            float sz = scale * Mathf.Lerp(0.72f, 1.24f, 1f - Mathf.Pow(1f - prog, 2.2f));

            ruptureProps ??= new MaterialPropertyBlock();
            ruptureProps.SetColor(MimicryMaterials.PropColor, new Color(0.96f, 0.08f, 0.12f, 1.0f));
            ruptureProps.SetColor(MimicryMaterials.PropCoreColor, new Color(1.0f, 0.80f, 0.62f, 1.0f));
            ruptureProps.SetColor(MimicryMaterials.PropDarkColor, new Color(0.06f, 0.005f, 0.01f, 1.0f));
            ruptureProps.SetFloat(MimicryMaterials.PropProgress, prog);
            ruptureProps.SetFloat(MimicryMaterials.PropAgeSecs, ageTicks / 60f);
            ruptureProps.SetFloat(MimicryMaterials.PropAlpha, alpha);
            ruptureProps.SetFloat(MimicryMaterials.PropMode, 0f);

            Quaternion rot = Quaternion.AngleAxis(yawDeg, Vector3.up);
            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(exactPos.x, alt, exactPos.z), rot, new Vector3(sz, 1f, sz * 0.85f));
            Graphics.DrawMesh(MeshPool.plane10, matrix, MimicryMaterials.GroundRuptureMat, 0, null, 0, ruptureProps);
        }
    }
}
