using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// 幸灾乐祸机械钻腿穿刺冲击特效（LC_SchadenfreudeSawShred _Mode=1）：
    /// 渲染从本体射向受击者的螺旋钻头钢刃突刺与猩红血雾飞溅。
    /// </summary>
    public class Thing_SchadenfreudeDrillThrust : Thing
    {
        private Vector3 startPos;
        private Vector3 endPos;
        private int ageTicks;
        private int durationTicks = 18;
        private bool initialized;
        private MaterialPropertyBlock thrustProps;

        public void Initialize(Vector3 fromPos, Vector3 toPos, int lifeTicks = 18)
        {
            startPos = fromPos.Yto0();
            endPos = toPos.Yto0();
            durationTicks = Mathf.Clamp(lifeTicks, 10, 32);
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
            if (!initialized || SchadenfreudeMaterials.SawShredMat == null)
            {
                return;
            }

            Vector3 delta = endPos - startPos;
            delta.y = 0f;
            float dist = Mathf.Max(0.8f, delta.magnitude);
            Vector3 dir = delta.sqrMagnitude > 0.001f ? delta.normalized : Vector3.forward;
            float len = Mathf.Clamp(dist + 0.85f, 1.65f, 3.6f);
            Vector3 mid = startPos + dir * (len * 0.5f);
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;

            thrustProps ??= new MaterialPropertyBlock();
            thrustProps.SetColor(SchadenfreudeMaterials.PropColor, new Color(0.80f, 0.90f, 0.94f, 1.0f));
            thrustProps.SetColor(SchadenfreudeMaterials.PropBloodColor, new Color(0.95f, 0.07f, 0.10f, 1.0f));
            thrustProps.SetColor(SchadenfreudeMaterials.PropSparkColor, new Color(1.0f, 0.86f, 0.50f, 1.0f));
            thrustProps.SetFloat(SchadenfreudeMaterials.PropProgress, t);
            thrustProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, ageTicks / 60f);
            thrustProps.SetFloat(SchadenfreudeMaterials.PropAlpha, 0.96f);
            thrustProps.SetFloat(SchadenfreudeMaterials.PropSpinSpeed, 24f);
            thrustProps.SetFloat(SchadenfreudeMaterials.PropMode, 1f);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(mid.x, alt, mid.z),
                rot,
                new Vector3(1.15f, 1f, len));
            Graphics.DrawMesh(MeshPool.plane10, mat, SchadenfreudeMaterials.SawShredMat, 0, null, 0, thrustProps);
        }
    }
}
