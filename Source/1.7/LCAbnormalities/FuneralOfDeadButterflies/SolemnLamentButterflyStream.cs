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
    /// 亡蝶葬仪开棺范围攻击的“直线黑白蝴蝶洪流”专属特效实体：
    /// 1) 底层使用 GLSL 450 着色器 LC_FuneralButterflyStream 绘制沿直线奔涌的素白/墨黑哀悼气流薄纱带；
    /// 2) 上层内置轻量级粒子池（单实体统一渲染、零额外 Thing 污染），驱动 50+ 只 3 帧振翅黑白蝴蝶从棺材口笔直横扫整条直线走廊。
    /// </summary>
    public class SolemnLamentButterflyStream : Thing
    {
        private struct StreamButterfly
        {
            public float along;          // 沿直线方向已前进距离（格）
            public float maxAlong;       // 飞达终点距离（格）
            public float lateralBase;    // 横向基准偏移（格）
            public float lateralAmp;     // 横向正弦摆幅
            public float lateralFreq;    // 横向正弦频率
            public float speedPerTick;   // 沿直线前进速度（格/tick）
            public float scale;          // 蝴蝶尺寸
            public float phaseSeed;      // 振翅与摆动随机初相
            public int ageTicks;         // 已存活 tick
            public int flapDivisor;      // 振翅周期除数（2~3）
            public bool isBlack;         // 黑蝶 / 白蝶
            public float altOffset;      // 微小高度层次避免 Z-fighting
        }

        private const int MaxStreamButterflies = 96;

        private Vector3 startPos;
        private Vector3 streamDir = Vector3.right;
        private Vector3 streamRight = Vector3.back;
        private float streamLength = 13f;
        private float streamHalfWidth = 1.65f;
        private int emitDurationTicks = 80;
        private int ageTicks;
        private int emitStopTick = -1;
        private bool initialized;

        private readonly List<StreamButterfly> butterflies = new List<StreamButterfly>(MaxStreamButterflies);
        private MaterialPropertyBlock ribbonProps;

        public void Init(Vector3 origin, Vector3 direction, float length, float halfWidth, int emitTicks)
        {
            startPos = origin.Yto0();
            Vector3 d = direction.Yto0();
            if (d.sqrMagnitude < 0.0001f)
            {
                d = Vector3.right;
            }
            streamDir = d.normalized;
            streamRight = new Vector3(-streamDir.z, 0f, streamDir.x);

            streamLength = Mathf.Clamp(length, 2.5f, 24f);
            streamHalfWidth = Mathf.Clamp(halfWidth, 0.8f, 3.0f);
            emitDurationTicks = Mathf.Max(20, emitTicks);
            ageTicks = 0;
            emitStopTick = -1;
            butterflies.Clear();
            initialized = true;

            // 开棺瞬间先放出一批紧密错落的先锋蝶群，立刻勾勒出一条直线蝶潮轮廓
            for (int i = 0; i < 18; i++)
            {
                float initialAlong = Rand.Range(0f, Mathf.Min(2.4f, streamLength * 0.28f));
                SpawnInternalButterfly(initialAlong, initialBurst: true);
            }
        }

        public void StopEmitting()
        {
            if (emitStopTick < 0)
            {
                emitStopTick = ageTicks;
            }
        }

        private bool IsEmitting => emitStopTick < 0 && ageTicks < emitDurationTicks;

        private void SpawnInternalButterfly(float initialAlong = 0f, bool initialBurst = false)
        {
            if (butterflies.Count >= MaxStreamButterflies)
            {
                return;
            }

            // 使用三角分布让中心线更密集、边缘略轻盈，形成鲜明的“一条线”视觉聚焦
            float u = (Rand.Value + Rand.Value - 1f);
            float lateralLimit = streamHalfWidth * 0.62f;
            float lateral = u * lateralLimit;

            // 前进速度保证 34~50 tick 内笔直贯穿整条直线，绝不在棺口停滞
            float baseSpeed = Mathf.Max(0.24f, streamLength / 42f);
            float speed = baseSpeed * Rand.Range(0.84f, 1.24f);
            if (initialBurst)
            {
                speed *= 1.12f;
            }

            StreamButterfly b = new StreamButterfly
            {
                along = initialAlong,
                maxAlong = streamLength * Rand.Range(0.88f, 1.04f),
                lateralBase = lateral,
                lateralAmp = Rand.Range(0.08f, 0.24f),
                lateralFreq = Rand.Range(0.20f, 0.34f),
                speedPerTick = speed,
                scale = Rand.Range(0.56f, 0.92f),
                phaseSeed = Rand.Range(0f, Mathf.PI * 2f),
                ageTicks = Rand.Range(0, 6),
                flapDivisor = Rand.Bool ? 2 : 3,
                isBlack = Rand.Value < 0.32f,
                altOffset = Rand.Range(0.025f, 0.075f)
            };
            butterflies.Add(b);
        }

        protected override void Tick()
        {
            if (!initialized || Map == null)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (IsEmitting)
            {
                // 每 tick 持续喷射 1~2 只，使整条直线内常驻 50~70 只高频振翅的黑白蝴蝶
                int emitCount = (ageTicks % 2 == 0) ? 2 : 1;
                for (int i = 0; i < emitCount; i++)
                {
                    SpawnInternalButterfly(Rand.Range(-0.15f, 0.35f));
                }

                // 定期在直线中远端补一小簇绽放微光，强调蝶潮冲击感
                if (ageTicks > 14 && ageTicks % 24 == 0 && streamLength >= 4f)
                {
                    float dist = Rand.Range(streamLength * 0.45f, streamLength * 0.92f);
                    Vector3 bloomPos = startPos + streamDir * dist + streamRight * Rand.Range(-0.45f, 0.45f);
                    FuneralVfxUtility.SpawnTargetButterflyBloom(Map, bloomPos, isBlack: Rand.Value < 0.38f, scale: 0.72f, flutterCount: 0);
                }
            }
            else if (emitStopTick < 0)
            {
                emitStopTick = emitDurationTicks;
            }

            for (int i = butterflies.Count - 1; i >= 0; i--)
            {
                StreamButterfly b = butterflies[i];
                b.ageTicks++;
                b.along += b.speedPerTick;
                if (b.along >= b.maxAlong)
                {
                    butterflies.RemoveAt(i);
                }
                else
                {
                    butterflies[i] = b;
                }
            }

            int ticksSinceStop = emitStopTick < 0 ? 0 : (ageTicks - emitStopTick);
            if (!IsEmitting && butterflies.Count == 0 && ticksSinceStop >= 26)
            {
                Destroy();
            }
            else if (ageTicks > emitDurationTicks + 95)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float baseAlt = AltitudeLayer.MoteOverhead.AltitudeFor();
            float ageSecs = ageTicks / 60f;

            // 1. 底层 GLSL 450 直线哀悼气流薄纱带（先快速推进至全长，合棺后由棺口向远端自然收尾散去）
            if (FuneralVfxUtility.StreamRibbonMat != null)
            {
                float headProgress = Mathf.Clamp01(ageTicks / 20f);
                float tailProgress = emitStopTick < 0
                    ? 0f
                    : Mathf.Clamp01((ageTicks - emitStopTick) / 34f);
                float ribbonAlpha = emitStopTick < 0
                    ? Mathf.Clamp01(ageTicks / 8f)
                    : Mathf.Clamp01(1f - (ageTicks - emitStopTick) / 38f);

                if (ribbonAlpha > 0.01f && tailProgress < 0.99f)
                {
                    ribbonProps ??= new MaterialPropertyBlock();
                    ribbonProps.SetColor(FuneralVfxUtility.PropColor, new Color(0.93f, 0.95f, 1.0f, 0.85f));
                    ribbonProps.SetColor(FuneralVfxUtility.PropDarkColor, new Color(0.04f, 0.04f, 0.07f, 0.72f));
                    ribbonProps.SetFloat(FuneralVfxUtility.PropHeadProgress, headProgress);
                    ribbonProps.SetFloat(FuneralVfxUtility.PropTailProgress, tailProgress);
                    ribbonProps.SetFloat(FuneralVfxUtility.PropAgeSecs, ageSecs);
                    ribbonProps.SetFloat(FuneralVfxUtility.PropAlpha, ribbonAlpha);

                    Vector3 mid = startPos + streamDir * (streamLength * 0.5f);
                    Quaternion ribbonRot = Quaternion.LookRotation(streamDir, Vector3.up);
                    Matrix4x4 ribbonMatrix = Matrix4x4.TRS(
                        new Vector3(mid.x, baseAlt + 0.005f, mid.z),
                        ribbonRot,
                        new Vector3(streamHalfWidth * 1.65f, 1f, streamLength));
                    Graphics.DrawMesh(MeshPool.plane10, ribbonMatrix, FuneralVfxUtility.StreamRibbonMat, 0, null, 0, ribbonProps);
                }
            }

            // 2. 上层密集直线飞驰的 3 帧振翅黑白蝴蝶群
            Material[] whiteFrames = FuneralVfxUtility.FlutterWhiteMats;
            Material[] blackFrames = FuneralVfxUtility.FlutterBlackMats;
            if (whiteFrames == null || whiteFrames.Length < 3 || blackFrames == null || blackFrames.Length < 3)
            {
                return;
            }

            FuneralVfxUtility.ComputeButterflyOrientation(streamDir, out Mesh baseMesh, out float baseAngleDeg);
            bool flipSign = streamDir.x < 0f;

            for (int i = 0; i < butterflies.Count; i++)
            {
                StreamButterfly b = butterflies[i];
                float t = Mathf.Clamp01(b.along / Mathf.Max(0.5f, b.maxAlong));

                // 离开棺口平滑淡入、抵达远端平滑消散
                float alpha = t < 0.09f
                    ? Mathf.Lerp(0.15f, 1f, t / 0.09f)
                    : (t > 0.78f ? Mathf.Lerp(1f, 0f, (t - 0.78f) / 0.22f) : 1f);
                if (alpha <= 0.02f)
                {
                    continue;
                }

                // 0 -> 1 -> 2 -> 1 振翅循环（每只独立初相，群蝶交错扑翼）
                int cycle = ((b.ageTicks + (int)(b.phaseSeed * 5f)) / b.flapDivisor) % 4;
                int frameIdx = cycle == 3 ? 1 : cycle;
                Material mat = b.isBlack ? blackFrames[frameIdx] : whiteFrames[frameIdx];
                if (mat == null)
                {
                    continue;
                }

                // 沿直线行进并伴随轻柔横向正弦起伏
                float waveOffset = Mathf.Sin(b.ageTicks * b.lateralFreq + b.phaseSeed) * b.lateralAmp;
                float waveSlope = Mathf.Cos(b.ageTicks * b.lateralFreq + b.phaseSeed) * b.lateralAmp * b.lateralFreq;
                Vector3 worldPos = startPos + streamDir * b.along + streamRight * (b.lateralBase + waveOffset);
                worldPos.y = baseAlt + b.altOffset;

                float pitchJitter = Mathf.Clamp(waveSlope * 90f, -14f, 14f) * (flipSign ? -1f : 1f);
                float size = b.scale * Mathf.Lerp(0.88f, 1.12f, t);

                Matrix4x4 matrix = Matrix4x4.TRS(
                    worldPos,
                    Quaternion.AngleAxis(baseAngleDeg + pitchJitter, Vector3.up),
                    new Vector3(size, 1f, size));
                Graphics.DrawMesh(baseMesh, matrix, mat, 0, null, 0, FuneralVfxUtility.GetAlphaPropBlock(alpha));
            }
        }
    }
}
