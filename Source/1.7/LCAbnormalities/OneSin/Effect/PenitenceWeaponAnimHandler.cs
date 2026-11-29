using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    /// <summary>
    /// O-03-03 一罪与百善 E.G.O. 武器「忏悔」（EgoWeapon_OneSin）专属动画处理器：
    /// 贴图原图圣骨权杖朝右（0°），支持庄严高举重槌与十字圣光闪烁（ClipNormalSwing）及
    /// 主动技能「赎罪圣辉」的净罪光轮祈祷蓄力与大范围苍白赎罪圣洗演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class PenitenceWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_OneSin";

        public const string ClipNormalSwing = "Penitence_NormalSwing";
        public const string ClipSkillWarmup = "Penitence_SkillWarmup";
        public const string ClipSkillAbsolution = "Penitence_SkillAbsolution";

        private static readonly Vector2 MaceDrawSize = new Vector2(1.25f, 1.25f);
        private static readonly Color HolyGhostTint = new Color(0.98f, 0.94f, 0.72f, 0.85f);

        // === Normal Swing (52 ticks): solemn crown lift -> clean radiant mace slam -> recover ===
        private static readonly BodyKeyframe[] NormalSwingBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(9f, -0.09f, 0.02f, -9f),
            new BodyKeyframe(16f, 0.22f, -0.02f, 16f),
            new BodyKeyframe(30f, 0.12f, 0f, 8f),
            new BodyKeyframe(52f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalSwingMace =
        {
            new WeaponKeyframe(0f, 0.30f, -0.08f, -14f, 1.00f),
            new WeaponKeyframe(9f, 0.04f, 0.36f, -52f, 1.05f),
            new WeaponKeyframe(16f, 0.62f, -0.10f, 32f, 1.12f),
            new WeaponKeyframe(30f, 0.48f, -0.14f, 20f, 1.03f),
            new WeaponKeyframe(52f, 0.30f, -0.08f, -14f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise crown-mace upright in solemn absolution prayer ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.06f, 0.02f, -6f),
            new BodyKeyframe(1.00f, -0.12f, 0.04f, -12f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupMace =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.08f, -14f, 1.00f),
            new WeaponKeyframe(0.45f, 0.10f, 0.36f, -60f, 1.06f),
            new WeaponKeyframe(1.00f, 0.02f, 0.48f, -82f, 1.12f)
        };

        // === Skill Absolution (88 ticks): fierce smite @ 7 -> second elevated sanctum plant @ 20 ===
        private static readonly BodyKeyframe[] SkillAbsolutionBody =
        {
            new BodyKeyframe(0f, -0.12f, 0.04f, -12f),
            new BodyKeyframe(7f, 0.28f, -0.03f, 20f),
            new BodyKeyframe(14f, 0.04f, 0.02f, 2f),
            new BodyKeyframe(20f, 0.22f, -0.02f, 14f),
            new BodyKeyframe(48f, 0.08f, 0f, 5f),
            new BodyKeyframe(88f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillAbsolutionMace =
        {
            new WeaponKeyframe(0f, 0.02f, 0.48f, -82f, 1.12f),
            new WeaponKeyframe(7f, 0.68f, -0.12f, 38f, 1.20f),
            new WeaponKeyframe(14f, 0.14f, 0.42f, -72f, 1.18f),
            new WeaponKeyframe(20f, 0.62f, -0.10f, 26f, 1.24f),
            new WeaponKeyframe(48f, 0.46f, -0.10f, 12f, 1.08f),
            new WeaponKeyframe(88f, 0.30f, -0.08f, -14f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillAbsolution))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalSwing, 52, aimAngle);

            Map map = attacker.MapHeld;
            if (map != null && OneSin.Def.ThingDefOf.LC_PenitenceHaloFX != null)
            {
                IntVec3 cell = targetPos.ToIntVec3().ClampInsideMap(map);
                if (cell.InBounds(map) && GenSpawn.Spawn(OneSin.Def.ThingDefOf.LC_PenitenceHaloFX, cell, map) is Thing_PenitenceHaloFX fx)
                {
                    fx.Initialize(targetPos, haloScale: 1.85f, duration: 18, haloMode: 0f);
                }
            }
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
                case ClipNormalSwing:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalSwingBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillAbsolution:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillAbsolutionBody, elapsedTicks);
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
                float tickPhase = (Find.TickManager?.TicksGame ?? 0) * 0.07f;
                float sway = Mathf.Sin(tickPhase) * (moving ? 4.0f : 1.6f);
                float posX = moving ? 0.28f : 0.30f;
                float posZ = (moving ? -0.02f : -0.08f) + Mathf.Sin(tickPhase * 0.7f) * 0.010f;
                float angle = (moving ? -24f : -14f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, MaceDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalSwing:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalSwingMace, t);
                    if (t >= 7f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalSwingMace, t, ctx.BaseDrawPos, alt, MaceDrawSize, ctx.FacingLeft, HolyGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, MaceDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupMace, prog);
                    float auraFloat = Mathf.Sin(t * 1.1f) * 0.012f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ + auraFloat, kf.AngleDeg, MaceDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillAbsolution:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillAbsolutionMace, t);
                    if (t >= 2f && t <= 30f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillAbsolutionMace, t, ctx.BaseDrawPos, alt, MaceDrawSize, ctx.FacingLeft, HolyGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, MaceDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
