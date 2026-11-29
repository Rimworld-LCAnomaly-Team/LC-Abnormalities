using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>
    /// F-01-02 焦化少女 E.G.O. 武器「终末火柴之光」（EgoWeapon_ScorchedGirl）专属动画处理器：
    /// 贴图原图火柴加农炮朝右（0°），支持厚重火柴炮后坐喷焰（ClipRangeShot）、近战钝砸（ClipMeleeBash）与
    /// 主动技能「第四根火柴之焰」的擦火蓄燃、膛口喷涌及终末爆燃轰击。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class FourthMatchWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_ScorchedGirl";

        public const string ClipRangeShot = "FourthMatch_RangeShot";
        public const string ClipMeleeBash = "FourthMatch_MeleeBash";
        public const string ClipSkillWarmup = "FourthMatch_SkillWarmup";
        public const string ClipSkillIgnition = "FourthMatch_SkillIgnition";

        private static readonly Vector2 CannonDrawSize = new Vector2(1.85f, 1.85f);
        private static readonly Color EmberGhostTint = new Color(1.0f, 0.44f, 0.12f, 0.85f);

        // === Range Shot (28 ticks): braced heavy match-cannon kick -> slow smoke recovery ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.05f, 0f, -4f),
            new BodyKeyframe(5f, -0.14f, 0.01f, -11f),
            new BodyKeyframe(16f, -0.03f, 0f, -2f),
            new BodyKeyframe(28f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotCannon =
        {
            new WeaponKeyframe(0f, 0.44f, -0.02f, -2f, 1.00f),
            new WeaponKeyframe(5f, 0.24f, 0.14f, -22f, 1.10f),
            new WeaponKeyframe(16f, 0.42f, 0.00f, -4f, 1.04f),
            new WeaponKeyframe(28f, 0.40f, -0.04f, 0f, 1.00f)
        };

        // === Melee Bash (44 ticks): heavy matchstick club swing ===
        private static readonly BodyKeyframe[] MeleeBashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(8f, -0.08f, 0.01f, -8f),
            new BodyKeyframe(14f, 0.20f, -0.02f, 16f),
            new BodyKeyframe(28f, 0.10f, 0f, 8f),
            new BodyKeyframe(44f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeBashCannon =
        {
            new WeaponKeyframe(0f, 0.40f, -0.04f, 0f, 1.00f),
            new WeaponKeyframe(8f, 0.10f, 0.30f, -50f, 1.04f),
            new WeaponKeyframe(14f, 0.62f, -0.10f, 28f, 1.12f),
            new WeaponKeyframe(28f, 0.48f, -0.12f, 18f, 1.04f),
            new WeaponKeyframe(44f, 0.40f, -0.04f, 0f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise cannon shoulder-high while striker sparks fizz ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.08f, 0.01f, -8f),
            new BodyKeyframe(1.00f, -0.15f, 0.02f, -15f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupCannon =
        {
            new WeaponKeyframe(0.00f, 0.40f, -0.04f, 0f, 1.00f),
            new WeaponKeyframe(0.45f, 0.22f, 0.18f, -32f, 1.08f),
            new WeaponKeyframe(1.00f, 0.16f, 0.24f, -44f, 1.15f)
        };

        // === Skill Ignition (86 ticks): point-blank ignition roar -> heavy cannon blast @ 12 -> bomb flash @ 24 ===
        private static readonly BodyKeyframe[] SkillIgnitionBody =
        {
            new BodyKeyframe(0f, -0.15f, 0.02f, -15f),
            new BodyKeyframe(12f, 0.12f, 0f, 8f),
            new BodyKeyframe(18f, -0.22f, 0.03f, -20f),
            new BodyKeyframe(32f, -0.12f, 0.02f, -10f),
            new BodyKeyframe(56f, -0.03f, 0f, -2f),
            new BodyKeyframe(86f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillIgnitionCannon =
        {
            new WeaponKeyframe(0f, 0.16f, 0.24f, -44f, 1.15f),
            new WeaponKeyframe(10f, 0.50f, 0.00f, 0f, 1.18f),
            new WeaponKeyframe(15f, 0.18f, 0.18f, -28f, 1.26f),
            new WeaponKeyframe(26f, 0.28f, 0.14f, -18f, 1.18f),
            new WeaponKeyframe(52f, 0.42f, -0.02f, -4f, 1.06f),
            new WeaponKeyframe(86f, 0.40f, -0.04f, 0f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillIgnition))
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
                case ClipSkillIgnition:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillIgnitionBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.5f : 1.8f);
                float posX = moving ? 0.36f : 0.40f;
                float posZ = (moving ? -0.02f : -0.04f) + Mathf.Sin(tickPhase * 0.7f) * 0.010f;
                float angle = (moving ? -8f : 0f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, CannonDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeShotCannon, t);
                    if (t >= 3f && t <= 16f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, RangeShotCannon, t, ctx.BaseDrawPos, alt, CannonDrawSize, ctx.FacingLeft, EmberGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, CannonDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipMeleeBash:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(MeleeBashCannon, t);
                    if (t >= 6f && t <= 20f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, MeleeBashCannon, t, ctx.BaseDrawPos, alt, CannonDrawSize, ctx.FacingLeft, EmberGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, CannonDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupCannon, prog);
                    float ember = Mathf.Sin(t * 1.7f) * 0.014f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + ember, kf.PosZ, kf.AngleDeg, CannonDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillIgnition:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillIgnitionCannon, t);
                    if (t >= 8f && t <= 34f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillIgnitionCannon, t, ctx.BaseDrawPos, alt, CannonDrawSize, ctx.FacingLeft, EmberGhostTint);
                    }
                    float shake = (t >= 12f && t <= 30f) ? Mathf.Sin(t * 2.4f) * 0.022f * (1f - (t - 12f) / 18f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + shake, kf.AngleDeg, CannonDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
