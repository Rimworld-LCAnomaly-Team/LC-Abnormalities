using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.VoidDream
{
    /// <summary>
    /// T-02-99 虚空之梦 E.G.O. 武器「梦乡」（EgoWeapon_VoidDream）专属动画处理器：
    /// 贴图原图星月梦角铳枪口朝右（0°），支持星辉睡弹轻柔后坐（ClipRangeShot）、近战钝击（ClipMeleeTap）与
    /// 主动技能「吞梦催眠爆裂」的双重唤醒啼鸣-噩梦撕裂波演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class VoidDreamWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_VoidDream";

        public const string ClipRangeShot = "VoidDream_RangeShot";
        public const string ClipMeleeTap = "VoidDream_MeleeTap";
        public const string ClipSkillWarmup = "VoidDream_SkillWarmup";
        public const string ClipSkillLullaby = "VoidDream_SkillLullaby";

        private static readonly Vector2 HornDrawSize = new Vector2(0.72f, 0.72f);
        private static readonly Color LilacGhostTint = new Color(0.76f, 0.54f, 1.0f, 0.85f);

        // === Range Shot (24 ticks): gentle dreamy kickback -> calm floaty aim recovery ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -3f),
            new BodyKeyframe(5f, -0.08f, 0.01f, -7f),
            new BodyKeyframe(14f, -0.02f, 0f, -1f),
            new BodyKeyframe(24f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotHorn =
        {
            new WeaponKeyframe(0f, 0.42f, -0.02f, -3f, 1.00f),
            new WeaponKeyframe(5f, 0.28f, 0.12f, -24f, 1.08f),
            new WeaponKeyframe(14f, 0.40f, 0.01f, -5f, 1.03f),
            new WeaponKeyframe(24f, 0.38f, -0.04f, 0f, 1.00f)
        };

        // === Melee Tap (40 ticks): sweeping crescent horn whack ===
        private static readonly BodyKeyframe[] MeleeTapBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(7f, 0.16f, -0.01f, 13f),
            new BodyKeyframe(18f, 0.08f, 0f, 6f),
            new BodyKeyframe(40f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeTapHorn =
        {
            new WeaponKeyframe(0f, 0.14f, 0.24f, -40f, 1.00f),
            new WeaponKeyframe(7f, 0.56f, -0.06f, 24f, 1.08f),
            new WeaponKeyframe(18f, 0.46f, -0.08f, 12f, 1.02f),
            new WeaponKeyframe(40f, 0.38f, -0.04f, 0f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise horn heavenward to chime dreamy echoes ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.06f, 0.02f, -6f),
            new BodyKeyframe(1.00f, -0.10f, 0.03f, -10f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupHorn =
        {
            new WeaponKeyframe(0.00f, 0.38f, -0.04f, 0f, 1.00f),
            new WeaponKeyframe(0.45f, 0.22f, 0.24f, -42f, 1.06f),
            new WeaponKeyframe(1.00f, 0.16f, 0.32f, -54f, 1.12f)
        };

        // === Skill Lullaby (88 ticks): forward chime burst (0..10) + nightmare roar recoil @ tick 26 ===
        private static readonly BodyKeyframe[] SkillLullabyBody =
        {
            new BodyKeyframe(0f, -0.10f, 0.03f, -10f),
            new BodyKeyframe(8f, 0.14f, 0.00f, 10f),
            new BodyKeyframe(20f, -0.06f, 0.02f, -6f),
            new BodyKeyframe(26f, -0.16f, 0.03f, -15f),
            new BodyKeyframe(48f, -0.04f, 0.01f, -4f),
            new BodyKeyframe(88f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillLullabyHorn =
        {
            new WeaponKeyframe(0f, 0.16f, 0.32f, -54f, 1.12f),
            new WeaponKeyframe(8f, 0.54f, 0.00f, 4f, 1.16f),
            new WeaponKeyframe(20f, 0.40f, 0.12f, -18f, 1.14f),
            new WeaponKeyframe(26f, 0.24f, 0.26f, -38f, 1.24f),
            new WeaponKeyframe(48f, 0.42f, 0.02f, -6f, 1.08f),
            new WeaponKeyframe(88f, 0.38f, -0.04f, 0f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillLullaby))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipMeleeTap, 40, aimAngle);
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
                case ClipMeleeTap:
                    kf = EgoWeaponAnimationUtility.SampleBody(MeleeTapBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillLullaby:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillLullabyBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 5.0f : 2.2f);
                float posX = moving ? 0.34f : 0.38f;
                float posZ = (moving ? 0.00f : -0.04f) + Mathf.Sin(tickPhase * 0.8f) * 0.014f;
                float angle = (moving ? -6f : 0f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, HornDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeShotHorn, t);
                    if (t >= 2f && t <= 12f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, RangeShotHorn, t, ctx.BaseDrawPos, alt, HornDrawSize, ctx.FacingLeft, LilacGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, HornDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipMeleeTap:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(MeleeTapHorn, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, HornDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupHorn, prog);
                    float chime = Mathf.Sin(t * 1.4f) * 0.014f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + chime, kf.AngleDeg, HornDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillLullaby:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillLullabyHorn, t);
                    if (t >= 3f && t <= 34f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillLullabyHorn, t, ctx.BaseDrawPos, alt, HornDrawSize, ctx.FacingLeft, LilacGhostTint);
                    }
                    float shake = (t >= 25f && t <= 35f) ? Mathf.Sin(t * 2.2f) * 0.02f * (1f - (t - 25f) / 10f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + shake, kf.AngleDeg, HornDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
