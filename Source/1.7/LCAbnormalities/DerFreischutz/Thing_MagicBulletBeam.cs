using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// 魔弹贯穿拖尾特效实体：贴合脑叶公司原版表现——高速黑蓝魔弹本体拖曳修长收尖的冷蓝幽光尾迹与淡雅侵蚀残烟，
    /// 随弹头掠过后自然收束消散，避免过度浮夸的全屏激光炮观感。
    /// </summary>
    public class Thing_MagicBulletBeam : Thing
    {
        private Vector3 startPos;
        private Vector3 endPos;
        private Vector3 dir = Vector3.right;
        private float beamLength = 1f;
        private float beamWidth = 0.68f;
        private float curProgress;
        private float fallbackSpeedPerTick = 3.2f;
        private int ageTicks;
        private int lingerTicksAfterFull = 26;
        private int ticksSinceFull = -1;
        private bool isCursedSeventh;
        private bool initialized;

        private MaterialPropertyBlock riftProps;
        private MaterialPropertyBlock beamProps;

        public void Initialize(Vector3 start, Vector3 end, float width, float speedCellsPerSec, bool cursedSeventh = false)
        {
            startPos = start.Yto0();
            endPos = end.Yto0();
            Vector3 delta = endPos - startPos;
            beamLength = Mathf.Max(0.5f, delta.magnitude);
            dir = delta / beamLength;
            beamWidth = Mathf.Max(0.38f, width);
            fallbackSpeedPerTick = Mathf.Max(1.2f, speedCellsPerSec / 60f);
            isCursedSeventh = cursedSeventh;
            curProgress = 0.01f;
            ageTicks = 0;
            ticksSinceFull = -1;
            lingerTicksAfterFull = cursedSeventh ? 34 : 26;
            initialized = true;
        }

        public void SyncHeadPosition(Vector3 worldPos)
        {
            if (!initialized || beamLength <= 0.01f)
            {
                return;
            }

            float along = Vector3.Dot((worldPos.Yto0() - startPos), dir);
            float p = Mathf.Clamp01(along / beamLength);
            if (p > curProgress)
            {
                curProgress = p;
            }
        }

        public void NotifyReachedEnd()
        {
            if (curProgress < 1.0f)
            {
                curProgress = 1.0f;
            }
            if (ticksSinceFull < 0)
            {
                ticksSinceFull = 0;
            }
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;

            // Continue advancing curProgress smoothly past 1.0 so the finite-length comet tail naturally sweeps out the far end!
            float maxTailOvershoot = 1.0f + Mathf.Clamp(12.5f / Mathf.Max(beamLength, 1f), 0.15f, 1.4f);
            if (curProgress < maxTailOvershoot)
            {
                curProgress = Mathf.Min(maxTailOvershoot, curProgress + fallbackSpeedPerTick / beamLength);
            }

            if (curProgress >= 1.0f)
            {
                if (ticksSinceFull < 0)
                {
                    ticksSinceFull = 0;
                }
                else
                {
                    ticksSinceFull++;
                }
            }

            if (ticksSinceFull >= lingerTicksAfterFull || ageTicks > 200)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || beamLength <= 0.05f)
            {
                return;
            }

            float fadeT = ticksSinceFull < 0 ? 0f : Mathf.Clamp01(ticksSinceFull / (float)lingerTicksAfterFull);
            float alpha = Mathf.Pow(1f - fadeT, 1.5f);
            if (alpha <= 0.005f)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            Vector3 mid = (startPos + endPos) * 0.5f;
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

            float widthAnim = beamWidth * Mathf.Lerp(1.0f, 0.65f, fadeT);
            float baseAlt = AltitudeLayer.MoteOverhead.AltitudeFor();

            Color beamColor = isCursedSeventh
                ? new Color(0.38f, 0.24f, 0.80f, 1.0f)
                : new Color(0.18f, 0.48f, 0.90f, 1.0f);
            Color coreColor = isCursedSeventh
                ? new Color(0.86f, 0.72f, 0.98f, 1.0f)
                : new Color(0.76f, 0.91f, 1.0f, 1.0f);
            Color riftColor = isCursedSeventh
                ? new Color(0.06f, 0.02f, 0.12f, 0.58f)
                : new Color(0.02f, 0.04f, 0.10f, 0.52f);

            // Pass 1: Subtle dark-indigo smoke/erosion wake directly behind the bullet
            if (MagicBulletMaterials.DarkRiftMat != null)
            {
                riftProps ??= new MaterialPropertyBlock();
                riftProps.SetColor(MagicBulletMaterials.PropColor, riftColor);
                riftProps.SetFloat(MagicBulletMaterials.PropProgress, curProgress);
                riftProps.SetFloat(MagicBulletMaterials.PropAgeSecs, ageSecs);
                riftProps.SetFloat(MagicBulletMaterials.PropAlpha, alpha);

                Matrix4x4 riftMat = Matrix4x4.TRS(
                    new Vector3(mid.x, baseAlt - 0.02f, mid.z),
                    rot,
                    new Vector3(widthAnim * 1.08f, 1f, beamLength));
                Graphics.DrawMesh(MeshPool.plane10, riftMat, MagicBulletMaterials.DarkRiftMat, 0, null, 0, riftProps);
            }

            // Pass 2: Sleek tapered blue comet trail + delicate residual vapor thread
            if (MagicBulletMaterials.BeamMat != null)
            {
                beamProps ??= new MaterialPropertyBlock();
                beamProps.SetColor(MagicBulletMaterials.PropColor, beamColor);
                beamProps.SetColor(MagicBulletMaterials.PropCoreColor, coreColor);
                beamProps.SetFloat(MagicBulletMaterials.PropProgress, curProgress);
                beamProps.SetFloat(MagicBulletMaterials.PropAgeSecs, ageSecs);
                beamProps.SetFloat(MagicBulletMaterials.PropAlpha, alpha);
                beamProps.SetFloat(MagicBulletMaterials.PropIntensity, isCursedSeventh ? 1.15f : 1.0f);

                Matrix4x4 beamMat = Matrix4x4.TRS(
                    new Vector3(mid.x, baseAlt, mid.z),
                    rot,
                    new Vector3(widthAnim, 1f, beamLength));
                Graphics.DrawMesh(MeshPool.plane10, beamMat, MagicBulletMaterials.BeamMat, 0, null, 0, beamProps);
            }

            // Pass 3: Crisp obsidian-black & cobalt Magic Bullet head (FreischutzBullet.png) streaking at the tip!
            if (curProgress < 1.0f && MagicBulletMaterials.BulletHeadMat != null)
            {
                Vector3 headPos = Vector3.Lerp(startPos, endPos, Mathf.Clamp01(curProgress));
                float bulletW = beamWidth * 0.58f;
                float bulletL = beamWidth * 1.48f;
                Matrix4x4 headMat = Matrix4x4.TRS(
                    new Vector3(headPos.x, baseAlt + 0.02f, headPos.z),
                    rot,
                    new Vector3(bulletW, 1f, bulletL));
                Graphics.DrawMesh(MeshPool.plane10, headMat, MagicBulletMaterials.BulletHeadMat, 0);
            }
        }
    }
}
