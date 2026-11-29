using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>蕾蒂希娅粉紫黑伤绸带曳光弹道载体。</summary>
    public class Thing_LaetitiaRibbonTracer : Thing
    {
        private Vector3 startPos;
        private Vector3 endPos;
        private bool empowered;
        private int ageTicks;
        private int maxTicks = 10;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 start, Vector3 end, bool isEmpowered)
        {
            startPos = start.Yto0();
            endPos = end.Yto0();
            empowered = isEmpowered;
            ageTicks = 0;
            maxTicks = isEmpowered ? 14 : 9;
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
            if (!initialized || LaetitiaMaterials.RibbonMat == null)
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
            float width = (empowered ? 0.24f : 0.13f) * (0.5f + 0.5f * fade);
            Vector3 mid = (startPos + endPos) * 0.5f;
            mid.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            float yawDeg = Mathf.Atan2(-delta.z, delta.x) * Mathf.Rad2Deg;

            props ??= new MaterialPropertyBlock();
            Color col = empowered
                ? new Color(0.95f, 0.22f, 0.62f, fade * 0.94f)
                : new Color(0.98f, 0.50f, 0.78f, fade * 0.85f);
            props.SetColor(ShaderPropertyIDs.Color, col);

            Matrix4x4 matrix = Matrix4x4.TRS(mid, Quaternion.AngleAxis(yawDeg, Vector3.up), new Vector3(len, 1f, width));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LaetitiaMaterials.RibbonMat, 0, null, 0, props);
        }
    }
}
