using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>
    /// 蕾蒂希娅（EgoWeapon_Laetitia）专属武器动画处理器：
    /// 贴图原图呈 0° 水平朝右。
    /// 支持复古卡宾步枪清脆点射回弹（ClipRangeShot）、近战枪托推击（ClipMeleeBash），
    /// 以及主动技能「送出礼物」的优雅心蕾蓄能（ClipSkillWarmup）与双拍连射礼赞（ClipSkillGift）。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class LaetitiaWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_Laetitia";

        public const string ClipRangeShot = "Laetitia_RangeShot";
        public const string ClipMeleeBash = "Laetitia_MeleeBash";
        public const string ClipSkillWarmup = "Laetitia_SkillWarmup";
        public const string ClipSkillGift = "Laetitia_SkillGift";

        private static readonly Vector2 RifleDrawSize = new Vector2(1.48f, 1.48f);
        private static readonly Color MagentaGhostTint = new Color(0.96f, 0.30f, 0.65f, 0.80f);

        // === Range Shot (28 ticks): crisp carbine recoil tilt -> graceful recover ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.05f, 0f, -4f),
            new BodyKeyframe(6f, -0.09f, 0.01f, -8f),
            new BodyKeyframe(16f, 0f, 0f, 0f),
            new BodyKeyframe(28f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotRifle =
        {
            new WeaponKeyframe(0f, 0.36f, -0.04f, -4f, 1.00f),
            new WeaponKeyframe(5f, 0.26f, 0.12f, -24f, 1.08f),
            new WeaponKeyframe(15f, 0.38f, -0.02f, -4f, 1.03f),
            new WeaponKeyframe(28f, 0.30f, -0.10f, 8f, 1.00f)
        };

        // === Melee Bash (44 ticks): short stock swing ===
        private static readonly BodyKeyframe[] MeleeBashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(8f, 0.16f, -0.01f, 14f),
            new BodyKeyframe(22f, 0.10f, 0f, 8f),
            new BodyKeyframe(44f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeBashRifle =
        {
            new WeaponKeyframe(0f, 0.12f, 0.26f, -44f, 1.00f),
            new WeaponKeyframe(8f, 0.56f, -0.04f, 22f, 1.06f),
            new WeaponKeyframe(22f, 0.44f, -0.10f, 16f, 1.02f),
            new WeaponKeyframe(44f, 0.30f, -0.10f, 8f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise rifle proudly as heart-lace aura gathers ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.05f, 0.01f, -5f),
            new BodyKeyframe(1.00f, -0.09f, 0.02f, -9f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupRifle =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.10f, 8f, 1.00f),
            new WeaponKeyframe(0.45f, 0.38f, 0.04f, -10f, 1.05f),
            new WeaponKeyframe(1.00f, 0.42f, 0.05f, -4f, 1.08f)
        };

        // === Skill Gift (74 ticks): 2-beat enchanted volley recoil @ tick 0 and tick 16 ===
        private static readonly BodyKeyframe[] SkillGiftBody =
        {
            new BodyKeyframe(0f, -0.08f, 0.01f, -8f),
            new BodyKeyframe(6f, -0.12f, 0.02f, -12f),
            new BodyKeyframe(13f, -0.04f, 0f, -3f),
            new BodyKeyframe(18f, -0.14f, 0.02f, -14f),
            new BodyKeyframe(36f, 0.02f, 0f, 2f),
            new BodyKeyframe(74f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillGiftRifle =
        {
            new WeaponKeyframe(0f, 0.34f, 0.08f, -14f, 1.08f),
            new WeaponKeyframe(6f, 0.25f, 0.16f, -26f, 1.12f),
            new WeaponKeyframe(13f, 0.38f, 0.04f, -6f, 1.06f),
            new WeaponKeyframe(18f, 0.22f, 0.19f, -32f, 1.16f),
            new WeaponKeyframe(38f, 0.38f, -0.02f, -2f, 1.04f),
            new WeaponKeyframe(74f, 0.30f, -0.10f, 8f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillGift))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipMeleeBash, 44, aimAngle);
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
                case ClipMeleeBash:
                    kf = EgoWeaponAnimationUtility.SampleBody(MeleeBashBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillGift:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillGiftBody, elapsedTicks);
                    break;
                default:
                    return EgoWeaponBodyPose.None;
            }

            return EgoWeaponAnimationUtility.ToWorldBodyPose(kf.OffsetX, kf.OffsetZ, kf.LeanDeg, playback.FacingLeft);
        }

        public bool TryDrawWeapon(in EgoWeaponDrawContext ctx)
        {
            Material mat = ctx.Weapon.Graphic?.MatSingleFor(ctx.Weapon);
            if (mat == null)
            {
                return false;
            }

            float alt = ctx.BaseDrawPos.y + 0.015f;

            if (ctx.ActiveAnim == null)
            {
                bool moving = ctx.Pawn.pather != null && ctx.Pawn.pather.Moving;
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.10f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 4f : 1.8f);
                float posX = moving ? 0.28f : 0.30f;
                float posZ = (moving ? -0.04f : -0.10f) + Mathf.Sin(tickPhase * 0.75f) * 0.010f;
                float angle = (moving ? 0f : 8f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, RifleDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeShotRifle, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipMeleeBash:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(MeleeBashRifle, t);
                    if (t >= 4f && t <= 16f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, MeleeBashRifle, t, ctx.BaseDrawPos, alt, RifleDrawSize, ctx.FacingLeft, MagentaGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupRifle, prog);
                    float pulse = Mathf.Sin(t * 1.4f) * 0.009f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + pulse, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillGift:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillGiftRifle, t);
                    if (t <= 24f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillGiftRifle, t, ctx.BaseDrawPos, alt, RifleDrawSize, ctx.FacingLeft, MagentaGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
