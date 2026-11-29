using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>正义裁决者（Justitia）与审判鸟专属苍白月牙斩击（由自定义 GLSL 450 着色器 LC_JustitiaPaleSlash 渲染）。</summary>
    public class Thing_JustitiaSlash : Thing
    {
        private Vector3 exactPos;
        private float angleDeg;
        private float scale = 1.6f;
        private float arcSpan = 2.45f;
        private bool mirrorSweep;
        private bool goldenVerdict;
        private int ageTicks;
        private int durationTicks = 16;
        private bool initialized;

        private MaterialPropertyBlock slashProps;

        public void Initialize(Vector3 pos, float yawAngleDeg, float slashScale, bool flipSweep, bool isGoldenVerdict = false, int lifeTicks = 16, float spanRad = 2.45f)
        {
            exactPos = pos.Yto0();
            angleDeg = yawAngleDeg;
            scale = Mathf.Max(0.6f, slashScale);
            mirrorSweep = flipSweep;
            goldenVerdict = isGoldenVerdict;
            durationTicks = Mathf.Clamp(lifeTicks, 10, 32);
            arcSpan = Mathf.Clamp(spanRad, 1.4f, 3.6f);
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
            if (!initialized || JudgementBirdMaterials.JustitiaSlashMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, durationTicks));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;

            Color mainCol = goldenVerdict
                ? new Color(0.76f, 0.96f, 1.0f, 1.0f)
                : new Color(0.54f, 0.92f, 1.0f, 1.0f);
            Color coreCol = goldenVerdict
                ? new Color(1.0f, 0.97f, 0.84f, 1.0f)
                : new Color(0.95f, 0.99f, 1.0f, 1.0f);
            Color edgeCol = goldenVerdict
                ? new Color(1.0f, 0.86f, 0.44f, 1.0f)
                : new Color(0.74f, 0.60f, 1.0f, 1.0f);

            slashProps ??= new MaterialPropertyBlock();
            slashProps.SetColor(JudgementBirdMaterials.PropColor, mainCol);
            slashProps.SetColor(JudgementBirdMaterials.PropCoreColor, coreCol);
            slashProps.SetColor(JudgementBirdMaterials.PropEdgeColor, edgeCol);
            slashProps.SetFloat(JudgementBirdMaterials.PropProgress, t);
            slashProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageTicks / 60f);
            slashProps.SetFloat(JudgementBirdMaterials.PropAlpha, 1.0f);
            slashProps.SetFloat(JudgementBirdMaterials.PropArcSpan, arcSpan);

            float grow = Mathf.Lerp(0.88f, 1.12f, t);
            float sx = scale * grow;
            float sz = scale * grow;
            Mesh mesh = mirrorSweep ? MeshPool.plane10Flip : MeshPool.plane10;
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis(angleDeg, Vector3.up),
                new Vector3(sx, 1f, sz));
            Graphics.DrawMesh(mesh, matrix, JudgementBirdMaterials.JustitiaSlashMat, 0, null, 0, slashProps);
        }
    }
}
