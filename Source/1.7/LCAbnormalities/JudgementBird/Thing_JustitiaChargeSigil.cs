using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>
    /// 正义裁决者蓄力阶段（0.85s）悬停于持握者头顶的发光黄金天平印记与眼部苍白裁决微光特效。
    /// </summary>
    public class Thing_JustitiaChargeSigil : Thing
    {
        private Pawn caster;
        private Verb warmupVerb;
        private int ageTicks;
        private int totalTicks = 54;
        private bool initialized;

        private MaterialPropertyBlock scaleProps;
        private MaterialPropertyBlock glintProps;

        public void Initialize(Pawn casterPawn, Verb requiredWarmupVerb, int warmupTicks)
        {
            caster = casterPawn;
            warmupVerb = requiredWarmupVerb;
            totalTicks = Mathf.Max(12, warmupTicks);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned)
            {
                Destroy();
                return;
            }

            if (warmupVerb != null)
            {
                if (!(caster.stances?.curStance is Stance_Warmup sw) || sw.verb != warmupVerb)
                {
                    Destroy();
                    return;
                }
            }

            Position = caster.Position.ClampInsideMap(Map);
            if (ageTicks % 14 == 0 && Map != null)
            {
                JudgementBirdVfxUtility.SpawnBandageWisp(
                    Map,
                    caster.DrawPos.Yto0() + new Vector3(Rand.Range(-0.55f, 0.55f), 0f, Rand.Range(-0.1f, 0.6f)),
                    new Vector3(Rand.Range(-0.015f, 0.015f), 0f, Rand.Range(0.016f, 0.032f)),
                    Rand.Range(0.42f, 0.68f),
                    Rand.Range(32, 48));
            }

            if (++ageTicks >= totalTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || caster == null || !caster.Spawned)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, totalTicks));
            float alpha = Mathf.Clamp01(ageTicks / 10f);
            if (alpha <= 0.01f)
            {
                return;
            }

            Vector3 anchor = caster.DrawPos.Yto0();
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;
            float ageSecs = ageTicks / 60f;

            // 1. Golden glowing Unbalanced Scale hovering overhead
            if (JudgementBirdMaterials.ScaleGlowMat != null)
            {
                float tilt = Mathf.Lerp(-8f, 18f, Mathf.SmoothStep(0f, 1f, prog));
                float sz = Mathf.Lerp(1.15f, 1.55f, prog);
                scaleProps ??= new MaterialPropertyBlock();
                scaleProps.SetColor(JudgementBirdMaterials.PropColor, new Color(1.0f, 0.91f, 0.54f, 1.0f));
                scaleProps.SetColor(JudgementBirdMaterials.PropPaleColor, new Color(0.66f, 0.96f, 1.0f, 1.0f));
                scaleProps.SetFloat(JudgementBirdMaterials.PropProgress, prog);
                scaleProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageSecs);
                scaleProps.SetFloat(JudgementBirdMaterials.PropAlpha, alpha * 0.94f);
                scaleProps.SetFloat(JudgementBirdMaterials.PropPulse, 1.25f + 0.45f * prog);

                Matrix4x4 smat = Matrix4x4.TRS(
                    new Vector3(anchor.x, alt, anchor.z + 1.05f),
                    Quaternion.AngleAxis(tilt, Vector3.up),
                    new Vector3(sz, 1f, sz));
                Graphics.DrawMesh(MeshPool.plane10, smat, JudgementBirdMaterials.ScaleGlowMat, 0, null, 0, scaleProps);
            }

            // 2. Sharp horizontal Pale eye-glint flare across the wielder's brow
            if (JudgementBirdMaterials.JustitiaSlashMat != null && prog > 0.25f)
            {
                float glintProg = (prog - 0.25f) / 0.75f;
                glintProps ??= new MaterialPropertyBlock();
                glintProps.SetColor(JudgementBirdMaterials.PropColor, new Color(0.65f, 0.96f, 1.0f, 1.0f));
                glintProps.SetColor(JudgementBirdMaterials.PropCoreColor, Color.white);
                glintProps.SetColor(JudgementBirdMaterials.PropEdgeColor, new Color(1.0f, 0.90f, 0.56f, 1.0f));
                glintProps.SetFloat(JudgementBirdMaterials.PropProgress, Mathf.Lerp(0.20f, 0.72f, glintProg));
                glintProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageSecs);
                glintProps.SetFloat(JudgementBirdMaterials.PropAlpha, alpha * 0.85f);
                glintProps.SetFloat(JudgementBirdMaterials.PropArcSpan, 1.55f);

                Matrix4x4 gmat = Matrix4x4.TRS(
                    new Vector3(anchor.x, alt + 0.02f, anchor.z + 0.34f),
                    Quaternion.identity,
                    new Vector3(0.95f, 1f, 0.42f));
                Graphics.DrawMesh(MeshPool.plane10, gmat, JudgementBirdMaterials.JustitiaSlashMat, 0, null, 0, glintProps);
            }
        }
    }
}
