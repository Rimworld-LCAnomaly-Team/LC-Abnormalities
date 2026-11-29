using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    /// <summary>祈祷蓄力期间环绕持握者的圣光光环粒子实体。</summary>
    public class Thing_PenitenceChargeAura : Thing
    {
        private Pawn caster;
        private int ageTicks;
        private int durationTicks = 40;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Pawn casterPawn, int duration = 40)
        {
            caster = casterPawn;
            durationTicks = Mathf.Max(12, duration);
            ageTicks = 0;
            initialized = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref caster, "caster");
            Scribe_Values.Look(ref ageTicks, "ageTicks", 0);
            Scribe_Values.Look(ref durationTicks, "durationTicks", 40);
            Scribe_Values.Look(ref initialized, "initialized", false);
        }

        protected override void Tick()
        {
            base.Tick();
            if (!initialized || caster == null || caster.Dead || !caster.Spawned || ++ageTicks >= durationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || caster == null || !caster.Spawned || PenitenceMaterials.HaloMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Sin(t * Mathf.PI) * 0.85f;
            if (alpha <= 0.02f)
            {
                return;
            }

            Vector3 p = caster.DrawPos.Yto0();
            props ??= new MaterialPropertyBlock();
            props.SetColor(PenitenceMaterials.PropColor, new Color(1.0f, 0.94f, 0.68f, 1.0f));
            props.SetColor(PenitenceMaterials.PropCoreColor, new Color(1.0f, 0.98f, 0.88f, 1.0f));
            props.SetFloat(PenitenceMaterials.PropProgress, (ageTicks % 24) / 24f);
            props.SetFloat(PenitenceMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(PenitenceMaterials.PropAlpha, alpha);
            props.SetFloat(PenitenceMaterials.PropMode, 1f);

            float size = Mathf.Lerp(1.6f, 2.3f, t);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f;
            Matrix4x4 mat = Matrix4x4.TRS(new Vector3(p.x, alt, p.z), Quaternion.identity, new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, PenitenceMaterials.HaloMat, 0, null, 0, props);
        }
    }
}
