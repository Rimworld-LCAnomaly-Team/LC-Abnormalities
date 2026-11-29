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
    /// <summary>3 帧振翅飞散的小型黑白亡蝶（使用解包 ButterflyEffect 三帧贴图）。</summary>
    public class SolemnLamentButterflyFlutter : Thing
    {
        private Vector3 exactPos;
        private Vector3 velocity;
        private bool isBlack;
        private float baseScale = 0.4f;
        private int ageTicks;
        private int lifetimeTicks = 34;
        private float phaseSeed;

        public void Init(Vector3 pos, Vector3 vel, bool black, float scale, int life)
        {
            exactPos = pos;
            velocity = vel;
            isBlack = black;
            baseScale = scale;
            lifetimeTicks = Mathf.Max(10, life);
            ageTicks = 0;
            phaseSeed = Rand.Range(0f, 6.28f);
        }

        protected override void Tick()
        {
            ageTicks++;
            exactPos += velocity;
            // 轻微正弦飘摇感，模拟蝴蝶振翅飞舞
            float wave = Mathf.Sin(ageTicks * 0.35f + phaseSeed) * 0.014f;
            exactPos.z += wave;
            velocity *= 0.965f;

            if (Map != null)
            {
                IntVec3 cell = exactPos.ToIntVec3();
                if (cell.InBounds(Map) && cell != Position)
                {
                    Position = cell;
                }
            }

            if (ageTicks >= lifetimeTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            float progress = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, lifetimeTicks));
            Material[] frames = isBlack ? FuneralVfxUtility.FlutterBlackMats : FuneralVfxUtility.FlutterWhiteMats;
            if (frames == null || frames.Length < 3)
            {
                return;
            }

            // 0 -> 1 -> 2 -> 1 循环振翅
            int cycle = (ageTicks / 3) % 4;
            int frameIdx = cycle == 3 ? 1 : cycle;
            Material mat = frames[frameIdx];
            if (mat == null)
            {
                return;
            }

            float alpha = progress < 0.15f
                ? progress / 0.15f
                : (progress > 0.65f ? Mathf.Lerp(1f, 0f, (progress - 0.65f) / 0.35f) : 1f);

            float size = baseScale * Mathf.Lerp(0.85f, 1.15f, progress);
            Vector3 pos = exactPos;
            pos.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;

            FuneralVfxUtility.ComputeButterflyOrientation(velocity, out Mesh mesh, out float angleDeg);

            Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.AngleAxis(angleDeg, Vector3.up), new Vector3(size, 1f, size));
            Graphics.DrawMesh(mesh, matrix, mat, 0, null, 0, FuneralVfxUtility.GetAlphaPropBlock(alpha));
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref exactPos, "slFlutPos");
            Scribe_Values.Look(ref velocity, "slFlutVel");
            Scribe_Values.Look(ref isBlack, "slFlutBlack");
            Scribe_Values.Look(ref baseScale, "slFlutScale", 0.4f);
            Scribe_Values.Look(ref ageTicks, "slFlutAge", 0);
            Scribe_Values.Look(ref lifetimeTicks, "slFlutLife", 34);
            Scribe_Values.Look(ref phaseSeed, "slFlutSeed", 0f);
        }
    }
}
