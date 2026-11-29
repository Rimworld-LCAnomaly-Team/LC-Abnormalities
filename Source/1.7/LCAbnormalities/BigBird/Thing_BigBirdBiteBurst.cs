using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟咬头处决特效：蓄力压暗凝视 + 咬合瞬间的猩红群瞳黑域裂斩冲击（BigBirdDead.png 着色器）。</summary>
    public class Thing_BigBirdBiteBurst : Thing
    {
        private Vector3 exactPos;
        private float scale = 3.2f;
        private int ageTicks;
        private int durationTicks = 38;
        private bool isWindupOnly;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Vector3 pos, float burstScale = 3.2f, int duration = 38, bool windup = false)
        {
            exactPos = pos.Yto0();
            scale = Mathf.Max(1.4f, burstScale);
            durationTicks = Mathf.Max(14, duration);
            isWindupOnly = windup;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= durationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || BigBirdMaterials.BiteBurstMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = isWindupOnly
                ? Mathf.Sin(t * Mathf.PI) * 0.72f
                : Mathf.Pow(1f - t, 1.25f);
            if (alpha <= 0.01f)
            {
                return;
            }

            Color col = isWindupOnly
                ? new Color(1.0f, 0.58f, 0.14f, 1.0f)
                : new Color(0.95f, 0.12f, 0.08f, 1.0f);
            Color voidCol = isWindupOnly
                ? new Color(0.03f, 0.02f, 0.04f, 0.72f)
                : new Color(0.03f, 0.005f, 0.02f, 0.94f);

            props ??= new MaterialPropertyBlock();
            props.SetColor(BigBirdMaterials.PropColor, col);
            props.SetColor(BigBirdMaterials.PropVoidColor, voidCol);
            props.SetFloat(BigBirdMaterials.PropProgress, t);
            props.SetFloat(BigBirdMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(BigBirdMaterials.PropAlpha, alpha);
            props.SetFloat(BigBirdMaterials.PropSlashAmt, isWindupOnly ? 0.25f : 1.35f);

            float curSize = isWindupOnly
                ? scale * Mathf.Lerp(1.15f, 0.70f, t)
                : scale * Mathf.Lerp(0.75f, 1.35f, 1f - Mathf.Pow(1f - t, 2f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(curSize, 1f, curSize));
            Graphics.DrawMesh(MeshPool.plane10, mat, BigBirdMaterials.BiteBurstMat, 0, null, 0, props);
        }
    }
}
