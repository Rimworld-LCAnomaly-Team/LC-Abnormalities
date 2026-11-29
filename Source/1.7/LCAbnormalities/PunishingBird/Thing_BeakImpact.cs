using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>惩戒鸟星芒啄击火花（Mode 0）与血色兽口啃噬震荡（Mode 1）渲染载体。</summary>
    public class Thing_BeakImpact : Thing
    {
        private Vector3 worldPos;
        private float mode;
        private float scale = 1.0f;
        private int ageTicks;
        private int maxTicks = 12;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float shaderMode, float drawScale, int lifeTicks)
        {
            worldPos = pos.Yto0();
            mode = shaderMode;
            scale = Mathf.Max(0.4f, drawScale);
            ageTicks = 0;
            maxTicks = Mathf.Max(6, lifeTicks);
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
            if (!initialized || BeakMaterials.ImpactMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, maxTicks));
            props ??= new MaterialPropertyBlock();
            props.SetColor(BeakMaterials.PropColor, mode < 0.5f ? new Color(0.96f, 0.18f, 0.22f, 1.0f) : new Color(0.88f, 0.08f, 0.14f, 1.0f));
            props.SetColor(BeakMaterials.PropCoreColor, new Color(1.0f, 0.96f, 0.92f, 1.0f));
            props.SetFloat(BeakMaterials.PropProgress, prog);
            props.SetFloat(BeakMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(BeakMaterials.PropAlpha, 1.0f);
            props.SetFloat(BeakMaterials.PropMode, mode);

            Vector3 p = worldPos;
            p.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;
            float sz = scale * (mode < 0.5f ? Mathf.Lerp(0.85f, 1.25f, prog) : Mathf.Lerp(0.75f, 1.30f, prog));
            Matrix4x4 matrix = Matrix4x4.TRS(p, Quaternion.identity, new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, BeakMaterials.ImpactMat, 0, null, 0, props);
        }
    }
}
