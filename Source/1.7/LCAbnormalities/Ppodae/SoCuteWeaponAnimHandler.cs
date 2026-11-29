using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Ppodae
{
    /// <summary>
    /// D-02-107 宇宙小可爱 / 波大 E.G.O. 武器「好可爱」（EgoWeapon_Ppodae）专属动画处理器：
    /// 贴图原图兽爪朝正下方（-Z），因此 localAngleDeg=-90° 为正前方（+X），-138° 为高抬上举，-46° 为猛扑下劈。
    /// 支持凶猛兽爪撕抓连击（ClipNormalClaw）与主动技能「狂犬撕咬扑杀」的三连猛抓扑地红震爆裂。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class SoCuteWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_Ppodae";

        public const string ClipNormalClaw = "SoCute_NormalClaw";
        public const string ClipSkillWarmup = "SoCute_SkillWarmup";
        public const string ClipSkillMaul = "SoCute_SkillMaul";

        private static readonly Vector2 PawDrawSize = new Vector2(0.64f, 0.64f);
        private static readonly Color CrimsonGhostTint = new Color(0.95f, 0.16f, 0.22f, 0.85f);

        // === Normal Claw (46 ticks): quick raise -> ferocious downward beast swipe -> recover ===
        private static readonly BodyKeyframe[] NormalClawBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -5f),
            new BodyKeyframe(7f, -0.10f, 0.02f, -10f),
            new BodyKeyframe(14f, 0.24f, -0.02f, 18f),
            new BodyKeyframe(26f, 0.12f, 0f, 8f),
            new BodyKeyframe(46f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalClawPaws =
        {
            new WeaponKeyframe(0f, 0.28f, -0.08f, -80f, 1.00f),
            new WeaponKeyframe(7f, 0.04f, 0.34f, -138f, 1.06f),
            new WeaponKeyframe(14f, 0.62f, -0.10f, -48f, 1.16f),
            new WeaponKeyframe(26f, 0.50f, -0.16f, -38f, 1.04f),
            new WeaponKeyframe(46f, 0.28f, -0.08f, -80f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): crouch low and draw claws back with beastly growl ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.10f, 0.01f, -11f),
            new BodyKeyframe(1.00f, -0.18f, 0.02f, -18f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupPaws =
        {
            new WeaponKeyframe(0.00f, 0.28f, -0.08f, -80f, 1.00f),
            new WeaponKeyframe(0.45f, 0.02f, 0.30f, -132f, 1.06f),
            new WeaponKeyframe(1.00f, -0.12f, 0.40f, -148f, 1.12f)
        };

        // === Skill Maul (84 ticks): Strike 1 @ 5 -> Strike 2 @ 15 -> Leap Beast Slam @ 28 ===
        private static readonly BodyKeyframe[] SkillMaulBody =
        {
            new BodyKeyframe(0f, -0.18f, 0.02f, -18f),
            new BodyKeyframe(5f, 0.24f, -0.01f, 17f),
            new BodyKeyframe(11f, -0.10f, 0.02f, -10f),
            new BodyKeyframe(16f, 0.26f, -0.02f, 20f),
            new BodyKeyframe(22f, -0.16f, 0.04f, -16f),
            new BodyKeyframe(28f, 0.34f, -0.05f, 26f),
            new BodyKeyframe(48f, 0.20f, -0.02f, 14f),
            new BodyKeyframe(84f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillMaulPaws =
        {
            new WeaponKeyframe(0f, -0.12f, 0.40f, -148f, 1.12f),
            new WeaponKeyframe(5f, 0.64f, -0.08f, -50f, 1.16f),
            new WeaponKeyframe(11f, 0.06f, 0.36f, -138f, 1.12f),
            new WeaponKeyframe(16f, 0.66f, -0.06f, -46f, 1.18f),
            new WeaponKeyframe(22f, -0.14f, 0.44f, -154f, 1.20f),
            new WeaponKeyframe(28f, 0.72f, -0.16f, -40f, 1.26f),
            new WeaponKeyframe(48f, 0.54f, -0.14f, -46f, 1.12f),
            new WeaponKeyframe(84f, 0.28f, -0.08f, -80f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillMaul))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalClaw, 46, aimAngle);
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
                case ClipNormalClaw:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalClawBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillMaul:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillMaulBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 6.5f : 2.8f);
                float posX = moving ? 0.30f : 0.28f;
                float posZ = (moving ? -0.04f : -0.08f) + Mathf.Sin(tickPhase * 0.8f) * 0.012f;
                float angle = (moving ? -94f : -80f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, PawDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalClaw:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalClawPaws, t);
                    if (t >= 6f && t <= 20f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalClawPaws, t, ctx.BaseDrawPos, alt, PawDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, PawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupPaws, prog);
                    float snarl = Mathf.Sin(t * 1.9f) * 0.014f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + snarl, kf.PosZ, kf.AngleDeg, PawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillMaul:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillMaulPaws, t);
                    if (t >= 1f && t <= 36f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillMaulPaws, t, ctx.BaseDrawPos, alt, PawDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                    }
                    float quake = (t >= 27f && t <= 37f) ? Mathf.Sin(t * 2.5f) * 0.022f * (1f - (t - 27f) / 10f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + quake, kf.AngleDeg, PawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
