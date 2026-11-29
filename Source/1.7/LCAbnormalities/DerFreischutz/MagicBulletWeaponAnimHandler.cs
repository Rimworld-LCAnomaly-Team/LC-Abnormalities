using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// F-01-69 魔弹射手 E.G.O. 武器「魔弹」（EgoWeapon_DerFreischutz）专属动画处理器：
    /// 贴图原图呈 0° 水平朝右（左为暗色枪托、右为长管魔弹步枪枪口）。
    /// 支持沉稳扛肩瞄准蓄力（ClipRangeWarmup）、后坐重震（ClipRangeShot）、近战枪托敲击（ClipMeleeBash），
    /// 以及主动技能「魔弹齐射」的冥蓝主弹贯穿 + 双翼紫黑魔门会心汇聚演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class MagicBulletWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_DerFreischutz";

        public const string ClipRangeWarmup = "MagicBullet_RangeWarmup";
        public const string ClipRangeShot = "MagicBullet_RangeShot";
        public const string ClipMeleeBash = "MagicBullet_MeleeBash";
        public const string ClipSkillWarmup = "MagicBullet_SkillWarmup";
        public const string ClipSkillSalvo = "MagicBullet_SkillSalvo";

        private static readonly Vector2 RifleDrawSize = new Vector2(2.05f, 2.05f);
        private static readonly Color ArcaneGhostTint = new Color(0.28f, 0.58f, 1.0f, 0.80f);

        // === Range Warmup (normalized 0..1): shoulder rifle firmly and steady aim ===
        private static readonly BodyKeyframe[] RangeWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.04f, 0.01f, -4f),
            new BodyKeyframe(1.00f, -0.07f, 0.01f, -6f)
        };

        private static readonly WeaponKeyframe[] RangeWarmupRifle =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.10f, 10f, 1.00f),
            new WeaponKeyframe(0.45f, 0.38f, 0.02f, -4f, 1.03f),
            new WeaponKeyframe(1.00f, 0.42f, 0.03f, -2f, 1.05f)
        };

        // === Range Shot (38 ticks): heavy caliber recoil kick -> smooth lower ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.10f, 0.02f, -10f),
            new BodyKeyframe(7f, -0.14f, 0.02f, -12f),
            new BodyKeyframe(20f, -0.04f, 0f, -3f),
            new BodyKeyframe(38f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotRifle =
        {
            new WeaponKeyframe(0f, 0.38f, 0.04f, -6f, 1.06f),
            new WeaponKeyframe(5f, 0.24f, 0.14f, -24f, 1.10f),
            new WeaponKeyframe(18f, 0.36f, 0.02f, -4f, 1.04f),
            new WeaponKeyframe(38f, 0.30f, -0.10f, 10f, 1.00f)
        };

        // === Melee Bash (46 ticks): barrel swing knock ===
        private static readonly BodyKeyframe[] MeleeBashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(8f, 0.18f, -0.02f, 15f),
            new BodyKeyframe(22f, 0.12f, 0f, 8f),
            new BodyKeyframe(46f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeBashRifle =
        {
            new WeaponKeyframe(0f, 0.12f, 0.28f, -48f, 1.00f),
            new WeaponKeyframe(8f, 0.62f, -0.04f, 22f, 1.08f),
            new WeaponKeyframe(22f, 0.48f, -0.10f, 18f, 1.03f),
            new WeaponKeyframe(46f, 0.30f, -0.10f, 10f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): solemn ceremonial brace ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.06f, 0.01f, -6f),
            new BodyKeyframe(1.00f, -0.12f, 0.02f, -11f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupRifle =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.10f, 10f, 1.00f),
            new WeaponKeyframe(0.40f, 0.40f, 0.04f, -6f, 1.06f),
            new WeaponKeyframe(1.00f, 0.44f, 0.05f, -3f, 1.10f)
        };

        // === Skill Salvo (92 ticks): main lance recoil + steady command pose for flanking convergence @ 28 ===
        private static readonly BodyKeyframe[] SkillSalvoBody =
        {
            new BodyKeyframe(0f, -0.12f, 0.02f, -12f),
            new BodyKeyframe(6f, -0.18f, 0.03f, -16f),
            new BodyKeyframe(20f, -0.06f, 0.01f, -5f),
            new BodyKeyframe(32f, -0.10f, 0.01f, -8f),
            new BodyKeyframe(56f, -0.04f, 0f, -3f),
            new BodyKeyframe(92f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillSalvoRifle =
        {
            new WeaponKeyframe(0f, 0.34f, 0.06f, -10f, 1.12f),
            new WeaponKeyframe(6f, 0.22f, 0.16f, -26f, 1.14f),
            new WeaponKeyframe(20f, 0.40f, 0.03f, -4f, 1.08f),
            new WeaponKeyframe(32f, 0.34f, 0.06f, -12f, 1.10f),
            new WeaponKeyframe(58f, 0.36f, -0.02f, 0f, 1.04f),
            new WeaponKeyframe(92f, 0.30f, -0.10f, 10f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillSalvo))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipMeleeBash, 46, aimAngle);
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
                case ClipRangeWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(RangeWarmupBody, prog);
                    break;
                }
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
                case ClipSkillSalvo:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillSalvoBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.08f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 3.5f : 1.5f);
                float posX = moving ? 0.28f : 0.30f;
                float posZ = (moving ? -0.04f : -0.10f) + Mathf.Sin(tickPhase * 0.7f) * 0.008f;
                float angle = (moving ? 2f : 10f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, RifleDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeWarmupRifle, prog);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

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
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, MeleeBashRifle, t, ctx.BaseDrawPos, alt, RifleDrawSize, ctx.FacingLeft, ArcaneGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupRifle, prog);
                    float hum = Mathf.Sin(t * 1.3f) * 0.008f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + hum, kf.PosZ, kf.AngleDeg, RifleDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillSalvo:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillSalvoRifle, t);
                    if (t <= 14f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillSalvoRifle, t, ctx.BaseDrawPos, alt, RifleDrawSize, ctx.FacingLeft, ArcaneGhostTint);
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
