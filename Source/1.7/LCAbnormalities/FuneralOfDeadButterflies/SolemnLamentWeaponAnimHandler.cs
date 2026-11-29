using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>
    /// T-01-68 亡蝶葬仪 E.G.O. 武器「圣宣」（EgoWeapon_FuneralOfDeadButterflies）专属动画处理器：
    /// 贴图原图黑白双枪枪口朝右（0°），支持敏捷双枪交替连点后坐（ClipRangeShot）、近战枪托鞭击（ClipMeleeWhip）与
    /// 主动技能「死蝶哀歌」（SolemnLament_ButterflyRequiem）的开棺安魂齐射演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class SolemnLamentWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_FuneralOfDeadButterflies";

        public const string ClipRangeShot = "SolemnLament_RangeShot";
        public const string ClipMeleeWhip = "SolemnLament_MeleeWhip";
        public const string ClipSkillWarmup = "SolemnLament_SkillWarmup";
        public const string ClipSkillRequiem = "SolemnLament_SkillRequiem";

        private static readonly Vector2 PistolsDrawSize = new Vector2(1.35f, 1.35f);

        // === Range Shot (20 ticks): alternating twin-pistol kick -> calm aim recovery ===
        private static readonly BodyKeyframe[] RangeShotBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -3f),
            new BodyKeyframe(4f, -0.07f, 0.01f, -6f),
            new BodyKeyframe(12f, 0f, 0f, 0f),
            new BodyKeyframe(20f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] RangeShotPistols =
        {
            new WeaponKeyframe(0f, 0.42f, -0.02f, -4f, 1.00f),
            new WeaponKeyframe(4f, 0.30f, 0.12f, -26f, 1.06f),
            new WeaponKeyframe(11f, 0.40f, 0.00f, -6f, 1.02f),
            new WeaponKeyframe(20f, 0.38f, -0.04f, 0f, 1.00f)
        };

        // === Melee Whip (42 ticks): quick solemn strike ===
        private static readonly BodyKeyframe[] MeleeWhipBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(7f, 0.16f, -0.01f, 14f),
            new BodyKeyframe(18f, 0.10f, 0f, 8f),
            new BodyKeyframe(42f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] MeleeWhipPistols =
        {
            new WeaponKeyframe(0f, 0.16f, 0.22f, -42f, 1.00f),
            new WeaponKeyframe(7f, 0.56f, -0.04f, 22f, 1.06f),
            new WeaponKeyframe(18f, 0.46f, -0.08f, 14f, 1.02f),
            new WeaponKeyframe(42f, 0.38f, -0.04f, 0f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise both pistols solemnly ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.05f, 0.01f, -5f),
            new BodyKeyframe(1.00f, -0.09f, 0.02f, -9f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupPistols =
        {
            new WeaponKeyframe(0.00f, 0.38f, -0.04f, 0f, 1.00f),
            new WeaponKeyframe(0.45f, 0.30f, 0.16f, -32f, 1.04f),
            new WeaponKeyframe(1.00f, 0.42f, 0.04f, -4f, 1.06f)
        };

        // === Skill Requiem (88 ticks): 6 rapid shots (0..30) + solemn final coffin salvo @ 38 ===
        private static readonly BodyKeyframe[] SkillRequiemBody =
        {
            new BodyKeyframe(0f, -0.07f, 0f, -6f),
            new BodyKeyframe(16f, -0.04f, 0f, -3f),
            new BodyKeyframe(30f, -0.08f, 0.01f, -7f),
            new BodyKeyframe(38f, -0.14f, 0.02f, -14f),
            new BodyKeyframe(56f, -0.03f, 0f, -2f),
            new BodyKeyframe(88f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillRequiemPistols =
        {
            new WeaponKeyframe(0f, 0.34f, 0.10f, -22f, 1.05f),
            new WeaponKeyframe(6f, 0.40f, 0.04f, -12f, 1.04f),
            new WeaponKeyframe(12f, 0.32f, 0.12f, -24f, 1.06f),
            new WeaponKeyframe(18f, 0.40f, 0.04f, -12f, 1.04f),
            new WeaponKeyframe(24f, 0.31f, 0.13f, -26f, 1.06f),
            new WeaponKeyframe(30f, 0.39f, 0.05f, -14f, 1.05f),
            new WeaponKeyframe(38f, 0.24f, 0.18f, -38f, 1.12f),
            new WeaponKeyframe(56f, 0.40f, 0.00f, -8f, 1.03f),
            new WeaponKeyframe(88f, 0.38f, -0.04f, 0f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillRequiem))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipMeleeWhip, 42, aimAngle);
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
                case ClipMeleeWhip:
                    kf = EgoWeaponAnimationUtility.SampleBody(MeleeWhipBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillRequiem:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillRequiemBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.11f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.5f : 1.8f);
                float posX = moving ? 0.34f : 0.38f;
                float posZ = (moving ? -0.02f : -0.04f) + Mathf.Sin(tickPhase * 0.8f) * 0.008f;
                float angle = (moving ? -6f : 0f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, PistolsDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipRangeShot:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(RangeShotPistols, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, PistolsDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipMeleeWhip:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(MeleeWhipPistols, t);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, PistolsDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupPistols, prog);
                    float tremble = Mathf.Sin(t * 1.8f) * 0.008f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + tremble, kf.PosZ, kf.AngleDeg, PistolsDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillRequiem:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillRequiemPistols, t);
                    float kick = (t < 34f) ? Mathf.Sin(t * 2.8f) * 2.2f : 0f;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg + kick, PistolsDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
