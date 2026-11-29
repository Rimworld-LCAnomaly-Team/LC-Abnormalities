using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.HeartOfAspiration
{
    /// <summary>
    /// 佩戴渴望之心的殖民者专属活体特效：
    /// 1) 脚下随双倍心率脉动的猩红/绯紫/宝石金心律光环；
    /// 2) 悬浮于佩戴者肩侧、随 Lub-Dub 心跳律动收缩发光的迷你渴望之心实体；
    /// 3) 临近 60 秒躁动期时心率骤升、心脏剧烈震颤并迸发血色火星。
    /// </summary>
    public class Thing_HeartBearerAura : Thing
    {
        private Pawn bearer;
        private Thing toolEntity;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock auraProps;
        private MaterialPropertyBlock heartProps;

        public Pawn Bearer => bearer;

        public void Initialize(Pawn equipper, Thing sourceTool)
        {
            bearer = equipper;
            toolEntity = sourceTool;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || bearer == null || bearer.Destroyed || bearer.Dead || !bearer.Spawned || bearer.Map != Map)
            {
                Destroy();
                return;
            }

            CompHeartOfAspiration comp = (toolEntity as ThingWithComps)?.TryGetComp<CompHeartOfAspiration>();
            if (comp == null || !comp.IsEquipped || comp.ActiveEquipper != bearer)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (bearer.Position.InBounds(Map) && Position != bearer.Position)
            {
                Position = bearer.Position;
            }

            bool satisfied = comp.HasDealtCombatDamage;
            float restlessFrac = comp.RestlessFraction;

            int motePeriod = restlessFrac > 0.01f ? 10 : 22;
            if (ageTicks % motePeriod == 0)
            {
                Color moteCol = satisfied
                    ? new Color(1.0f, 0.54f, 0.26f)
                    : Color.Lerp(new Color(0.95f, 0.18f, 0.26f), new Color(0.98f, 0.14f, 0.56f), restlessFrac);
                FleckMaker.ThrowDustPuffThick(
                    bearer.DrawPos + new Vector3(Rand.Range(-0.32f, 0.32f), 0f, Rand.Range(-0.15f, 0.45f)),
                    Map,
                    restlessFrac > 0.01f ? 0.58f : 0.44f,
                    moteCol);

                if (restlessFrac > 0.35f)
                {
                    FleckMaker.ThrowMicroSparks(bearer.DrawPos, Map);
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || bearer == null || !bearer.Spawned)
            {
                return;
            }

            CompHeartOfAspiration comp = (toolEntity as ThingWithComps)?.TryGetComp<CompHeartOfAspiration>();
            if (comp == null || !comp.IsEquipped || comp.ActiveEquipper != bearer)
            {
                return;
            }

            bool satisfied = comp.HasDealtCombatDamage;
            float restless = comp.RestlessFraction;
            float ageSecs = ageTicks / 60f;
            float fadeIn = Mathf.Clamp01(ageTicks / 14f);

            // Doubled heartbeat when equipped; escalates rapidly during Restless warning
            float bpm = satisfied
                ? 1.45f
                : Mathf.Lerp(1.85f, 2.85f, restless);
            float beat = HeartOfAspirationMaterials.EvaluateLubDub(ageSecs, bpm);

            Color auraCol = satisfied
                ? new Color(0.98f, 0.42f, 0.22f, 0.88f)
                : Color.Lerp(new Color(0.96f, 0.16f, 0.26f, 0.90f), new Color(1.0f, 0.12f, 0.48f, 0.96f), restless);
            Color coreCol = satisfied
                ? new Color(1.0f, 0.92f, 0.68f, 1.0f)
                : new Color(1.0f, 0.82f, 0.86f, 1.0f);

            Vector3 p = bearer.DrawPos.Yto0();

            // 1. Underfoot rhythmic heartbeat pulse aura
            if (HeartOfAspirationMaterials.PulseAuraMat != null)
            {
                auraProps ??= new MaterialPropertyBlock();
                auraProps.SetColor(HeartOfAspirationMaterials.PropColor, auraCol);
                auraProps.SetColor(HeartOfAspirationMaterials.PropCoreColor, coreCol);
                auraProps.SetFloat(HeartOfAspirationMaterials.PropProgress, beat);
                auraProps.SetFloat(HeartOfAspirationMaterials.PropAgeSecs, ageSecs);
                auraProps.SetFloat(HeartOfAspirationMaterials.PropAlpha, fadeIn * (0.68f + 0.24f * beat));
                auraProps.SetFloat(HeartOfAspirationMaterials.PropIntensity, 1.15f + 0.45f * restless + 0.35f * beat);
                auraProps.SetFloat(HeartOfAspirationMaterials.PropMode, 0.0f);

                float ringSize = 1.48f + 0.22f * beat + 0.12f * restless;
                float groundAlt = AltitudeLayer.Blueprint.AltitudeFor() + 0.05f;
                Matrix4x4 aMat = Matrix4x4.TRS(
                    new Vector3(p.x, groundAlt, p.z - 0.04f),
                    Quaternion.identity,
                    new Vector3(ringSize, 1f, ringSize));
                Graphics.DrawMesh(MeshPool.plane10, aMat, HeartOfAspirationMaterials.PulseAuraMat, 0, null, 0, auraProps);
            }

            // 2. Floating miniature beating Heart of Aspiration beside/above the bearer
            if (HeartOfAspirationMaterials.HeartCoreMat != null)
            {
                float hoverZ = 0.72f + 0.06f * Mathf.Sin(ageSecs * 3.4f);
                float sideX = 0.34f + 0.04f * Mathf.Cos(ageSecs * 2.1f);
                float shakeX = restless > 0.01f ? Mathf.Sin(ageSecs * 48f) * 0.025f * restless : 0f;
                float shakeZ = restless > 0.01f ? Mathf.Cos(ageSecs * 55f) * 0.020f * restless : 0f;
                float heartScale = 0.46f * (1f + 0.22f * beat);

                heartProps ??= new MaterialPropertyBlock();
                heartProps.SetColor(HeartOfAspirationMaterials.PropColor, new Color(1f, 1f, 1f, fadeIn * 0.95f));
                heartProps.SetColor(HeartOfAspirationMaterials.PropGlowColor, new Color(1.0f, 0.18f, 0.24f, 1.0f));
                heartProps.SetFloat(HeartOfAspirationMaterials.PropAgeSecs, ageSecs);
                heartProps.SetFloat(HeartOfAspirationMaterials.PropBeatAmt, beat);
                heartProps.SetFloat(HeartOfAspirationMaterials.PropRestlessAmt, restless);
                heartProps.SetFloat(HeartOfAspirationMaterials.PropSatisfiedAmt, satisfied ? 1.0f : 0.0f);

                float overAlt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f;
                Matrix4x4 hMat = Matrix4x4.TRS(
                    new Vector3(p.x + sideX + shakeX, overAlt, p.z + hoverZ + shakeZ),
                    Quaternion.AngleAxis(Mathf.Sin(ageSecs * 3.2f) * 6f, Vector3.up),
                    new Vector3(heartScale, 1f, heartScale));
                Graphics.DrawMesh(MeshPool.plane10, hMat, HeartOfAspirationMaterials.HeartCoreMat, 0, null, 0, heartProps);
            }
        }
    }
}
