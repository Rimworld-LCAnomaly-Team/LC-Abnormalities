using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    /// <summary>
    /// O-02-40 大鸟 E.G.O. 武器「目灯」（EgoWeapon_BigBird）专属动画处理器：
    /// 贴图原图呈 0° 水平朝右（长柄在左、琥珀金焰鸟笼锤头在右）。
    /// 支持沉重单手/双手提灯待机微晃、重锤蓄力高举挥砸（ClipNormalSmash），
    /// 以及主动技能「提灯引渡」的过顶摇灯诱惑蓄力与破防金黑重砸演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class LampWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_BigBird";

        public const string ClipNormalSmash = "Lamp_NormalSmash";
        public const string ClipSkillWarmup = "Lamp_SkillWarmup";
        public const string ClipSkillSlam = "Lamp_SkillSlam";

        private static readonly Vector2 HammerDrawSize = new Vector2(1.58f, 1.58f);
        private static readonly Color AmberGhostTint = new Color(1.0f, 0.80f, 0.24f, 0.85f);

        // === Normal Smash (64 ticks): overhead hoist -> heavy lantern crush -> recovery ===
        private static readonly BodyKeyframe[] NormalSmashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(11f, -0.10f, 0.02f, -12f),
            new BodyKeyframe(18f, 0.20f, -0.03f, 18f),
            new BodyKeyframe(34f, 0.14f, -0.01f, 12f),
            new BodyKeyframe(64f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalSmashHammer =
        {
            new WeaponKeyframe(0f, 0.30f, -0.14f, 14f, 1.00f),
            new WeaponKeyframe(11f, -0.14f, 0.54f, -112f, 1.08f),
            new WeaponKeyframe(18f, 0.62f, -0.22f, 34f, 1.15f),
            new WeaponKeyframe(34f, 0.56f, -0.24f, 38f, 1.06f),
            new WeaponKeyframe(64f, 0.30f, -0.14f, 14f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise glowing brass lantern high & sway solemnly ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.35f, -0.07f, 0.02f, -8f),
            new BodyKeyframe(1.00f, -0.12f, 0.03f, -14f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupHammer =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.14f, 14f, 1.00f),
            new WeaponKeyframe(0.40f, 0.14f, 0.42f, -68f, 1.06f),
            new WeaponKeyframe(1.00f, 0.02f, 0.56f, -88f, 1.10f)
        };

        // === Skill Slam (96 ticks): beacon flare sweep + colossal overhead lantern crush (beat 2 @ tick 26) ===
        private static readonly BodyKeyframe[] SkillSlamBody =
        {
            new BodyKeyframe(0f, -0.12f, 0.03f, -14f),
            new BodyKeyframe(10f, 0.08f, 0.00f, 8f),
            new BodyKeyframe(18f, -0.18f, 0.04f, -20f),
            new BodyKeyframe(26f, 0.28f, -0.05f, 28f),
            new BodyKeyframe(46f, 0.24f, -0.04f, 22f),
            new BodyKeyframe(68f, 0.12f, -0.02f, 10f),
            new BodyKeyframe(96f, 0.00f, 0.00f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillSlamHammer =
        {
            new WeaponKeyframe(0f, 0.02f, 0.56f, -88f, 1.10f),
            new WeaponKeyframe(8f, 0.46f, 0.12f, -14f, 1.14f),
            new WeaponKeyframe(18f, -0.18f, 0.60f, -124f, 1.18f),
            new WeaponKeyframe(26f, 0.68f, -0.24f, 38f, 1.24f),
            new WeaponKeyframe(44f, 0.66f, -0.25f, 40f, 1.14f),
            new WeaponKeyframe(68f, 0.48f, -0.20f, 24f, 1.06f),
            new WeaponKeyframe(96f, 0.30f, -0.14f, 14f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillSlam))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalSmash, 64, aimAngle);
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
                case ClipNormalSmash:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalSmashBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillSlam:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillSlamBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.09f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 5.5f : 3.0f);
                float posX = moving ? 0.20f : 0.30f;
                float posZ = (moving ? 0.02f : -0.14f) + Mathf.Sin(tickPhase * 0.75f) * 0.018f;
                float angle = (moving ? -18f : 14f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(
                    mat,
                    ctx.BaseDrawPos,
                    alt,
                    posX,
                    posZ,
                    angle,
                    HammerDrawSize,
                    ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalSmash:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalSmashHammer, t);
                    if (t >= 10f && t <= 24f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalSmashHammer, t, ctx.BaseDrawPos, alt, HammerDrawSize, ctx.FacingLeft, AmberGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, HammerDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupHammer, prog);
                    float lanternSway = Mathf.Sin(t * 0.16f) * 10f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg + lanternSway, HammerDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillSlam:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillSlamHammer, t);
                    if (t >= 18f && t <= 32f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillSlamHammer, t, ctx.BaseDrawPos, alt, HammerDrawSize, ctx.FacingLeft, AmberGhostTint);
                    }
                    float impactQuake = (t >= 25f && t <= 35f) ? Mathf.Sin(t * 2.5f) * 0.025f * (1f - (t - 25f) / 10f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + impactQuake, kf.AngleDeg, HammerDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
