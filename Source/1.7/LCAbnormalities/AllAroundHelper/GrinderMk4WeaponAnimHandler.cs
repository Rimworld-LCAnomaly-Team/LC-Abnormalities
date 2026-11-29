using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>
    /// T-05-41 万能帮手 E.G.O. 武器「研磨机 Mk4」（EgoWeapon_AllAroundHelper）专属动画处理器：
    /// 贴图原图刃盘朝右上 +45°（angle=+45° 水平向前、-45° 垂直向上）。
    /// 支持机械电机高频细颤、高速回拉平斩（ClipNormalSaw），以及主动技能「过载突切」的多拍火花撕锯连段。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class GrinderMk4WeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_AllAroundHelper";

        public const string ClipNormalSaw = "GrinderMk4_NormalSaw";
        public const string ClipSkillWarmup = "GrinderMk4_SkillWarmup";
        public const string ClipSkillRush = "GrinderMk4_SkillRush";

        private static readonly Vector2 SawDrawSize = new Vector2(2.05f, 2.05f);
        private static readonly Color CrimsonSawGhostTint = new Color(0.98f, 0.22f, 0.24f, 0.85f);

        // === Normal Saw (54 ticks): windup pullback -> ferocious forward saw carve -> retract ===
        private static readonly BodyKeyframe[] NormalSawBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(8f, -0.10f, 0.01f, -9f),
            new BodyKeyframe(15f, 0.22f, -0.01f, 16f),
            new BodyKeyframe(30f, 0.16f, 0f, 11f),
            new BodyKeyframe(54f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalSawKeys =
        {
            new WeaponKeyframe(0f, 0.28f, -0.12f, 22f, 1.00f),
            new WeaponKeyframe(8f, -0.04f, 0.36f, -62f, 1.06f),
            new WeaponKeyframe(15f, 0.64f, -0.04f, 44f, 1.14f),
            new WeaponKeyframe(30f, 0.56f, -0.08f, 50f, 1.06f),
            new WeaponKeyframe(54f, 0.28f, -0.12f, 22f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): coil red-spattered buzzsaw behind hip ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.40f, -0.09f, 0.01f, -9f),
            new BodyKeyframe(1.00f, -0.16f, 0.02f, -15f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupKeys =
        {
            new WeaponKeyframe(0.00f, 0.28f, -0.12f, 22f, 1.00f),
            new WeaponKeyframe(0.45f, -0.06f, 0.32f, -54f, 1.06f),
            new WeaponKeyframe(1.00f, -0.16f, 0.38f, -74f, 1.12f)
        };

        // === Skill Rush (88 ticks): dash surge -> 3 rapid saw arcs (12, 24, 36) -> overdrive cleave @ 44 ===
        private static readonly BodyKeyframe[] SkillRushBody =
        {
            new BodyKeyframe(0f, -0.16f, 0.02f, -15f),
            new BodyKeyframe(7f, 0.32f, -0.02f, 22f),
            new BodyKeyframe(18f, 0.20f, 0.02f, 12f),
            new BodyKeyframe(30f, 0.28f, -0.02f, 20f),
            new BodyKeyframe(40f, -0.06f, 0.03f, -10f),
            new BodyKeyframe(46f, 0.34f, -0.03f, 26f),
            new BodyKeyframe(66f, 0.18f, -0.01f, 10f),
            new BodyKeyframe(88f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillRushKeys =
        {
            new WeaponKeyframe(0f, -0.16f, 0.38f, -74f, 1.12f),
            new WeaponKeyframe(7f, 0.68f, -0.04f, 44f, 1.20f),
            new WeaponKeyframe(18f, 0.14f, 0.26f, -34f, 1.16f),
            new WeaponKeyframe(28f, 0.66f, -0.12f, 58f, 1.20f),
            new WeaponKeyframe(38f, -0.08f, 0.44f, -82f, 1.22f),
            new WeaponKeyframe(45f, 0.74f, -0.10f, 48f, 1.26f),
            new WeaponKeyframe(66f, 0.52f, -0.14f, 50f, 1.10f),
            new WeaponKeyframe(88f, 0.28f, -0.12f, 22f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillRush))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalSaw, 54, aimAngle);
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
                case ClipNormalSaw:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalSawBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillRush:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillRushBody, elapsedTicks);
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
            float idleHum = Mathf.Sin((Find.TickManager?.TicksGame ?? 0) * 2.1f) * 0.007f;

            if (ctx.ActiveAnim == null)
            {
                bool moving = ctx.Pawn.pather != null && ctx.Pawn.pather.Moving;
                float sway = Mathf.Sin((Find.TickManager?.TicksGame ?? 0) * 0.11f) * (moving ? 4.5f : 2.0f);
                float posX = moving ? 0.25f : 0.28f;
                float posZ = (moving ? -0.05f : -0.12f) + idleHum;
                float angle = (moving ? 32f : 22f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, SawDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;
            float revVib = Mathf.Sin(t * 3.0f) * 0.017f;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalSaw:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalSawKeys, t);
                    if (t >= 7f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalSawKeys, t, ctx.BaseDrawPos, alt, SawDrawSize, ctx.FacingLeft, CrimsonSawGhostTint);
                    }
                    float vib = (t >= 11f && t <= 32f) ? revVib : idleHum;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + vib, kf.PosZ, kf.AngleDeg, SawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupKeys, prog);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + revVib * prog, kf.PosZ, kf.AngleDeg, SawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillRush:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillRushKeys, t);
                    if (t >= 3f && t <= 52f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillRushKeys, t, ctx.BaseDrawPos, alt, SawDrawSize, ctx.FacingLeft, CrimsonSawGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + revVib, kf.PosZ, kf.AngleDeg, SawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
