using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>
    /// F-05-52 韦尔奇乐牌汽水核心组件：
    /// 1. 保留标准 ZAYIN 异想体四维工作/产 PE-Box/提取苏打 E.G.O 机制；
    /// 2. 对齐脑叶公司原作口味规则：本能→红罐(外伤)、洞察→蓝罐(精神)、沟通/压迫→紫罐(双效)；
    /// 3. 支持收容平台右键直接交互与 Gizmo 点选饮用汽水（含独立冷却、双虾舞动与差结果海浪渔船演出）。
    /// </summary>
    public class CompWellCheers : CompLCAbnormality
    {
        private WellCheersFlavor currentFlavor = WellCheersFlavor.Purple;
        private EAnomalyWorkType lastStudyWorkType = EAnomalyWorkType.Attachment;
        private int lastDirectDrinkTick = -999999;
        private int canVisibleUntilTick = -1;

        public CompProperties_WellCheers PropsWellCheers => (CompProperties_WellCheers)props;

        public LC_WellCheersPawn WellCheersPawn => parent as LC_WellCheersPawn;

        public WellCheersFlavor CurrentFlavor => currentFlavor;

        public int DirectDrinkCooldownTicksRemaining
        {
            get
            {
                if (PropsWellCheers.directDrinkCooldownTicks <= 0 || Find.TickManager == null)
                {
                    return 0;
                }

                int elapsed = Find.TickManager.TicksGame - lastDirectDrinkTick;
                return Mathf.Max(0, PropsWellCheers.directDrinkCooldownTicks - elapsed);
            }
        }

        public bool IsDirectDrinkOnCooldown => DirectDrinkCooldownTicksRemaining > 0;

        /// <summary>工作、直接交互或刚刚出罐期间在 FREE! 出货槽显示对应颜色汽水罐。</summary>
        public bool ShouldShowDispensedCan
        {
            get
            {
                if (Find.TickManager == null)
                {
                    return true;
                }

                int now = Find.TickManager.TicksGame;
                if (now < canVisibleUntilTick)
                {
                    return true;
                }

                LC_WellCheersPawn pawn = WellCheersPawn;
                return pawn != null && (pawn.IsWorkingNow || pawn.IsDispensingNow);
            }
        }

        public static WellCheersFlavor MapWorkTypeToFlavor(EAnomalyWorkType workType)
        {
            switch (workType)
            {
                case EAnomalyWorkType.Instinct:
                    return WellCheersFlavor.Red;
                case EAnomalyWorkType.Insight:
                    return WellCheersFlavor.Blue;
                default:
                    return WellCheersFlavor.Purple;
            }
        }

        public static EAnomalyWorkType MapFlavorToWorkType(WellCheersFlavor flavor)
        {
            switch (flavor)
            {
                case WellCheersFlavor.Red:
                    return EAnomalyWorkType.Instinct;
                case WellCheersFlavor.Blue:
                    return EAnomalyWorkType.Insight;
                default:
                    return EAnomalyWorkType.Attachment;
            }
        }

        public static string GetFlavorLabel(WellCheersFlavor flavor)
        {
            switch (flavor)
            {
                case WellCheersFlavor.Red:
                    return "LC_WellCheers_FlavorRed".Translate();
                case WellCheersFlavor.Blue:
                    return "LC_WellCheers_FlavorBlue".Translate();
                default:
                    return "LC_WellCheers_FlavorPurple".Translate();
            }
        }

        public static Color GetFlavorColor(WellCheersFlavor flavor)
        {
            switch (flavor)
            {
                case WellCheersFlavor.Red:
                    return new Color(1f, 0.36f, 0.36f, 1f);
                case WellCheersFlavor.Blue:
                    return new Color(0.28f, 0.88f, 0.96f, 1f);
                default:
                    return new Color(0.66f, 0.40f, 1f, 1f);
            }
        }

        public void SetFlavor(WellCheersFlavor flavor)
        {
            currentFlavor = flavor;
        }

        #region 标准工作回调

        public override void Notify_StudyStart(Pawn studier)
        {
            base.Notify_StudyStart(studier);
            IAbnormalityContainmentUnit unit = HoldingPlaformTargetComp?.HeldUnit;
            if (unit != null)
            {
                lastStudyWorkType = unit.CurWorkType;
                currentFlavor = MapWorkTypeToFlavor(lastStudyWorkType);
            }

            WellCheersPawn?.NotifyWorkingTick();
            LCAbnormalitiesHelper.PlaySoundAt(WellCheersDefOf.LC_WellCheers_Dispense, parent);
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            WellCheersPawn?.NotifyWorkingTick();
        }

        public override bool Notify_StudyInterval(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            lastStudyWorkType = workType;
            currentFlavor = MapWorkTypeToFlavor(workType);
            return base.Notify_StudyInterval(studier, workType);
        }

        protected override void StudyEvent_Good(Pawn studier)
        {
            base.StudyEvent_Good(studier);
            ServeCan(studier, MapWorkTypeToFlavor(lastStudyWorkType), scale: 1f);
        }

        protected override void StudyEvent_Normal(Pawn studier)
        {
            base.StudyEvent_Normal(studier);
            ServeCan(studier, MapWorkTypeToFlavor(lastStudyWorkType), scale: 0.7f);
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            base.StudyEvent_Bad(studier);
            ApplyBadDrink(studier);
        }

        #endregion 标准工作回调

        #region 直接右键交互与 Gizmo

        private Thing GetDirectDrinkTarget()
        {
            IAbnormalityContainmentUnit unit = HoldingPlaformTargetComp?.HeldUnit;
            if (unit == null)
            {
                return null;
            }

            return (unit.IsRoomContainment && parent.Spawned) ? (Thing)parent : unit.UnitThing;
        }

        public AcceptanceReport CanDirectDrink(Pawn pawn)
        {
            Thing target = GetDirectDrinkTarget();
            if (target == null || !target.Spawned || target.Map == null)
            {
                return false;
            }

            if (pawn == null || pawn.Dead || pawn.Downed || !pawn.RaceProps.Humanlike)
            {
                return false;
            }

            if (IsDirectDrinkOnCooldown)
            {
                return "LC_WellCheers_DrinkOnCooldown".Translate(DirectDrinkCooldownTicksRemaining.ToStringTicksToPeriod());
            }

            return true;
        }

        public bool TryOrderDirectDrink(Pawn pawn, WellCheersFlavor flavor)
        {
            Thing target = GetDirectDrinkTarget();
            if (target == null || WellCheersDefOf.LC_DrinkWellCheers == null || !CanDirectDrink(pawn).Accepted)
            {
                return false;
            }

            if (!pawn.CanReach(target, PathEndMode.Touch, Danger.Deadly) || !pawn.CanReserve(target))
            {
                return false;
            }

            Job job = JobMaker.MakeJob(WellCheersDefOf.LC_DrinkWellCheers, target);
            job.count = (int)flavor;
            return pawn.jobs?.TryTakeOrderedJob(job, JobTag.Misc) ?? false;
        }

        public void Notify_DirectDrinkStart(Pawn drinker, WellCheersFlavor flavor)
        {
            currentFlavor = flavor;
            if (parent != null)
            {
                AbnormalityUtility.Discover(parent.def);
            }

            WellCheersPawn?.NotifyWorkingTick();
            LCAbnormalitiesHelper.PlaySoundAt(WellCheersDefOf.LC_WellCheers_Dispense, parent);
        }

        public void Notify_DirectDrinkTick(Pawn drinker)
        {
            WellCheersPawn?.NotifyWorkingTick();
        }

        public void CompleteDirectDrink(Pawn drinker, WellCheersFlavor flavor)
        {
            if (drinker == null || drinker.Dead)
            {
                return;
            }

            currentFlavor = flavor;
            lastDirectDrinkTick = Find.TickManager?.TicksGame ?? 0;
            if (parent != null)
            {
                AbnormalityUtility.Discover(parent.def);
            }

            float successChance = ComputeDirectDrinkSuccessChance(drinker, flavor);
            if (Rand.Chance(successChance))
            {
                float scale = Rand.Chance(0.6f) ? 0.9f : 0.7f;
                ServeCan(drinker, flavor, scale);
            }
            else
            {
                ApplyBadDrink(drinker);
            }
        }

        private float ComputeDirectDrinkSuccessChance(Pawn drinker, WellCheersFlavor flavor)
        {
            CompPawnStatus status = drinker?.TryGetComp<CompPawnStatus>();
            if (status != null && status.Enabled)
            {
                float rate = CheckStudierSkillRequire(status, MapFlavorToWorkType(flavor));
                return Mathf.Clamp(rate + 0.12f, 0.55f, 0.94f);
            }

            float unlockBonus = StudiableComp?.GetWorkSuccessRateOffset() ?? 0f;
            return Mathf.Clamp(PropsWellCheers.directDrinkBaseSuccessChance + unlockBonus, 0.60f, 0.92f);
        }

        public override IEnumerable<FloatMenuOption> GetPlatformFloatMenuOptions(Pawn selPawn)
        {
            Thing target = GetDirectDrinkTarget();
            if (selPawn == null || target == null || !target.Spawned || target.Map == null || !selPawn.RaceProps.Humanlike)
            {
                yield break;
            }

            AcceptanceReport canDrink = CanDirectDrink(selPawn);
            if (!canDrink.Accepted)
            {
                string label = canDrink.Reason.NullOrEmpty()
                    ? "LC_WellCheers_DrinkMenuBase".Translate(parent.LabelCap).Resolve()
                    : "LC_WellCheers_DrinkMenuDisabled".Translate(parent.LabelCap, canDrink.Reason).Resolve();
                yield return new FloatMenuOption(label, null);
                yield break;
            }

            if (!selPawn.CanReach(target, PathEndMode.Touch, Danger.Deadly))
            {
                yield return new FloatMenuOption(
                    "LC_WellCheers_DrinkMenuDisabled".Translate(parent.LabelCap, "NoPath".Translate()).Resolve(),
                    null);
                yield break;
            }

            if (!selPawn.CanReserve(target))
            {
                yield return new FloatMenuOption(
                    "LC_WellCheers_DrinkMenuDisabled".Translate(parent.LabelCap, "Reserved".Translate()).Resolve(),
                    null);
                yield break;
            }

            yield return MakeFlavorFloatOption(selPawn, target, WellCheersFlavor.Red, "LC_WellCheers_DrinkRedOption");
            yield return MakeFlavorFloatOption(selPawn, target, WellCheersFlavor.Blue, "LC_WellCheers_DrinkBlueOption");
            yield return MakeFlavorFloatOption(selPawn, target, WellCheersFlavor.Purple, "LC_WellCheers_DrinkPurpleOption");
        }

        private FloatMenuOption MakeFlavorFloatOption(Pawn selPawn, Thing interactTarget, WellCheersFlavor flavor, string labelKey)
        {
            return FloatMenuUtility.DecoratePrioritizedTask(
                new FloatMenuOption(
                    labelKey.Translate(),
                    delegate
                    {
                        TryOrderDirectDrink(selPawn, flavor);
                    },
                    MenuOptionPriority.Default,
                    null,
                    interactTarget),
                selPawn,
                interactTarget);
        }

        public override IEnumerable<Gizmo> GetPlatformGizmos()
        {
            IAbnormalityContainmentUnit unit = HoldingPlaformTargetComp?.HeldUnit;
            Thing target = GetDirectDrinkTarget();
            if (unit == null || target == null || !target.Spawned || target.Map == null)
            {
                yield break;
            }

            WellCheersFlavor platformFlavor = MapWorkTypeToFlavor(unit.CurWorkType);
            Command_Action cmd = new Command_Action
            {
                defaultLabel = "LC_WellCheers_DrinkGizmoLabel".Translate(),
                defaultDesc = "LC_WellCheers_DrinkGizmoDesc".Translate(GetFlavorLabel(platformFlavor)),
                icon = ContentFinder<Texture2D>.Get("UI/CodexEntries/WellCheers", reportFailure: false) ?? BaseContent.BadTex,
                action = () => OpenDirectDrinkColonistMenu(target, platformFlavor)
            };

            if (IsDirectDrinkOnCooldown)
            {
                cmd.Disable("LC_WellCheers_DrinkOnCooldown".Translate(DirectDrinkCooldownTicksRemaining.ToStringTicksToPeriod()));
            }

            yield return cmd;
        }

        private void OpenDirectDrinkColonistMenu(Thing interactTarget, WellCheersFlavor flavor)
        {
            Map map = interactTarget?.Map;
            if (map?.mapPawns?.FreeColonistsSpawned == null)
            {
                return;
            }

            List<FloatMenuOption> options = new List<FloatMenuOption>();
            List<Pawn> colonists = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < colonists.Count; i++)
            {
                Pawn c = colonists[i];
                if (c == null || c.Dead || c.Downed || !c.CanReach(interactTarget, PathEndMode.Touch, Danger.Deadly))
                {
                    continue;
                }

                Pawn captured = c;
                options.Add(new FloatMenuOption(
                    "LC_WellCheers_DrinkColonistOption".Translate(captured.LabelShortCap, GetFlavorLabel(flavor)),
                    () => TryOrderDirectDrink(captured, flavor)));
            }

            if (options.Count == 0)
            {
                options.Add(new FloatMenuOption("NoColonistAbleToReachTarget".Translate(), null));
            }

            Find.WindowStack.Add(new FloatMenu(options));
        }

        public override string GetPlatformInspectString()
        {
            string flavorName = GetFlavorLabel(currentFlavor);
            if (IsDirectDrinkOnCooldown)
            {
                return "LC_WellCheers_InspectCooldown".Translate(flavorName, DirectDrinkCooldownTicksRemaining.ToStringTicksToPeriod());
            }

            return "LC_WellCheers_InspectReady".Translate(flavorName);
        }

        #endregion 直接右键交互与 Gizmo

        #region 饮用结算与演出特效

        private void ServeCan(Pawn drinker, WellCheersFlavor flavor, float scale)
        {
            if (drinker == null || drinker.Dead)
            {
                return;
            }

            currentFlavor = flavor;
            if (Find.TickManager != null)
            {
                canVisibleUntilTick = Find.TickManager.TicksGame + 180;
            }

            LCAbnormalitiesHelper.PlaySoundAt(WellCheersDefOf.LC_WellCheers_Dispense, parent);
            SoundDef drinkSound = drinker.gender == Gender.Female
                ? (WellCheersDefOf.LC_WellCheers_Drink_Female ?? WellCheersDefOf.LC_WellCheers_Drink)
                : (WellCheersDefOf.LC_WellCheers_Drink_Male ?? WellCheersDefOf.LC_WellCheers_Drink);
            LCAbnormalitiesHelper.PlaySoundAt(drinkSound, drinker);
            WellCheersPawn?.PlayDispenseAnimation();
            SpawnBubbleFx(flavor);

            switch (flavor)
            {
                case WellCheersFlavor.Red:
                    LCAbnormalitiesHelper.HealInjuries(drinker, 18f * scale);
                    LCAbnormalitiesHelper.ApplyOrRefreshHediff(drinker, WellCheersDefOf.LC_WellCheers_Red, 1f);
                    Messages.Message("LC_WellCheers_RedCanMsg".Translate(drinker.LabelShortCap), drinker, MessageTypeDefOf.PositiveEvent, historical: false);
                    break;
                case WellCheersFlavor.Blue:
                    LCAbnormalitiesHelper.RestoreMentalHealth(drinker, 0.45f * scale, 0.10f * scale);
                    LCAbnormalitiesHelper.ApplyOrRefreshHediff(drinker, WellCheersDefOf.LC_WellCheers_Blue, 1f);
                    Messages.Message("LC_WellCheers_BlueCanMsg".Translate(drinker.LabelShortCap), drinker, MessageTypeDefOf.PositiveEvent, historical: false);
                    break;
                default:
                    LCAbnormalitiesHelper.HealInjuries(drinker, 10f * scale);
                    LCAbnormalitiesHelper.RestoreMentalHealth(drinker, 0.25f * scale, 0.06f * scale);
                    LCAbnormalitiesHelper.ApplyOrRefreshHediff(drinker, WellCheersDefOf.LC_WellCheers_Purple, 1f);
                    Messages.Message("LC_WellCheers_PurpleCanMsg".Translate(drinker.LabelShortCap), drinker, MessageTypeDefOf.PositiveEvent, historical: false);
                    break;
            }
        }

        private void ApplyBadDrink(Pawn drinker)
        {
            if (drinker == null || drinker.Dead)
            {
                return;
            }

            LCAbnormalitiesHelper.PlaySoundAt(WellCheersDefOf.LC_WellCheers_Sleep, parent);
            WellCheersPawn?.PlayAbductAnimation();
            SpawnSeaWaveFx();

            LCAbnormalitiesHelper.ApplyOrRefreshHediff(drinker, WellCheersDefOf.LC_WellCheers_DeepSleep, 1f);
            LCAbnormalitiesHelper.ApplyOrRefreshHediff(drinker, RimWorld.HediffDefOf.Hypothermia, 0.25f);
            drinker.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, 15f, instigator: parent));

            Messages.Message(
                "LC_WellCheers_BadDrinkMsg".Translate(drinker.LabelShortCap),
                drinker,
                MessageTypeDefOf.NegativeEvent,
                historical: false);
        }

        private void SpawnSeaWaveFx()
        {
            Map map = parent?.MapHeld;
            IntVec3 pos = parent?.PositionHeld ?? IntVec3.Invalid;
            if (map == null || !pos.InBounds(map) || WellCheersDefOf.LC_FX_WellCheersSeaWave == null)
            {
                return;
            }

            GenSpawn.Spawn(WellCheersDefOf.LC_FX_WellCheersSeaWave, pos, map);
        }

        private void SpawnBubbleFx(WellCheersFlavor flavor)
        {
            Map map = parent?.MapHeld;
            IntVec3 pos = parent?.PositionHeld ?? IntVec3.Invalid;
            if (map == null || !pos.InBounds(map) || WellCheersDefOf.LC_FX_WellCheersBubble == null)
            {
                return;
            }

            if (GenSpawn.Spawn(WellCheersDefOf.LC_FX_WellCheersBubble, pos, map) is LC_FX_WellCheersBubble fx)
            {
                fx.SetFlavor(flavor);
            }
        }

        #endregion 饮用结算与演出特效

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref currentFlavor, "wcCurrentFlavor", WellCheersFlavor.Purple);
            Scribe_Values.Look(ref lastStudyWorkType, "wcLastStudyWorkType", EAnomalyWorkType.Attachment);
            Scribe_Values.Look(ref lastDirectDrinkTick, "wcLastDirectDrinkTick", -999999);
            Scribe_Values.Look(ref canVisibleUntilTick, "wcCanVisibleUntilTick", -1);
        }
    }
}
