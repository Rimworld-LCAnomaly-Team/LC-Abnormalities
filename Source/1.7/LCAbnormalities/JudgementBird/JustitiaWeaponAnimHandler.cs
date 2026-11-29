using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>
    /// 正义裁决者（EgoWeapon_JudgementBird）E.G.O. 武器持握姿势、垂直竖举斩击（Attack_JudeSword_01）与
    /// 「苍白裁决」多段连斩风暴（Attack_JudgeSword_02）动画处理器。
    /// 注：EgoWeapon_JudgementBird.png 刀柄在左下、剑刃指向右上 45°（angle=0° 右上、+45° 水平向前、-45° 垂直向上、-115° 脑后高举）。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class JustitiaWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_JudgementBird";

        public const string ClipNormalSlash = "Justitia_NormalSlash";
        public const string ClipVerdictCharge = "Justitia_VerdictCharge";
        public const string ClipVerdictFlurry = "Justitia_VerdictFlurry";

        private static readonly Vector2 BladeDrawSize = new Vector2(2.05f, 2.05f);
        private static readonly Color PaleGhostTint = new Color(0.60f, 0.94f, 1.0f, 0.85f);
        private static readonly Color GoldGhostTint = new Color(1.0f, 0.90f, 0.56f, 0.80f);

        // === Normal Overhead Slash (62 ticks, Attack_JudeSword_01) ===
        private static readonly BodyKeyframe[] NormalSlashBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(7f, -0.08f, 0.02f, -8f),
            new BodyKeyframe(14f, 0.18f, -0.01f, 12f),
            new BodyKeyframe(38f, 0.14f, 0f, 9f),
            new BodyKeyframe(62f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalSlashSword =
        {
            new WeaponKeyframe(0f, 0.34f, -0.22f, 48f, 1.00f),
            new WeaponKeyframe(7f, 0.02f, 0.52f, -48f, 1.06f),
            new WeaponKeyframe(14f, 0.52f, -0.14f, 56f, 1.12f),
            new WeaponKeyframe(38f, 0.50f, -0.16f, 60f, 1.04f),
            new WeaponKeyframe(62f, 0.34f, -0.22f, 48f, 1.00f)
        };

        // === Verdict Charge (normalized 0..1, Attack_JudgeSword_02 0..1.33s): solemn upright stance ===
        private static readonly BodyKeyframe[] VerdictChargeBody =
        {
            new BodyKeyframe(0.0f, 0f, 0f, 0f),
            new BodyKeyframe(0.35f, -0.03f, 0.01f, -3f),
            new BodyKeyframe(1.0f, -0.05f, 0.02f, -4f)
        };

        private static readonly WeaponKeyframe[] VerdictChargeSword =
        {
            new WeaponKeyframe(0.0f, 0.34f, -0.22f, 48f, 1.00f),
            new WeaponKeyframe(0.5f, 0.28f, -0.19f, 45f, 1.02f),
            new WeaponKeyframe(1.0f, 0.26f, -0.18f, 44f, 1.04f)
        };

        // === Verdict Flurry (150 ticks, Attack_JudgeSword_02 1.33..5.00s): 3 heavy cuts + overhead hoist + 7-strike Pale storm ===
        private static readonly BodyKeyframe[] VerdictFlurryBody =
        {
            new BodyKeyframe(0f, -0.05f, 0.02f, -4f),
            new BodyKeyframe(6f, -0.08f, 0.02f, -9f),
            new BodyKeyframe(14f, 0.18f, -0.01f, 16f),
            new BodyKeyframe(22f, 0.12f, 0f, 8f),
            new BodyKeyframe(32f, 0.20f, -0.01f, 15f),
            new BodyKeyframe(44f, 0.14f, 0f, 10f),
            new BodyKeyframe(54f, 0.28f, -0.02f, 18f),
            new BodyKeyframe(64f, -0.02f, 0.01f, -6f),
            new BodyKeyframe(74f, -0.12f, 0.02f, -15f),
            new BodyKeyframe(82f, 0.32f, -0.02f, 14f),
            new BodyKeyframe(112f, 0.26f, -0.01f, 10f),
            new BodyKeyframe(150f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] VerdictFlurrySword =
        {
            new WeaponKeyframe(0f, 0.26f, -0.18f, 44f, 1.04f),
            new WeaponKeyframe(5f, -0.02f, 0.48f, -105f, 1.08f),
            new WeaponKeyframe(14f, 0.56f, -0.16f, 54f, 1.12f),
            new WeaponKeyframe(22f, 0.38f, -0.04f, 32f, 1.08f),
            new WeaponKeyframe(32f, 0.58f, 0.02f, 45f, 1.14f),
            new WeaponKeyframe(42f, 0.36f, 0.02f, 44f, 1.08f),
            new WeaponKeyframe(54f, 0.74f, 0.04f, 44f, 1.16f),
            new WeaponKeyframe(64f, 0.20f, 0.40f, -45f, 1.10f),
            new WeaponKeyframe(74f, -0.14f, 0.58f, -115f, 1.15f),
            new WeaponKeyframe(82f, 0.62f, -0.12f, 50f, 1.18f),
            new WeaponKeyframe(112f, 0.58f, -0.18f, 54f, 1.10f),
            new WeaponKeyframe(130f, 0.46f, -0.20f, 52f, 1.04f),
            new WeaponKeyframe(150f, 0.34f, -0.22f, 48f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipVerdictCharge)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipVerdictFlurry))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalSlash, 62, aimAngle);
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
                case ClipVerdictCharge:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(VerdictChargeBody, prog);
                    break;
                }
                case ClipVerdictFlurry:
                    kf = EgoWeaponAnimationUtility.SampleBody(VerdictFlurryBody, elapsedTicks);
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
                // Low horizontal trailing bandaged greatsword carry matching Video 3 (00:00-00:17)
                EgoWeaponAnimationUtility.DrawWeaponSprite(
                    mat,
                    ctx.BaseDrawPos,
                    alt,
                    0.34f,
                    -0.22f,
                    48f,
                    BladeDrawSize,
                    ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalSlash:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalSlashSword, t);
                    if (t >= 6f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalSlashSword, t, ctx.BaseDrawPos, alt, BladeDrawSize, ctx.FacingLeft, PaleGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, BladeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipVerdictCharge:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(VerdictChargeSword, prog);
                    float pulse = Mathf.Sin(t * 0.35f) * 0.012f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + pulse, kf.AngleDeg, BladeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipVerdictFlurry:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(VerdictFlurrySword, t);
                    float extraAngle = 0f;

                    // During rapid 7-strike Pale storm finisher (ticks 82..112), draw shimmering criss-cross Pale & Gold blade ghosts!
                    if (t >= 82f && t <= 112f)
                    {
                        extraAngle = Mathf.Sin(t * 1.65f) * 14f;
                        float ghostSweepA = Mathf.Sin(t * 1.15f) * 48f + 16f;
                        float ghostSweepB = -Mathf.Cos(t * 1.35f) * 42f + 22f;
                        EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt - 0.003f, 0.56f, 0.02f, ghostSweepA, BladeDrawSize, ctx.FacingLeft, 1.16f, 0.45f, PaleGhostTint);
                        EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt - 0.006f, 0.52f, -0.06f, ghostSweepB, BladeDrawSize, ctx.FacingLeft, 1.12f, 0.38f, GoldGhostTint);
                    }
                    else if ((t >= 4f && t <= 18f) || (t >= 26f && t <= 38f) || (t >= 48f && t <= 60f) || (t >= 74f && t < 82f))
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, VerdictFlurrySword, t, ctx.BaseDrawPos, alt, BladeDrawSize, ctx.FacingLeft, PaleGhostTint);
                    }

                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg + extraAngle, BladeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
