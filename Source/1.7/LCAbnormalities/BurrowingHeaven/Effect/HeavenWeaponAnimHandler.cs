using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    /// <summary>
    /// 天堂（EgoWeapon_BurrowingHeaven）专属武器动画处理器：
    /// 贴图原图呈 0° 水平朝右（左为细长暗红枪柄，右为双叉荆棘枪尖）。
    /// 支持锐利前刺突进（ClipNormalThrust）、蓄力背弓蓄势（ClipSkillWarmup）以及主动技能「地棘贯狱」的双拍贯穿与根刺爆发。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class HeavenWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_BurrowingHeaven";

        public const string ClipNormalThrust = "Heaven_NormalThrust";
        public const string ClipSkillWarmup = "Heaven_SkillWarmup";
        public const string ClipSkillSkewer = "Heaven_SkillSkewer";

        private static readonly Vector2 SpearDrawSize = new Vector2(1.92f, 1.92f);
        private static readonly Color CrimsonAfterimageTint = new Color(0.92f, 0.16f, 0.22f, 0.85f);

        // === Normal Thrust (54 ticks): windup pullback -> lightning spear lunge -> crisp recovery ===
        private static readonly BodyKeyframe[] NormalThrustBody =
        {
            new BodyKeyframe(0f, -0.05f, 0f, -5f),
            new BodyKeyframe(10f, -0.14f, 0.01f, -12f),
            new BodyKeyframe(17f, 0.24f, 0f, 18f),
            new BodyKeyframe(30f, 0.16f, 0f, 12f),
            new BodyKeyframe(54f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalThrustSpear =
        {
            new WeaponKeyframe(0f, 0.24f, -0.08f, -12f, 1.00f),
            new WeaponKeyframe(10f, -0.10f, -0.04f, 8f, 1.05f),
            new WeaponKeyframe(17f, 0.88f, -0.02f, -2f, 1.14f),
            new WeaponKeyframe(29f, 0.72f, -0.04f, 2f, 1.06f),
            new WeaponKeyframe(54f, 0.24f, -0.08f, -14f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): coil low, pull twin prongs back behind hip ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.35f, -0.10f, -0.01f, -10f),
            new BodyKeyframe(1.00f, -0.18f, -0.02f, -16f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupSpear =
        {
            new WeaponKeyframe(0.00f, 0.24f, -0.08f, -14f, 1.00f),
            new WeaponKeyframe(0.45f, -0.08f, -0.02f, 8f, 1.06f),
            new WeaponKeyframe(1.00f, -0.22f, 0.02f, 14f, 1.12f)
        };

        // === Skill Skewer (90 ticks): long lance surge -> plant spear upright -> root spire detonation @ tick 20 ===
        private static readonly BodyKeyframe[] SkillSkewerBody =
        {
            new BodyKeyframe(0f, -0.18f, -0.02f, -16f),
            new BodyKeyframe(7f, 0.34f, 0.01f, 24f),
            new BodyKeyframe(17f, 0.26f, 0.02f, 16f),
            new BodyKeyframe(22f, 0.14f, 0.04f, -6f),
            new BodyKeyframe(48f, 0.10f, 0.02f, -3f),
            new BodyKeyframe(90f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillSkewerSpear =
        {
            new WeaponKeyframe(0f, -0.22f, 0.02f, 14f, 1.12f),
            new WeaponKeyframe(7f, 1.02f, -0.02f, -2f, 1.24f),
            new WeaponKeyframe(16f, 0.86f, 0.02f, -18f, 1.18f),
            new WeaponKeyframe(22f, 0.44f, 0.16f, -72f, 1.14f),
            new WeaponKeyframe(48f, 0.40f, 0.10f, -58f, 1.08f),
            new WeaponKeyframe(90f, 0.24f, -0.08f, -14f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillSkewer))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalThrust, 54, aimAngle);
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
                case ClipNormalThrust:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalThrustBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillSkewer:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillSkewerBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.11f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.5f : 2.2f);
                float posX = moving ? 0.28f : 0.24f;
                float posZ = (moving ? -0.04f : -0.08f) + Mathf.Sin(tickPhase * 0.8f) * 0.012f;
                float angle = (moving ? -6f : -14f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, SpearDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalThrust:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalThrustSpear, t);
                    if (t >= 10f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalThrustSpear, t, ctx.BaseDrawPos, alt, SpearDrawSize, ctx.FacingLeft, CrimsonAfterimageTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, SpearDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupSpear, prog);
                    float tremble = Mathf.Sin(t * 1.4f) * (0.012f + 0.015f * prog);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + tremble, kf.PosZ, kf.AngleDeg, SpearDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillSkewer:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillSkewerSpear, t);
                    if (t >= 1f && t <= 24f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillSkewerSpear, t, ctx.BaseDrawPos, alt, SpearDrawSize, ctx.FacingLeft, CrimsonAfterimageTint);
                    }
                    float rumble = (t >= 20f && t <= 32f) ? Mathf.Sin(t * 2.8f) * 0.024f * (1f - (t - 20f) / 12f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + rumble, kf.AngleDeg, SpearDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
