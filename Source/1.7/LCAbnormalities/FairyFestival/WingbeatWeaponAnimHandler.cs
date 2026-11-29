using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// F-04-83 精灵盛宴 E.G.O. 武器「振翅」（EgoWeapon_FairyFestival）专属动画处理器：
    /// 贴图原图翅刃朝右（0°），支持轻盈妖精连斩（ClipNormalSlash）与
    /// 主动技能「精灵贪飨盛宴」的猩红翅刃连劈及吸血愈伤演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class WingbeatWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_FairyFestival";

        public const string ClipNormalSlash = "Wingbeat_NormalSlash";
        public const string ClipSkillWarmup = "Wingbeat_SkillWarmup";
        public const string ClipSkillFeast = "Wingbeat_SkillFeast";

        private static readonly Vector2 WingDrawSize = new Vector2(1.20f, 1.20f);
        private static readonly Color RoseGhostTint = new Color(0.95f, 0.34f, 0.56f, 0.85f);

        // === Normal Slash (48 ticks): nimble twin-wing sweep -> crisp follow-through -> recover ===
        private static readonly BodyKeyframe[] NormalSlashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(7f, -0.09f, 0.01f, -9f),
            new BodyKeyframe(14f, 0.22f, -0.02f, 16f),
            new BodyKeyframe(26f, 0.12f, 0f, 8f),
            new BodyKeyframe(48f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalSlashWingA =
        {
            new WeaponKeyframe(0f, 0.30f, -0.06f, -10f, 1.00f),
            new WeaponKeyframe(7f, 0.04f, 0.34f, -48f, 1.05f),
            new WeaponKeyframe(14f, 0.62f, -0.08f, 28f, 1.14f),
            new WeaponKeyframe(26f, 0.48f, -0.14f, 38f, 1.04f),
            new WeaponKeyframe(48f, 0.30f, -0.06f, -10f, 1.00f)
        };

        private static readonly WeaponKeyframe[] NormalSlashWingB =
        {
            new WeaponKeyframe(0f, 0.30f, -0.06f, -10f, 1.00f),
            new WeaponKeyframe(7f, 0.16f, -0.24f, 38f, 1.05f),
            new WeaponKeyframe(14f, 0.64f, 0.14f, -26f, 1.14f),
            new WeaponKeyframe(26f, 0.46f, 0.10f, -18f, 1.04f),
            new WeaponKeyframe(48f, 0.30f, -0.06f, -10f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise wing fan as emerald-crimson sparkles gather ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.06f, 0.02f, -7f),
            new BodyKeyframe(1.00f, -0.14f, 0.03f, -14f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupWing =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.06f, -10f, 1.00f),
            new WeaponKeyframe(0.45f, 0.10f, 0.32f, -46f, 1.08f),
            new WeaponKeyframe(1.00f, -0.04f, 0.44f, -64f, 1.14f)
        };

        // === Skill Feast (86 ticks): Slash 1 @ 5 -> Reversed Slash 2 @ 12 -> Feast Rend @ 24 ===
        private static readonly BodyKeyframe[] SkillFeastBody =
        {
            new BodyKeyframe(0f, -0.14f, 0.03f, -14f),
            new BodyKeyframe(5f, 0.24f, -0.02f, 18f),
            new BodyKeyframe(12f, 0.18f, 0.01f, 10f),
            new BodyKeyframe(18f, -0.12f, 0.03f, -12f),
            new BodyKeyframe(24f, 0.34f, -0.04f, 26f),
            new BodyKeyframe(48f, 0.16f, -0.01f, 10f),
            new BodyKeyframe(86f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillFeastWing =
        {
            new WeaponKeyframe(0f, -0.04f, 0.44f, -64f, 1.14f),
            new WeaponKeyframe(5f, 0.64f, -0.08f, 28f, 1.18f),
            new WeaponKeyframe(12f, 0.60f, 0.16f, -24f, 1.18f),
            new WeaponKeyframe(18f, -0.06f, 0.48f, -70f, 1.22f),
            new WeaponKeyframe(24f, 0.72f, -0.14f, 40f, 1.28f),
            new WeaponKeyframe(48f, 0.50f, -0.10f, 16f, 1.10f),
            new WeaponKeyframe(86f, 0.30f, -0.06f, -10f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillFeast))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            int variant = ((Find.TickManager?.TicksGame ?? 0) & 1);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalSlash, 48, aimAngle, variant: variant);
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
                case ClipNormalSlash:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalSlashBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillFeast:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillFeastBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.12f;
                float flutter = Mathf.Sin(tickPhase) * (moving ? 5.5f : 2.6f);
                float posX = moving ? 0.30f : 0.30f;
                float posZ = (moving ? -0.02f : -0.06f) + Mathf.Sin(tickPhase * 0.9f) * 0.014f;
                float angle = (moving ? -16f : -10f) + flutter;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, WingDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalSlash:
                {
                    WeaponKeyframe[] keys = ctx.ActiveAnim.Variant == 0 ? NormalSlashWingA : NormalSlashWingB;
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(keys, t);
                    if (t >= 6f && t <= 20f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, keys, t, ctx.BaseDrawPos, alt, WingDrawSize, ctx.FacingLeft, RoseGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, WingDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupWing, prog);
                    float shimmer = Mathf.Sin(t * 1.5f) * 0.012f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + shimmer, kf.PosZ, kf.AngleDeg, WingDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillFeast:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillFeastWing, t);
                    if (t >= 1f && t <= 34f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillFeastWing, t, ctx.BaseDrawPos, alt, WingDrawSize, ctx.FacingLeft, RoseGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, WingDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
