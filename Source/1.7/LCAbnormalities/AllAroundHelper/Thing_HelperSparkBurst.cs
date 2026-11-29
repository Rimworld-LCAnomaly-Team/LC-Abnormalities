using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>电弧/金属摩擦火花粒子（使用解包 Spark.png，用于蓄力、锯切命中与过热宕机短路）。</summary>
    public class Thing_HelperSparkBurst : Thing
    {
        private Vector3 exactPos;
        private Vector3 velocity;
        private float baseScale = 0.75f;
        private float angleDeg;
        private int ageTicks;
        private int lifetimeTicks = 14;
        private bool crimsonTint;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float scale = 0.75f, int life = 14, bool isCrimson = false)
        {
            exactPos = pos.Yto0();
            velocity = new Vector3(Rand.Range(-0.025f, 0.025f), 0f, Rand.Range(0.01f, 0.035f));
            baseScale = Mathf.Max(0.25f, scale);
            lifetimeTicks = Mathf.Clamp(life, 6, 36);
            angleDeg = Rand.Range(0f, 360f);
            crimsonTint = isCrimson;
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
            velocity *= 0.92f;
            if (ageTicks >= lifetimeTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || AllAroundHelperMaterials.ElecArcMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)lifetimeTicks);
            float alpha = Mathf.Pow(1f - t, 1.35f);
            if (alpha <= 0.01f)
            {
                return;
            }

            Color tint = crimsonTint
                ? new Color(1.0f, 0.42f, 0.22f, alpha)
                : new Color(1.0f, 0.88f, 0.36f, alpha);

            props ??= new MaterialPropertyBlock();
            props.SetColor(ShaderPropertyIDs.Color, tint);

            float sz = baseScale * Mathf.Lerp(0.75f, 1.28f, t);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.07f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis(angleDeg, Vector3.up),
                new Vector3(sz, 1f, sz * 0.45f));
            Graphics.DrawMesh(MeshPool.plane10, mat, AllAroundHelperMaterials.ElecArcMat, 0, null, 0, props);
        }
    }
}
