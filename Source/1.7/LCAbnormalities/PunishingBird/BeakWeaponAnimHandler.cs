using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>
    /// 喙（EgoWeapon_PunishingBird）专属武器动画处理器：
    /// 关键几何约束：EgoWeapon_PunishingBird.png 原图枪口朝左（-X），所有 DrawWeaponSprite 调用必须传入 spriteNativeFacingLeft: true。
    /// 支持轻快手枪连射跳动后坐力（ClipRangeShot）、紧急枪托鞭击（ClipMeleeWhip）与「惩戒连射」疾速点射加血口终结（ClipSkillBarrage）。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class BeakWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_PunishingBird";

        public const string ClipRangeShot = "Beak_RangeShot";
        public const string ClipMeleeWhip = "Beak_MeleeWhip";
        public const string ClipSkillWarmup = "Beak_SkillWarmup";
        public const string ClipSkillBarrage = "Beak_SkillBarrage";

        private static readonly Vector2 PistolDrawSize = new Vector2(1.55f, 1.55f);

        // === Range Shot (22 ticks): snappy recoil kick-up -> quick snap back to bead ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -3f),
            new BodyKeyframe(5f, -0.07f, 0.01f, -6f),
            new BodyKeyframe(12f, 0.01f, 0f, 1f),
            new BodyKeyframe(22f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotPistol =
        {
            new WeaponKeyframe(0f, 0.42f, -0.04f, -4f, 1.00f),
            new WeaponKeyframe(4f, 0.30f, 0.12f, -28f, 1.06f),
            new WeaponKeyframe(11f, 0.39f, 0.01f, -8f, 1.02f),
            new WeaponKeyframe(22f, 0.40f, -0.05f, 0f, 1.00f)
        };

        // === Melee Whip (44 ticks): crisp close pistol whip ===
        private static readonly BodyKeyframe[] MeleeWhipBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(7f, 0.16f, -0.01f, 14f),
            new BodyKeyframe(18f, 0.12f, 0f, 9f),
            new BodyKeyframe(44f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeWhipPistol =
        {
            new WeaponKeyframe(0f, 0.18f, 0.24f, -42f, 1.00f),
            new WeaponKeyframe(7f, 0.58f, -0.04f, 24f, 1.08f),
            new WeaponKeyframe(18f, 0.48f, -0.08f, 14f, 1.03f),
            new WeaponKeyframe(44f, 0.40f, -0.05f, 0f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise pistol sharp toward target ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.05f, 0.01f, -5f),
            new BodyKeyframe(1.00f, -0.09f, 0.02f, -8f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupPistol =
        {
            new WeaponKeyframe(0.00f, 0.40f, -0.05f, 0f, 1.00f),
            new WeaponKeyframe(0.45f, 0.34f, 0.16f, -32f, 1.04f),
            new WeaponKeyframe(1.00f, 0.44f, 0.04f, -6f, 1.06f)
        };

        // === Skill Barrage (82 ticks): 5 rapid shots (0, 6, 12, 18, 24) + enraged crimson maw kick @ 32 ===
        private static readonly BodyKeyframe[] SkillBarrageBody =
        {
            new BodyKeyframe(0f, -0.06f, 0f, -5f),
            new BodyKeyframe(14f, -0.04f, 0f, -4f),
            new BodyKeyframe(26f, -0.08f, 0.01f, -8f),
            new BodyKeyframe(32f, -0.14f, 0.03f, -15f),
            new BodyKeyframe(48f, -0.04f, 0f, -4f),
            new BodyKeyframe(82f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillBarragePistol =
        {
            new WeaponKeyframe(0f, 0.34f, 0.10f, -24f, 1.06f),
            new WeaponKeyframe(6f, 0.38f, 0.06f, -18f, 1.05f),
            new WeaponKeyframe(12f, 0.33f, 0.11f, -26f, 1.06f),
            new WeaponKeyframe(18f, 0.38f, 0.06f, -18f, 1.05f),
            new WeaponKeyframe(24f, 0.32f, 0.13f, -28f, 1.07f),
            new WeaponKeyframe(32f, 0.24f, 0.20f, -42f, 1.14f),
            new WeaponKeyframe(48f, 0.42f, 0.02f, -10f, 1.04f),
            new WeaponKeyframe(82f, 0.40f, -0.05f, 0f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillBarrage))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipMeleeWhip, 44, aimAngle);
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
                case ClipMeleeWhip:
                    kf = EgoWeaponAnimationUtility.SampleBody(MeleeWhipBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillBarrage:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillBarrageBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.14f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 5f : 2.2f);
                float posX = moving ? 0.34f : 0.40f;
                float posZ = (moving ? -0.02f : -0.05f) + Mathf.Sin(tickPhase * 0.8f) * 0.010f;
                float angle = (moving ? -8f : 0f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(
                    mat,
                    ctx.BaseDrawPos,
                    alt,
                    posX,
                    posZ,
                    angle,
                    PistolDrawSize,
                    ctx.FacingLeft,
                    spriteNativeFacingLeft: true);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeShotPistol, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, PistolDrawSize, ctx.FacingLeft, kf.Scale, spriteNativeFacingLeft: true);
                    return true;
                }

                case ClipMeleeWhip:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(MeleeWhipPistol, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, PistolDrawSize, ctx.FacingLeft, kf.Scale, spriteNativeFacingLeft: true);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupPistol, prog);
                    float jitter = Mathf.Sin(t * 2.2f) * 0.010f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + jitter, kf.PosZ, kf.AngleDeg, PistolDrawSize, ctx.FacingLeft, kf.Scale, spriteNativeFacingLeft: true);
                    return true;
                }

                case ClipSkillBarrage:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillBarragePistol, t);
                    float fireJitter = (t < 30f) ? Mathf.Sin(t * 3.1f) * 2.6f : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg + fireJitter, PistolDrawSize, ctx.FacingLeft, kf.Scale, spriteNativeFacingLeft: true);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
