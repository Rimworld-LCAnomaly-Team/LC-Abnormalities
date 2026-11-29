using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>
    /// 驱动正义裁决者「苍白裁决」第 2~10 节拍（横扫、突刺、高举黄金天平蓄势及 7 连苍白风暴）的演出实体。
    /// </summary>
    public class Thing_JustitiaVerdictRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 lastAnchorPos;
        private float sweepPaleDmg;
        private float stormTickDmg;
        private float cleaveRadius;
        private int ageTicks;
        private const int TotalTicks = 148;
        private int nextBeatIndex;
        private bool initialized;

        private MaterialPropertyBlock scaleProps;

        private static readonly int[] ScheduleTicks = { 22, 44, 68, 82, 86, 90, 94, 98, 102, 106 };

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float sweepDamage,
            float stormDamage,
            float radius)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            lastAnchorPos = initialAnchor.Yto0();
            sweepPaleDmg = sweepDamage;
            stormTickDmg = stormDamage;
            cleaveRadius = Mathf.Max(1.8f, radius);
            ageTicks = 0;
            nextBeatIndex = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != JustitiaWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            Pawn beatTarget = ResolveBeatTarget();
            if (beatTarget != null && beatTarget.Spawned)
            {
                lastAnchorPos = beatTarget.DrawPos.Yto0();
                float updatedAim = EgoWeaponAnimationUtility.ResolveAimAngle(caster, lastAnchorPos);
                EgoWeaponAnimationManager.UpdateAimAngle(caster, updatedAim);
            }
            else
            {
                Vector3 fallbackDir = caster.DrawPos.Yto0() + (caster.Rotation == Rot4.West ? Vector3.left : Vector3.right) * 1.4f;
                lastAnchorPos = fallbackDir;
            }

            while (nextBeatIndex < ScheduleTicks.Length && ageTicks >= ScheduleTicks[nextBeatIndex])
            {
                int idx = nextBeatIndex++;
                if (idx == 0)
                {
                    // Beat 2 (tick 22): flat horizontal sweep
                    CompAbilityEffect_JustitiaVerdict.ExecutePaleCleaveBeat(
                        caster, beatTarget, lastAnchorPos, sweepPaleDmg, cleaveRadius, maxSecondary: 2,
                        isGolden: false, flipSweep: true, scale: 2.25f, sfx: JudgementBirdDefOf.LC_Justitia_Slash2, spanRad: 2.95f);
                }
                else if (idx == 1)
                {
                    // Beat 3 (tick 44): deep piercing thrust + bandage wisps
                    CompAbilityEffect_JustitiaVerdict.ExecutePaleCleaveBeat(
                        caster, beatTarget, lastAnchorPos, sweepPaleDmg * 1.12f, cleaveRadius, maxSecondary: 2,
                        isGolden: true, flipSweep: false, scale: 2.40f, sfx: JudgementBirdDefOf.LC_Justitia_Slash3 ?? JudgementBirdDefOf.LC_Justitia_Slash1, spanRad: 2.50f);

                    for (int b = 0; b < 3; b++)
                    {
                        JudgementBirdVfxUtility.SpawnBandageWisp(
                            Map,
                            lastAnchorPos + new Vector3(Rand.Range(-0.4f, 0.4f), 0f, Rand.Range(0f, 0.6f)),
                            new Vector3(Rand.Range(-0.024f, 0.024f), 0f, Rand.Range(0.02f, 0.045f)),
                            Rand.Range(0.45f, 0.72f),
                            Rand.Range(28, 44));
                    }
                }
                else if (idx == 2)
                {
                    // Beat 4 (tick 68): overhead golden scale flare
                    LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_On, caster);
                }
                else
                {
                    // Beats 5..11 (ticks 82..106): 7-strike Pale storm finisher!
                    int stormIdx = idx - 3;
                    if (stormIdx == 0)
                    {
                        JudgementBirdVfxUtility.SpawnPaleWave(Map, lastAnchorPos, 3.0f);
                    }

                    SoundDef s = (stormIdx == 0 || stormIdx == 6)
                        ? (JudgementBirdDefOf.LC_Justitia_Slash4 ?? JudgementBirdDefOf.LC_Justitia_Slash1)
                        : ((stormIdx % 2 == 0) ? JudgementBirdDefOf.LC_Justitia_Slash2 : JudgementBirdDefOf.LC_Justitia_Slash1);

                    CompAbilityEffect_JustitiaVerdict.ExecutePaleCleaveBeat(
                        caster, beatTarget, lastAnchorPos, stormTickDmg, cleaveRadius, maxSecondary: 2,
                        isGolden: stormIdx == 0 || stormIdx == 6,
                        flipSweep: (stormIdx % 2) == 1,
                        scale: stormIdx == 6 ? 2.55f : Rand.Range(1.65f, 2.05f),
                        sfx: s,
                        spanRad: stormIdx == 6 ? 3.15f : 2.45f);
                }
            }

            if (ageTicks >= TotalTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || caster == null || !caster.Spawned || JudgementBirdMaterials.ScaleGlowMat == null)
            {
                return;
            }

            // Flash golden Unbalanced Scale above target/caster during overhead hoist & storm (ticks 64..116)
            if (ageTicks < 64 || ageTicks > 116)
            {
                return;
            }

            float localT = (ageTicks - 64) / 52f;
            float fadeIn = Mathf.Clamp01(localT / 0.16f);
            float fadeOut = localT > 0.65f ? Mathf.Clamp01(1f - (localT - 0.65f) / 0.35f) : 1f;
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            Vector3 pos = lastAnchorPos;
            float tilt = Mathf.Lerp(-12f, 22f, Mathf.SmoothStep(0f, 1f, localT));
            float sz = Mathf.Lerp(1.25f, 1.85f, 1f - Mathf.Pow(1f - localT, 2f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.07f;

            scaleProps ??= new MaterialPropertyBlock();
            scaleProps.SetColor(JudgementBirdMaterials.PropColor, new Color(1.0f, 0.92f, 0.56f, 1.0f));
            scaleProps.SetColor(JudgementBirdMaterials.PropPaleColor, new Color(0.70f, 0.96f, 1.0f, 1.0f));
            scaleProps.SetFloat(JudgementBirdMaterials.PropProgress, localT);
            scaleProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, ageTicks / 60f);
            scaleProps.SetFloat(JudgementBirdMaterials.PropAlpha, alpha * 0.94f);
            scaleProps.SetFloat(JudgementBirdMaterials.PropPulse, 1.65f);

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(pos.x, alt, pos.z + 1.0f),
                Quaternion.AngleAxis(tilt, Vector3.up),
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, JudgementBirdMaterials.ScaleGlowMat, 0, null, 0, scaleProps);
        }

        private Pawn ResolveBeatTarget()
        {
            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed && primaryTarget.Spawned && primaryTarget.Map == Map)
            {
                return primaryTarget;
            }

            if (Map == null || caster == null)
            {
                return null;
            }

            Pawn best = null;
            float bestDistSq = (cleaveRadius + 1.2f) * (cleaveRadius + 1.2f);
            IReadOnlyList<Pawn> pawns = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn candidate = pawns[i];
                if (candidate == null || candidate == caster || candidate.Dead || candidate.Destroyed || !candidate.Spawned)
                {
                    continue;
                }

                if (!candidate.HostileTo(caster))
                {
                    continue;
                }

                float dSq = (candidate.DrawPos.Yto0() - caster.DrawPos.Yto0()).sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    best = candidate;
                }
            }

            if (best != null)
            {
                primaryTarget = best;
            }
            return best;
        }
    }
}
