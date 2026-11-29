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
    /// <summary>小红帽与赤红疤痕命中瞬间的猩红冲击波环与灼热火星爆发特效。</summary>
    public class Thing_LittleRedImpactBurst : Thing
    {
        private Vector3 exactPos;
        private float scale = 1.15f;
        private bool isBerserk;
        private int ageTicks;
        private const int DurationTicks = 14;
        private bool initialized;

        private MaterialPropertyBlock ringProps;

        public void Initialize(Vector3 pos, float burstScale = 1.15f, bool berserk = false)
        {
            exactPos = pos.Yto0();
            scale = Mathf.Max(0.6f, burstScale);
            isBerserk = berserk;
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
            if (!initialized || LittleRedMaterials.SlashMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float alpha = Mathf.Pow(1f - t, 1.3f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;
            float sz = scale * Mathf.Lerp(0.55f, 1.65f, 1f - Mathf.Pow(1f - t, 2f));

            ringProps ??= new MaterialPropertyBlock();
            ringProps.SetColor(LittleRedMaterials.PropColor, isBerserk
                ? new Color(1.0f, 0.12f, 0.12f, 1.0f)
                : new Color(1.0f, 0.36f, 0.14f, 1.0f));
            ringProps.SetColor(LittleRedMaterials.PropCoreColor, new Color(0.05f, 0.01f, 0.01f, 1.0f));
            ringProps.SetColor(LittleRedMaterials.PropTipColor, new Color(1.0f, 0.92f, 0.58f, 1.0f));
            ringProps.SetFloat(LittleRedMaterials.PropProgress, t);
            ringProps.SetFloat(LittleRedMaterials.PropAgeSecs, ageTicks / 60f);
            ringProps.SetFloat(LittleRedMaterials.PropAlpha, alpha);
            ringProps.SetFloat(LittleRedMaterials.PropArcSpan, 3.55f);
            ringProps.SetFloat(LittleRedMaterials.PropBerserk, isBerserk ? 1.0f : 0.35f);

            Quaternion rot = Quaternion.AngleAxis(ageTicks * 18f, Vector3.up);
            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(exactPos.x, alt, exactPos.z), rot, new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LittleRedMaterials.SlashMat, 0, null, 0, ringProps);
        }
    }
}
