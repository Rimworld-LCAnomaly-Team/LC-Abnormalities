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
    /// <summary>小红帽雇佣兵镇压消散演出：还原单膝跪地插镰的战败姿势与猩红斗篷余烬消散，最终凝结为收容蛋。</summary>
    public class DyingLittleRed : LC_FX_Standard
    {
        private const int TotalDurationTicks = 84;
        private int startTick;
        private MaterialPropertyBlock fadeProps;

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
                LCAbnormalitiesHelper.PlaySoundAt(LittleRedDefOf.LC_LittleRed_Change, this);
                Vector3 center = Position.ToVector3Shifted();
                FleckMaker.ThrowDustPuffThick(center, Map, 2.0f, new Color(0.68f, 0.08f, 0.10f));
                FleckMaker.ThrowMicroSparks(center, Map);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!hasInited || LittleRedMaterials.DeadPoseMat == null)
            {
                return;
            }

            int elapsed = Mathf.Clamp((Find.TickManager?.TicksGame ?? startTick) - startTick, 0, TotalDurationTicks);
            float t = elapsed / (float)TotalDurationTicks;
            // Hold kneeling defeated pose clearly for first 55%, then dissolve into crimson mist
            float fadeT = Mathf.Clamp01((t - 0.50f) / 0.50f);
            float alpha = Mathf.Pow(1f - fadeT, 1.35f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.Pawn.AltitudeFor();
            float sz = Mathf.Lerp(2.40f, 2.10f, fadeT);
            fadeProps ??= new MaterialPropertyBlock();
            fadeProps.SetColor(LittleRedMaterials.PropColor, new Color(1f, Mathf.Lerp(1f, 0.35f, fadeT), Mathf.Lerp(1f, 0.35f, fadeT), alpha));

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(drawLoc.x, alt, drawLoc.z),
                Quaternion.identity,
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LittleRedMaterials.DeadPoseMat, 0, null, 0, fadeProps);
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
            Scribe_Values.Look(ref startTick, "lrDeadStartTick", 0);
        }
    }
}
