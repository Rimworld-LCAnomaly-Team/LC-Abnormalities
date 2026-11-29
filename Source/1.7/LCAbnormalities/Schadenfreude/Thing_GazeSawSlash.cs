using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>E.G.O. 武器“凝视”猩红黑铁锯齿刀光特效（LC_GazeSawSlash _Mode=0）。</summary>
    public class Thing_GazeSawSlash : Thing
    {
        private Vector3 exactPos;
        private float angleDeg;
        private float scale = 1.60f;
        private float arcSpan = 2.65f;
        private bool mirrorSweep;
        private int ageTicks;
        private int durationTicks = 14;
        private bool initialized;
        private MaterialPropertyBlock slashProps;

        public void Initialize(Vector3 pos, float yawAngleDeg, float slashScale = 1.60f, bool flipSweep = false, int lifeTicks = 14, float spanRad = 2.65f)
        {
            exactPos = pos.Yto0();
            angleDeg = yawAngleDeg;
            scale = Mathf.Max(0.6f, slashScale);
            mirrorSweep = flipSweep;
            durationTicks = Mathf.Clamp(lifeTicks, 8, 28);
            arcSpan = Mathf.Clamp(spanRad, 1.5f, 3.6f);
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
            if (!initialized || SchadenfreudeMaterials.GazeSlashMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;

            slashProps ??= new MaterialPropertyBlock();
            slashProps.SetColor(SchadenfreudeMaterials.PropColor, new Color(0.94f, 0.07f, 0.11f, 1.0f));
            slashProps.SetColor(SchadenfreudeMaterials.PropCoreColor, new Color(0.88f, 0.95f, 0.98f, 1.0f));
            slashProps.SetColor(SchadenfreudeMaterials.PropSparkColor, new Color(1.0f, 0.64f, 0.24f, 1.0f));
            slashProps.SetFloat(SchadenfreudeMaterials.PropProgress, t);
            slashProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, ageTicks / 60f);
            slashProps.SetFloat(SchadenfreudeMaterials.PropAlpha, 1.0f);
            slashProps.SetFloat(SchadenfreudeMaterials.PropArcSpan, arcSpan);
            slashProps.SetFloat(SchadenfreudeMaterials.PropMode, 0f);

            float sz = scale * Mathf.Lerp(0.84f, 1.18f, t);
            Mesh mesh = mirrorSweep ? MeshPool.plane10Flip : MeshPool.plane10;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis(angleDeg, Vector3.up),
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(mesh, mat, SchadenfreudeMaterials.GazeSlashMat, 0, null, 0, slashProps);
        }
    }
}
