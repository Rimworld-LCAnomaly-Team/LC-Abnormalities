using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// O-05-76 幸灾乐祸 E.G.O. 武器「凝视」（EgoWeapon_Schadenfreude）专属动画处理器：
    /// 贴图原图刃盘朝右上 +45°（angle=0° 右上、+45° 水平向前、-45° 垂直向上）。
    /// 支持高速高频锯齿震颤（电锯嗡鸣手感）、回拉前压撕锯（ClipNormalGrind），
    /// 以及主动技能「窥孔锯暴」的四拍连环高速切割与末段红眸破裂终结。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class GazeWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_Schadenfreude";

        public const string ClipNormalGrind = "Gaze_NormalGrind";
        public const string ClipSkillWarmup = "Gaze_SkillWarmup";
        public const string ClipSkillStorm = "Gaze_SkillStorm";

        private static readonly Vector2 SawDrawSize = new Vector2(1.60f, 1.60f);
        private static readonly Color CrimsonSawGhostTint = new Color(0.95f, 0.14f, 0.22f, 0.85f);

        // === Normal Grind (58 ticks): pullback rev -> high-RPM forward buzzsaw carve -> retract ===
        private static readonly BodyKeyframe[] NormalGrindBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(9f, -0.10f, 0.01f, -9f),
            new BodyKeyframe(16f, 0.22f, -0.02f, 16f),
            new BodyKeyframe(32f, 0.18f, -0.01f, 12f),
            new BodyKeyframe(58f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalGrindSaw =
        {
            new WeaponKeyframe(0f, 0.28f, -0.14f, 26f, 1.00f),
            new WeaponKeyframe(9f, -0.04f, 0.34f, -56f, 1.05f),
            new WeaponKeyframe(16f, 0.62f, -0.06f, 46f, 1.14f),
            new WeaponKeyframe(32f, 0.54f, -0.10f, 52f, 1.08f),
            new WeaponKeyframe(58f, 0.28f, -0.14f, 26f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): coil red saw across shoulder while keyhole pulses ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.35f, -0.08f, 0.02f, -9f),
            new BodyKeyframe(1.00f, -0.14f, 0.02f, -15f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupSaw =
        {
            new WeaponKeyframe(0.00f, 0.28f, -0.14f, 26f, 1.00f),
            new WeaponKeyframe(0.45f, -0.04f, 0.36f, -54f, 1.08f),
            new WeaponKeyframe(1.00f, -0.14f, 0.42f, -72f, 1.14f)
        };

        // === Skill Storm (96 ticks): 4-beat continuous keyhole frenzy slash ===
        private static readonly BodyKeyframe[] SkillStormBody =
        {
            new BodyKeyframe(0f, -0.14f, 0.02f, -15f),
            new BodyKeyframe(8f, 0.28f, -0.02f, 20f),
            new BodyKeyframe(20f, 0.18f, 0.02f, 10f),
            new BodyKeyframe(32f, 0.28f, -0.03f, 22f),
            new BodyKeyframe(42f, -0.08f, 0.03f, -12f),
            new BodyKeyframe(50f, 0.32f, -0.04f, 26f),
            new BodyKeyframe(70f, 0.22f, -0.02f, 14f),
            new BodyKeyframe(96f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillStormSaw =
        {
            new WeaponKeyframe(0f, -0.14f, 0.42f, -72f, 1.14f),
            new WeaponKeyframe(8f, 0.66f, -0.06f, 44f, 1.20f),
            new WeaponKeyframe(18f, 0.14f, 0.28f, -38f, 1.16f),
            new WeaponKeyframe(28f, 0.68f, -0.14f, 62f, 1.22f),
            new WeaponKeyframe(40f, -0.10f, 0.46f, -84f, 1.24f),
            new WeaponKeyframe(49f, 0.72f, -0.12f, 52f, 1.28f),
            new WeaponKeyframe(68f, 0.56f, -0.18f, 58f, 1.12f),
            new WeaponKeyframe(96f, 0.28f, -0.14f, 26f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillStorm))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalGrind, 58, aimAngle);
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
                case ClipNormalGrind:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalGrindBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillStorm:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillStormBody, elapsedTicks);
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
            float motorJitter = Mathf.Sin((Find.TickManager?.TicksGame ?? 0) * 2.3f) * 0.008f;

            if (ctx.ActiveAnim == null)
            {
                bool moving = ctx.Pawn.pather != null && ctx.Pawn.pather.Moving;
                float sway = Mathf.Sin((Find.TickManager?.TicksGame ?? 0) * 0.12f) * (moving ? 5f : 2.5f);
                float posX = moving ? 0.24f : 0.28f;
                float posZ = (moving ? -0.06f : -0.14f) + motorJitter;
                float angle = (moving ? 36f : 26f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, SawDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;
            float grindVib = Mathf.Sin(t * 3.1f) * 0.018f;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalGrind:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalGrindSaw, t);
                    if (t >= 8f && t <= 24f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalGrindSaw, t, ctx.BaseDrawPos, alt, SawDrawSize, ctx.FacingLeft, CrimsonSawGhostTint);
                    }
                    float activeVib = (t >= 12f && t <= 34f) ? grindVib : motorJitter;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + activeVib, kf.PosZ + activeVib * 0.6f, kf.AngleDeg, SawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupSaw, prog);
                    float revVib = Mathf.Sin(t * 2.8f) * (0.010f + 0.018f * prog);
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + revVib, kf.PosZ, kf.AngleDeg, SawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillStorm:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillStormSaw, t);
                    if (t >= 4f && t <= 56f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillStormSaw, t, ctx.BaseDrawPos, alt, SawDrawSize, ctx.FacingLeft, CrimsonSawGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + grindVib, kf.PosZ - grindVib * 0.6f, kf.AngleDeg, SawDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
