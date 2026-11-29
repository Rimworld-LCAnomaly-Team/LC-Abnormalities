using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    /// <summary>
    /// O-03-60 宇宙碎片 E.G.O. 武器「宇宙之矛」（EgoWeapon_FragmentOfTheUniverse）专属动画处理器：
    /// 贴图原图矛尖朝右上 +45°（angle=0° 右上、+45° 水平正前、-45° 竖直向上）。
    /// 支持敏捷星光突刺连击（ClipNormalThrust）与主动技能「星辉回响」的突刺+宇宙歌咏黑洞音浪冲击。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class CosmosSpearWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_FragmentOfTheUniverse";

        public const string ClipNormalThrust = "CosmosSpear_NormalThrust";
        public const string ClipSkillWarmup = "CosmosSpear_SkillWarmup";
        public const string ClipSkillEcho = "CosmosSpear_SkillEcho";

        private static readonly Vector2 SpearDrawSize = new Vector2(1.58f, 1.58f);
        private static readonly Color StarlightGhostTint = new Color(0.66f, 0.24f, 0.98f, 0.85f);

        // === Normal Thrust (52 ticks): crisp pull-back -> gleaming starlight lance thrust -> sweep recover ===
        private static readonly BodyKeyframe[] NormalThrustBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(8f, -0.10f, 0.01f, -9f),
            new BodyKeyframe(14f, 0.28f, -0.02f, 20f),
            new BodyKeyframe(26f, 0.16f, 0f, 10f),
            new BodyKeyframe(52f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalThrustSpear =
        {
            new WeaponKeyframe(0f, 0.32f, -0.08f, 34f, 1.00f),
            new WeaponKeyframe(8f, -0.04f, 0.24f, 22f, 1.04f),
            new WeaponKeyframe(14f, 0.86f, 0.02f, 45f, 1.16f),
            new WeaponKeyframe(26f, 0.56f, -0.10f, 56f, 1.06f),
            new WeaponKeyframe(52f, 0.32f, -0.08f, 34f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise starlight spear high as cosmos resonates ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.07f, 0.02f, -7f),
            new BodyKeyframe(1.00f, -0.14f, 0.03f, -14f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupSpear =
        {
            new WeaponKeyframe(0.00f, 0.32f, -0.08f, 34f, 1.00f),
            new WeaponKeyframe(0.45f, 0.08f, 0.36f, -18f, 1.06f),
            new WeaponKeyframe(1.00f, -0.06f, 0.44f, -40f, 1.12f)
        };

        // === Skill Echo (88 ticks): piercing lance lunge @ 6 -> sweeping resonance flourish @ 20 ===
        private static readonly BodyKeyframe[] SkillEchoBody =
        {
            new BodyKeyframe(0f, -0.14f, 0.03f, -14f),
            new BodyKeyframe(7f, 0.32f, -0.02f, 22f),
            new BodyKeyframe(14f, 0.14f, 0.02f, 8f),
            new BodyKeyframe(20f, 0.24f, -0.03f, 16f),
            new BodyKeyframe(44f, 0.10f, 0f, 6f),
            new BodyKeyframe(88f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillEchoSpear =
        {
            new WeaponKeyframe(0f, -0.06f, 0.44f, -40f, 1.12f),
            new WeaponKeyframe(7f, 0.92f, 0.04f, 45f, 1.24f),
            new WeaponKeyframe(14f, 0.18f, 0.28f, -12f, 1.16f),
            new WeaponKeyframe(20f, 0.72f, -0.14f, 66f, 1.22f),
            new WeaponKeyframe(44f, 0.50f, -0.10f, 44f, 1.10f),
            new WeaponKeyframe(88f, 0.32f, -0.08f, 34f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillEcho))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalThrust, 52, aimAngle);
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
                case ClipSkillEcho:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillEchoBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.2f : 2.0f);
                float posX = moving ? 0.30f : 0.32f;
                float posZ = (moving ? -0.02f : -0.08f) + Mathf.Sin(tickPhase * 0.7f) * 0.012f;
                float angle = (moving ? 24f : 34f) + sway;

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
                    if (t >= 7f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalThrustSpear, t, ctx.BaseDrawPos, alt, SpearDrawSize, ctx.FacingLeft, StarlightGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, SpearDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupSpear, prog);
                    float shimmer = Mathf.Sin(t * 1.3f) * 0.012f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + shimmer, kf.PosZ, kf.AngleDeg, SpearDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillEcho:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillEchoSpear, t);
                    if (t >= 1f && t <= 28f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillEchoSpear, t, ctx.BaseDrawPos, alt, SpearDrawSize, ctx.FacingLeft, StarlightGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, SpearDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
