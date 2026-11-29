using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>蕾蒂希娅心芒绽放（Mode 0）与碎心黑蕾丝范围爆震（Mode 1）渲染载体。</summary>
    public class Thing_LaetitiaHeartBurst : Thing
    {
        private Vector3 worldPos;
        private float mode;
        private float scale = 1.0f;
        private int ageTicks;
        private int maxTicks = 16;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float shaderMode, float drawScale, int lifeTicks)
        {
            worldPos = pos.Yto0();
            mode = shaderMode;
            scale = Mathf.Max(0.4f, drawScale);
            ageTicks = 0;
            maxTicks = Mathf.Max(8, lifeTicks);
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || Map == null)
            {
                Destroy();
                return;
            }

            if (++ageTicks >= maxTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || LaetitiaMaterials.HeartBurstMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, maxTicks));
            props ??= new MaterialPropertyBlock();
            props.SetColor(LaetitiaMaterials.PropColor, mode < 0.5f ? new Color(0.96f, 0.24f, 0.58f, 1.0f) : new Color(0.90f, 0.14f, 0.48f, 1.0f));
            props.SetColor(LaetitiaMaterials.PropCoreColor, new Color(0.18f, 0.03f, 0.22f, 1.0f));
            props.SetFloat(LaetitiaMaterials.PropProgress, prog);
            props.SetFloat(LaetitiaMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(LaetitiaMaterials.PropAlpha, 1.0f);
            props.SetFloat(LaetitiaMaterials.PropMode, mode);

            Vector3 p = worldPos;
            p.y = AltitudeLayer.MoteOverhead.AltitudeFor() + (mode < 0.5f ? 0.06f : 0.04f);
            float sz = scale * (mode < 0.5f ? Mathf.Lerp(0.85f, 1.35f, prog) : Mathf.Lerp(0.70f, 1.30f, prog));
            Matrix4x4 matrix = Matrix4x4.TRS(p, Quaternion.identity, new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LaetitiaMaterials.HeartBurstMat, 0, null, 0, props);
        }
    }
}
