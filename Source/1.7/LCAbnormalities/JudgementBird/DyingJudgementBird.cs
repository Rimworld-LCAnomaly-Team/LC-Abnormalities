using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟镇压消散演出：失衡天平逐渐黯淡、苍白绷带随风飘散，最终凝结为审判鸟收容蛋。</summary>
    public class DyingJudgementBird : LC_FX_Standard
    {
        private const int TotalDurationTicks = 90;
        private int startTick;
        private MaterialPropertyBlock scaleProps;

        public override void InitWith(Pawn targetPawn)
        {
            CompAbnormality comp = targetPawn?.TryGetComp<CompAbnormality>();
            if (comp != null)
            {
                bioSignature = comp.biosignature;
                suppressEgg = comp.suppressEggOnDeath;
            }

            startTick = Find.TickManager?.TicksGame ?? TickSpawned;
            completeTick = startTick + TotalDurationTicks;
            hasInited = true;

            if (Map != null && Position.InBounds(Map))
            {
                LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_Stun, this);
                Vector3 center = Position.ToVector3Shifted();
                FleckMaker.ThrowDustPuffThick(center, Map, 2.2f, new Color(0.68f, 0.92f, 1.0f));
                for (int i = 0; i < 6; i++)
                {
                    JudgementBirdVfxUtility.SpawnBandageWisp(
                        Map,
                        center + new Vector3(Rand.Range(-0.7f, 0.7f), 0f, Rand.Range(-0.3f, 0.9f)),
                        new Vector3(Rand.Range(-0.02f, 0.02f), 0f, Rand.Range(0.02f, 0.045f)),
                        Rand.Range(0.55f, 0.95f),
                        Rand.Range(55, 85));
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!hasInited || JudgementBirdMaterials.ScaleGlowMat == null)
            {
                return;
            }

            int elapsed = Mathf.Clamp((Find.TickManager?.TicksGame ?? startTick) - startTick, 0, TotalDurationTicks);
            float t = elapsed / (float)TotalDurationTicks;
            float alpha = Mathf.Pow(1f - t, 1.4f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float sz = Mathf.Lerp(2.1f, 0.65f, t);
            float tilt = Mathf.Lerp(18f, -26f, t);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f;

            scaleProps ??= new MaterialPropertyBlock();
            scaleProps.SetColor(JudgementBirdMaterials.PropColor, new Color(1.0f, 0.90f, 0.56f, 1.0f));
            scaleProps.SetColor(JudgementBirdMaterials.PropPaleColor, new Color(0.68f, 0.94f, 1.0f, 1.0f));
            scaleProps.SetFloat(JudgementBirdMaterials.PropProgress, 1f - t);
            scaleProps.SetFloat(JudgementBirdMaterials.PropAgeSecs, elapsed / 60f);
            scaleProps.SetFloat(JudgementBirdMaterials.PropAlpha, alpha);
            scaleProps.SetFloat(JudgementBirdMaterials.PropPulse, 1.25f);

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(drawLoc.x, alt, drawLoc.z + Mathf.Lerp(0.85f, 0.1f, t)),
                Quaternion.AngleAxis(tilt, Vector3.up),
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, JudgementBirdMaterials.ScaleGlowMat, 0, null, 0, scaleProps);
        }

        public override void Complete()
        {
            if (!hasInited)
            {
                Destroy();
                return;
            }

            EggReturnExtension ext = def.GetModExtension<EggReturnExtension>();
            if (ext?.eggDef != null && MapHeld != null && PositionHeld.InBounds(MapHeld))
            {
                if (!suppressEgg)
                {
    Thing egg = ThingMaker.MakeThing(ext.eggDef);
                    AbnormalityUtility.TransferSignature(egg, bioSignature);
                    LCAnomalyCore.Util.AbnormalityUtility.TryPlaceReturnedEgg(egg, PositionHeld, MapHeld);
                }
            }

            Destroy();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref startTick, "jbDeadStartTick", 0);
        }
    }
}
