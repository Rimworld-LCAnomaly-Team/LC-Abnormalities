using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    /// <summary>
    /// F-01-87 索求智慧的稻草人 E.G.O. 武器「收获」（EgoWeapon_ScarecrowSearchingForWisdom）专属动画处理器：
    /// 贴图原图铁耙朝右上 +45°（angle=0° 右上、+45° 水平向前）。
    /// 支持凶狠长耙拖刺连击（ClipNormalRake）与主动技能「智慧收割」的吸取脑智共鸣波动演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class HarvestWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_ScarecrowSearchingForWisdom";

        public const string ClipNormalRake = "Harvest_NormalRake";
        public const string ClipSkillWarmup = "Harvest_SkillWarmup";
        public const string ClipSkillDrain = "Harvest_SkillDrain";

        private static readonly Vector2 RakeDrawSize = new Vector2(1.58f, 1.58f);
        private static readonly Color VioletGhostTint = new Color(0.84f, 0.28f, 0.92f, 0.85f);

        // === Normal Rake (54 ticks): pull rake high/back -> snapping forward claw rake -> recover ===
        private static readonly BodyKeyframe[] NormalRakeBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(9f, -0.10f, 0.01f, -9f),
            new BodyKeyframe(16f, 0.22f, -0.02f, 17f),
            new BodyKeyframe(30f, 0.14f, -0.01f, 10f),
            new BodyKeyframe(54f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalRakeKeys =
        {
            new WeaponKeyframe(0f, 0.28f, -0.12f, 22f, 1.00f),
            new WeaponKeyframe(9f, -0.06f, 0.40f, -68f, 1.06f),
            new WeaponKeyframe(16f, 0.72f, -0.06f, 44f, 1.15f),
            new WeaponKeyframe(30f, 0.56f, -0.12f, 54f, 1.05f),
            new WeaponKeyframe(54f, 0.28f, -0.12f, 22f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise rake overhead as violet siphon whispers ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.40f, -0.08f, 0.02f, -8f),
            new BodyKeyframe(1.00f, -0.15f, 0.02f, -14f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupKeys =
        {
            new WeaponKeyframe(0.00f, 0.28f, -0.12f, 22f, 1.00f),
            new WeaponKeyframe(0.45f, -0.02f, 0.40f, -66f, 1.06f),
            new WeaponKeyframe(1.00f, -0.14f, 0.48f, -92f, 1.12f)
        };

        // === Skill Drain (88 ticks): thrust rake deep into target + hold siphon @ ticks 16 & 32 ===
        private static readonly BodyKeyframe[] SkillDrainBody =
        {
            new BodyKeyframe(0f, -0.15f, 0.02f, -14f),
            new BodyKeyframe(8f, 0.28f, -0.02f, 20f),
            new BodyKeyframe(22f, 0.20f, 0f, 14f),
            new BodyKeyframe(36f, 0.26f, -0.02f, 18f),
            new BodyKeyframe(56f, 0.12f, 0f, 8f),
            new BodyKeyframe(88f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillDrainKeys =
        {
            new WeaponKeyframe(0f, -0.14f, 0.48f, -92f, 1.12f),
            new WeaponKeyframe(8f, 0.78f, -0.04f, 44f, 1.22f),
            new WeaponKeyframe(18f, 0.62f, -0.02f, 38f, 1.16f),
            new WeaponKeyframe(32f, 0.76f, -0.08f, 48f, 1.20f),
            new WeaponKeyframe(56f, 0.50f, -0.12f, 36f, 1.08f),
            new WeaponKeyframe(88f, 0.28f, -0.12f, 22f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillDrain))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalRake, 54, aimAngle);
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
                case ClipNormalRake:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalRakeBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillDrain:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillDrainBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.5f : 2.0f);
                float posX = moving ? 0.24f : 0.28f;
                float posZ = (moving ? -0.05f : -0.12f) + Mathf.Sin(tickPhase * 0.8f) * 0.012f;
                float angle = (moving ? 12f : 22f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, RakeDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalRake:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalRakeKeys, t);
                    if (t >= 7f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalRakeKeys, t, ctx.BaseDrawPos, alt, RakeDrawSize, ctx.FacingLeft, VioletGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RakeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupKeys, prog);
                    float hum = Mathf.Sin(t * 1.5f) * 0.010f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + hum, kf.PosZ, kf.AngleDeg, RakeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillDrain:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillDrainKeys, t);
                    if (t >= 1f && t <= 36f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillDrainKeys, t, ctx.BaseDrawPos, alt, RakeDrawSize, ctx.FacingLeft, VioletGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, RakeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
