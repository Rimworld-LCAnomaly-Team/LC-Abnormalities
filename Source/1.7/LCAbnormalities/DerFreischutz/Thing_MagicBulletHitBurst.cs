using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>魔弹贯穿目标瞬间生成的克制蓝白穿透微闪特效。</summary>
    public class Thing_MagicBulletHitBurst : Thing
    {
        private Vector3 exactPos;
        private Vector3 shotDir = Vector3.right;
        private float scale = 0.55f;
        private bool isCursedSeventh;
        private int ageTicks;
        private const int DurationTicks = 12;
        private bool initialized;

        private MaterialPropertyBlock flashProps;

        public void Initialize(Vector3 pos, Vector3 dir, float burstScale = 0.55f, bool cursedSeventh = false)
        {
            exactPos = pos.Yto0();
            shotDir = dir.Yto0().sqrMagnitude > 0.001f ? dir.Yto0().normalized : Vector3.right;
            scale = burstScale;
            isCursedSeventh = cursedSeventh;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= DurationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float alpha = Mathf.Pow(1f - t, 1.6f) * 0.72f;
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            Quaternion alongRot = Quaternion.LookRotation(shotDir, Vector3.up);

            Color glintCol = isCursedSeventh
                ? new Color(0.68f, 0.42f, 0.96f, alpha)
                : new Color(0.45f, 0.76f, 1.0f, alpha);

            // Clean, sharp directional piercing glint along the bullet trajectory
            if (MagicBulletMaterials.TrailOrbMat != null)
            {
                flashProps ??= new MaterialPropertyBlock();
                flashProps.SetColor(MagicBulletMaterials.PropColor, glintCol);

                float sx = scale * Mathf.Lerp(0.42f, 0.12f, t);
                float sz = scale * Mathf.Lerp(1.25f, 2.15f, t);
                Matrix4x4 slashMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, alt + 0.01f, exactPos.z),
                    alongRot,
                    new Vector3(sx, 1f, sz));
                Graphics.DrawMesh(MeshPool.plane10, slashMat, MagicBulletMaterials.TrailOrbMat, 0, null, 0, flashProps);
            }
        }
    }
}
