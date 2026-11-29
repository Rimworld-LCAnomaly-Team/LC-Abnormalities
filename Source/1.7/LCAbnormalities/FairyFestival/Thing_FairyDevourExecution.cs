using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// 精灵盛宴嫉妒分食处决演出（还原解包 fairyAgentDead 死亡动画）：
    /// 阶段 1（0~22t）：环绕小精灵由翠绿骤然转为嗜血猩红并向受害者扑拢；
    /// 阶段 2（22~118t）：自定义 GLSL 血雾漩涡 + 撕咬利爪闪光 + 4 只染血小精灵高频扑咬 + 红光球爆闪 + 血迹飞溅；
    /// 阶段 3（118~150t）：饱餐消散。
    /// </summary>
    public class Thing_FairyDevourExecution : Thing
    {
        private Vector3 exactPos;
        private int ageTicks;
        private const int DurationTicks = 150;
        private bool initialized;
        private MaterialPropertyBlock feastProps;
        private MaterialPropertyBlock spriteProps;

        public void Initialize(Vector3 pos)
        {
            exactPos = pos.Yto0();
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;

            // Periodic bloody chomp bursts & gore flecks during the feeding frenzy (ticks 20..115)
            if (Map != null && ageTicks >= 20 && ageTicks <= 115 && (ageTicks % 18 == 2))
            {
                IntVec3 cell = exactPos.ToIntVec3().ClampInsideMap(Map);
                Vector3 jitter = new Vector3(Rand.Range(-0.45f, 0.45f), 0f, Rand.Range(-0.35f, 0.45f));
                FleckMaker.ThrowDustPuffThick(exactPos + jitter, Map, 1.35f, new Color(0.75f, 0.06f, 0.09f));
                FleckMaker.ThrowMicroSparks(exactPos + jitter * 0.6f, Map);

                FairyFestivalVfxUtility.SpawnWingbeatSlash(
                    Map,
                    exactPos + jitter * 0.35f,
                    Rand.Range(0f, 360f),
                    scale: Rand.Range(1.35f, 1.85f),
                    flipSweep: (ageTicks % 36) == 2,
                    crimsonFeastMode: true,
                    durationTicks: 14);

                if (cell.InBounds(Map))
                {
                    IntVec3 bloodCell = (cell + GenRadial.RadialPattern[Rand.Range(0, 9)]).ClampInsideMap(Map);
                    if (bloodCell.InBounds(Map) && RimWorld.ThingDefOf.Filth_Blood != null)
                    {
                        FilthMaker.TryMakeFilth(bloodCell, Map, RimWorld.ThingDefOf.Filth_Blood);
                    }
                }

                if (Find.CurrentMap == Map && Find.CameraDriver != null)
                {
                    Find.CameraDriver.shaker.DoShake(0.32f);
                }
            }

            if (ageTicks >= DurationTicks)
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
            float ageSecs = ageTicks / 60f;
            float fadeIn = Mathf.Clamp01(ageTicks / 12f);
            float fadeOut = t > 0.74f ? Mathf.Clamp01(1f - (t - 0.74f) / 0.26f) : 1f;
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            float frenzy = (ageTicks >= 18 && ageTicks <= 120) ? 1.25f : 0.45f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;

            // 1. Swirling crimson-mint predatory feast vortex & gore mark shader
            if (FairyFestivalMaterials.DevourFeastMat != null)
            {
                feastProps ??= new MaterialPropertyBlock();
                feastProps.SetColor(FairyFestivalMaterials.PropColor, new Color(0.94f, 0.08f, 0.12f, 1.0f));
                feastProps.SetColor(FairyFestivalMaterials.PropMintColor, new Color(0.30f, 0.98f, 0.68f, 1.0f));
                feastProps.SetColor(FairyFestivalMaterials.PropVoidColor, new Color(0.11f, 0.01f, 0.02f, 0.90f));
                feastProps.SetFloat(FairyFestivalMaterials.PropProgress, t);
                feastProps.SetFloat(FairyFestivalMaterials.PropAgeSecs, ageSecs);
                feastProps.SetFloat(FairyFestivalMaterials.PropAlpha, alpha);
                feastProps.SetFloat(FairyFestivalMaterials.PropFrenzy, frenzy);

                float vortexSz = Mathf.Lerp(1.65f, 2.85f, 1f - Mathf.Pow(1f - t, 2f));
                Matrix4x4 feastMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, alt - 0.01f, exactPos.z),
                    Quaternion.identity,
                    new Vector3(vortexSz, 1f, vortexSz));
                Graphics.DrawMesh(MeshPool.plane10, feastMat, FairyFestivalMaterials.DevourFeastMat, 0, null, 0, feastProps);
            }

            // 2. Four blood-stained devouring mini fairies + glowing crimson orbs (effect_eating/light)
            bool isCrimson = ageTicks >= 16;
            float converge = Mathf.Clamp01(ageTicks / 24f);
            spriteProps ??= new MaterialPropertyBlock();
            spriteProps.SetColor(FairyFestivalMaterials.PropColor, new Color(1f, 1f, 1f, alpha));

            for (int i = 0; i < 4; i++)
            {
                float speed = isCrimson ? (7.5f + i * 1.1f) : 2.6f;
                float ang = ageSecs * speed + i * 1.570796f;
                float lunge = isCrimson ? (0.18f + 0.36f * Mathf.Abs(Mathf.Sin(ageSecs * (9.5f + i * 1.3f) + i))) : Mathf.Lerp(0.85f, 0.32f, converge);
                float ox = Mathf.Cos(ang) * lunge;
                float oz = Mathf.Sin(ang) * lunge * 0.72f + 0.16f + 0.14f * Mathf.Sin(ageSecs * 11f + i * 2.1f);
                Vector3 fPos = new Vector3(exactPos.x + ox, alt + 0.02f + i * 0.004f, exactPos.z + oz);

                // Red devouring orb flare (matching fairyAgentDead effect_eating/light)
                if (isCrimson && FairyFestivalMaterials.RedOrbMat != null)
                {
                    float orbPulse = 0.62f + 0.32f * Mathf.Sin(ageSecs * 14f + i * 1.6f);
                    Matrix4x4 orbMat = Matrix4x4.TRS(
                        new Vector3(fPos.x, fPos.y - 0.006f, fPos.z),
                        Quaternion.identity,
                        new Vector3(orbPulse, 1f, orbPulse));
                    Graphics.DrawMesh(MeshPool.plane10, orbMat, FairyFestivalMaterials.RedOrbMat, 0, null, 0, spriteProps);
                }

                int frameIdx = ((ageTicks / 2) + i * 2) % 8;
                Material mat = isCrimson
                    ? FairyFestivalMaterials.MiniFairyCrimsonMats[frameIdx]
                    : FairyFestivalMaterials.MiniFairyMats[frameIdx];
                if (mat != null)
                {
                    float chompScale = isCrimson
                        ? (0.54f + 0.10f * Mathf.Sin(ageSecs * 18f + i))
                        : 0.46f;
                    float tilt = Mathf.Sin(ageSecs * 15f + i * 1.7f) * 22f;
                    Matrix4x4 fMat = Matrix4x4.TRS(
                        fPos,
                        Quaternion.AngleAxis(tilt, Vector3.up),
                        new Vector3(chompScale, 1f, chompScale));
                    Graphics.DrawMesh(MeshPool.plane10, fMat, mat, 0, null, 0, spriteProps);
                }
            }
        }
    }
}
