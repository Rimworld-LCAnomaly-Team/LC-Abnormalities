using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>
    /// F-05-52 韦尔奇乐牌汽水 E.G.O. 武器「汽水」（EgoWeapon_WellCheers）专属动画处理器：
    /// 贴图原图汽水喷枪朝右（0°），支持清凉气泡后坐连射（ClipRangeShot）、近战钝敲（ClipMeleeBash）与
    /// 主动技能「气泡激浪喷射」的加压汽水范围洗礼与回复演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class SodaWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_WellCheers";

        public const string ClipRangeShot = "Soda_RangeShot";
        public const string ClipMeleeBash = "Soda_MeleeBash";
        public const string ClipSkillWarmup = "Soda_SkillWarmup";
        public const string ClipSkillSplash = "Soda_SkillSplash";

        private static readonly Vector2 SodaDrawSize = new Vector2(0.68f, 0.68f);
        private static readonly Color FizzGhostTint = new Color(0.24f, 0.88f, 0.96f, 0.85f);

        // === Range Shot (22 ticks): snappy fizzy kickback -> crisp aim recovery ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -3f),
            new BodyKeyframe(4f, -0.08f, 0.01f, -7f),
            new BodyKeyframe(12f, -0.01f, 0f, -1f),
            new BodyKeyframe(22f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotGun =
        {
            new WeaponKeyframe(0f, 0.42f, -0.02f, -2f, 1.00f),
            new WeaponKeyframe(4f, 0.28f, 0.12f, -24f, 1.08f),
            new WeaponKeyframe(12f, 0.40f, 0.00f, -5f, 1.03f),
            new WeaponKeyframe(22f, 0.38f, -0.04f, 0f, 1.00f)
        };

        // === Melee Bash (40 ticks): light pressurized canister bash ===
        private static readonly BodyKeyframe[] MeleeBashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(7f, 0.16f, -0.01f, 13f),
            new BodyKeyframe(18f, 0.08f, 0f, 6f),
            new BodyKeyframe(40f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeBashGun =
        {
            new WeaponKeyframe(0f, 0.16f, 0.22f, -38f, 1.00f),
            new WeaponKeyframe(7f, 0.54f, -0.06f, 24f, 1.08f),
            new WeaponKeyframe(18f, 0.44f, -0.08f, 12f, 1.02f),
            new WeaponKeyframe(40f, 0.38f, -0.04f, 0f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): shake pressurized soda gun enthusiastically ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.06f, 0.01f, -6f),
            new BodyKeyframe(1.00f, -0.10f, 0.02f, -10f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupGun =
        {
            new WeaponKeyframe(0.00f, 0.38f, -0.04f, 0f, 1.00f),
            new WeaponKeyframe(0.45f, 0.24f, 0.14f, -26f, 1.06f),
            new WeaponKeyframe(1.00f, 0.20f, 0.18f, -34f, 1.12f)
        };

        // === Skill Splash (84 ticks): pressure blast forward (0..10) -> giant fizz splash recoil @ 18 ===
        private static readonly BodyKeyframe[] SkillSplashBody =
        {
            new BodyKeyframe(0f, -0.10f, 0.02f, -10f),
            new BodyKeyframe(7f, 0.14f, 0f, 10f),
            new BodyKeyframe(18f, -0.16f, 0.03f, -15f),
            new BodyKeyframe(42f, -0.04f, 0.01f, -4f),
            new BodyKeyframe(84f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillSplashGun =
        {
            new WeaponKeyframe(0f, 0.20f, 0.18f, -34f, 1.12f),
            new WeaponKeyframe(7f, 0.54f, -0.02f, 2f, 1.16f),
            new WeaponKeyframe(18f, 0.24f, 0.22f, -36f, 1.22f),
            new WeaponKeyframe(42f, 0.42f, 0.00f, -6f, 1.06f),
            new WeaponKeyframe(84f, 0.38f, -0.04f, 0f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillSplash))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipMeleeBash, 40, aimAngle);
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
                case ClipSkillSplash:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillSplashBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 5.0f : 2.0f);
                float posX = moving ? 0.34f : 0.38f;
                float posZ = (moving ? 0.00f : -0.04f) + Mathf.Sin(tickPhase * 0.8f) * 0.010f;
                float angle = (moving ? -6f : 0f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, SodaDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeShotGun, t);
                    if (t >= 2f && t <= 12f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, RangeShotGun, t, ctx.BaseDrawPos, alt, SodaDrawSize, ctx.FacingLeft, FizzGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, SodaDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipMeleeBash:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(MeleeBashGun, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, SodaDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupGun, prog);
                    float shakeFizz = Mathf.Sin(t * 2.2f) * 0.016f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + shakeFizz, kf.PosZ, kf.AngleDeg, SodaDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillSplash:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillSplashGun, t);
                    if (t >= 2f && t <= 26f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillSplashGun, t, ctx.BaseDrawPos, alt, SodaDrawSize, ctx.FacingLeft, FizzGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, SodaDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
