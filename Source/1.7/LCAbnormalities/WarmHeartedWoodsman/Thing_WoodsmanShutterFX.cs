using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class Thing_WoodsmanShutterFX : Thing
    {
        private int startTick;
        private int lifeTicks = 34;
        private float scale = 2.6f;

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
            if (WarmHeartedWoodsmanMaterials.ShutterMat == null || Find.TickManager == null) return;
            float progress = Mathf.Clamp01((float)(Find.TickManager.TicksGame - startTick) / lifeTicks);
            float h = scale * (progress < 0.25f ? Mathf.Lerp(0.2f, 1.0f, progress / 0.25f) : 1.0f);
            Color col = new Color(1f, 1f, 1f, 1f - Mathf.Max(0f, (progress - 0.55f) / 0.45f));
            WarmHeartedWoodsmanMaterials.ShutterMat.color = col;
            Matrix4x4 mat = Matrix4x4.TRS(drawLoc.Yto0() + Vector3.up * AltitudeLayer.MoteOverhead.AltitudeFor(), Quaternion.identity, new Vector3(scale, 1f, h));
            Graphics.DrawMesh(MeshPool.plane10, mat, WarmHeartedWoodsmanMaterials.ShutterMat, 0);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref startTick, "startTick", 0);
            Scribe_Values.Look(ref lifeTicks, "lifeTicks", 34);
            Scribe_Values.Look(ref scale, "scale", 2.6f);
        }
    }
}
