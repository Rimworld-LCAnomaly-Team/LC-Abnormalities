using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace MeatLantern.Effect
{
    /// <summary>
    /// O-04-84 肉食提灯 E.G.O. 武器「灯笼」（EgoWeapon_MeatLantern）专属动画处理器：
    /// 贴图原图颚锤朝右（0°），支持血腥张颌重砸（ClipNormalChomp）与主动技能「旋风饕餮啃咬」（Whirlwind_OmNomNom）的狂咬演出。
    /// </summary>
    [StaticConstructorOnStartup]
    public sealed class MeatLanternWeaponAnimHandler : IEgoWeaponAnimationHandler
    {
        public const string WeaponDefName = "EgoWeapon_MeatLantern";

        public const string ClipNormalChomp = "MeatLantern_NormalChomp";
        public const string ClipSkillWarmup = "MeatLantern_SkillWarmup";
        public const string ClipSkillChomp = "MeatLantern_SkillChomp";

        private static readonly Vector2 LanternDrawSize = new Vector2(1.85f, 1.85f);
        private static readonly Color MawGhostTint = new Color(0.92f, 0.14f, 0.18f, 0.85f);

        // === Normal Chomp (54 ticks): heave heavy meat-maw up -> crushing bite slam -> recover ===
        private static readonly BodyKeyframe[] NormalChompBody =
        {
            new BodyKeyframe(0f, -0.04f, 0f, -4f),
            new BodyKeyframe(9f, -0.10f, 0.02f, -10f),
            new BodyKeyframe(16f, 0.24f, -0.03f, 18f),
            new BodyKeyframe(32f, 0.14f, -0.01f, 10f),
            new BodyKeyframe(54f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] NormalChompMaw =
        {
            new WeaponKeyframe(0f, 0.30f, -0.08f, -12f, 1.00f),
            new WeaponKeyframe(9f, 0.04f, 0.38f, -54f, 1.06f),
            new WeaponKeyframe(16f, 0.64f, -0.14f, 34f, 1.15f),
            new WeaponKeyframe(32f, 0.50f, -0.16f, 24f, 1.04f),
            new WeaponKeyframe(54f, 0.30f, -0.08f, -12f, 1.00f)
        };

        // === Skill Warmup (normalized 0..1): raise gaping jagged maw high ===
        private static readonly BodyKeyframe[] SkillWarmupBody =
        {
            new BodyKeyframe(0.00f, 0.00f, 0.00f, 0f),
            new BodyKeyframe(0.45f, -0.08f, 0.02f, -8f),
            new BodyKeyframe(1.00f, -0.15f, 0.03f, -15f)
        };

        private static readonly WeaponKeyframe[] SkillWarmupMaw =
        {
            new WeaponKeyframe(0.00f, 0.30f, -0.08f, -12f, 1.00f),
            new WeaponKeyframe(0.45f, 0.08f, 0.32f, -48f, 1.08f),
            new WeaponKeyframe(1.00f, -0.06f, 0.44f, -68f, 1.15f)
        };

        // === Skill Chomp (72 ticks): lunge forward and slam maw shut on prey ===
        private static readonly BodyKeyframe[] SkillChompBody =
        {
            new BodyKeyframe(0f, -0.15f, 0.03f, -15f),
            new BodyKeyframe(8f, 0.32f, -0.04f, 24f),
            new BodyKeyframe(22f, 0.24f, -0.02f, 16f),
            new BodyKeyframe(42f, 0.10f, 0f, 6f),
            new BodyKeyframe(72f, 0f, 0f, 0f)
        };

        private static readonly WeaponKeyframe[] SkillChompMaw =
        {
            new WeaponKeyframe(0f, -0.06f, 0.44f, -68f, 1.15f),
            new WeaponKeyframe(8f, 0.72f, -0.14f, 42f, 1.24f),
            new WeaponKeyframe(20f, 0.64f, -0.10f, 26f, 1.16f),
            new WeaponKeyframe(40f, 0.48f, -0.12f, 18f, 1.08f),
            new WeaponKeyframe(72f, 0.30f, -0.08f, -12f, 1.00f)
        };

        public void OnNormalMeleeAttack(Pawn attacker, ThingWithComps weapon, Thing target, Verb_MeleeAttack verb)
        {
            if (attacker == null || weapon == null)
            {
                return;
            }

            if (EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillWarmup)
                || EgoWeaponAnimationManager.IsPlaying(attacker, ClipSkillChomp))
            {
                return;
            }

            Vector3 targetPos = target != null
                ? (target.Spawned ? target.DrawPos.Yto0() : target.PositionHeld.ToVector3Shifted().Yto0())
                : (attacker.DrawPos.Yto0() + Vector3.right);
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, targetPos);
            EgoWeaponAnimationManager.Play(attacker, weapon, ClipNormalChomp, 54, aimAngle);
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
                case ClipNormalChomp:
                    kf = EgoWeaponAnimationUtility.SampleBody(NormalChompBody, elapsedTicks);
                    break;
                case ClipSkillWarmup:
                {
                    float prog = Mathf.Clamp01(elapsedTicks / Mathf.Max(1, playback.DurationTicks));
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillWarmupBody, prog);
                    break;
                }
                case ClipSkillChomp:
                    kf = EgoWeaponAnimationUtility.SampleBody(SkillChompBody, elapsedTicks);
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
                float sway = Mathf.Sin(tickPhase) * (moving ? 5.0f : 2.4f);
                float posX = moving ? 0.28f : 0.30f;
                float posZ = (moving ? -0.02f : -0.08f) + Mathf.Sin(tickPhase * 0.8f) * 0.012f;
                float angle = (moving ? -22f : -12f) + sway;

                EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, posX, posZ, angle, LanternDrawSize, ctx.FacingLeft);
                return true;
            }

            float t = ctx.ElapsedTicks;
            float prog = ctx.NormalizedProgress;

            switch (ctx.ActiveAnim.ClipId)
            {
                case ClipNormalChomp:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(NormalChompMaw, t);
                    if (t >= 7f && t <= 22f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, NormalChompMaw, t, ctx.BaseDrawPos, alt, LanternDrawSize, ctx.FacingLeft, MawGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, LanternDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillWarmup:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillWarmupMaw, prog);
                    float tremble = Mathf.Sin(t * 1.6f) * 0.014f * prog;
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX + tremble, kf.PosZ, kf.AngleDeg, LanternDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                case ClipSkillChomp:
                {
                    WeaponKeyframe kf = EgoWeaponAnimationUtility.SampleWeapon(SkillChompMaw, t);
                    if (t >= 2f && t <= 26f)
                    {
                        EgoWeaponAnimationUtility.DrawWeaponAfterimages(mat, SkillChompMaw, t, ctx.BaseDrawPos, alt, LanternDrawSize, ctx.FacingLeft, MawGhostTint);
                    }
                    EgoWeaponAnimationUtility.DrawWeaponSprite(mat, ctx.BaseDrawPos, alt, kf.PosX, kf.PosZ, kf.AngleDeg, LanternDrawSize, ctx.FacingLeft, kf.Scale);
                    return true;
                }

                default:
                    return false;
            }
        }
    }
}
