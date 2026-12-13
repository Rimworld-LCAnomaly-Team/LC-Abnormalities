using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>
    /// 亡蝶葬仪镇压死亡演出（还原原作 Butterfly.txt dead 动画名场面）：
    /// 水平棺材置于地面开盖 -> 身体缓缓垂直浮起 -> 空中放平平移至棺材正上方 -> 缓缓沉入棺材内部（前后棺壁遮挡）-> 盖上棺盖化作异想体蛋。
    /// </summary>
    public class DyingFuneralOfDeadButterflies : LC_FX_Standard
    {
        private const int TotalDurationTicks = 210; // 3.5 秒
        private int startTick;
        private bool closedSoundPlayed;

        public override void InitWith(Pawn targetPawn)
        {
            CompAbnormality comp = targetPawn?.TryGetComp<CompAbnormality>();
            if (comp != null)
            {
                bioSignature = comp.biosignature;
                suppressEgg = comp.suppressEggOnDeath;
            }

            startTick = Find.TickManager?.TicksGame ?? TickSpawned;
            completeTick = startTick + TotalDurationTicks;
            closedSoundPlayed = false;
            hasInited = true;

            if (Map != null && Position.InBounds(Map))
            {
                LCAbnormalitiesHelper.PlaySoundAt(FuneralDefOf.LC_Funeral_Dead, this);
                FuneralVfxUtility.SpawnCoffinSwarmWave(Map, Position.ToVector3Shifted(), facingLeft: false, count: 6);
            }
        }

        protected override void Tick()
        {
            if (hasInited && Map != null && Position.InBounds(Map))
            {
                int elapsed = (Find.TickManager?.TicksGame ?? startTick) - startTick;
                if (elapsed > 0 && elapsed < 170 && elapsed % 28 == 0)
                {
                    FuneralVfxUtility.SpawnFlutterButterfly(
                        Map,
                        Position.ToVector3Shifted() + new Vector3(Rand.Range(-0.55f, 0.55f), 0f, Rand.Range(-0.1f, 0.5f)),
                        new Vector3(Rand.Range(-0.018f, 0.018f), 0f, Rand.Range(0.024f, 0.045f)),
                        isBlack: Rand.Value < 0.25f,
                        scale: Rand.Range(0.36f, 0.52f),
                        lifetimeTicks: 42);
                }

                if (!closedSoundPlayed && elapsed >= 175)
                {
                    closedSoundPlayed = true;
                    LCAbnormalitiesHelper.PlaySoundAt(FuneralDefOf.LC_Funeral_Close, this);
                    FuneralVfxUtility.SpawnTargetButterflyBloom(Map, Position.ToVector3Shifted() + new Vector3(0f, 0f, 0.05f), isBlack: false, scale: 1.25f, flutterCount: 5);
                }
            }

            base.Tick();
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!hasInited)
            {
                return;
            }

            int elapsed = Mathf.Clamp((Find.TickManager?.TicksGame ?? startTick) - startTick, 0, TotalDurationTicks);
            float t = elapsed / (float)TotalDurationTicks; // 0..1

            float baseY = AltitudeLayer.Pawn.AltitudeFor();
            Vector3 center = drawLoc;
            float drawSize = 2.45f;
            float fadeOut = t > 0.88f ? Mathf.Lerp(1f, 0f, (t - 0.88f) / 0.12f) : 1f;

            // 1. 棺材底座背板（在身体后方）
            DrawLayer(FuneralVfxUtility.DeadCoffinBackMat, new Vector3(center.x, baseY, center.z), 0f, drawSize, fadeOut);

            // 2. 身体动画轨迹（起立 -> 垂直浮空 -> 90°放平平移 -> 缓缓沉入棺材内）
            bool drawBody = t < 0.80f;
            if (drawBody)
            {
                float bodyOffX = 0f;
                float bodyOffZ = 0f;
                float bodyAngle = 0f;
                float bodyAlpha = 1f;

                if (t < 0.16f)
                {
                    // 阶段 1：立于棺材旁
                    float u = t / 0.16f;
                    bodyOffX = -0.55f;
                    bodyOffZ = Mathf.SmoothStep(0.18f, 0.24f, u);
                }
                else if (t < 0.40f)
                {
                    // 阶段 2：直挺挺缓缓浮起
                    float u = (t - 0.16f) / 0.24f;
                    bodyOffX = -0.55f;
                    bodyOffZ = Mathf.SmoothStep(0.24f, 0.92f, u);
                }
                else if (t < 0.58f)
                {
                    // 阶段 3：在空中放平并平移到棺材正上方
                    float u = (t - 0.40f) / 0.18f;
                    float s = Mathf.SmoothStep(0f, 1f, u);
                    bodyOffX = Mathf.Lerp(-0.55f, 0.02f, s);
                    bodyOffZ = Mathf.Lerp(0.92f, 0.84f, s);
                    bodyAngle = Mathf.Lerp(0f, 90f, s);
                }
                else
                {
                    // 阶段 4：水平缓缓降入棺材内部并被棺壁遮挡
                    float u = (t - 0.58f) / 0.22f;
                    float s = Mathf.SmoothStep(0f, 1f, u);
                    bodyOffX = 0.02f;
                    bodyOffZ = Mathf.Lerp(0.84f, -0.36f, s);
                    bodyAngle = 90f;
                    bodyAlpha = u > 0.72f ? Mathf.Lerp(1f, 0f, (u - 0.72f) / 0.28f) : 1f;
                }

                DrawLayer(
                    FuneralVfxUtility.DeadBodyMat,
                    new Vector3(center.x + bodyOffX, baseY + 0.02f, center.z + bodyOffZ),
                    bodyAngle,
                    drawSize * 0.92f,
                    bodyAlpha * fadeOut);
            }

            // 3. 棺材前壁（在身体前方，营造身体沉入棺材内部的真实遮挡感）
            DrawLayer(FuneralVfxUtility.DeadCoffinFrontMat, new Vector3(center.x, baseY + 0.04f, center.z), 0f, drawSize, fadeOut);

            // 4. 棺材盖（阶段 1 滑落在一旁；阶段 5 从下方缓缓合回棺口封棺）
            float lidOffZ;
            if (t < 0.16f)
            {
                lidOffZ = Mathf.SmoothStep(0.35f, 0.0f, t / 0.16f);
            }
            else if (t < 0.74f)
            {
                lidOffZ = 0.0f;
            }
            else if (t < 0.86f)
            {
                lidOffZ = Mathf.SmoothStep(0.0f, 0.35f, (t - 0.74f) / 0.12f);
            }
            else
            {
                lidOffZ = 0.35f;
            }

            DrawLayer(FuneralVfxUtility.DeadCoffinLidMat, new Vector3(center.x, baseY + 0.06f, center.z + lidOffZ), 0f, drawSize, fadeOut);
        }

        private void DrawLayer(Material mat, Vector3 pos, float angleDeg, float size, float alpha)
        {
            if (mat == null || alpha <= 0.005f)
            {
                return;
            }

            Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.AngleAxis(angleDeg, Vector3.up), new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, matrix, mat, 0, null, 0, FuneralVfxUtility.GetAlphaPropBlock(alpha));
        }

        public override void Complete()
        {
            if (!hasInited)
            {
                Destroy();
                return;
            }

            EggReturnExtension ext = def.GetModExtension<EggReturnExtension>();
            if (ext?.eggDef != null && MapHeld != null && PositionHeld.InBounds(MapHeld))
            {
                if (!suppressEgg)
                {
    Thing egg = ThingMaker.MakeThing(ext.eggDef);
                    AbnormalityUtility.TransferSignature(egg, bioSignature);
                    LCAnomalyCore.Util.AbnormalityUtility.TryPlaceReturnedEgg(egg, PositionHeld, MapHeld);
                }
            }

            Destroy();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref startTick, "fdbDeadStartTick", 0);
            Scribe_Values.Look(ref closedSoundPlayed, "fdbDeadClosedSound", false);
        }
    }
}
