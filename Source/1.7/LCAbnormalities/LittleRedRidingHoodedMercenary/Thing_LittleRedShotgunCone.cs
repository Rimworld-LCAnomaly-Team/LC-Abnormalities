using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 猩红霰弹手炮枪口火光锥与散射曳光弹道特效（自定义 GLSL LC_LittleRedShotgunBlast）：
    /// 呈现炽烈金橙枪口爆焰、5 束散射猩红曳光弹线与冲击波弧。
    /// </summary>
    public class Thing_LittleRedShotgunCone : Thing
    {
        private Vector3 muzzlePos;
        private Vector3 dir = Vector3.right;
        private float coneLength = 4.2f;
        private float coneWidth = 2.1f;
        private float spread = 0.58f;
        private bool isBerserk;
        private int ageTicks;
        private int durationTicks = 15;
        private bool initialized;

        private MaterialPropertyBlock blastProps;

        public void Initialize(Vector3 start, Vector3 aimDir, float length = 4.2f, float width = 2.1f, float coneSpread = 0.58f, bool berserk = false, int lifeTicks = 15)
        {
            muzzlePos = start.Yto0();
            dir = aimDir.Yto0().sqrMagnitude > 0.001f ? aimDir.Yto0().normalized : Vector3.right;
            coneLength = Mathf.Max(1.6f, length);
            coneWidth = Mathf.Max(0.9f, width);
            spread = Mathf.Clamp(coneSpread, 0.25f, 0.92f);
            isBerserk = berserk;
            durationTicks = Mathf.Max(8, lifeTicks);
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
            if (!initialized || LittleRedMaterials.ShotgunBlastMat == null)
            {
                return;
            }

            float prog = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Pow(1f - prog, 0.85f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
            Vector3 center = muzzlePos + dir * (coneLength * 0.5f);
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

            blastProps ??= new MaterialPropertyBlock();
            blastProps.SetColor(LittleRedMaterials.PropColor, isBerserk
                ? new Color(1.0f, 0.12f, 0.14f, 1.0f)
                : new Color(1.0f, 0.30f, 0.14f, 1.0f));
            blastProps.SetColor(LittleRedMaterials.PropCoreColor, new Color(1.0f, 0.93f, 0.64f, 1.0f));
            blastProps.SetFloat(LittleRedMaterials.PropProgress, prog);
            blastProps.SetFloat(LittleRedMaterials.PropAgeSecs, ageTicks / 60f);
            blastProps.SetFloat(LittleRedMaterials.PropAlpha, alpha);
            blastProps.SetFloat(LittleRedMaterials.PropSpread, spread);
            blastProps.SetFloat(LittleRedMaterials.PropBerserk, isBerserk ? 1.0f : 0.0f);

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(center.x, alt, center.z),
                rot,
                new Vector3(coneWidth, 1f, coneLength));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LittleRedMaterials.ShotgunBlastMat, 0, null, 0, blastProps);
        }
    }
}
