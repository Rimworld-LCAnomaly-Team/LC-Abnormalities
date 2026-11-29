using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    /// <summary>「提灯引渡」蓄力阶段环绕持握者脉动的金色明灯与群瞳视界光环特效。</summary>
    public class Thing_LampSkillBeacon : Thing
    {
        private Pawn caster;
        private Verb warmupVerb;
        private int ageTicks;
        private int maxTicks = 80;
        private bool initialized;

        private MaterialPropertyBlock waveProps;
        private MaterialPropertyBlock eyeProps;

        public void Initialize(Pawn casterPawn, Verb verb, int expectedTicks)
        {
            caster = casterPawn;
            warmupVerb = verb;
            ageTicks = 0;
            maxTicks = Mathf.Max(16, expectedTicks);
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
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
            if (++ageTicks >= maxTicks)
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

            float t = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, maxTicks));
            float alpha = Mathf.Clamp01(ageTicks / 6f) * (t > 0.85f ? Mathf.Clamp01((1f - t) / 0.15f) : 1f);
            if (alpha <= 0.01f)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;
            float ageSecs = ageTicks / 60f;

            if (BigBirdMaterials.LanternWaveMat != null)
            {
                waveProps ??= new MaterialPropertyBlock();
                waveProps.SetColor(BigBirdMaterials.PropColor, new Color(1.0f, 0.84f, 0.24f, 1.0f));
                waveProps.SetFloat(BigBirdMaterials.PropProgress, (ageTicks % 24) / 24f);
                waveProps.SetFloat(BigBirdMaterials.PropAgeSecs, ageSecs);
                waveProps.SetFloat(BigBirdMaterials.PropAlpha, alpha * 0.72f);
                waveProps.SetFloat(BigBirdMaterials.PropIntensity, 1.35f);

                float sz = Mathf.Lerp(1.6f, 3.0f, (ageTicks % 24) / 24f);
                Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(cPos.x, alt, cPos.z + 0.25f), Quaternion.identity, new Vector3(sz, 1f, sz));
                Graphics.DrawMesh(MeshPool.plane10, matrix, BigBirdMaterials.LanternWaveMat, 0, null, 0, waveProps);
            }

            if (BigBirdMaterials.EyeMarkMat != null)
            {
                eyeProps ??= new MaterialPropertyBlock();
                eyeProps.SetColor(BigBirdMaterials.PropEyeTint, new Color(1.0f, 0.88f, 0.22f, 1.0f));
                eyeProps.SetFloat(BigBirdMaterials.PropProgress, t);
                eyeProps.SetFloat(BigBirdMaterials.PropAgeSecs, ageSecs);
                eyeProps.SetFloat(BigBirdMaterials.PropAlpha, alpha * 0.90f);
                eyeProps.SetFloat(BigBirdMaterials.PropDanger, 0.65f);

                for (int i = 0; i < 3; i++)
                {
                    float orbitAng = ageSecs * 2.4f + i * (Mathf.PI * 2f / 3f);
                    Vector3 eyePos = cPos + new Vector3(Mathf.Cos(orbitAng) * 0.72f, 0f, Mathf.Sin(orbitAng) * 0.56f + 0.55f);
                    eyePos.y = alt + 0.03f;
                    Matrix4x4 emat = Matrix4x4.TRS(eyePos, Quaternion.identity, new Vector3(0.70f, 1f, 0.70f));
                    Graphics.DrawMesh(MeshPool.plane10, emat, BigBirdMaterials.EyeMarkMat, 0, null, 0, eyeProps);
                }
            }
        }
    }
}
