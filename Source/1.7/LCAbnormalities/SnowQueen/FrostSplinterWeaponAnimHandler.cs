using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// F-01-37 冰雪女皇 E.G.O. 武器「霜之碎片」（EgoWeapon_SnowQueen）专属动画处理器：
    /// 关键几何约束：EgoWeapon_SnowQueen.png 原图枪柄在右上、冰晶矛尖指向左下 -135°（CW +135°），
    /// 故 localAngleDeg = -135° 时冰晶矛尖水平向前，-165° 上挑，-215° 高举，-115° 下压戒备。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class FrostSplinterWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_SnowQueen";

        public const string ClipNormalThrust = "FrostSplinter_NormalThrust";
        public const string ClipSkillWarmup = "FrostSplinter_SkillWarmup";
        public const string ClipSkillPierce = "FrostSplinter_SkillPierce";

        private static readonly Vector2 LanceDrawSize = new Vector2(2.10f, 2.10f);
        private static readonly Color IceAfterimageTint = new Color(0.62f, 0.94f, 1.0f, 0.85f);

        // === Normal Thrust (54 ticks): pull back glacial lance -> razor forward lunge -> recover ===
        private static readonly BodyKeyframe[] NormalThrustBody =
        {
            new BodyKeyframe(0f, -0.05f, 0f, -5f),
            new BodyKeyframe(10f, -0.13f, 0.01f, -11f),
            new BodyKeyframe(17f, 0.24f, 0f, 18f),
            new BodyKeyframe(30f, 0.14f, 0f, 10f),
            new BodyKeyframe(54f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalThrustLance =
        {
            new WeaponKeyframe(0f, 0.24f, -0.08f, -148f, 1.00f),
            new WeaponKeyframe(10f, -0.08f, 0.04f, -118f, 1.05f),
            new WeaponKeyframe(17f, 0.88f, -0.02f, -135f, 1.15f),
            new WeaponKeyframe(30f, 0.68f, -0.05f, -128f, 1.05f),
            new WeaponKeyframe(54f, 0.24f, -0.08f, -148f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise lance diagonally & draw back ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.09f, 0.01f, -9f),
            new BodyKeyframe(1.00f, -0.17f, 0.02f, -15f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupLance =
        {
            new WeaponKeyframe(0.00f, 0.24f, -0.08f, -148f, 1.00f),
            new WeaponKeyframe(0.45f, -0.04f, 0.14f, -172f, 1.06f),
            new WeaponKeyframe(1.00f, -0.18f, 0.18f, -122f, 1.12f)
        };

        // === Skill Pierce (84 ticks): long glacial skewer lunge + burst shatter @ tick 18 ===
        private static readonly BodyKeyframe[] SkillPierceBody =
        {
            new BodyKeyframe(0f, -0.17f, 0.02f, -15f),
            new BodyKeyframe(7f, 0.34f, -0.01f, 24f),
            new BodyKeyframe(16f, 0.22f, 0.02f, 14f),
            new BodyKeyframe(22f, 0.14f, 0.03f, 6f),
            new BodyKeyframe(50f, 0.08f, 0.01f, 4f),
            new BodyKeyframe(84f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillPierceLance =
        {
            new WeaponKeyframe(0f, -0.18f, 0.18f, -122f, 1.12f),
            new WeaponKeyframe(7f, 0.98f, -0.02f, -135f, 1.24f),
            new WeaponKeyframe(16f, 0.80f, 0.04f, -152f, 1.18f),
            new WeaponKeyframe(22f, 0.36f, 0.22f, -198f, 1.14f),
            new WeaponKeyframe(50f, 0.32f, 0.08f, -172f, 1.06f),
            new WeaponKeyframe(84f, 0.24f, -0.08f, -148f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillPierce))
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
                case ClipSkillPierce:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillPierceBody, elapsedTicks);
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
                float posX = moving ? 0.26f : 0.24f;
                float posZ = (moving ? -0.04f : -0.08f) + Mathf.Sin(tickPhase * 0.8f) * 0.010f;
                float angle = (moving ? -140f : -148f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, LanceDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalThrust:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalThrustLance, t);
                    if (t >= 9f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalThrustLance, t, ctx.BaseDrawPos, alt, LanceDrawSize, ctx.FacingLeft, IceAfterimageTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, LanceDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupLance, prog);
                    float chill = Mathf.Sin(t * 1.6f) * 0.010f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + chill, kf.PosZ, kf.AngleDeg, LanceDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillPierce:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillPierceLance, t);
                    if (t >= 1f && t <= 20f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillPierceLance, t, ctx.BaseDrawPos, alt, LanceDrawSize, ctx.FacingLeft, IceAfterimageTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, LanceDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
