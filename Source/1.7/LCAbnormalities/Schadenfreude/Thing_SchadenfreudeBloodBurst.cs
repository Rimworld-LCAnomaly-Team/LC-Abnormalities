using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>猩红血溅粒子（使用解包 blood-splatter-1.png，用于钻腿穿刺、双电锯切割与 E.G.O. 凝视撕裂命中）。</summary>
    public class Thing_SchadenfreudeBloodBurst : Thing
    {
        private Vector3 exactPos;
        private Vector3 velocity;
        private float baseScale = 1.0f;
        private float angleDeg;
        private int ageTicks;
        private int lifetimeTicks = 18;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float yawDeg, float scale = 1.0f, int life = 18)
        {
            exactPos = pos.Yto0();
            float rad = yawDeg * Mathf.Deg2Rad;
            velocity = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * Rand.Range(0.015f, 0.042f);
            baseScale = Mathf.Max(0.35f, scale);
            angleDeg = yawDeg + Rand.Range(-35f, 35f);
            lifetimeTicks = Mathf.Clamp(life, 8, 36);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;
            exactPos += velocity;
            velocity *= 0.88f;
            if (ageTicks >= lifetimeTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || SchadenfreudeMaterials.BloodSprayMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)lifetimeTicks);
            float alpha = Mathf.Pow(1f - t, 1.25f) * 0.92f;
            if (alpha <= 0.01f)
            {
                return;
            }

            props ??= new MaterialPropertyBlock();
            props.SetColor(ShaderPropertyIDs.Color, new Color(0.90f, 0.07f, 0.10f, alpha));

            float sz = baseScale * Mathf.Lerp(0.55f, 1.38f, 1f - Mathf.Pow(1f - t, 2f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis(angleDeg, Vector3.up),
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, mat, SchadenfreudeMaterials.BloodSprayMat, 0, null, 0, props);
        }
    }
}
