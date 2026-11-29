using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class Thing_WoodsmanFurnaceAuraFX : Thing
    {
        private int startTick;
        private int lifeTicks = 32;
        private float scale = 2.4f;
        private MaterialPropertyBlock mpb;

        public void Init(float s, int ticks)
        {
            scale = s;
            lifeTicks = Mathf.Max(10, ticks);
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
            if (WarmHeartedWoodsmanMaterials.FurnaceMat == null || Find.TickManager == null) return;
            int age = Find.TickManager.TicksGame - startTick;
            float progress = Mathf.Clamp01((float)age / lifeTicks);
            if (mpb == null) mpb = new MaterialPropertyBlock();

            mpb.SetColor(WarmHeartedWoodsmanMaterials.PropColor, new Color(0.96f, 0.14f, 0.12f, 1f));
            mpb.SetColor(WarmHeartedWoodsmanMaterials.PropEmberColor, new Color(1f, 0.58f, 0.18f, 1f));
            mpb.SetFloat(WarmHeartedWoodsmanMaterials.PropProgress, progress);
            mpb.SetFloat(WarmHeartedWoodsmanMaterials.PropAgeSecs, age / 60f);
            mpb.SetFloat(WarmHeartedWoodsmanMaterials.PropAlpha, 1f - progress * 0.65f);

            Matrix4x4 mat = Matrix4x4.TRS(drawLoc.Yto0() + Vector3.up * AltitudeLayer.MoteOverhead.AltitudeFor(), Quaternion.identity, new Vector3(scale, 1f, scale));
            Graphics.DrawMesh(MeshPool.plane10, mat, WarmHeartedWoodsmanMaterials.FurnaceMat, 0, null, 0, mpb);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref startTick, "startTick", 0);
            Scribe_Values.Look(ref lifeTicks, "lifeTicks", 32);
            Scribe_Values.Look(ref scale, "scale", 2.4f);
        }
    }
}
