using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>
    /// 正义裁决者（Justitia）多段连斩演出驱动器（还原脑叶解包 LongBirdWeapon Attack_JudeSword_01 5连斩 / Attack_JudgeSword_02 扩展裁决连斩）：
    /// 按错落节奏释放多道苍白月牙刀光、音效与黄金天平裁决闪影。
    /// </summary>
    public class Thing_JustitiaComboRunner : Thing
    {
        private Vector3 targetPos;
        private float baseAngleDeg;
        private bool extendedCombo;
        private int ageTicks;
        private int totalTicks = 24;
        private int nextStepIndex;
        private bool initialized;

        private MaterialPropertyBlock scaleProps;

        // Tick timings matching Attack_JudeSword_01 (5 rapid hits) vs Attack_JudgeSword_02 (heavy triple + 5 rapid flurry)
        private static readonly int[] StandardTicks = { 0, 4, 8, 12, 16 };
        private static readonly int[] ExtendedTicks = { 0, 6, 12, 18, 21, 24, 27, 30 };

        public void Initialize(Vector3 worldPos, float attackYawDeg, bool isExtendedVerdict)
        {
            targetPos = worldPos.Yto0();
            baseAngleDeg = attackYawDeg;
            extendedCombo = isExtendedVerdict;
            ageTicks = 0;
            nextStepIndex = 0;
            totalTicks = isExtendedVerdict ? 42 : 24;
            initialized = true;
            TriggerPendingSteps();
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;
            TriggerPendingSteps();

            if (ageTicks >= totalTicks)
            {
                Destroy();
            }
        }

        private void TriggerPendingSteps()
        {
            if (Map == null)
            {
                return;
            }

            int[] schedule = extendedCombo ? ExtendedTicks : StandardTicks;
            while (nextStepIndex < schedule.Length && ageTicks >= schedule[nextStepIndex])
            {
                int idx = nextStepIndex++;
                bool isHeavy = extendedCombo && idx < 3;
                float angleJitter = isHeavy
                    ? (idx - 1) * 48f + Rand.Range(-10f, 10f)
                    : Rand.Range(-165f, 165f);
                Vector3 posJitter = new Vector3(Rand.Range(-0.24f, 0.24f), 0f, Rand.Range(-0.24f, 0.24f));
                float slashScale = isHeavy ? Rand.Range(2.15f, 2.55f) : Rand.Range(1.35f, 1.85f);
                float span = isHeavy ? 2.85f : 2.35f;
                int life = isHeavy ? 18 : 13;

                JudgementBirdVfxUtility.SpawnPaleSlash(
                    Map,
                    targetPos + posJitter,
                    baseAngleDeg + angleJitter,
                    slashScale,
                    flipSweep: (idx % 2) == 1,
                    isGoldenVerdict: extendedCombo && (isHeavy || idx == schedule.Length - 1),
                    lifeTicks: life,
                    spanRad: span);

                // Play authentic Lobotomy Corp Justitia blade SFX on key beats
                if (idx == 0)
                {
                    SoundDef s = extendedCombo
                        ? (JudgementBirdDefOf.LC_Justitia_Slash4 ?? JudgementBirdDefOf.LC_Justitia_Slash1)
                        : JudgementBirdDefOf.LC_Justitia_Slash1;
                    LCAbnormalitiesHelper.PlaySoundAt(s, this);
                }
                else if (idx == 2)
                {
                    LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_Justitia_Slash2, this);
                }
                else if (extendedCombo && idx == 4)
                {
                    LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_Justitia_Slash3 ?? JudgementBirdDefOf.LC_Justitia_Slash1, this);
                }

                if (extendedCombo && (idx == 0 || idx == 3))
                {
                    JudgementBirdVfxUtility.SpawnBandageWisp(
                        Map,
                        targetPos + posJitter,
                        new Vector3(Rand.Range(-0.025f, 0.025f), 0f, Rand.Range(0.02f, 0.045f)),
                        Rand.Range(0.45f, 0.70f),
                        Rand.Range(28, 44));
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            // During the 40% extended Judgement Verdict combo, manifest a crisp golden Unbalanced Scale flash above the judged foe!
            if (!initialized || !extendedCombo || JudgementBirdMaterials.ScaleGlowMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, totalTicks));
            float fadeIn = Mathf.Clamp01(t / 0.14f);
            float fadeOut = t > 0.55f ? Mathf.Clamp01(1f - (t - 0.55f) / 0.45f) : 1f;
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            float tilt = Mathf.Lerp(-12f, 20f, Mathf.SmoothStep(0f, 1f, t));
            float sz = Mathf.Lerp(1.15f, 1.65f, 1f - Mathf.Pow(1f - t, 2f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.07f;

            scaleProps ??= new MaterialPropertyBlock();
            scaleProps.SetColor(JudgementBirdMaterials.PropColor, new Color(1.0f, 0.92f, 0.56f, 1.0f));
            scaleProps.SetColor(JudgementBirdMaterials.PropPaleColor, new Color(0.70f, 0.96f, 1.0f, 1.0f));
            scaleProps.SetFloat(JudgementBirdMaterials.PropProgress, t);
            scaleProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageTicks / 60f);
            scaleProps.SetFloat(JudgementBirdMaterials.PropAlpha, alpha * 0.92f);
            scaleProps.SetFloat(JudgementBirdMaterials.PropPulse, 1.45f);

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(targetPos.x, alt, targetPos.z + 0.95f),
                Quaternion.AngleAxis(tilt, Vector3.up),
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, JudgementBirdMaterials.ScaleGlowMat, 0, null, 0, scaleProps);
        }
    }
}
