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
    /// <summary>亡蝶葬仪与圣宣 E.G.O. 共用的蝴蝶绽放、群蝶飞散及棺材入葬材质缓存与特效工具。</summary>
    [StaticConstructorOnStartup]
    public static class FuneralVfxUtility
    {
        public static readonly Material[] BloomWhiteMats;
        public static readonly Material[] BloomBlackMats;
        public static readonly Material[] FlutterWhiteMats;
        public static readonly Material[] FlutterBlackMats;

        public static readonly Material StreamRibbonMat;
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropDarkColor = Shader.PropertyToID("_DarkColor");
        public static readonly int PropHeadProgress = Shader.PropertyToID("_HeadProgress");
        public static readonly int PropTailProgress = Shader.PropertyToID("_TailProgress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");

        public static readonly Material DeadCoffinBackMat;
        public static readonly Material DeadCoffinFrontMat;
        public static readonly Material DeadCoffinLidMat;
        public static readonly Material DeadBodyMat;

        private const int AlphaBucketCount = 24;
        private static readonly MaterialPropertyBlock[] AlphaPropBlocks;

        private static readonly Dictionary<int, bool> LauncherBlackToggle = new Dictionary<int, bool>();

        static FuneralVfxUtility()
        {
            BloomWhiteMats = new[]
            {
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyBloom_White_0", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyBloom_White_1", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyBloom_White_2", ShaderDatabase.Transparent),
            };
            BloomBlackMats = new[]
            {
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyBloom_Black_0", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyBloom_Black_1", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyBloom_Black_2", ShaderDatabase.Transparent),
            };
            FlutterWhiteMats = new[]
            {
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyFlutter_White_0", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyFlutter_White_1", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyFlutter_White_2", ShaderDatabase.Transparent),
            };
            FlutterBlackMats = new[]
            {
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyFlutter_Black_0", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyFlutter_Black_1", ShaderDatabase.Transparent),
                MaterialPool.MatFrom("Effects/FuneralOfDeadButterflies/ButterflyFlutter_Black_2", ShaderDatabase.Transparent),
            };

            Shader streamShader = ShaderDatabase.LoadShader("Map/LC_FuneralButterflyStream") ?? ShaderDatabase.Transparent;
            StreamRibbonMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = streamShader,
                color = new Color(0.92f, 0.94f, 0.98f, 0.85f)
            });

            DeadCoffinBackMat = MaterialPool.MatFrom("Things/Pawn/FuneralOfDeadButterflies/Parts/Dead_CoffinBack", ShaderDatabase.Transparent);
            DeadCoffinFrontMat = MaterialPool.MatFrom("Things/Pawn/FuneralOfDeadButterflies/Parts/Dead_CoffinFront", ShaderDatabase.Transparent);
            DeadCoffinLidMat = MaterialPool.MatFrom("Things/Pawn/FuneralOfDeadButterflies/Parts/Dead_CoffinLid", ShaderDatabase.Transparent);
            DeadBodyMat = MaterialPool.MatFrom("Things/Pawn/FuneralOfDeadButterflies/Parts/Dead_Body", ShaderDatabase.Transparent);

            AlphaPropBlocks = new MaterialPropertyBlock[AlphaBucketCount];
            for (int i = 0; i < AlphaBucketCount; i++)
            {
                float a = i / (float)(AlphaBucketCount - 1);
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                block.SetColor(ShaderPropertyIDs.Color, new Color(1f, 1f, 1f, a));
                AlphaPropBlocks[i] = block;
            }
        }

        /// <summary>按量化透明度返回预分配的只读 MaterialPropertyBlock，避免多实例同帧绘制相互覆写。</summary>
        public static MaterialPropertyBlock GetAlphaPropBlock(float alpha)
        {
            int idx = Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(alpha) * (AlphaBucketCount - 1)), 0, AlphaBucketCount - 1);
            return AlphaPropBlocks[idx];
        }

        /// <summary>根据水平飞行方向计算蝴蝶贴图（原图触角朝右）对应的网格与 Y 轴旋转角，确保任意 360° 方向均头朝前且翅膀朝上。</summary>
        public static void ComputeButterflyOrientation(Vector3 moveDir, out Mesh mesh, out float angleDeg)
        {
            Vector3 d = moveDir.Yto0();
            if (d.sqrMagnitude < 0.0001f)
            {
                mesh = MeshPool.plane10;
                angleDeg = 0f;
                return;
            }

            d.Normalize();
            if (d.x >= 0f)
            {
                mesh = MeshPool.plane10;
                angleDeg = Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg;
            }
            else
            {
                mesh = MeshPool.plane10Flip;
                angleDeg = Mathf.Atan2(d.z, -d.x) * Mathf.Rad2Deg;
            }
        }

        /// <summary>按发射者交替返回黑白双枪属性，实现圣宣白/黑双蝶交替绽放。</summary>
        public static bool NextShotIsBlack(Thing launcher)
        {
            if (launcher == null)
            {
                return Rand.Bool;
            }

            if (LauncherBlackToggle.Count > 256)
            {
                LauncherBlackToggle.Clear();
            }

            int id = launcher.thingIDNumber;
            bool next = !LauncherBlackToggle.TryGetValue(id, out bool prev) ? false : !prev;
            LauncherBlackToggle[id] = next;
            return next;
        }

        /// <summary>在目标点生成原版脑叶公司风格的 3 帧蝴蝶绽放特效，并伴随数只飞散小蝶。</summary>
        public static void SpawnTargetButterflyBloom(Map map, Vector3 worldPos, bool isBlack, float scale = 1.0f, int flutterCount = 2)
        {
            if (map == null || FuneralDefOf.LC_SolemnLamentButterflyBloom == null)
            {
                return;
            }

            IntVec3 cell = worldPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            Vector3 jitter = new Vector3(Rand.Range(-0.16f, 0.16f), 0f, Rand.Range(-0.14f, 0.18f));
            if (GenSpawn.Spawn(FuneralDefOf.LC_SolemnLamentButterflyBloom, cell, map) is SolemnLamentButterflyBloom bloom)
            {
                bloom.Init(worldPos + jitter, isBlack, scale * Rand.Range(0.92f, 1.12f), Rand.Range(-20f, 20f));
            }

            if (FuneralDefOf.LC_SolemnLamentButterflyFlutter != null && flutterCount > 0)
            {
                for (int i = 0; i < flutterCount; i++)
                {
                    float ang = Rand.Range(0f, Mathf.PI * 2f);
                    float spd = Rand.Range(0.022f, 0.052f);
                    Vector3 vel = new Vector3(Mathf.Cos(ang) * spd, 0f, Mathf.Sin(ang) * spd + 0.015f);
                    bool flutterBlack = i == 0 ? isBlack : (Rand.Value < 0.45f ? !isBlack : isBlack);
                    SpawnFlutterButterfly(map, worldPos + jitter * 0.5f, vel, flutterBlack, Rand.Range(0.32f, 0.48f), Rand.Range(26, 40));
                }
            }
        }

        /// <summary>在枪口位置生成一缕短暂黑白蝶影，替代原版火药枪口火光。</summary>
        public static void SpawnMuzzleFlutter(Map map, Vector3 origin, Vector3 direction, bool isBlack)
        {
            if (map == null || FuneralDefOf.LC_SolemnLamentButterflyFlutter == null)
            {
                return;
            }

            Vector3 dir = direction.Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            Vector3 spawnPos = origin + dir * 0.42f;
            Vector3 vel = dir * Rand.Range(0.03f, 0.055f) + new Vector3(Rand.Range(-0.012f, 0.012f), 0f, Rand.Range(0.005f, 0.020f));
            SpawnFlutterButterfly(map, spawnPos, vel, isBlack, Rand.Range(0.28f, 0.38f), Rand.Range(14, 22));
        }

        /// <summary>开棺爆发期间释放沿直线席卷前方的密集黑白蝴蝶洪流（底带哀悼气流 + 高密度振翅亡蝶群）。</summary>
        public static SolemnLamentButterflyStream SpawnCoffinButterflyStream(
            Map map,
            Vector3 startPos,
            Vector3 direction,
            float length = 13f,
            float halfWidth = 1.65f,
            int emitDurationTicks = 80)
        {
            if (map == null || FuneralDefOf.LC_SolemnLamentButterflyStream == null)
            {
                return null;
            }

            IntVec3 cell = startPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return null;
            }

            if (GenSpawn.Spawn(FuneralDefOf.LC_SolemnLamentButterflyStream, cell, map) is SolemnLamentButterflyStream stream)
            {
                stream.Init(startPos, direction, length, halfWidth, emitDurationTicks);
                return stream;
            }

            return null;
        }

        /// <summary>开棺爆发 / 死亡入棺期间释放向四周飞舞的零散亡蝶群。</summary>
        public static void SpawnCoffinSwarmWave(Map map, Vector3 origin, bool facingLeft, int count = 5)
        {
            if (map == null || FuneralDefOf.LC_SolemnLamentButterflyFlutter == null)
            {
                return;
            }

            float baseDirX = facingLeft ? -1f : 1f;
            for (int i = 0; i < count; i++)
            {
                float spreadAng = Rand.Range(-1.15f, 1.15f);
                float spd = Rand.Range(0.06f, 0.12f);
                Vector3 vel = new Vector3(Mathf.Cos(spreadAng) * baseDirX * spd, 0f, Mathf.Sin(spreadAng) * spd + 0.012f);
                Vector3 start = origin + new Vector3(baseDirX * Rand.Range(0.15f, 0.45f), 0f, Rand.Range(-0.25f, 0.35f));
                bool isBlack = Rand.Value < 0.30f;
                SpawnFlutterButterfly(map, start, vel, isBlack, Rand.Range(0.45f, 0.68f), Rand.Range(36, 56));
            }
        }

        public static void SpawnFlutterButterfly(Map map, Vector3 worldPos, Vector3 velocityPerTick, bool isBlack, float scale, int lifetimeTicks)
        {
            if (map == null || FuneralDefOf.LC_SolemnLamentButterflyFlutter == null)
            {
                return;
            }

            IntVec3 cell = worldPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(FuneralDefOf.LC_SolemnLamentButterflyFlutter, cell, map) is SolemnLamentButterflyFlutter fx)
            {
                fx.Init(worldPos, velocityPerTick, isBlack, scale, lifetimeTicks);
            }
        }
    }
}
