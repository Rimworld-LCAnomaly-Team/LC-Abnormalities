using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 冰雪女皇收容冰棺与决斗结界持续视觉实体：
    /// 呈现地面六瓣冰晶阵、渐进式 EnergyFreeze 霜蚀纹理、FrozenCaptive 冰封囚笼，
    /// 以及决斗期间激活的 DuelFrostFrame / DuelIronGate 决斗框与 RoseSword 双剑交锋光影。
    /// </summary>
    public class Thing_SnowQueenFrozenPrison : Thing
    {
        private Pawn queenPawn;
        private int ageTicks;
        private MaterialPropertyBlock auraProps;
        private MaterialPropertyBlock crystalProps;
        private MaterialPropertyBlock alphaProps;

        public Pawn QueenPawn => queenPawn;

        public void Attach(Pawn queen)
        {
            queenPawn = queen;
            ageTicks = 0;
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;

            CompSnowQueen comp = queenPawn?.TryGetComp<CompSnowQueen>();
            if (queenPawn == null || queenPawn.Dead || queenPawn.Destroyed || comp == null || !comp.HasFrozenCaptive || Map == null)
            {
                Destroy();
                return;
            }

            IntVec3 queenCell = queenPawn.PositionHeld;
            if (queenCell.InBounds(Map) && Position != queenCell)
            {
                Position = queenCell;
            }

            if (ageTicks % 32 == 0 && Map.flecks != null && queenCell.InBounds(Map))
            {
                Vector3 puffPos = queenPawn.DrawPos + new Vector3(Rand.Range(-0.85f, 0.25f), 0f, Rand.Range(-0.4f, 0.55f));
                if (puffPos.ToIntVec3().InBounds(Map))
                {
                    FleckMaker.ThrowDustPuffThick(puffPos, Map, Rand.Range(0.75f, 1.25f), new Color(0.68f, 0.94f, 1.0f, 0.55f));
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            CompSnowQueen comp = queenPawn?.TryGetComp<CompSnowQueen>();
            if (queenPawn == null || comp == null || !comp.HasFrozenCaptive)
            {
                return;
            }

            Vector3 anchor = queenPawn.Spawned ? queenPawn.DrawPos : queenPawn.PositionHeld.ToVector3Shifted();
            int maxFreezeTicks = Mathf.Max(1, comp.PropsSnow.freezeTimeoutTicks);
            float freezeUrgency = Mathf.Clamp01(1f - (comp.FreezeTicksLeft / (float)maxFreezeTicks));
            bool inDuel = comp.IsDuelInProgress;
            float visualUrgency = inDuel ? Mathf.Max(0.75f, freezeUrgency) : freezeUrgency;
            float ageSecs = ageTicks / 60f;

            // 1. 地面六瓣霜阵光环
            if (auraProps == null) auraProps = new MaterialPropertyBlock();
            auraProps.Clear();
            auraProps.SetColor(SnowQueenMaterials.PropColor, inDuel ? new Color(0.55f, 0.94f, 1.0f, 0.95f) : new Color(0.42f, 0.88f, 1.0f, 0.80f));
            auraProps.SetColor(SnowQueenMaterials.PropCoreColor, new Color(0.92f, 0.99f, 1.0f, 1.0f));
            auraProps.SetFloat(SnowQueenMaterials.PropProgress, visualUrgency);
            auraProps.SetFloat(SnowQueenMaterials.PropAgeSecs, ageSecs);
            auraProps.SetFloat(SnowQueenMaterials.PropAlpha, 0.85f);
            auraProps.SetFloat(SnowQueenMaterials.PropIntensity, inDuel ? 1.55f : 1.25f);
            auraProps.SetFloat(SnowQueenMaterials.PropMode, 0f);

            float auraScale = inDuel ? 3.45f : 2.95f;
            Vector3 auraPos = new Vector3(anchor.x, AltitudeLayer.MoteLow.AltitudeFor(), anchor.z - 0.1f);
            Matrix4x4 auraMat = Matrix4x4.TRS(auraPos, Quaternion.identity, new Vector3(auraScale, 1f, auraScale));
            Graphics.DrawMesh(MeshPool.plane10, auraMat, SnowQueenMaterials.FrostAuraMat, 0, null, 0, auraProps);

            // 2. EnergyFreeze_0..5 渐进霜蚀晶体纹
            if (crystalProps == null) crystalProps = new MaterialPropertyBlock();
            crystalProps.Clear();
            crystalProps.SetColor(SnowQueenMaterials.PropColor, Color.white);
            crystalProps.SetColor(SnowQueenMaterials.PropGlowColor, new Color(0.52f, 0.94f, 1.0f, 1.0f));
            crystalProps.SetFloat(SnowQueenMaterials.PropAgeSecs, ageSecs);
            crystalProps.SetFloat(SnowQueenMaterials.PropUrgency, visualUrgency);
            crystalProps.SetFloat(SnowQueenMaterials.PropShimmer, 1.15f);

            int freezeIdx = Mathf.Clamp(Mathf.FloorToInt(freezeUrgency * 5.99f), 0, SnowQueenMaterials.EnergyFreezeMats.Length - 1);
            Material freezeMat = SnowQueenMaterials.EnergyFreezeMats[freezeIdx];
            if (freezeMat != null)
            {
                Vector3 freezePos = new Vector3(anchor.x - 0.65f, AltitudeLayer.MoteOverhead.AltitudeFor() - 0.03f, anchor.z - 0.12f);
                float freezeScale = 1.65f + Mathf.Sin(ageSecs * 2.2f) * 0.03f;
                Matrix4x4 freezeMtx = Matrix4x4.TRS(freezePos, Quaternion.identity, new Vector3(freezeScale, 1f, freezeScale));
                Graphics.DrawMesh(MeshPool.plane10, freezeMtx, freezeMat, 0, null, 0, crystalProps);
            }

            // 3. 被冰封的囚笼员工冰棺（位于女皇身侧略前方）
            if (SnowQueenMaterials.FrozenCaptiveMat != null)
            {
                float pulseScale = 1.55f + 0.03f * Mathf.Sin(ageSecs * (3.0f + 8.0f * visualUrgency));
                Vector3 captivePos = new Vector3(anchor.x - 0.65f, AltitudeLayer.MoteOverhead.AltitudeFor(), anchor.z - 0.02f);
                Matrix4x4 captiveMtx = Matrix4x4.TRS(captivePos, Quaternion.identity, new Vector3(pulseScale, 1f, pulseScale));
                Graphics.DrawMesh(MeshPool.plane10, captiveMtx, SnowQueenMaterials.FrozenCaptiveMat, 0, null, 0, crystalProps);
            }

            // 4. 决斗状态叠加铁栅决斗框、霜花边饰与交锋玫瑰剑
            if (inDuel)
            {
                if (alphaProps == null) alphaProps = new MaterialPropertyBlock();
                float duelFade = Mathf.Clamp01(0.72f + 0.25f * Mathf.Sin(ageSecs * 6.5f));
                alphaProps.Clear();
                alphaProps.SetColor(SnowQueenMaterials.PropColor, new Color(1f, 1f, 1f, duelFade));

                Vector3 gatePos = new Vector3(anchor.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f, anchor.z + 0.08f);
                if (SnowQueenMaterials.DuelIronGateMat != null)
                {
                    Matrix4x4 gateMtx = Matrix4x4.TRS(gatePos, Quaternion.identity, new Vector3(2.85f, 1f, 2.25f));
                    Graphics.DrawMesh(MeshPool.plane10, gateMtx, SnowQueenMaterials.DuelIronGateMat, 0, null, 0, alphaProps);
                }

                if (SnowQueenMaterials.DuelFrostFrameMat != null)
                {
                    Vector3 framePos = new Vector3(anchor.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.035f, anchor.z + 0.08f);
                    Matrix4x4 frameMtx = Matrix4x4.TRS(framePos, Quaternion.identity, new Vector3(2.95f, 1f, 2.35f));
                    Graphics.DrawMesh(MeshPool.plane10, frameMtx, SnowQueenMaterials.DuelFrostFrameMat, 0, null, 0, alphaProps);
                }

                if (SnowQueenMaterials.RoseSwordMat != null)
                {
                    float clashPhase = Mathf.Sin(ageSecs * 14.0f);
                    float leftAngle = -28f + clashPhase * 16f;
                    float rightAngle = 28f - clashPhase * 16f;
                    Vector3 leftSwordPos = new Vector3(anchor.x - 0.14f, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.055f, anchor.z + 0.55f);
                    Vector3 rightSwordPos = new Vector3(anchor.x + 0.14f, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.055f, anchor.z + 0.55f);

                    Matrix4x4 leftMtx = Matrix4x4.TRS(leftSwordPos, Quaternion.AngleAxis(leftAngle, Vector3.up), new Vector3(1.15f, 1f, 1.15f));
                    Matrix4x4 rightMtx = Matrix4x4.TRS(rightSwordPos, Quaternion.AngleAxis(rightAngle, Vector3.up), new Vector3(-1.15f, 1f, 1.15f));
                    Graphics.DrawMesh(MeshPool.plane10, leftMtx, SnowQueenMaterials.RoseSwordMat, 0, null, 0, alphaProps);
                    Graphics.DrawMesh(MeshPool.plane10, rightMtx, SnowQueenMaterials.RoseSwordMat, 0, null, 0, alphaProps);
                }
            }
        }
    }
}
