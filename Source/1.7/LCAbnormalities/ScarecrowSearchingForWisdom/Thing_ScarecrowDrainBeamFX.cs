using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class Thing_ScarecrowDrainBeamFX : Thing
    {
        private int startTick;
        private int lifeTicks = 210;
        private float scale = 2.6f;
        private MaterialPropertyBlock mpb;

        public void Init(float s, int ticks)
        {
            scale = s;
            lifeTicks = Mathf.Max(12, ticks);
            startTick = Find.TickManager?.TicksGame ?? 0;
        }

        protected override void Tick()
        {
            if (Find.TickManager != null && Find.TickManager.TicksGame - startTick >= lifeTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (ScarecrowMaterials.DrainMat == null || Find.TickManager == null) return;
            int age = Find.TickManager.TicksGame - startTick;
            float progress = Mathf.Clamp01((float)age / lifeTicks);
            if (mpb == null) mpb = new MaterialPropertyBlock();

            mpb.SetColor(ScarecrowMaterials.PropColor, new Color(0.84f, 0.12f, 0.16f, 1f));
            mpb.SetColor(ScarecrowMaterials.PropStrawColor, new Color(0.92f, 0.72f, 0.32f, 1f));
            mpb.SetFloat(ScarecrowMaterials.PropProgress, progress);
            mpb.SetFloat(ScarecrowMaterials.PropAgeSecs, age / 60f);
            mpb.SetFloat(ScarecrowMaterials.PropAlpha, 1f - Mathf.Max(0f, (progress - 0.75f) / 0.25f));

            Matrix4x4 mat = Matrix4x4.TRS(drawLoc.Yto0() + Vector3.up * AltitudeLayer.MoteOverhead.AltitudeFor(), Quaternion.identity, new Vector3(scale, 1f, scale));
            Graphics.DrawMesh(MeshPool.plane10, mat, ScarecrowMaterials.DrainMat, 0, null, 0, mpb);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref startTick, "startTick", 0);
            Scribe_Values.Look(ref lifeTicks, "lifeTicks", 210);
            Scribe_Values.Look(ref scale, "scale", 2.6f);
        }
    }
}
