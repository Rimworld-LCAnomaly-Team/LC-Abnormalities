using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>
    /// F-01-02 焦化少女核心逻辑：良评估 50%/差评估 100% 降计数；突破后点燃导火索伴随哭泣与脚步声冲向人类，
    /// 贴近目标或满 20 秒进入 1.5 秒睁红眼蓄力演出后引爆高额红伤自毁化蛋；若在引爆前被击杀则熄灭化蛋。
    /// </summary>
    public class CompScorchedGirl : CompLCAbnormality
    {
        private int fuseTicksLeft;
        private int detonationPrimeTicks;
        private bool detonated;
        private int studyingGraceTicks;
        private int walkStepCooldown;
        private bool nearTargetForRedEyes;
        private Sustainer fuseSustainer;
        private Sustainer weepingSustainer;

        public CompProperties_ScorchedGirl PropsScorched => (CompProperties_ScorchedGirl)props;

        public int FuseTicksLeft => fuseTicksLeft;

        public bool IsBeingStudiedNow => studyingGraceTicks > 0 && !Escaped;

        public bool IsPrimingDetonation => Escaped && !detonated && detonationPrimeTicks > 0;

        public float DetonationPrimeProgress
        {
            get
            {
                if (!IsPrimingDetonation)
                {
                    return 0f;
                }

                int total = Mathf.Max(1, PropsScorched.primeDurationTicks);
                return Mathf.Clamp01(1f - (detonationPrimeTicks / (float)total));
            }
        }

        public bool ShouldShowRedEyes =>
            IsPrimingDetonation || (Escaped && (nearTargetForRedEyes || fuseTicksLeft <= 300));

        public override void Notify_StudyStart(Pawn studier)
        {
            base.Notify_StudyStart(studier);
            studyingGraceTicks = 30;
            LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_Enter, parent);
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            studyingGraceTicks = 25;
        }

        protected override void StudyEvent_Normal(Pawn studier)
        {
            base.StudyEvent_Normal(studier);
            if (!Escaped && parent != null && !parent.Destroyed && Rand.Chance(0.5f))
            {
                QliphothCountCurrent--;
                EmitMatchFlareFeedback();
            }
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            base.StudyEvent_Bad(studier);
            if (!Escaped && parent != null && !parent.Destroyed)
            {
                EmitMatchFlareFeedback();
            }
        }

        private void EmitMatchFlareFeedback()
        {
            LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_MatchStrike, parent);
            if (parent?.MapHeld != null && parent.PositionHeld.InBounds(parent.MapHeld))
            {
                Vector3 pos = parent.DrawPos;
                for (int i = 0; i < 3; i++)
                {
                    ScorchedGirlVfx.SpawnEmberSpark(pos, parent.MapHeld, Rand.Range(0.55f, 0.85f));
                }
            }
        }

        public override void Notify_Escaped()
        {
            base.Notify_Escaped();
            fuseTicksLeft = PropsScorched.fuseDurationTicks;
            detonationPrimeTicks = 0;
            detonated = false;
            nearTargetForRedEyes = false;
            walkStepCooldown = 15;

            LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_MatchStrike, parent);
            LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_Escape, parent);
            if (parent?.Map != null)
            {
                ScorchedGirlVfx.SpawnWarningMark(parent.DrawPos, parent.Map, 1.15f);
            }

            TryStartBreachSustainers();
        }

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            EndBreachSustainers();
            fuseTicksLeft = 0;
            detonationPrimeTicks = 0;
            detonated = false;
            nearTargetForRedEyes = false;
            studyingGraceTicks = 0;
        }

        public override void TickContained()
        {
            base.TickContained();
            if (studyingGraceTicks > 0)
            {
                studyingGraceTicks--;
            }

            if (parent?.MapHeld == null || !parent.PositionHeld.InBounds(parent.MapHeld))
            {
                return;
            }

            // 火柴随计数器下降或工作激动而燃大，周期性飘散火星
            int interval = (QliphothCountCurrent <= 1 || IsBeingStudiedNow) ? 42 : 110;
            if (parent.IsHashIntervalTick(interval))
            {
                Vector3 sparkPos = parent.DrawPos + new Vector3(-0.32f, 0f, 0.14f);
                ScorchedGirlVfx.SpawnEmberSpark(sparkPos, parent.MapHeld, QliphothCountCurrent <= 1 ? 0.65f : 0.45f);
            }
        }

        public override void TickBreached()
        {
            base.TickBreached();
            if (!Escaped || detonated || parent == null || parent.Destroyed || !parent.Spawned)
            {
                EndBreachSustainers();
                return;
            }

            MaintainBreachSustainers();

            Pawn pawn = parent as Pawn;

            // 自爆蓄力演出阶段（对应原版 MatchGirl_Attack_Baked：停步下蹲 -> 闭眼 -> 睁血红竖瞳 -> 核爆）
            if (detonationPrimeTicks > 0)
            {
                if (pawn?.pather?.Moving == true)
                {
                    pawn.pather.StopDead();
                }

                detonationPrimeTicks--;
                if (detonationPrimeTicks % 8 == 0 && parent.Map != null)
                {
                    ScorchedGirlVfx.SpawnEmberSpark(parent.DrawPos, parent.Map, Rand.Range(0.75f, 1.15f));
                    if (detonationPrimeTicks == PropsScorched.primeDurationTicks / 2 && ScorchedGirlDefOf.LC_FourthMatch_Glow != null)
                    {
                        FleckCreationData flash = FleckMaker.GetDataStatic(parent.DrawPos, parent.Map, ScorchedGirlDefOf.LC_FourthMatch_Glow, 1.15f);
                        parent.Map.flecks.CreateFleck(flash);
                    }
                }

                if (detonationPrimeTicks <= 0)
                {
                    DetonateAndReturnToEgg();
                }
                return;
            }

            // 行走脚步声（每 30 ticks 与 60-tick Walk 动画双脚落地卡点同步）
            if (pawn?.pather?.Moving == true)
            {
                walkStepCooldown--;
                if (walkStepCooldown <= 0)
                {
                    walkStepCooldown = 30;
                    LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_Walk, parent);
                }
            }
            else
            {
                walkStepCooldown = 12;
            }

            // 沿途从火柴头飘洒燃烧火星与热辉光
            if (parent.IsHashIntervalTick(10) && parent.Map != null)
            {
                float side = (pawn as LC_ScorchedGirlPawn)?.IsFacingLeft == true ? 0.34f : -0.34f;
                ScorchedGirlVfx.SpawnEmberSpark(parent.DrawPos + new Vector3(side, 0f, 0.14f), parent.Map, Rand.Range(0.55f, 0.85f));
            }

            fuseTicksLeft--;
            Pawn closeTarget = LCAbnormalitiesHelper.FindNearestHumanlike(parent.Map, parent.Position, PropsScorched.detonateDistance);
            if (parent.IsHashIntervalTick(15))
            {
                nearTargetForRedEyes = closeTarget != null
                    || LCAbnormalitiesHelper.FindNearestHumanlike(parent.Map, parent.Position, 6.5f) != null;
            }

            if (fuseTicksLeft <= 0 || closeTarget != null)
            {
                BeginDetonationPrime(closeTarget);
            }
        }

        private void BeginDetonationPrime(Pawn target)
        {
            if (detonated || detonationPrimeTicks > 0 || parent == null || parent.Destroyed)
            {
                return;
            }

            detonationPrimeTicks = Mathf.Max(30, PropsScorched.primeDurationTicks);
            nearTargetForRedEyes = true;

            if (parent is LC_ScorchedGirlPawn sgPawn)
            {
                sgPawn.pather?.StopDead();
                if (target != null && target.Spawned)
                {
                    sgPawn.FaceCellHorizontal(target.Position);
                }
                sgPawn.UpdateAnimation(force: true);
            }

            LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_Prime, parent);
            if (parent.Map != null)
            {
                ScorchedGirlVfx.SpawnWarningMark(parent.DrawPos, parent.Map, 1.35f);
            }
        }

        public void DetonateAndReturnToEgg()
        {
            if (detonated || parent == null || parent.Destroyed)
            {
                return;
            }

            detonated = true;
            detonationPrimeTicks = 0;
            EndBreachSustainers();

            Map map = parent.MapHeld;
            IntVec3 pos = parent.PositionHeld;
            Vector3 drawPos = parent.Spawned ? parent.DrawPos : pos.ToVector3Shifted();
            int sig = biosignature;

            if (map != null && pos.InBounds(map))
            {
                LCAbnormalitiesHelper.PlaySoundAt(ScorchedGirlDefOf.LC_ScorchedGirl_Explode, parent);
                ScorchedGirlVfx.SpawnFlameExplosion(drawPos, map, scale: 2.15f);
                if (Find.CurrentMap == map)
                {
                    Find.CameraDriver?.shaker?.DoShake(1.6f);
                }

                GenExplosion.DoExplosion(
                    pos,
                    map,
                    PropsScorched.explosionRadius,
                    LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                    parent,
                    damAmount: PropsScorched.explosionDamage,
                    armorPenetration: 0.45f,
                    explosionSound: ScorchedGirlDefOf.LC_ScorchedGirl_Explode,
                    chanceToStartFire: 0.35f,
                    doSoundEffects: false);
                Messages.Message(
                    "LC_ScorchedGirl_DetonatedMsg".Translate(),
                    new LookTargets(pos, map),
                    MessageTypeDefOf.ThreatBig,
                    historical: false);
            }

            LCAbnormalitiesHelper.ReturnEntityToEgg((Pawn)parent, ScorchedGirlDefOf.ScorchedGirlEgg, sig);
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            EndBreachSustainers();
            detonationPrimeTicks = 0;
            if (!detonated)
            {
                if (prevMap != null && parent != null && parent.PositionHeld.InBounds(prevMap))
                {
                    ScorchedGirlDefOf.LC_ScorchedGirl_Death?.PlayOneShot(new TargetInfo(parent.PositionHeld, prevMap));
                }
                base.Notify_Killed(prevMap, dinfo);
            }
        }

        public override void PostDeSpawn(Map map, DestroyMode mode = DestroyMode.Vanish)
        {
            EndBreachSustainers();
            base.PostDeSpawn(map, mode);
        }

        private void TryStartBreachSustainers()
        {
            if (parent == null || !parent.Spawned || parent.Map == null)
            {
                return;
            }

            if ((fuseSustainer == null || fuseSustainer.Ended) && ScorchedGirlDefOf.LC_ScorchedGirl_Fuse != null)
            {
                SoundInfo info = SoundInfo.InMap(parent, MaintenanceType.PerTick);
                fuseSustainer = ScorchedGirlDefOf.LC_ScorchedGirl_Fuse.TrySpawnSustainer(info);
            }

            if ((weepingSustainer == null || weepingSustainer.Ended) && ScorchedGirlDefOf.LC_ScorchedGirl_Weeping != null)
            {
                SoundInfo info = SoundInfo.InMap(parent, MaintenanceType.PerTick);
                weepingSustainer = ScorchedGirlDefOf.LC_ScorchedGirl_Weeping.TrySpawnSustainer(info);
            }
        }

        private void MaintainBreachSustainers()
        {
            TryStartBreachSustainers();
            fuseSustainer?.Maintain();
            weepingSustainer?.Maintain();
        }

        private void EndBreachSustainers()
        {
            if (fuseSustainer != null && !fuseSustainer.Ended)
            {
                fuseSustainer.End();
            }
            fuseSustainer = null;

            if (weepingSustainer != null && !weepingSustainer.Ended)
            {
                weepingSustainer.End();
            }
            weepingSustainer = null;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref fuseTicksLeft, "sgFuseTicksLeft", 0);
            Scribe_Values.Look(ref detonationPrimeTicks, "sgDetonationPrimeTicks", 0);
            Scribe_Values.Look(ref detonated, "sgDetonated", false);
        }
    }
}
