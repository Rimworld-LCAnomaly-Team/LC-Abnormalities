using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 第三吻/决斗败北时处决目标的三段渐进冰封处决动画（IceDeath_1 -> 2 -> 3 + 碎裂波）。
    /// </summary>
    public class Thing_SnowQueenIceDeath : Thing
    {
        private Vector3 exactPos;
        private int ageTicks;
        private const int TotalTicks = 96;
        private bool spawnedShatterWave;
        private MaterialPropertyBlock crystalBlock;

        public void Configure(Vector3 pos)
        {
            exactPos = pos;
            ageTicks = 0;
            spawnedShatterWave = false;
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;

            if (!spawnedShatterWave && ageTicks >= 64 && Map != null)
            {
                spawnedShatterWave = true;
                SnowQueenVfxUtility.SpawnKissBurst(Map, exactPos, isThirdKiss: true);
            }

            if (ageTicks >= TotalTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (SnowQueenMaterials.IceDeathMats == null || SnowQueenMaterials.IceDeathMats.Length < 3)
            {
                return;
            }

            float progress = Mathf.Clamp01(ageTicks / (float)TotalTicks);
            int stage = progress < 0.34f ? 0 : (progress < 0.68f ? 1 : 2);
            Material mat = SnowQueenMaterials.IceDeathMats[stage];
            if (mat == null)
            {
                return;
            }

            float fadeOut = progress > 0.78f ? Mathf.Lerp(1f, 0f, (progress - 0.78f) / 0.22f) : 1f;
            float ageSecs = ageTicks / 60f;

            if (crystalBlock == null) crystalBlock = new MaterialPropertyBlock();
            crystalBlock.Clear();
            crystalBlock.SetColor(SnowQueenMaterials.PropColor, new Color(1f, 1f, 1f, fadeOut));
            crystalBlock.SetColor(SnowQueenMaterials.PropGlowColor, new Color(0.55f, 0.94f, 1.0f, 1.0f));
            crystalBlock.SetFloat(SnowQueenMaterials.PropAgeSecs, ageSecs);
            crystalBlock.SetFloat(SnowQueenMaterials.PropUrgency, stage >= 2 ? 0.95f : 0.35f);
            crystalBlock.SetFloat(SnowQueenMaterials.PropShimmer, 1.35f);

            float scale = Mathf.Lerp(1.35f, 1.75f, progress);
            Vector3 drawPos = new Vector3(exactPos.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f, exactPos.z + 0.1f);
            Matrix4x4 mtx = Matrix4x4.TRS(drawPos, Quaternion.identity, new Vector3(scale, 1f, scale));
            Graphics.DrawMesh(MeshPool.plane10, mtx, mat, 0, null, 0, crystalBlock);
        }
    }
}
