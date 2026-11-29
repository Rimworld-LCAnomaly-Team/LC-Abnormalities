using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Effect
{
    /// <summary>
    /// 拟态（EgoWeapon_NothingThere）E.G.O. 武器持握姿势、常规斜劈（Attack_02）与
    /// 「再见。」后仰蓄力高举→爆发前冲砸地全套动画处理器（还原参考视频与 NothingWeapon Spine 数据）。
    /// 注：EgoWeapon_NothingThere.png 刀柄在左下、刀尖指向右上 45°（angle=0° 右上、+45° 水平向前、-45° 垂直向上、-118° 脑后高举）。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class MimicryWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_NothingThere";

        public const string ClipNormalCleave = "Mimicry_NormalCleave";
        public const string ClipGoodbyeWindup = "Mimicry_GoodbyeWindup";
        public const string ClipGoodbyeSlam = "Mimicry_GoodbyeSlam";

        private static readonly Vector2 BladeDrawSize = new Vector2(2.15f, 2.15f);
        private static readonly Color CrimsonGhostTint = new Color(0.98f, 0.14f, 0.18f, 0.85f);

        // === Normal Cleave (54 ticks, Attack_02): fast diagonal overhead-to-ground chop ===
        private static readonly BodyKeyframe[] NormalCleaveBody =
        {
            new BodyKeyframe(0f, -0.05f, 0f, -5f),
            new BodyKeyframe(8f, -0.10f, 0.02f, -10f),
            new BodyKeyframe(14f, 0.22f, -0.02f, 18f),
            new BodyKeyframe(28f, 0.16f, -0.01f, 12f),
            new BodyKeyframe(54f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalCleaveSword =
        {
            new WeaponKeyframe(0f, 0.34f, -0.16f, 54f, 1.0f),
            new WeaponKeyframe(8f, 0.06f, 0.56f, -82f, 1.06f),
            new WeaponKeyframe(14f, 0.66f, -0.18f, 52f, 1.12f),
            new WeaponKeyframe(28f, 0.62f, -0.22f, 58f, 1.04f),
            new WeaponKeyframe(54f, 0.34f, -0.16f, 56f, 1.0f)
        };

        // === "Goodbye." Windup (normalized 0..1, Attack_01 0..1.33s): dramatic backstep + backward lean + overhead hoist behind head ===
        private static readonly BodyKeyframe[] GoodbyeWindupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.25f, -0.08f, 0.01f, -10f),
            new BodyKeyframe(0.55f, -0.15f, 0.02f, -19f),
            new BodyKeyframe(1.00f, -0.18f, 0.02f, -22f)
        };

        private static readonly WeaponKeyframe[] GoodbyeWindupSword =
        {
            new WeaponKeyframe(0.00f, 0.34f, -0.16f, 56f, 1.00f),
            new WeaponKeyframe(0.28f, 0.22f, 0.34f, -48f, 1.04f),
            new WeaponKeyframe(0.60f, -0.08f, 0.56f, -96f, 1.09f),
            new WeaponKeyframe(1.00f, -0.18f, 0.58f, -118f, 1.12f)
        };

        // === "Goodbye." Slam (78 ticks, Attack_01 1.35..2.67s): explosive lunge pinning blade flat onto earth + weighty hold + drag-back ===
        private static readonly BodyKeyframe[] GoodbyeSlamBody =
        {
            new BodyKeyframe(0f, -0.18f, 0.02f, -22f),
            new BodyKeyframe(4f, 0.08f, 0.00f, 10f),
            new BodyKeyframe(8f, 0.30f, -0.05f, 36f),
            new BodyKeyframe(40f, 0.28f, -0.04f, 32f),
            new BodyKeyframe(56f, 0.14f, -0.02f, 16f),
            new BodyKeyframe(78f, 0.00f, 0.00f, 0f)
        };

        private static readonly WeaponKeyframe[] GoodbyeSlamSword =
        {
            new WeaponKeyframe(0f, -0.18f, 0.58f, -118f, 1.12f),
            new WeaponKeyframe(4f, 0.34f, 0.42f, -28f, 1.18f),
            new WeaponKeyframe(8f, 0.68f, -0.24f, 46f, 1.16f),
            new WeaponKeyframe(40f, 0.68f, -0.24f, 46f, 1.06f),
            new WeaponKeyframe(58f, 0.52f, -0.22f, 52f, 1.02f),
            new WeaponKeyframe(78f, 0.34f, -0.16f, 56f, 1.00f)
        };

        /// <summary>判断是否仍处于「再见。」蓄力或主砸地动作锁定窗内（恢复收尾后允许衔接下一次普攻）。</summary>
        public static bool IsLockedInGoodbyeSlam(Pawn pawn)
        {
            if (pawn == null)
            {
                return false;
            }

            if (EgoWeaponAnimationManager.IsPlaying(pawn, ClipGoodbyeWindup))
            {
                return true;
            }

            if (EgoWeaponAnimationManager.TryGetActive(pawn, out EgoWeaponAnimPlayback active) &&
                string.Equals(active.ClipId, ClipGoodbyeSlam, System.StringComparison.Ordinal))
            {
                int elapsed = (Find.TickManager?.TicksGame ?? active.StartTick) - active.StartTick;
                return elapsed < 52;
            }

            return false;
        }

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null || IsLockedInGoodbyeSlam(attacker))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalCleave, 54, aimAngle);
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
                case ClipNormalCleave:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalCleaveBody, elapsedTicks);
                    break;
                case ClipGoodbyeWindup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(GoodbyeWindupBody, prog);
                    break;
                }
                case ClipGoodbyeSlam:
                    kf = EgoWeaponAnimationUtility.SampleBody(GoodbyeSlamBody, elapsedTicks);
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
                bool isMoving = ctx.Pawn.pather != null && ctx.Pawn.pather.Moving;
                float carryX = isMoving ? 0.16f : 0.34f;
                float carryZ = isMoving ? 0.08f : -0.16f;
                float carryAngle = isMoving ? -16f : 56f;

                EgoWeaponAnimationUtility.DrawWeaponSprite(
                    mat,
                    ctx.BaseDrawPos,
                    alt,
                    carryX,
                    carryZ,
                    carryAngle,
                    BladeDrawSize,
                    ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalCleave:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalCleaveSword, t);
                    if (t >= 7f && t <= 19f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalCleaveSword, t, ctx.BaseDrawPos, alt, BladeDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, BladeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipGoodbyeWindup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(GoodbyeWindupSword, prog);
                    float shake = prog > 0.55f ? Mathf.Sin(t * 1.9f) * 0.022f : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + shake, kf.PosZ + shake * 0.5f, kf.AngleDeg, BladeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipGoodbyeSlam:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(GoodbyeSlamSword, t);
                    if (t >= 1f && t <= 14f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, GoodbyeSlamSword, t, ctx.BaseDrawPos, alt, BladeDrawSize, ctx.FacingLeft, CrimsonGhostTint);
                    }
                    // Heavy impact tremor right as the giant greatsword slams into the earth
                    float impactShake = (t >= 8f && t <= 16f) ? Mathf.Sin(t * 2.6f) * 0.025f * (1f - (t - 8f) / 8f) : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + impactShake, kf.AngleDeg, BladeDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
