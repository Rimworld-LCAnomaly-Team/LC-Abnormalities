using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace MeatLantern.Effect
{
    /// <summary>肉食提灯巨颚扑咬闭合瞬爆视觉实体。</summary>
    public class Thing_MeatLanternChompFX : Thing
    {
        private Vector3 exactPos;
        private float scale = 2.6f;
        private int ageTicks;
        private int durationTicks = 28;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float chompScale = 2.6f, int duration = 28)
        {
            exactPos = pos.Yto0();
            scale = Mathf.Max(1.2f, chompScale);
            durationTicks = Mathf.Max(14, duration);
            ageTicks = 0;
            initialized = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref exactPos, "exactPos");
            Scribe_Values.Look(ref scale, "scale", 2.6f);
            Scribe_Values.Look(ref ageTicks, "ageTicks", 0);
            Scribe_Values.Look(ref durationTicks, "durationTicks", 28);
            Scribe_Values.Look(ref initialized, "initialized", false);
        }

        protected override void Tick()
        {
            base.Tick();
            if (!initialized || ++ageTicks >= durationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || MeatLanternWeaponMaterials.MouthMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = t < 0.22f ? Mathf.Clamp01(t / 0.22f) : Mathf.Pow(1f - (t - 0.22f) / 0.78f, 1.3f);
            if (alpha <= 0.02f)
            {
                return;
            }

            float snap = t < 0.40f ? Mathf.Lerp(1.28f, 0.74f, t / 0.40f) : Mathf.Lerp(0.74f, 0.92f, (t - 0.40f) / 0.60f);
            float curScale = scale * snap;

            props ??= new MaterialPropertyBlock();
            props.SetColor(MeatLanternWeaponMaterials.PropColor, new Color(1.0f, 0.28f, 0.28f, alpha));

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.AngleAxis((t - 0.2f) * 8f, Vector3.up),
                new Vector3(curScale, 1f, curScale));
            Graphics.DrawMesh(MeshPool.plane10, mat, MeatLanternWeaponMaterials.MouthMat, 0, null, 0, props);
        }
    }
}
