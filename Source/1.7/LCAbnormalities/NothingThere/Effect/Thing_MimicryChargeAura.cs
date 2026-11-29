using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Effect
{
    /// <summary>拟态「再见。」蓄力高举阶段围绕施放者的收束血气旋涡（LC_MimicryGroundRupture _Mode=1）。</summary>
    public class Thing_MimicryChargeAura : Thing
    {
        private Pawn caster;
        private Verb warmupVerb;
        private int ageTicks;
        private int totalTicks = 72;
        private bool initialized;

        private MaterialPropertyBlock auraProps;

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
            if (++ageTicks >= totalTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || caster == null || !caster.Spawned || MimicryMaterials.GroundRuptureMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, totalTicks));
            float alpha = Mathf.Clamp01(ageTicks / 10f) * 0.88f;
            if (alpha <= 0.01f)
            {
                return;
            }

            Vector3 anchor = caster.DrawPos.Yto0();
            float alt = AltitudeLayer.Blueprint.AltitudeFor() + 0.04f;
            float sz = Mathf.Lerp(2.15f, 1.55f, prog);

            auraProps ??= new MaterialPropertyBlock();
            auraProps.SetColor(MimicryMaterials.PropColor, new Color(0.92f, 0.07f, 0.12f, 1.0f));
            auraProps.SetColor(MimicryMaterials.PropCoreColor, new Color(1.0f, 0.72f, 0.56f, 1.0f));
            auraProps.SetColor(MimicryMaterials.PropDarkColor, new Color(0.05f, 0.005f, 0.01f, 1.0f));
            auraProps.SetFloat(MimicryMaterials.PropProgress, prog);
            auraProps.SetFloat(MimicryMaterials.PropAgeSecs, ageTicks / 60f);
            auraProps.SetFloat(MimicryMaterials.PropAlpha, alpha);
            auraProps.SetFloat(MimicryMaterials.PropMode, 1f);

            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(anchor.x, alt, anchor.z), Quaternion.identity, new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, MimicryMaterials.GroundRuptureMat, 0, null, 0, auraProps);
        }
    }
}
