using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// 魔弹双层钢蓝符文传送门特效（参考脑叶解包 FreischutzWeapon matanjin_1 & matanjin_2）：
    /// 还原原版细腻克制的几何符文质感，蓄力展开并在击发瞬间利落收束闭合。
    /// </summary>
    public class Thing_MagicBulletPortal : Thing
    {
        private Vector3 exactPos;
        private Vector3 aimDir = Vector3.right;
        private float portalScale = 1.12f;
        private bool isCursedSeventh;
        private bool isCharging;
        private bool burstTriggered;
        private int ageTicks;
        private int burstTick = -1;
        private int collapseDurationTicks = 14;
        private int maxLifetimeTicks = 180;
        private bool initialized;

        // Optional warmup tracking for E.G.O. Weapon colonist caster
        private Pawn trackedCaster;
        private Verb trackedVerb;
        private LocalTargetInfo trackedTarget;
        private float muzzleOffsetDist = 0.88f;

        private MaterialPropertyBlock outerProps;
        private MaterialPropertyBlock innerProps;
        private MaterialPropertyBlock glowProps;

        public void InitializeStatic(Vector3 pos, Vector3 dir, float scale, bool charging, bool cursedSeventh = false)
        {
            exactPos = pos.Yto0();
            aimDir = dir.Yto0().sqrMagnitude > 0.001f ? dir.Yto0().normalized : Vector3.right;
            portalScale = Mathf.Max(0.45f, scale);
            isCharging = charging;
            isCursedSeventh = cursedSeventh;
            burstTriggered = !charging;
            ageTicks = 0;
            burstTick = charging ? -1 : 0;
            collapseDurationTicks = charging ? 14 : 20;
            maxLifetimeTicks = charging ? 220 : 28;
            trackedCaster = null;
            trackedVerb = null;
            initialized = true;
        }

        public void InitializeForWarmup(Pawn caster, Verb verb, LocalTargetInfo target, float scale = 0.82f)
        {
            trackedCaster = caster;
            trackedVerb = verb;
            trackedTarget = target;
            muzzleOffsetDist = 0.86f;
            Vector3 cPos = caster != null ? caster.DrawPos.Yto0() : Position.ToVector3Shifted().Yto0();
            Vector3 tPos = target.IsValid ? target.CenterVector3.Yto0() : (cPos + Vector3.right);
            Vector3 d = (tPos - cPos).Yto0();
            if (d.sqrMagnitude < 0.01f) d = Vector3.right;
            d.Normalize();

            InitializeStatic(cPos + d * muzzleOffsetDist, d, scale, charging: true, cursedSeventh: false);
            maxLifetimeTicks = 200;
        }

        public void TriggerFireBurst()
        {
            if (burstTriggered)
            {
                return;
            }

            isCharging = false;
            burstTriggered = true;
            burstTick = ageTicks;
        }

        public void CancelEarly()
        {
            if (!burstTriggered)
            {
                isCharging = false;
                burstTriggered = true;
                burstTick = ageTicks;
                collapseDurationTicks = 10;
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

            // Track E.G.O. weapon colonist warmup stance
            if (trackedCaster != null && !burstTriggered)
            {
                if (trackedCaster.Destroyed || trackedCaster.Dead || !trackedCaster.Spawned)
                {
                    CancelEarly();
                }
                else
                {
                    Stance_Warmup warmup = trackedCaster.stances?.curStance as Stance_Warmup;
                    if (warmup == null || (trackedVerb != null && warmup.verb != trackedVerb))
                    {
                        CancelEarly();
                    }
                    else
                    {
                        Vector3 cPos = trackedCaster.DrawPos.Yto0();
                        Vector3 tPos = trackedTarget.IsValid ? trackedTarget.CenterVector3.Yto0() : (cPos + aimDir);
                        Vector3 d = (tPos - cPos).Yto0();
                        if (d.sqrMagnitude > 0.01f)
                        {
                            aimDir = d.normalized;
                        }
                        exactPos = cPos + aimDir * muzzleOffsetDist;
                    }
                }
            }

            if (burstTriggered && burstTick >= 0 && (ageTicks - burstTick) >= collapseDurationTicks)
            {
                Destroy();
                return;
            }

            if (ageTicks >= maxLifetimeTicks)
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

            float ageSecs = ageTicks / 60f;
            float openFrac = Mathf.Clamp01(ageTicks / 12f);
            float openEase = 1f - Mathf.Pow(1f - openFrac, 3f);

            float scaleMult = openEase;
            float alpha = openEase;
            float pulse = 0.85f + 0.12f * Mathf.Sin(ageSecs * 14f);

            if (burstTriggered && burstTick >= 0)
            {
                float postT = Mathf.Clamp01((ageTicks - burstTick) / (float)Mathf.Max(1, collapseDurationTicks));
                // Composed crisp flash then sharp collapse matching FreischutzWeapon Attack_01
                pulse = 1.0f + Mathf.Exp(-postT * 7.0f) * 0.45f;
                scaleMult = Mathf.Lerp(1.06f, 0.02f, Mathf.Pow(postT, 1.3f));
                alpha = Mathf.Pow(1f - postT, 1.35f);
            }
            else if (isCharging)
            {
                float jitter = 1f + 0.025f * Mathf.Sin(ageSecs * 26f);
                scaleMult *= jitter;
            }

            if (alpha <= 0.01f || scaleMult <= 0.01f)
            {
                return;
            }

            Quaternion portalRot = Quaternion.LookRotation(aimDir, Vector3.up) * Quaternion.AngleAxis(90f, Vector3.up);
            float baseAlt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            Color mainCol = isCursedSeventh
                ? new Color(0.46f, 0.30f, 0.82f, 1.0f)
                : new Color(0.32f, 0.56f, 0.88f, 1.0f);
            Color rimCol = isCursedSeventh
                ? new Color(0.86f, 0.74f, 0.98f, 1.0f)
                : new Color(0.76f, 0.90f, 1.0f, 1.0f);

            // Layer 0: Restrained soft cobalt halo behind the geometric rings
            if (MagicBulletMaterials.PortalGlowMat != null)
            {
                glowProps ??= new MaterialPropertyBlock();
                Color glowCol = mainCol;
                glowCol.a = alpha * 0.24f;
                glowProps.SetColor(MagicBulletMaterials.PropColor, glowCol);

                float glowSize = portalScale * scaleMult * 1.12f;
                Matrix4x4 glowMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, baseAlt - 0.01f, exactPos.z),
                    portalRot,
                    new Vector3(glowSize * 0.58f, 1f, glowSize));
                Graphics.DrawMesh(MeshPool.plane10, glowMat, MagicBulletMaterials.PortalGlowMat, 0, null, 0, glowProps);
            }

            // Layer 1: Outer runic gate (matanjin_2)
            if (MagicBulletMaterials.PortalOuterMat != null)
            {
                outerProps ??= new MaterialPropertyBlock();
                outerProps.SetColor(MagicBulletMaterials.PropColor, mainCol);
                outerProps.SetColor(MagicBulletMaterials.PropRimColor, rimCol);
                outerProps.SetFloat(MagicBulletMaterials.PropAgeSecs, ageSecs);
                outerProps.SetFloat(MagicBulletMaterials.PropAlpha, alpha * 0.92f);
                outerProps.SetFloat(MagicBulletMaterials.PropPulse, pulse);

                float outerSz = portalScale * scaleMult * 1.05f;
                Matrix4x4 outerMat = Matrix4x4.TRS(
                    new Vector3(exactPos.x, baseAlt, exactPos.z),
                    portalRot,
                    new Vector3(outerSz, 1f, outerSz));
                Graphics.DrawMesh(MeshPool.plane10, outerMat, MagicBulletMaterials.PortalOuterMat, 0, null, 0, outerProps);
            }

            // Layer 2: Inner forward runic gate (matanjin_1) slightly ahead along aimDir
            if (MagicBulletMaterials.PortalInnerMat != null)
            {
                float innerOpen = Mathf.Clamp01((ageTicks - 4) / 10f);
                float innerScale = (burstTriggered ? scaleMult * 0.68f : scaleMult * 0.64f * innerOpen);
                if (innerScale > 0.02f)
                {
                    innerProps ??= new MaterialPropertyBlock();
                    innerProps.SetColor(MagicBulletMaterials.PropColor, mainCol);
                    innerProps.SetColor(MagicBulletMaterials.PropRimColor, rimCol);
                    innerProps.SetFloat(MagicBulletMaterials.PropAgeSecs, -ageSecs * 1.25f);
                    innerProps.SetFloat(MagicBulletMaterials.PropAlpha, alpha * 0.88f);
                    innerProps.SetFloat(MagicBulletMaterials.PropPulse, pulse);

                    Vector3 innerPos = exactPos + aimDir * (0.24f * portalScale * scaleMult);
                    float innerSz = portalScale * innerScale;
                    Matrix4x4 innerMat = Matrix4x4.TRS(
                        new Vector3(innerPos.x, baseAlt + 0.015f, innerPos.z),
                        portalRot,
                        new Vector3(innerSz, 1f, innerSz));
                    Graphics.DrawMesh(MeshPool.plane10, innerMat, MagicBulletMaterials.PortalInnerMat, 0, null, 0, innerProps);
                }
            }
        }
    }
}
