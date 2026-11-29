using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    /// <summary>「地棘贯狱」蓄力阶段脚下渗血与猩红棘脉聚能光环。</summary>
    public class Thing_HeavenChargeAura : Thing
    {
        private Pawn caster;
        private Verb warmupVerb;
        private int ageTicks;
        private int maxTicks = 60;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Pawn casterPawn, Verb verb, int expectedTicks)
        {
            caster = casterPawn;
            warmupVerb = verb;
            ageTicks = 0;
            maxTicks = Mathf.Max(12, expectedTicks);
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
            if (!initialized || caster == null || !caster.Spawned || HeavenMaterials.ThornsMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, maxTicks));
            float alpha = Mathf.Clamp01(ageTicks / 5f) * 0.85f;
            props ??= new MaterialPropertyBlock();
            props.SetColor(HeavenMaterials.PropColor, new Color(0.90f, 0.10f, 0.18f, 1.0f));
            props.SetColor(HeavenMaterials.PropCoreColor, new Color(0.18f, 0.02f, 0.05f, 1.0f));
            props.SetFloat(HeavenMaterials.PropProgress, 0.15f + 0.65f * ((ageTicks % 20) / 20f));
            props.SetFloat(HeavenMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(HeavenMaterials.PropAlpha, alpha);
            props.SetFloat(HeavenMaterials.PropMode, 1.0f);

            Vector3 cPos = caster.DrawPos.Yto0();
            cPos.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f;
            float sz = Mathf.Lerp(1.25f, 2.05f, prog);
            Matrix4x4 mat = Matrix4x4.TRS(cPos, Quaternion.identity, new Vector3(sz, 1f, sz * 0.75f));
            Graphics.DrawMesh(MeshPool.plane10, mat, HeavenMaterials.ThornsMat, 0, null, 0, props);
        }
    }
}
