using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>小帮手被镇压后的短路宕机消散演出：电锯残影减速熄灭、电弧四溅，最终凝结为收容蛋。</summary>
    public class DyingAllAroundHelper : LC_FX_Standard
    {
        private const int TotalDurationTicks = 78;
        private int startTick;
        private MaterialPropertyBlock vortexProps;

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
                LCAbnormalitiesHelper.PlaySoundAt(AllAroundHelperDefOf.LC_AllAroundHelper_SystemOff, this);
                Vector3 center = Position.ToVector3Shifted();
                FleckMaker.ThrowSmoke(center, Map, 1.8f);
                FleckMaker.ThrowMicroSparks(center, Map);
                for (int i = 0; i < 4; i++)
                {
                    AllAroundHelperVfxUtility.SpawnSparkBurst(
                        Map,
                        center + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.4f, 0.7f)),
                        scale: Rand.Range(0.7f, 1.15f),
                        lifeTicks: Rand.Range(18, 32),
                        isCrimson: i % 2 == 0);
                }
            }
        }

        protected override void Tick()
        {
            base.Tick();
            if (!hasInited || Destroyed || Map == null)
            {
                return;
            }

            int elapsed = (Find.TickManager?.TicksGame ?? startTick) - startTick;
            if (elapsed > 0 && elapsed < TotalDurationTicks - 12 && elapsed % 16 == 0)
            {
                Vector3 center = Position.ToVector3Shifted();
                AllAroundHelperVfxUtility.SpawnSparkBurst(
                    Map,
                    center + new Vector3(Rand.Range(-0.5f, 0.5f), 0f, Rand.Range(-0.3f, 0.6f)),
                    scale: 0.75f,
                    lifeTicks: 14,
                    isCrimson: false);
                FleckMaker.ThrowSmoke(center, Map, 0.9f);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!hasInited || AllAroundHelperMaterials.SawVortexMat == null)
            {
                return;
            }

            int elapsed = Mathf.Clamp((Find.TickManager?.TicksGame ?? startTick) - startTick, 0, TotalDurationTicks);
            float t = elapsed / (float)TotalDurationTicks;
            float alpha = Mathf.Pow(1f - t, 1.35f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float sz = Mathf.Lerp(2.35f, 0.55f, t);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f;

            vortexProps ??= new MaterialPropertyBlock();
            vortexProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(0.95f, 0.95f, 1.0f, 1.0f));
            vortexProps.SetColor(AllAroundHelperMaterials.PropBloodColor, new Color(0.92f, 0.14f, 0.10f, 1.0f));
            vortexProps.SetColor(AllAroundHelperMaterials.PropSparkColor, new Color(1.0f, 0.80f, 0.28f, 1.0f));
            vortexProps.SetFloat(AllAroundHelperMaterials.PropProgress, t);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, elapsed / 60f);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropAlpha, alpha * 0.85f);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropSpinSpeed, Mathf.Lerp(16f, 2f, t));
            vortexProps.SetFloat(AllAroundHelperMaterials.PropMode, 0f);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(drawLoc.x, alt, drawLoc.z),
                Quaternion.identity,
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, mat, AllAroundHelperMaterials.SawVortexMat, 0, null, 0, vortexProps);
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
            Scribe_Values.Look(ref startTick, "aahDeadStartTick", 0);
        }
    }
}
