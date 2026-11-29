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
    /// 审判鸟蓄力审判领域与发光不公天平印记（参考脑叶解包 Unbalanced_Scale + ScaleEffect）：
    /// 地面铺开 8.5 格苍白蓝伤审判法阵并随读条向边界收束，头顶浮现摇曳倾斜的发光黄金天平与飘散白绷带。
    /// </summary>
    public class Thing_JudgementCastAura : Thing
    {
        private Pawn caster;
        private Vector3 anchorPos;
        private float radius = 8.5f;
        private int totalCastTicks = 275;
        private int ageTicks;
        private bool finished;
        private int fadeOutTicks;
        private const int FadeDuration = 18;
        private bool initialized;

        private MaterialPropertyBlock fieldProps;
        private MaterialPropertyBlock scaleProps;

        public void Initialize(Pawn casterPawn, float judgeRadius, int castDurationTicks)
        {
            caster = casterPawn;
            anchorPos = casterPawn != null ? casterPawn.DrawPos.Yto0() : Position.ToVector3Shifted().Yto0();
            radius = Mathf.Max(2f, judgeRadius);
            totalCastTicks = Mathf.Max(30, castDurationTicks);
            ageTicks = 0;
            finished = false;
            fadeOutTicks = 0;
            initialized = true;
        }

        public void NotifyVerdictTriggered()
        {
            finished = true;
            fadeOutTicks = 0;
        }

        public void CancelEarly()
        {
            finished = true;
            fadeOutTicks = FadeDuration / 2;
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (!finished)
            {
                if (caster == null || caster.Dead || caster.Destroyed || !caster.Spawned)
                {
                    finished = true;
                }
                else
                {
                    CompJudgementBird comp = caster.TryGetComp<CompJudgementBird>();
                    if (comp == null || !comp.Escaped || !comp.IsJudging)
                    {
                        finished = true;
                    }
                    else
                    {
                        anchorPos = caster.DrawPos.Yto0();
                        // Periodically spawn drifting white bandages around Judgement Bird while weighing souls
                        if (ageTicks % 20 == 0 && Map != null)
                        {
                            JudgementBirdVfxUtility.SpawnBandageWisp(
                                Map,
                                anchorPos + new Vector3(Rand.Range(-1.1f, 1.1f), 0f, Rand.Range(-0.2f, 1.2f)),
                                new Vector3(Rand.Range(-0.014f, 0.014f), 0f, Rand.Range(0.018f, 0.036f)),
                                Rand.Range(0.55f, 0.85f),
                                Rand.Range(42, 68));
                        }
                    }
                }

                if (ageTicks > totalCastTicks + 40)
                {
                    finished = true;
                }
            }
            else
            {
                fadeOutTicks++;
                if (fadeOutTicks >= FadeDuration)
                {
                    Destroy();
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float progress = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, totalCastTicks));
            float openAlpha = Mathf.Clamp01(ageTicks / 24f);
            float closeAlpha = finished ? Mathf.Clamp01(1f - fadeOutTicks / (float)FadeDuration) : 1f;
            float alpha = openAlpha * closeAlpha;
            if (alpha <= 0.01f)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float fieldAlt = AltitudeLayer.Blueprint.AltitudeFor() + 0.02f;
            float overheadAlt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            // 1. Ground Pale Soul Judgement Domain Ring (8.5-cell exact radius)
            if (JudgementBirdMaterials.PaleFieldMat != null)
            {
                fieldProps ??= new MaterialPropertyBlock();
                fieldProps.SetColor(JudgementBirdMaterials.PropColor, new Color(0.58f, 0.94f, 1.0f, 1.0f));
                fieldProps.SetColor(JudgementBirdMaterials.PropAccentColor, new Color(1.0f, 0.90f, 0.56f, 1.0f));
                fieldProps.SetFloat(JudgementBirdMaterials.PropProgress, progress);
                fieldProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageSecs);
                fieldProps.SetFloat(JudgementBirdMaterials.PropAlpha, alpha * 0.90f);
                fieldProps.SetFloat(JudgementBirdMaterials.PropMode, 0f);

                float diameter = radius * 2.08f;
                Matrix4x4 fieldMat = Matrix4x4.TRS(
                    new Vector3(anchorPos.x, fieldAlt, anchorPos.z),
                    Quaternion.identity,
                    new Vector3(diameter, 1f, diameter));
                Graphics.DrawMesh(MeshPool.plane10, fieldMat, JudgementBirdMaterials.PaleFieldMat, 0, null, 0, fieldProps);
            }

            // 2. Floating Luminous Unbalanced Scale Sigil overhead (appears prominently once BigChoo manifests)
            if (JudgementBirdMaterials.ScaleGlowMat != null)
            {
                float sigilReveal = Mathf.Clamp01((ageTicks - 20f) / 36f);
                float sigilAlpha = sigilReveal * closeAlpha;
                if (sigilAlpha > 0.01f)
                {
                    // Gentle sway early, then snaps to a steep unbalanced verdict tilt after 55% cast progress
                    float tiltDeg = progress < 0.52f
                        ? Mathf.Sin(ageSecs * 2.4f) * 8f - 6f
                        : Mathf.Lerp(-8f, 19f, Mathf.SmoothStep(0f, 1f, (progress - 0.52f) / 0.22f))
                          + Mathf.Sin(ageSecs * 9f) * 1.6f;

                    float scalePulse = 1.18f + 0.35f * Mathf.SmoothStep(0.65f, 1.0f, progress);
                    float sz = Mathf.Lerp(1.65f, 2.35f, sigilReveal) * (1f + 0.06f * Mathf.Sin(ageSecs * 4.5f));

                    scaleProps ??= new MaterialPropertyBlock();
                    scaleProps.SetColor(JudgementBirdMaterials.PropColor, new Color(1.0f, 0.91f, 0.54f, 1.0f));
                    scaleProps.SetColor(JudgementBirdMaterials.PropPaleColor, new Color(0.66f, 0.96f, 1.0f, 1.0f));
                    scaleProps.SetFloat(JudgementBirdMaterials.PropProgress, progress);
                    scaleProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageSecs);
                    scaleProps.SetFloat(JudgementBirdMaterials.PropAlpha, sigilAlpha * 0.95f);
                    scaleProps.SetFloat(JudgementBirdMaterials.PropPulse, scalePulse);

                    Vector3 sigilPos = new Vector3(
                        anchorPos.x,
                        overheadAlt,
                        anchorPos.z + 1.55f + Mathf.Sin(ageSecs * 2.1f) * 0.08f);
                    Matrix4x4 sigilMat = Matrix4x4.TRS(
                        sigilPos,
                        Quaternion.AngleAxis(tiltDeg, Vector3.up),
                        new Vector3(sz, 1f, sz));
                    Graphics.DrawMesh(MeshPool.plane10, sigilMat, JudgementBirdMaterials.ScaleGlowMat, 0, null, 0, scaleProps);
                }
            }
        }
    }
}
