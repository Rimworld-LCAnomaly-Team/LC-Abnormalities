using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    /// <summary>穿刺乐园矛刺射线（Mode 0）与血色荆棘地刺爆发（Mode 1）渲染载体。</summary>
    public class Thing_HeavenSpearThrust : Thing
    {
        private Vector3 worldOrigin;
        private float yawDeg;
        private float mode;
        private float scaleX = 2.4f;
        private float scaleZ = 1.1f;
        private int ageTicks;
        private int maxTicks = 20;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 origin, float yaw, float shaderMode, float sx, float sz, int lifeTicks)
        {
            worldOrigin = origin.Yto0();
            yawDeg = yaw;
            mode = shaderMode;
            scaleX = Mathf.Max(0.4f, sx);
            scaleZ = Mathf.Max(0.4f, sz);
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
            if (!initialized || HeavenMaterials.ThornsMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, maxTicks));
            props ??= new MaterialPropertyBlock();
            props.SetColor(HeavenMaterials.PropColor, mode < 0.5f ? new Color(0.95f, 0.15f, 0.20f, 1.0f) : new Color(0.84f, 0.08f, 0.14f, 1.0f));
            props.SetColor(HeavenMaterials.PropCoreColor, new Color(0.14f, 0.02f, 0.04f, 1.0f));
            props.SetFloat(HeavenMaterials.PropProgress, prog);
            props.SetFloat(HeavenMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(HeavenMaterials.PropAlpha, 1.0f);
            props.SetFloat(HeavenMaterials.PropMode, mode);

            Vector3 pos = worldOrigin;
            pos.y = AltitudeLayer.MoteOverhead.AltitudeFor() + (mode < 0.5f ? 0.06f : 0.03f);
            Quaternion rot = Quaternion.AngleAxis(yawDeg, Vector3.up);
            if (mode < 0.5f)
            {
                pos += rot * new Vector3(scaleX * 0.42f, 0f, 0f);
            }
            else
            {
                pos.z += scaleZ * 0.25f;
            }

            Matrix4x4 matrix = Matrix4x4.TRS(pos, rot, new Vector3(scaleX, 1f, scaleZ));
            Graphics.DrawMesh(MeshPool.plane10, matrix, HeavenMaterials.ThornsMat, 0, null, 0, props);
        }
    }
}
