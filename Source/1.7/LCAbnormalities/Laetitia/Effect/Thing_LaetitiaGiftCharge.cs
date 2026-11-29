using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>「送出礼物」蓄力阶段围绕持握者闪耀的玫红心芒光环载体。</summary>
    public class Thing_LaetitiaGiftCharge : Thing
    {
        private Pawn caster;
        private Verb warmupVerb;
        private int ageTicks;
        private int maxTicks = 50;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Pawn casterPawn, Verb verb, int expectedTicks)
        {
            caster = casterPawn;
            warmupVerb = verb;
            ageTicks = 0;
            maxTicks = Mathf.Max(10, expectedTicks);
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
            if (!initialized || caster == null || !caster.Spawned || LaetitiaMaterials.HeartBurstMat == null)
            {
                return;
            }

            float loop = (ageTicks % 20) / 20f;
            float alpha = Mathf.Clamp01(ageTicks / 5f) * 0.85f;
            props ??= new MaterialPropertyBlock();
            props.SetColor(LaetitiaMaterials.PropColor, new Color(0.98f, 0.30f, 0.64f, 1.0f));
            props.SetColor(LaetitiaMaterials.PropCoreColor, new Color(0.24f, 0.04f, 0.30f, 1.0f));
            props.SetFloat(LaetitiaMaterials.PropProgress, loop);
            props.SetFloat(LaetitiaMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(LaetitiaMaterials.PropAlpha, alpha);
            props.SetFloat(LaetitiaMaterials.PropMode, 0f);

            Vector3 p = caster.DrawPos.Yto0();
            p.y = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;
            float sz = Mathf.Lerp(1.25f, 1.90f, loop);
            Matrix4x4 matrix = Matrix4x4.TRS(p, Quaternion.identity, new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LaetitiaMaterials.HeartBurstMat, 0, null, 0, props);
        }
    }
}
