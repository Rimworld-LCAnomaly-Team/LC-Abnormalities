using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>
    /// 韦尔奇差结果深海浪潮与橙色远洋渔船演出特效：
    /// 还原脑叶公司原作中海浪漫过收容单元、伴随浪涛与海鸥鸣叫（WellCheers_Dance）且橙色捕虾渔船乘浪驶过的经典演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public class LC_FX_WellCheersSeaWave : Thing
    {
        private const int DurationTicks = 240;
        private static readonly Material WaveMat = MaterialPool.MatFrom("Things/Pawn/WellCheers/FX/WellCheers_Wave", ShaderDatabase.Transparent);
        private static readonly Material ShipMat = MaterialPool.MatFrom("Things/Pawn/WellCheers/FX/WellCheers_Ship", ShaderDatabase.Transparent);

        private int elapsedTicks;
        private Sustainer seaAmbienceSustainer;

        protected override void Tick()
        {
            base.Tick();
            if (Spawned && Map != null && WellCheersDefOf.LC_WellCheers_Dance != null)
            {
                if (seaAmbienceSustainer == null || seaAmbienceSustainer.Ended)
                {
                    seaAmbienceSustainer = WellCheersDefOf.LC_WellCheers_Dance.TrySpawnSustainer(SoundInfo.InMap(this, MaintenanceType.PerTick));
                }
                seaAmbienceSustainer?.Maintain();
            }

            elapsedTicks++;
            if (elapsedTicks >= DurationTicks)
            {
                EndAmbience();
                Destroy(DestroyMode.Vanish);
            }
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            EndAmbience();
            base.DeSpawn(mode);
        }

        private void EndAmbience()
        {
            if (seaAmbienceSustainer != null && !seaAmbienceSustainer.Ended)
            {
                seaAmbienceSustainer.End();
            }
            seaAmbienceSustainer = null;
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            float t = Mathf.Clamp01(elapsedTicks / (float)DurationTicks);
            float alpha = ComputeEnvelopeAlpha(t, 0.16f, 0.25f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float baseY = AltitudeLayer.MoteOverhead.AltitudeFor();

            // 1. 涌起的海浪层（上下起伏 + 横向涌动）
            if (WaveMat != null)
            {
                Material fadedWave = FadedMaterialPool.FadedVersionOf(WaveMat, alpha * 0.86f);
                float waveRise = Mathf.Sin(t * Mathf.PI) * 0.45f - 0.30f;
                float waveSwayX = Mathf.Sin(t * Mathf.PI * 5f) * 0.24f;
                Vector3 wavePos = new Vector3(drawLoc.x + waveSwayX, baseY, drawLoc.z + waveRise);
                Matrix4x4 waveMatrix = Matrix4x4.TRS(wavePos, Quaternion.identity, new Vector3(3.6f, 1f, 2.2f));
                GenDraw.DrawMeshNowOrLater(MeshPool.plane10, waveMatrix, fadedWave, drawNow: false);
            }

            // 2. 乘浪驶过的橙色远洋捕虾渔船（左→右航行并随浪摇摆）
            if (ShipMat != null)
            {
                Material fadedShip = FadedMaterialPool.FadedVersionOf(ShipMat, alpha * 0.96f);
                float shipX = Mathf.Lerp(-1.35f, 1.35f, t);
                float shipBobZ = Mathf.Sin(t * Mathf.PI * 6f) * 0.10f + Mathf.Sin(t * Mathf.PI) * 0.36f + 0.18f;
                float shipTilt = Mathf.Sin(t * Mathf.PI * 6f) * 8.5f;
                Vector3 shipPos = new Vector3(drawLoc.x + shipX, baseY + 0.04f, drawLoc.z + shipBobZ);
                Matrix4x4 shipMatrix = Matrix4x4.TRS(shipPos, Quaternion.AngleAxis(shipTilt, Vector3.up), new Vector3(2.15f, 1f, 1.2f));
                GenDraw.DrawMeshNowOrLater(MeshPool.plane10, shipMatrix, fadedShip, drawNow: false);
            }
        }

        private static float ComputeEnvelopeAlpha(float t, float fadeIn, float fadeOut)
        {
            if (t < fadeIn)
            {
                return Mathf.SmoothStep(0f, 1f, t / fadeIn);
            }
            if (t > 1f - fadeOut)
            {
                return Mathf.SmoothStep(0f, 1f, (1f - t) / fadeOut);
            }
            return 1f;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref elapsedTicks, "wcWaveElapsedTicks", 0);
        }
    }
}
