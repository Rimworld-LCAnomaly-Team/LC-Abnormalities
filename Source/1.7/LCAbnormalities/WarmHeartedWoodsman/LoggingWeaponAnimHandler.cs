using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    /// <summary>
    /// F-05-32 铁皮樵夫 E.G.O. 武器「伐木」（EgoWeapon_WarmHeartedWoodsman）专属动画处理器：
    /// 贴图原图斧头朝右上 +45°（angle=0° 右上、+45° 水平向前、-110° 脑后高举蓄力）。
    /// 支持沉重蒸汽巨斧蓄力劈砍（ClipNormalChop）与主动技能「热心伐木斩」的高举熔炉处决演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class LoggingWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_WarmHeartedWoodsman";

        public const string ClipNormalChop = "Logging_NormalChop";
        public const string ClipSkillWarmup = "Logging_SkillWarmup";
        public const string ClipSkillCleave = "Logging_SkillCleave";

        private static readonly Vector2 AxeDrawSize = new Vector2(1.55f, 1.55f);
        private static readonly Color EmberGhostTint = new Color(1.0f, 0.34f, 0.16f, 0.85f);

        // === Normal Chop (62 ticks): heavy overhead hoist -> crushing downward axe chop -> recover ===
        private static readonly BodyKeyframe[] NormalChopBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(11f, -0.10f, 0.02f, -11f),
            new BodyKeyframe(18f, 0.22f, -0.03f, 18f),
            new BodyKeyframe(36f, 0.14f, -0.01f, 11f),
            new BodyKeyframe(62f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalChopAxe =
        {
            new WeaponKeyframe(0f, 0.30f, -0.14f, 20f, 1.00f),
            new WeaponKeyframe(11f, -0.14f, 0.54f, -112f, 1.08f),
            new WeaponKeyframe(18f, 0.62f, -0.20f, 44f, 1.15f),
            new WeaponKeyframe(36f, 0.54f, -0.24f, 52f, 1.06f),
            new WeaponKeyframe(62f, 0.30f, -0.14f, 20f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise massive cog-axe behind shoulder as furnace flares ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.40f, -0.08f, 0.02f, -9f),
            new BodyKeyframe(1.00f, -0.16f, 0.03f, -16f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupAxe =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.14f, 20f, 1.00f),
            new WeaponKeyframe(0.45f, 0.04f, 0.44f, -76f, 1.06f),
            new WeaponKeyframe(1.00f, -0.18f, 0.56f, -118f, 1.12f)
        };

        // === Skill Cleave (90 ticks): sweeping cleave -> colossal overhead guillotine chop @ tick 24 ===
        private static readonly BodyKeyframe[] SkillCleaveBody =
        {
            new BodyKeyframe(0f, -0.16f, 0.03f, -16f),
            new BodyKeyframe(9f, 0.22f, -0.01f, 16f),
            new BodyKeyframe(16f, -0.16f, 0.04f, -18f),
            new BodyKeyframe(24f, 0.32f, -0.05f, 28f),
            new BodyKeyframe(46f, 0.24f, -0.03f, 20f),
            new BodyKeyframe(90f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillCleaveAxe =
        {
            new WeaponKeyframe(0f, -0.18f, 0.56f, -118f, 1.12f),
            new WeaponKeyframe(9f, 0.58f, -0.10f, 38f, 1.16f),
            new WeaponKeyframe(16f, -0.20f, 0.62f, -128f, 1.20f),
            new WeaponKeyframe(24f, 0.70f, -0.24f, 48f, 1.26f),
            new WeaponKeyframe(46f, 0.64f, -0.26f, 52f, 1.14f),
            new WeaponKeyframe(90f, 0.30f, -0.14f, 20f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillCleave))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalChop, 62, aimAngle);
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
                case ClipNormalChop:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalChopBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillCleave:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillCleaveBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.5f : 2.2f);
                float posX = moving ? 0.24f : 0.30f;
                float posZ = (moving ? -0.04f : -0.14f) + Mathf.Sin(tickPhase * 0.7f) * 0.014f;
                float angle = (moving ? 8f : 20f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, AxeDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalChop:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalChopAxe, t);
                    if (t >= 9f && t <= 24f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalChopAxe, t, ctx.BaseDrawPos, alt, AxeDrawSize, ctx.FacingLeft, EmberGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, AxeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupAxe, prog);
                    float steamPulse = Mathf.Sin(t * 1.3f) * 0.012f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + steamPulse, kf.PosZ, kf.AngleDeg, AxeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillCleave:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillCleaveAxe, t);
                    if (t >= 1f && t <= 30f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillCleaveAxe, t, ctx.BaseDrawPos, alt, AxeDrawSize, ctx.FacingLeft, EmberGhostTint);
                    }
                    float impactQuake = (t >= 23f && t <= 33f) ? Mathf.Sin(t * 2.5f) * 0.025f * (1f - (t - 23f) / 10f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + impactQuake, kf.AngleDeg, AxeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
