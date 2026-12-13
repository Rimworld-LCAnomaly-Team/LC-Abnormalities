using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>幸灾乐祸被镇压后的机械崩溃消散演出（对应 LookAtMe dead：锁孔瞳光湮灭、铁壳炸出火花与血雾后凝结为收容蛋）。</summary>
    public class DyingSchadenfreude : LC_FX_Standard
    {
        private const int TotalDurationTicks = 72;
        private int startTick;
        private bool secondDeadSoundPlayed;
        private MaterialPropertyBlock auraProps;
        private MaterialPropertyBlock eyeProps;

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
            secondDeadSoundPlayed = false;
            hasInited = true;

            if (Map != null && Position.InBounds(Map))
            {
                LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Dead1, this);
                Vector3 center = Position.ToVector3Shifted();
                FleckMaker.ThrowSmoke(center, Map, 1.8f);
                FleckMaker.ThrowMicroSparks(center, Map);
                SchadenfreudeVfxUtility.SpawnBloodBurst(Map, center, Rand.Range(0f, 360f), scale: 1.35f, lifeTicks: 24);
                SchadenfreudeVfxUtility.SpawnBloodBurst(Map, center, Rand.Range(0f, 360f), scale: 1.15f, lifeTicks: 22);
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
            if (!secondDeadSoundPlayed && elapsed >= 42)
            {
                secondDeadSoundPlayed = true;
                LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Dead2, this);
                Vector3 center = Position.ToVector3Shifted();
                FleckMaker.ThrowMicroSparks(center, Map);
                FleckMaker.ThrowSmoke(center, Map, 1.3f);
            }
            else if (elapsed > 0 && elapsed < TotalDurationTicks - 10 && elapsed % 15 == 0)
            {
                Vector3 center = Position.ToVector3Shifted() + new Vector3(Rand.Range(-0.45f, 0.45f), 0f, Rand.Range(-0.35f, 0.45f));
                FleckMaker.ThrowMicroSparks(center, Map);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!hasInited || SchadenfreudeMaterials.KeyholeAuraMat == null)
            {
                return;
            }

            int elapsed = Mathf.Clamp((Find.TickManager?.TicksGame ?? startTick) - startTick, 0, TotalDurationTicks);
            float t = elapsed / (float)TotalDurationTicks;
            float alpha = Mathf.Pow(1f - t, 1.15f);
            if (alpha <= 0.01f)
            {
                return;
            }

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;
            auraProps ??= new MaterialPropertyBlock();
            auraProps.SetColor(SchadenfreudeMaterials.PropColor, new Color(0.55f, 0.65f, 0.72f, 1.0f));
            auraProps.SetColor(SchadenfreudeMaterials.PropDangerColor, new Color(0.92f, 0.08f, 0.12f, 1.0f));
            auraProps.SetColor(SchadenfreudeMaterials.PropCoreColor, new Color(1.0f, 0.85f, 0.85f, 1.0f));
            auraProps.SetFloat(SchadenfreudeMaterials.PropProgress, t);
            auraProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, elapsed / 60f);
            auraProps.SetFloat(SchadenfreudeMaterials.PropAlpha, alpha * 0.90f);
            auraProps.SetFloat(SchadenfreudeMaterials.PropMode, 1f);

            float sz = Mathf.Lerp(2.85f, 0.65f, t);
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(drawLoc.x, alt, drawLoc.z),
                Quaternion.identity,
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, mat, SchadenfreudeMaterials.KeyholeAuraMat, 0, null, 0, auraProps);

            if (SchadenfreudeMaterials.KeyholeEyeMat != null)
            {
                eyeProps ??= new MaterialPropertyBlock();
                eyeProps.SetColor(ShaderPropertyIDs.Color, new Color(1f - t * 0.6f, 0.7f * (1f - t), 0.7f * (1f - t), alpha * 0.85f));
                float eyeSz = Mathf.Lerp(1.35f, 0.35f, t);
                Matrix4x4 eyeMat = Matrix4x4.TRS(
                    new Vector3(drawLoc.x, alt + 0.02f, drawLoc.z),
                    Quaternion.identity,
                    new Vector3(eyeSz, 1f, eyeSz));
                Graphics.DrawMesh(MeshPool.plane10, eyeMat, SchadenfreudeMaterials.KeyholeEyeMat, 0, null, 0, eyeProps);
            }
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
            Scribe_Values.Look(ref startTick, "sfDeadStartTick", 0);
            Scribe_Values.Look(ref secondDeadSoundPlayed, "sfDeadSfx2", false);
        }
    }
}
