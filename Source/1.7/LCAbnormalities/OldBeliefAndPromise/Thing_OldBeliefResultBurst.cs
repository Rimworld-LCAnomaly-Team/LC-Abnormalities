using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.OldBeliefAndPromise
{
    /// <summary>古老的信念与承诺裁决爆发波：赐福成功时绽放圣金星芒，背叛毁灭时炸裂暗紫蚀裂冲击波。</summary>
    public class Thing_OldBeliefResultBurst : Thing
    {
        private Vector3 exactPos;
        private float maxDiameter = 5.4f;
        private int durationTicks = 44;
        private int ageTicks;
        private bool isBetrayal;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, bool betrayal, float radius = 2.8f, int duration = 44)
        {
            exactPos = pos.Yto0();
            isBetrayal = betrayal;
            maxDiameter = Mathf.Max(1.8f, radius * 2.0f);
            durationTicks = Mathf.Max(18, duration);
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
            if (!initialized || OldBeliefMaterials.OracleAuraMat == null)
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

            Color mainCol = isBetrayal
                ? new Color(0.46f, 0.20f, 0.85f, 1.0f)
                : new Color(1.0f, 0.82f, 0.22f, 1.0f);
            Color coreCol = isBetrayal
                ? new Color(0.90f, 0.78f, 1.0f, 1.0f)
                : new Color(1.0f, 0.99f, 0.86f, 1.0f);

            props ??= new MaterialPropertyBlock();
            props.SetColor(OldBeliefMaterials.PropColor, mainCol);
            props.SetColor(OldBeliefMaterials.PropCoreColor, coreCol);
            props.SetFloat(OldBeliefMaterials.PropProgress, easeOut);
            props.SetFloat(OldBeliefMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(OldBeliefMaterials.PropAlpha, alpha);
            props.SetFloat(OldBeliefMaterials.PropIntensity, isBetrayal ? 1.55f : 1.48f);
            props.SetFloat(OldBeliefMaterials.PropMode, isBetrayal ? 2.0f : 1.0f);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(maxDiameter, 1f, maxDiameter));
            Graphics.DrawMesh(MeshPool.plane10, mat, OldBeliefMaterials.OracleAuraMat, 0, null, 0, props);
        }
    }
}
