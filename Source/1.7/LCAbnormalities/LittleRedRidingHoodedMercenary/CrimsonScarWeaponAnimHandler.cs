using System;
using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 赤红疤痕（EgoWeapon_LittleRedRidingHoodedMercenary）双持武器（左手猩红手炮 + 右手弯镰）与
    /// 「猩红狩猎连射」主动技能动画处理器，还原参考视频与 skeleton #223139 动作节奏。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class CrimsonScarWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_LittleRedRidingHoodedMercenary";

        public const string ClipRangeShot = "CrimsonScar_RangeShot";
        public const string ClipMeleeSlash = "CrimsonScar_MeleeSlash";
        public const string ClipSkillWarmup = "CrimsonScar_SkillWarmup";
        public const string ClipSkillClose = "CrimsonScar_SkillClose";
        public const string ClipSkillRanged = "CrimsonScar_SkillRanged";

        private static readonly Material GunMat;
        private static readonly Material SickleMat;

        private static readonly Vector2 GunDrawSize = new Vector2(0.86f, 0.86f);
        private static readonly Vector2 SickleDrawSize = new Vector2(0.92f, 0.92f);

        private static readonly Color CrimsonGhostTint = new Color(1.0f, 0.24f, 0.26f, 0.85f);

        static CrimsonScarWeaponAnimHandler()
        {
            Texture2D gunTex = ContentFinder<Texture2D>.Get("Things/Item/Equipment/WeaponRanged/EgoWeapon_CrimsonScar_Gun", reportFailure: false);
            Texture2D sickleTex = ContentFinder<Texture2D>.Get("Things/Item/Equipment/WeaponRanged/EgoWeapon_CrimsonScar_Sickle", reportFailure: false);

            if (gunTex != null)
            {
                GunMat = MaterialPool.MatFrom(new MaterialRequest
                {
                    mainTex = gunTex,
                    shader = ShaderDatabase.Cutout,
                    color = Color.white
                });
            }

            if (sickleTex != null)
            {
                SickleMat = MaterialPool.MatFrom(new MaterialRequest
                {
                    mainTex = sickleTex,
                    shader = ShaderDatabase.Cutout,
                    color = Color.white
                });
            }
        }

        // === Normal Range Shot (34 ticks): sharp upward muzzle-flip recoil ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, 0f, 0f, 0f),
            new BodyKeyframe(3f, -0.06f, 0.01f, -5f),
            new BodyKeyframe(14f, -0.03f, 0f, -2f),
            new BodyKeyframe(34f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotGun =
        {
            new WeaponKeyframe(0f, 0.36f, -0.02f, 2f, 1.0f),
            new WeaponKeyframe(4f, 0.28f, 0.14f, -68f, 1.04f),
            new WeaponKeyframe(12f, 0.31f, 0.09f, -46f, 1.02f),
            new WeaponKeyframe(22f, 0.35f, 0.02f, -12f, 1.0f),
            new WeaponKeyframe(34f, 0.36f, -0.02f, 2f, 1.0f)
        };

        // === Normal Melee Slash (48 ticks): overhead sickle arc + forward lunge ===
        private static readonly BodyKeyframe[] MeleeSlashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(10f, -0.08f, 0.02f, -9f),
            new BodyKeyframe(18f, 0.14f, -0.01f, 11f),
            new BodyKeyframe(28f, 0.12f, 0f, 8f),
            new BodyKeyframe(48f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeSlashSickle =
        {
            new WeaponKeyframe(0f, -0.10f, -0.12f, -20f, 1.0f),
            new WeaponKeyframe(10f, -0.14f, 0.34f, -135f, 1.06f),
            new WeaponKeyframe(18f, 0.42f, -0.04f, 58f, 1.12f),
            new WeaponKeyframe(26f, 0.44f, -0.12f, 68f, 1.06f),
            new WeaponKeyframe(48f, -0.18f, -0.18f, -24f, 1.0f)
        };

        // === Skill Warmup (normalized 0..1): tight predatory crouch ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.0f, 0f, 0f, 0f),
            new BodyKeyframe(0.6f, -0.08f, -0.02f, -8f),
            new BodyKeyframe(1.0f, -0.10f, -0.03f, -10f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupGun =
        {
            new WeaponKeyframe(0.0f, 0.32f, -0.08f, 18f, 1.0f),
            new WeaponKeyframe(1.0f, 0.36f, -0.02f, 0f, 1.02f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupSickle =
        {
            new WeaponKeyframe(0.0f, -0.18f, -0.18f, -24f, 1.0f),
            new WeaponKeyframe(1.0f, -0.14f, 0.34f, -132f, 1.06f)
        };

        // === Skill Close Combo (126 ticks): double sickle cross-slash (ticks 8, 54) + twin point-blank shots (ticks 86, 106) ===
        private static readonly BodyKeyframe[] SkillCloseBody =
        {
            new BodyKeyframe(0f, -0.10f, -0.02f, -10f),
            new BodyKeyframe(3f, -0.02f, 0.01f, 0f),
            new BodyKeyframe(9f, 0.20f, -0.02f, 14f),
            new BodyKeyframe(32f, 0.14f, 0f, 10f),
            new BodyKeyframe(44f, 0.04f, 0.01f, -4f),
            new BodyKeyframe(54f, 0.24f, -0.02f, 16f),
            new BodyKeyframe(74f, 0.08f, 0f, 4f),
            new BodyKeyframe(86f, -0.02f, 0.01f, -6f),
            new BodyKeyframe(96f, 0.02f, 0f, 0f),
            new BodyKeyframe(106f, -0.06f, 0.01f, -8f),
            new BodyKeyframe(126f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillCloseSickle =
        {
            new WeaponKeyframe(0f, -0.14f, 0.34f, -132f, 1.06f),
            new WeaponKeyframe(3f, 0.12f, 0.36f, -64f, 1.12f),
            new WeaponKeyframe(9f, 0.48f, -0.08f, 64f, 1.16f),
            new WeaponKeyframe(30f, 0.44f, -0.16f, 76f, 1.08f),
            new WeaponKeyframe(44f, 0.22f, -0.24f, 84f, 1.06f),
            new WeaponKeyframe(54f, 0.46f, 0.28f, -88f, 1.16f),
            new WeaponKeyframe(68f, 0.10f, 0.22f, -110f, 1.04f),
            new WeaponKeyframe(80f, -0.18f, -0.18f, -24f, 1.0f),
            new WeaponKeyframe(126f, -0.18f, -0.18f, -24f, 1.0f)
        };

        private static readonly WeaponKeyframe[] SkillCloseGun =
        {
            new WeaponKeyframe(0f, 0.20f, -0.14f, 28f, 1.0f),
            new WeaponKeyframe(72f, 0.22f, -0.12f, 24f, 1.0f),
            new WeaponKeyframe(82f, 0.38f, -0.02f, 2f, 1.02f),
            new WeaponKeyframe(86f, 0.28f, 0.16f, -72f, 1.06f),
            new WeaponKeyframe(96f, 0.36f, 0.01f, -8f, 1.02f),
            new WeaponKeyframe(102f, 0.38f, -0.02f, 0f, 1.02f),
            new WeaponKeyframe(106f, 0.26f, 0.18f, -78f, 1.08f),
            new WeaponKeyframe(116f, 0.34f, 0.04f, -16f, 1.0f),
            new WeaponKeyframe(126f, 0.32f, -0.08f, 18f, 1.0f)
        };

        // === Skill Ranged Combo (108 ticks): twin shots (ticks 4, 26) + spinning boomerang sickle throw (ticks 56..98) ===
        private static readonly BodyKeyframe[] SkillRangedBody =
        {
            new BodyKeyframe(0f, 0f, 0f, 0f),
            new BodyKeyframe(4f, -0.07f, 0.01f, -6f),
            new BodyKeyframe(18f, 0f, 0f, 0f),
            new BodyKeyframe(26f, -0.08f, 0.01f, -7f),
            new BodyKeyframe(44f, 0f, 0f, 0f),
            new BodyKeyframe(64f, -0.12f, 0.02f, -12f),
            new BodyKeyframe(74f, 0.16f, -0.01f, 14f),
            new BodyKeyframe(92f, 0.08f, 0f, 6f),
            new BodyKeyframe(108f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillRangedGun =
        {
            new WeaponKeyframe(0f, 0.36f, -0.02f, 2f, 1.02f),
            new WeaponKeyframe(4f, 0.26f, 0.15f, -70f, 1.06f),
            new WeaponKeyframe(16f, 0.36f, 0f, -4f, 1.02f),
            new WeaponKeyframe(22f, 0.38f, -0.02f, 0f, 1.02f),
            new WeaponKeyframe(26f, 0.25f, 0.17f, -74f, 1.06f),
            new WeaponKeyframe(40f, 0.35f, -0.02f, 2f, 1.0f),
            new WeaponKeyframe(64f, 0.22f, -0.12f, 28f, 1.0f),
            new WeaponKeyframe(96f, 0.30f, -0.08f, 18f, 1.0f),
            new WeaponKeyframe(108f, 0.32f, -0.08f, 18f, 1.0f)
        };

        private static readonly WeaponKeyframe[] SkillRangedSickle =
        {
            new WeaponKeyframe(0f, -0.18f, -0.18f, -24f, 1.0f),
            new WeaponKeyframe(46f, -0.18f, -0.16f, -26f, 1.0f),
            new WeaponKeyframe(64f, -0.18f, 0.38f, -138f, 1.08f),
            new WeaponKeyframe(74f, 0.44f, 0.08f, 22f, 1.12f),
            new WeaponKeyframe(98f, 0.22f, -0.12f, -12f, 1.02f),
            new WeaponKeyframe(108f, -0.18f, -0.18f, -24f, 1.0f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null || EgoWeaponAnimationManager.IsPlaying(attacker, "CrimsonScar_Skill"))
            {
                return;
            }

            bool berserk = attacker.health?.summaryHealth != null && attacker.health.summaryHealth.SummaryHealthPercent < 0.55f;
            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(
                attacker,
                weapon,
                ClipMeleeSlash,
                48,
                aimAngle,
                variant: berserk ? 1 : 0);
        }

        public EgoWeaponBodyPose EvaluateBodyPose(EgoWeaponAnimPlayback playback, float elapsedTicks)
        {
            if (playback == null)
            {
                return EgoWeaponBodyPose.None;
            }

            BodyKeyframe kf;
            switch (playback.ClipId)
            {
                case ClipRangeShot:
                    kf = EgoWeaponAnimationUtility.SampleBody(RangeShotBody, elapsedTicks);
                    break;
                case ClipMeleeSlash:
                    kf = EgoWeaponAnimationUtility.SampleBody(MeleeSlashBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks)));
                    break;
                case ClipSkillClose:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillCloseBody, elapsedTicks);
                    break;
                case ClipSkillRanged:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillRangedBody, elapsedTicks);
                    break;
                default:
                    return EgoWeaponBodyPose.None;
            }

            return EgoWeaponAnimationUtility.ToWorldBodyPose(kf.OffsetX, kf.OffsetZ, kf.LeanDeg, playback.FacingLeft);
        }

        public bool TryDrawWeapon(in EgoWeaponDrawContext ctx)
        {
            Material gunMat = GunMat ?? ctx.Weapon.Graphic?.MatSingleFor(ctx.Weapon);
            Material sickleMat = SickleMat;
            if (gunMat == null)
            {
                return false;
            }

            float baseAlt = ctx.BaseDrawPos.y;
            float frontAlt = baseAlt + 0.015f;
            float backAlt = baseAlt - 0.015f;

            if (ctx.ActiveAnim == null)
            {
                float gunPosX = ctx.IsAiming ? 0.36f : 0.30f;
                float gunPosZ = ctx.IsAiming ? -0.02f : -0.14f;
                float gunAngle = ComputeAimLocalTilt(ctx.AimAngleDeg, ctx.FacingLeft, ctx.IsAiming ? 0f : 30f);

                float idleBob = Mathf.Sin((Find.TickManager?.TicksGame ?? 0) * 0.08f) * 3.5f;
                if (sickleMat != null)
                {
                    EgoWeaponAnimationUtility.DrawWeaponSprite(
                        sickleMat,
                        ctx.BaseDrawPos,
                        backAlt,
                        -0.20f,
                        -0.16f,
                        -22f + idleBob,
                        SickleDrawSize,
                        ctx.FacingLeft);
                }

                EgoWeaponAnimationUtility.DrawWeaponSprite(
                    gunMat,
                    ctx.BaseDrawPos,
                    frontAlt,
                    gunPosX,
                    gunPosZ,
                    gunAngle,
                    GunDrawSize,
                    ctx.FacingLeft);

                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe gk = EgoWeaponAnimationUtility.SampleWeapon(RangeShotGun, t);
                    float aimTilt = ComputeAimLocalTilt(ctx.AimAngleDeg, ctx.FacingLeft, 0f);
                    if (sickleMat != null)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponSprite(sickleMat, ctx.BaseDrawPos, backAlt, -0.20f, -0.16f, -24f, SickleDrawSize, ctx.FacingLeft);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(gunMat, ctx.BaseDrawPos, frontAlt, gk.PosX, gk.PosZ, gk.AngleDeg + aimTilt, GunDrawSize, ctx.FacingLeft, gk.Scale);
                    return true;
                }

                case ClipMeleeSlash:
                {
                    WeaponKeyframe sk = EgoWeaponAnimationUtility.SampleWeapon(MeleeSlashSickle, t);
                    if (sickleMat != null)
                    {
                        if (t >= 10f && t <= 27f)
                        {
                            EgoWeaponAnimationUtility.DrawWeaponAfterimages(sickleMat, MeleeSlashSickle, t, ctx.BaseDrawPos, frontAlt, SickleDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                        }
                        EgoWeaponAnimationUtility.DrawWeaponSprite(sickleMat, ctx.BaseDrawPos, frontAlt, sk.PosX, sk.PosZ, sk.AngleDeg, SickleDrawSize, ctx.FacingLeft, sk.Scale);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(gunMat, ctx.BaseDrawPos, backAlt, 0.22f, -0.14f, 26f, GunDrawSize, ctx.FacingLeft);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe gk = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupGun, prog);
                    WeaponKeyframe sk = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupSickle, prog);
                    if (sickleMat != null)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponSprite(sickleMat, ctx.BaseDrawPos, frontAlt, sk.PosX, sk.PosZ, sk.AngleDeg, SickleDrawSize, ctx.FacingLeft, sk.Scale);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(gunMat, ctx.BaseDrawPos, backAlt, gk.PosX, gk.PosZ, gk.AngleDeg, GunDrawSize, ctx.FacingLeft, gk.Scale);
                    return true;
                }

                case ClipSkillClose:
                {
                    WeaponKeyframe sk = EgoWeaponAnimationUtility.SampleWeapon(SkillCloseSickle, t);
                    WeaponKeyframe gk = EgoWeaponAnimationUtility.SampleWeapon(SkillCloseGun, t);
                    bool sickleActive = t < 78f;

                    if (sickleMat != null)
                    {
                        if ((t >= 1f && t <= 16f) || (t >= 44f && t <= 62f))
                        {
                            EgoWeaponAnimationUtility.DrawWeaponAfterimages(sickleMat, SkillCloseSickle, t, ctx.BaseDrawPos, frontAlt, SickleDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                        }
                        EgoWeaponAnimationUtility.DrawWeaponSprite(sickleMat, ctx.BaseDrawPos, sickleActive ? frontAlt : backAlt, sk.PosX, sk.PosZ, sk.AngleDeg, SickleDrawSize, ctx.FacingLeft, sk.Scale);
                    }

                    float gunAim = t >= 76f ? ComputeAimLocalTilt(ctx.AimAngleDeg, ctx.FacingLeft, 0f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(gunMat, ctx.BaseDrawPos, sickleActive ? backAlt : frontAlt, gk.PosX, gk.PosZ, gk.AngleDeg + gunAim, GunDrawSize, ctx.FacingLeft, gk.Scale);
                    return true;
                }

                case ClipSkillRanged:
                {
                    WeaponKeyframe gk = EgoWeaponAnimationUtility.SampleWeapon(SkillRangedGun, t);
                    WeaponKeyframe sk = EgoWeaponAnimationUtility.SampleWeapon(SkillRangedSickle, t);
                    float gunAim = t < 56f ? ComputeAimLocalTilt(ctx.AimAngleDeg, ctx.FacingLeft, 0f) : 0f;

                    EgoWeaponAnimationUtility.DrawWeaponSprite(gunMat, ctx.BaseDrawPos, t < 56f ? frontAlt : backAlt, gk.PosX, gk.PosZ, gk.AngleDeg + gunAim, GunDrawSize, ctx.FacingLeft, gk.Scale);

                    // Hide held sickle while the boomerang sickle is flying (ticks 74..98)
                    if (sickleMat != null && (t < 74f || t >= 98f))
                    {
                        if (t >= 64f && t < 74f)
                        {
                            EgoWeaponAnimationUtility.DrawWeaponAfterimages(sickleMat, SkillRangedSickle, t, ctx.BaseDrawPos, frontAlt, SickleDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                        }
                        EgoWeaponAnimationUtility.DrawWeaponSprite(sickleMat, ctx.BaseDrawPos, t >= 56f ? frontAlt : backAlt, sk.PosX, sk.PosZ, sk.AngleDeg, SickleDrawSize, ctx.FacingLeft, sk.Scale);
                    }
                    return true;
                }

                default:
                    return false;
            }
        }

        private static float ComputeAimLocalTilt(float aimAngleDeg, bool facingLeft, float idleFallbackTilt)
        {
            if (Mathf.Abs(Mathf.Sin(aimAngleDeg * Mathf.Deg2Rad)) < 0.08f)
            {
                return idleFallbackTilt;
            }

            float norm = ((aimAngleDeg % 360f) + 360f) % 360f;
            float tilt = facingLeft ? (270f - norm) : (norm - 90f);
            return Mathf.Clamp(tilt, -55f, 55f) + idleFallbackTilt * 0.25f;
        }
    }
}
