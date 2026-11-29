using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class Thing_CosmosSongWaveFX : Thing
    {
        private int startTick;
        private int lifeTicks = 42;
        private float maxScale = 6.0f;
        private MaterialPropertyBlock mpb;

        public void Init(float s, int ticks)
        {
            maxScale = s;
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
            if (FragmentOfTheUniverseMaterials.SongWaveMat == null || Find.TickManager == null) return;
            int age = Find.TickManager.TicksGame - startTick;
            float progress = Mathf.Clamp01((float)age / lifeTicks);
            if (mpb == null) mpb = new MaterialPropertyBlock();

            mpb.SetColor(FragmentOfTheUniverseMaterials.PropColor, new Color(0.66f, 0.24f, 0.98f, 1f));
            mpb.SetColor(FragmentOfTheUniverseMaterials.PropAccentColor, new Color(0.18f, 0.88f, 0.96f, 1f));
            mpb.SetFloat(FragmentOfTheUniverseMaterials.PropProgress, progress);
            mpb.SetFloat(FragmentOfTheUniverseMaterials.PropAgeSecs, age / 60f);
            mpb.SetFloat(FragmentOfTheUniverseMaterials.PropAlpha, 1f - progress * 0.65f);

            float s = maxScale * (0.55f + 0.5f * progress);
            Matrix4x4 mat = Matrix4x4.TRS(drawLoc.Yto0() + Vector3.up * AltitudeLayer.MoteOverhead.AltitudeFor(), Quaternion.identity, new Vector3(s, 1f, s));
            Graphics.DrawMesh(MeshPool.plane10, mat, FragmentOfTheUniverseMaterials.SongWaveMat, 0, null, 0, mpb);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref startTick, "startTick", 0);
            Scribe_Values.Look(ref lifeTicks, "lifeTicks", 42);
            Scribe_Values.Look(ref maxScale, "maxScale", 6.0f);
        }
    }
}
