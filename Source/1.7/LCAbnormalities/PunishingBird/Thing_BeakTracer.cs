using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>惩戒鸟「喙」纯白绯红流光曳光轨迹载体。</summary>
    public class Thing_BeakTracer : Thing
    {
        private Vector3 startPos;
        private Vector3 endPos;
        private bool heavy;
        private int ageTicks;
        private int maxTicks = 8;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 start, Vector3 end, bool isHeavy)
        {
            startPos = start.Yto0();
            endPos = end.Yto0();
            heavy = isHeavy;
            ageTicks = 0;
            maxTicks = isHeavy ? 12 : 8;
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
            if (!initialized || BeakMaterials.TracerMat == null)
            {
                return;
            }

            Vector3 delta = (endPos - startPos).Yto0();
            float len = delta.magnitude;
            if (len < 0.05f)
            {
                return;
            }

            float fade = 1f - Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, maxTicks));
            float width = (heavy ? 0.24f : 0.11f) * (0.5f + 0.5f * fade);
            Vector3 mid = (startPos + endPos) * 0.5f;
            mid.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            float yawDeg = Mathf.Atan2(-delta.z, delta.x) * Mathf.Rad2Deg;

            props ??= new MaterialPropertyBlock();
            Color col = heavy
                ? new Color(1.0f, 0.20f, 0.24f, fade * 0.92f)
                : new Color(1.0f, 0.92f, 0.90f, fade * 0.88f);
            props.SetColor(ShaderPropertyIDs.Color, col);

            Matrix4x4 matrix = Matrix4x4.TRS(mid, Quaternion.AngleAxis(yawDeg, Vector3.up), new Vector3(len, 1f, width));
            Graphics.DrawMesh(MeshPool.plane10, matrix, BeakMaterials.TracerMat, 0, null, 0, props);
        }
    }
}
