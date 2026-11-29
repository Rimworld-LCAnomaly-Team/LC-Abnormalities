using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 猩红黑核弯镰月牙斩击特效（自定义 GLSL LC_LittleRedSlash）：
    /// 还原脑叶公司 slash-half-circle-1C / slash-strong 的黑芯猩红刀光，支持常规斩、冲刺斩、强力二连重劈及狂暴猩红增幅。
    /// </summary>
    public class Thing_LittleRedSlash : Thing
    {
        private Vector3 exactPos;
        private float yawDeg;
        private float scale = 2.0f;
        private float arcSpanRad = 2.55f;
        private bool flipSweep;
        private bool isBerserk;
        private int ageTicks;
        private int durationTicks = 16;
        private bool initialized;

        private MaterialPropertyBlock slashProps;

        public void Initialize(Vector3 pos, float yawAngleDeg, float slashScale, bool flip, bool berserk = false, int lifeTicks = 16, float spanRad = 2.55f)
        {
            exactPos = pos.Yto0();
            yawDeg = yawAngleDeg;
            scale = Mathf.Max(0.75f, slashScale);
            flipSweep = flip;
            isBerserk = berserk;
            durationTicks = Mathf.Max(8, lifeTicks);
            arcSpanRad = Mathf.Clamp(spanRad, 1.4f, 3.6f);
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
            if (!initialized || LittleRedMaterials.SlashMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - prog, 0.72f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;
            float sz = scale * Mathf.Lerp(0.88f, 1.18f, 1f - Mathf.Pow(1f - prog, 2f));

            slashProps ??= new MaterialPropertyBlock();
            slashProps.SetColor(LittleRedMaterials.PropColor, isBerserk
                ? new Color(1.0f, 0.08f, 0.14f, 1.0f)
                : new Color(0.92f, 0.09f, 0.15f, 1.0f));
            slashProps.SetColor(LittleRedMaterials.PropCoreColor, new Color(0.03f, 0.005f, 0.01f, 1.0f));
            slashProps.SetColor(LittleRedMaterials.PropTipColor, isBerserk
                ? new Color(1.0f, 0.90f, 0.50f, 1.0f)
                : new Color(1.0f, 0.78f, 0.56f, 1.0f));
            slashProps.SetFloat(LittleRedMaterials.PropProgress, prog);
            slashProps.SetFloat(LittleRedMaterials.PropAgeSecs, ageTicks / 60f);
            slashProps.SetFloat(LittleRedMaterials.PropAlpha, alpha);
            slashProps.SetFloat(LittleRedMaterials.PropArcSpan, arcSpanRad);
            slashProps.SetFloat(LittleRedMaterials.PropBerserk, isBerserk ? 1.0f : 0.0f);

            Quaternion rot = Quaternion.AngleAxis(yawDeg, Vector3.up);
            Vector3 meshScale = new Vector3(sz, 1f, flipSweep ? -sz : sz);
            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(exactPos.x, alt, exactPos.z), rot, meshScale);
            Graphics.DrawMesh(MeshPool.plane10, matrix, LittleRedMaterials.SlashMat, 0, null, 0, slashProps);
        }
    }
}
