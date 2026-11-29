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
    /// 圣宣 / 亡蝶葬仪目标点 3 帧蝴蝶绽放特效（合翼 -> 展翼 -> 柔光盛放消散）。
    /// 使用解包 ButterflyAttackEffect 三帧贴图与预分配 MaterialPropertyBlock 实现无 GC 透明淡出。
    /// </summary>
    public class SolemnLamentButterflyBloom : Thing
    {
        private Vector3 exactPos;
        private bool isBlack;
        private float baseScale = 1.0f;
        private float angleDeg;
        private int ageTicks;
        private int lifetimeTicks = 22;

        public void Init(Vector3 pos, bool black, float scale, float angle)
        {
            exactPos = pos;
            isBlack = black;
            baseScale = scale;
            angleDeg = angle;
            ageTicks = 0;
            lifetimeTicks = 22;
        }

        protected override void Tick()
        {
            ageTicks++;
            if (ageTicks >= lifetimeTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            float progress = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, lifetimeTicks));
            Material[] frames = isBlack ? FuneralVfxUtility.BloomBlackMats : FuneralVfxUtility.BloomWhiteMats;
            if (frames == null || frames.Length < 3)
            {
                return;
            }

            // 帧 0（收拢竖翼 0..0.22）-> 帧 1（清晰展翼 0.22..0.58）-> 帧 2（盛放柔光消散 0.58..1.0）
            int frameIdx = progress < 0.22f ? 0 : (progress < 0.58f ? 1 : 2);
            Material mat = frames[frameIdx];
            if (mat == null)
            {
                return;
            }

            float scaleCurve = frameIdx == 0
                ? Mathf.Lerp(0.70f, 1.02f, progress / 0.22f)
                : (frameIdx == 1
                    ? Mathf.Lerp(1.02f, 1.24f, (progress - 0.22f) / 0.36f)
                    : Mathf.Lerp(1.24f, 1.50f, (progress - 0.58f) / 0.42f));

            float alpha = progress < 0.12f
                ? Mathf.Lerp(0.45f, 1f, progress / 0.12f)
                : (progress < 0.55f ? 1f : Mathf.Lerp(1f, 0f, (progress - 0.55f) / 0.45f));

            float finalScale = baseScale * 1.15f * scaleCurve;
            Vector3 pos = exactPos;
            pos.y = AltitudeLayer.MoteOverhead.AltitudeFor() + (isBlack ? 0.015f : 0.025f);
            pos.z += progress * 0.14f;

            Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.AngleAxis(angleDeg, Vector3.up), new Vector3(finalScale, 1f, finalScale));
            Graphics.DrawMesh(MeshPool.plane10, matrix, mat, 0, null, 0, FuneralVfxUtility.GetAlphaPropBlock(alpha));
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref exactPos, "slBloomPos");
            Scribe_Values.Look(ref isBlack, "slBloomBlack");
            Scribe_Values.Look(ref baseScale, "slBloomScale", 1f);
            Scribe_Values.Look(ref angleDeg, "slBloomAngle", 0f);
            Scribe_Values.Look(ref ageTicks, "slBloomAge", 0);
            Scribe_Values.Look(ref lifetimeTicks, "slBloomLife", 22);
        }
    }
}
