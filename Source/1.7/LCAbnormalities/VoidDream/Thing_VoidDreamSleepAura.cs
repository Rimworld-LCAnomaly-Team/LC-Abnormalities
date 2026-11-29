using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>
    /// 虚空催眠云与漂浮 Zzz 标记（绑定于 LC_VoidDreamSleep 昏睡目标）：
    /// 呈现托举沉睡者的梦幻云团与升腾 Z 字符；随着 60 秒噩梦倒计时逼近，云团由柔紫逐渐转为闪烁猩红噩梦脉冲。
    /// </summary>
    public class Thing_VoidDreamSleepAura : Thing
    {
        private Pawn sleeper;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock cloudProps;
        private MaterialPropertyBlock zProps;

        public Pawn TargetSleeper => sleeper;

        public void Initialize(Pawn victim)
        {
            sleeper = victim;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || sleeper == null || sleeper.Destroyed || sleeper.Dead || !sleeper.Spawned || sleeper.Map != Map)
            {
                Destroy();
                return;
            }

            Hediff sleepHediff = VoidDreamDefOf.LC_VoidDreamSleep != null
                ? sleeper.health?.hediffSet?.GetFirstHediffOfDef(VoidDreamDefOf.LC_VoidDreamSleep)
                : null;
            if (sleepHediff == null)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (sleeper.Position.InBounds(Map) && Position != sleeper.Position)
            {
                Position = sleeper.Position;
            }

            if (ageTicks % 32 == 0)
            {
                FleckMaker.ThrowDustPuffThick(sleeper.DrawPos + new Vector3(0f, 0f, 0.25f), Map, 0.48f, new Color(0.76f, 0.54f, 0.98f));
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || sleeper == null || !sleeper.Spawned || VoidDreamMaterials.SleepCloudMat == null)
            {
                return;
            }

            HediffWithComps hwc = sleeper.health?.hediffSet?.GetFirstHediffOfDef(VoidDreamDefOf.LC_VoidDreamSleep) as HediffWithComps;
            HediffComp_VoidDreamSleep sleepComp = hwc?.TryGetComp<HediffComp_VoidDreamSleep>();
            float danger = sleepComp != null ? sleepComp.DangerFraction : 0f;

            float ageSecs = ageTicks / 60f;
            float fadeIn = Mathf.Clamp01(ageTicks / 16f);
            Vector3 p = sleeper.DrawPos.Yto0();

            // Pass 1: Swirling hypnotic dream cloud halo underneath/around the sleeping colonist
            cloudProps ??= new MaterialPropertyBlock();
            cloudProps.SetColor(VoidDreamMaterials.PropColor, new Color(0.84f, 0.76f, 0.98f, 0.90f));
            cloudProps.SetColor(VoidDreamMaterials.PropDangerCol, new Color(0.92f, 0.16f, 0.44f, 0.96f));
            cloudProps.SetFloat(VoidDreamMaterials.PropAgeSecs, ageSecs);
            cloudProps.SetFloat(VoidDreamMaterials.PropAlpha, fadeIn);
            cloudProps.SetFloat(VoidDreamMaterials.PropDanger, danger);

            float cloudScale = 1.65f + 0.08f * Mathf.Sin(ageSecs * (2.6f + danger * 5.0f));
            float cloudAlt = AltitudeLayer.Blueprint.AltitudeFor() + 0.04f;
            Matrix4x4 cloudMat = Matrix4x4.TRS(
                new Vector3(p.x, cloudAlt, p.z - 0.08f),
                Quaternion.identity,
                new Vector3(cloudScale * 1.12f, 1f, cloudScale * 0.86f));
            Graphics.DrawMesh(MeshPool.plane10, cloudMat, VoidDreamMaterials.SleepCloudMat, 0, null, 0, cloudProps);

            // Pass 2: Two staggered floating bubbly 'Z' sleep glyphs drifting upward overhead
            if (VoidDreamMaterials.SleepZMat != null)
            {
                zProps ??= new MaterialPropertyBlock();
                float zAlt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;
                for (int i = 0; i < 2; i++)
                {
                    float phase = (ageSecs * 0.65f + i * 0.5f) % 1.0f;
                    float zAlpha = Mathf.Sin(phase * Mathf.PI) * fadeIn;
                    if (zAlpha <= 0.02f) continue;

                    float zSize = Mathf.Lerp(0.32f, 0.58f, phase);
                    float zx = p.x + 0.22f + 0.18f * Mathf.Sin(phase * 4.2f + i * 2.1f);
                    float zz = p.z + 0.58f + phase * 0.68f;
                    Color zTint = Color.Lerp(new Color(0.95f, 0.92f, 1.0f, zAlpha), new Color(1.0f, 0.42f, 0.64f, zAlpha), danger);
                    zProps.SetColor(VoidDreamMaterials.PropColor, zTint);

                    Matrix4x4 zMat = Matrix4x4.TRS(
                        new Vector3(zx, zAlt + i * 0.01f, zz),
                        Quaternion.AngleAxis(Mathf.Sin(phase * 5.0f) * 10f, Vector3.up),
                        new Vector3(zSize, 1f, zSize));
                    Graphics.DrawMesh(MeshPool.plane10, zMat, VoidDreamMaterials.SleepZMat, 0, null, 0, zProps);
                }
            }
        }
    }
}
