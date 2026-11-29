using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// F-01-69 魔弹射手核心逻辑：从不越狱但可通过 10 PE-Box 请托其发射穿透全图敌我的魔弹；
    /// 完整复刻脑叶公司举枪（Ready）→ 枪口展开符文传送门（create）→ 后坐力击发贯穿全图魔弹（Shoot/Attack）→ 收枪（End）演出，
    /// 第 7 发魔弹必定扭曲瞄准随机殖民者，熔毁时亦会走火穿透设施。
    /// </summary>
    public class CompDerFreischutz : CompLCAbnormality
    {
        private int shotsFired;
        private DerFreischutzAnimPhase animPhase = DerFreischutzAnimPhase.Idle;
        private int phaseTicksElapsed;
        private IntVec3 pendingTargetCell = IntVec3.Invalid;
        private Thing pendingTargetThing;
        private bool pendingShotFired;
        private bool pendingPortalSpawned;
        private bool pendingIsCursedSeventh;
        private bool isBeingStudied;
        private bool aimingLeft;

        // Non-saved runtime portal reference during Ready -> Shoot
        private Thing_MagicBulletPortal activeMuzzlePortal;

        public CompProperties_DerFreischutz PropsFreischutz => (CompProperties_DerFreischutz)props;

        public int ShotsFired => shotsFired;

        public bool IsAiming => animPhase != DerFreischutzAnimPhase.Idle;

        public bool IsBeingStudied => isBeingStudied;

        public bool IsAimingLeft => IsAiming && aimingLeft;

        public DerFreischutzAnimPhase CurrentPhase => animPhase;

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            isBeingStudied = false;
            (parent as LC_DerFreischutzPawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            isBeingStudied = true;
            (parent as LC_DerFreischutzPawn)?.UpdateAnimation();
        }

        public override void Notify_Studied(Pawn studier, bool interrupted = false)
        {
            base.Notify_Studied(studier, interrupted);
            isBeingStudied = false;
            (parent as LC_DerFreischutzPawn)?.UpdateAnimation();

            if (studier == null || parent == null || parent.Destroyed)
            {
                return;
            }

            CompPawnStatus status = studier.TryGetComp<CompPawnStatus>();
            if (status != null && status.GetPawnStatusELevel(EPawnStatus.Justice) < EPawnLevel.III)
            {
                QliphothCountCurrent--;
                Messages.Message("LC_DerFreischutz_LowJusticeMsg".Translate(studier.LabelShortCap), parent, MessageTypeDefOf.NegativeEvent, historical: false);
            }
        }

        public override void TickContained()
        {
            base.TickContained();
            TickFiringSequence();
            (parent as LC_DerFreischutzPawn)?.UpdateAnimation();
        }

        private void TickFiringSequence()
        {
            if (animPhase == DerFreischutzAnimPhase.Idle)
            {
                return;
            }

            phaseTicksElapsed++;
            CompProperties_DerFreischutz p = PropsFreischutz;

            switch (animPhase)
            {
                case DerFreischutzAnimPhase.Ready:
                    // At t=0.5333s (tick 32), Spine "create" event opens the glowing blue runic muzzle portal!
                    if (!pendingPortalSpawned && phaseTicksElapsed >= p.portalCreateTick)
                    {
                        pendingPortalSpawned = true;
                        SpawnMuzzlePortalForPendingShot();
                    }

                    if (phaseTicksElapsed >= p.readyDurationTicks)
                    {
                        animPhase = DerFreischutzAnimPhase.Shoot;
                        phaseTicksElapsed = 0;
                        pendingShotFired = false;
                        (parent as LC_DerFreischutzPawn)?.UpdateAnimation(force: true);
                    }
                    break;

                case DerFreischutzAnimPhase.Shoot:
                    // At t=0.10s (tick 6), Spine "Attack" event unleashes the map-spanning Magic Bullet!
                    if (!pendingShotFired && phaseTicksElapsed >= p.shootFireTick)
                    {
                        pendingShotFired = true;
                        ExecutePendingPiercingShot();
                    }

                    if (phaseTicksElapsed >= p.shootDurationTicks)
                    {
                        animPhase = DerFreischutzAnimPhase.End;
                        phaseTicksElapsed = 0;
                        (parent as LC_DerFreischutzPawn)?.UpdateAnimation(force: true);
                    }
                    break;

                case DerFreischutzAnimPhase.End:
                    if (phaseTicksElapsed == 8 && DerFreischutzDefOf.LC_DerFreischutz_Cocking != null && parent?.MapHeld != null && parent.PositionHeld.InBounds(parent.MapHeld))
                    {
                        DerFreischutzDefOf.LC_DerFreischutz_Cocking.PlayOneShot(new TargetInfo(parent.PositionHeld, parent.MapHeld));
                    }

                    if (phaseTicksElapsed >= p.endDurationTicks)
                    {
                        ResetFiringSequence();
                    }
                    break;
            }
        }

        private void ResetFiringSequence()
        {
            animPhase = DerFreischutzAnimPhase.Idle;
            phaseTicksElapsed = 0;
            pendingTargetCell = IntVec3.Invalid;
            pendingTargetThing = null;
            pendingShotFired = false;
            pendingPortalSpawned = false;
            pendingIsCursedSeventh = false;
            aimingLeft = false;
            if (activeMuzzlePortal != null && !activeMuzzlePortal.Destroyed)
            {
                activeMuzzlePortal.CancelEarly();
            }
            activeMuzzlePortal = null;
            (parent as LC_DerFreischutzPawn)?.UpdateAnimation(force: true);
        }

        protected override void QliphothMeltdown()
        {
            if (parent == null || parent.Destroyed)
            {
                return;
            }

            Map map = parent.MapHeld;
            IntVec3 origin = parent.PositionHeld;
            if (map != null && origin.IsValid)
            {
                Pawn rogueTarget = map.mapPawns?.FreeColonistsSpawned?.RandomElementWithFallback();
                IntVec3 cell = rogueTarget != null && rogueTarget.Spawned ? rogueTarget.Position : map.Center;
                if (cell == origin)
                {
                    cell = origin + IntVec3.East;
                }

                BeginFiringSequence(cell, rogueTarget, cursedSeventh: true);
                Find.LetterStack.ReceiveLetter(
                    "LC_DerFreischutz_MeltdownLabel".Translate(),
                    "LC_DerFreischutz_MeltdownText".Translate(),
                    LetterDefOf.ThreatBig,
                    new LookTargets(origin, map));
            }

            QliphothCountCurrent = QliphothCountMax;
        }

        public bool RequestMagicBulletAt(IntVec3 targetCell)
        {
            return RequestMagicBulletAtTarget(new LocalTargetInfo(targetCell));
        }

        public bool RequestMagicBulletAtTarget(LocalTargetInfo target)
        {
            if (parent == null || parent.Destroyed || PeBoxComp == null || parent.MapHeld == null)
            {
                return false;
            }

            int cost = PropsFreischutz.requestShotCost;
            if (PeBoxComp.CurAmountIndiPebox < cost)
            {
                return false;
            }

            PeBoxComp.CurAmountIndiPebox -= cost;
            shotsFired++;

            IntVec3 actualTarget = target.Cell;
            Thing actualTargetThing = target.HasThing && target.Thing != parent ? target.Thing : null;
            bool isSeventh = false;
            if (shotsFired >= 7)
            {
                shotsFired = 0;
                isSeventh = true;
                Pawn betrayedColonist = parent.MapHeld.mapPawns?.FreeColonistsSpawned?.RandomElementWithFallback();
                if (betrayedColonist != null && betrayedColonist.Spawned)
                {
                    actualTarget = betrayedColonist.Position;
                    actualTargetThing = betrayedColonist;
                    Messages.Message(
                        "LC_DerFreischutz_SeventhShotMsg".Translate(betrayedColonist.LabelShortCap),
                        betrayedColonist,
                        MessageTypeDefOf.ThreatBig,
                        historical: false);
                }
            }

            if (actualTarget == parent.PositionHeld)
            {
                actualTarget = parent.PositionHeld + IntVec3.East;
                actualTargetThing = null;
            }

            BeginFiringSequence(actualTarget, actualTargetThing, isSeventh);
            return true;
        }

        private void BeginFiringSequence(IntVec3 targetCell, Thing targetThing, bool cursedSeventh)
        {
            if (activeMuzzlePortal != null && !activeMuzzlePortal.Destroyed)
            {
                activeMuzzlePortal.CancelEarly();
                activeMuzzlePortal = null;
            }

            IntVec3 origin = parent?.PositionHeld ?? IntVec3.Invalid;
            aimingLeft = origin.IsValid && targetCell.IsValid && targetCell.x < origin.x;

            pendingTargetCell = targetCell;
            pendingTargetThing = targetThing;
            pendingIsCursedSeventh = cursedSeventh;
            pendingShotFired = false;
            pendingPortalSpawned = false;
            animPhase = DerFreischutzAnimPhase.Ready;
            phaseTicksElapsed = 0;

            if (DerFreischutzDefOf.LC_DerFreischutz_Reload != null && parent?.MapHeld != null && origin.InBounds(parent.MapHeld))
            {
                DerFreischutzDefOf.LC_DerFreischutz_Reload.PlayOneShot(new TargetInfo(origin, parent.MapHeld));
            }

            (parent as LC_DerFreischutzPawn)?.UpdateAnimation(force: true);
        }

        private Vector3 ResolvePendingTargetWorldPos(Map map, IntVec3 originCell)
        {
            if (pendingTargetThing != null && !pendingTargetThing.Destroyed && pendingTargetThing.Spawned && pendingTargetThing.Map == map)
            {
                pendingTargetCell = pendingTargetThing.Position;
                return pendingTargetThing.DrawPos.Yto0();
            }

            IntVec3 fallbackCell = pendingTargetCell.IsValid ? pendingTargetCell : (originCell + IntVec3.East);
            return fallbackCell.ToVector3Shifted().Yto0();
        }

        private Vector3 ComputeMuzzleWorldPos(IntVec3 originCell, Vector3 targetVec, out Vector3 exactShotDir)
        {
            Vector3 center = originCell.ToVector3Shifted().Yto0();
            if (parent != null && parent.Spawned)
            {
                center = parent.DrawPos.Yto0();
            }
            else if (parent?.ParentHolder is Thing holderThing)
            {
                center = holderThing.DrawPos.Yto0();
            }

            Vector3 roughDelta = (targetVec - center).Yto0();
            float roughDist = roughDelta.magnitude;
            Vector3 roughDir = roughDist > 0.01f
                ? roughDelta / roughDist
                : (aimingLeft ? Vector3.left : Vector3.right);

            // Align muzzle portal right at the outstretched rifle barrel tip (UV ~0.98, 0.61 at formScale 2.75)
            float signX = aimingLeft ? -1f : 1f;
            Vector3 rifleTip = center + new Vector3(signX * 1.31f, 0f, 0.30f);
            Vector3 muzzlePos = Vector3.Lerp(rifleTip, center + roughDir * 1.35f, 0.35f);

            // Keep muzzle strictly behind very close targets so the shot never reverses direction
            if (roughDist < 1.35f)
            {
                float shrink = Mathf.Clamp01((roughDist - 0.15f) / 1.20f);
                muzzlePos = Vector3.Lerp(center, muzzlePos, shrink);
            }

            // Aim directly from the actual muzzle position through targetVec to eliminate any parallel parallax offset
            Vector3 exactDelta = (targetVec - muzzlePos).Yto0();
            exactShotDir = exactDelta.sqrMagnitude > 0.01f ? exactDelta.normalized : roughDir;
            return muzzlePos;
        }

        private void SpawnMuzzlePortalForPendingShot()
        {
            Map map = parent?.MapHeld;
            IntVec3 originCell = parent?.PositionHeld ?? IntVec3.Invalid;
            if (map == null || !originCell.InBounds(map) || !pendingTargetCell.IsValid)
            {
                return;
            }

            Vector3 targetVec = ResolvePendingTargetWorldPos(map, originCell);
            aimingLeft = targetVec.x < originCell.ToVector3Shifted().x;

            Vector3 muzzlePos = ComputeMuzzleWorldPos(originCell, targetVec, out Vector3 dir);
            activeMuzzlePortal = MagicBulletVfxUtility.SpawnPortal(map, muzzlePos, dir, 1.15f, charging: true, cursedSeventh: pendingIsCursedSeventh);

            SoundDef createSound = pendingIsCursedSeventh
                ? (DerFreischutzDefOf.LC_DerFreischutz_CursedCreate ?? DerFreischutzDefOf.LC_DerFreischutz_Create)
                : DerFreischutzDefOf.LC_DerFreischutz_Create;
            if (createSound != null)
            {
                createSound.PlayOneShot(new TargetInfo(originCell, map));
            }
            if (DerFreischutzDefOf.LC_DerFreischutz_Portal != null)
            {
                DerFreischutzDefOf.LC_DerFreischutz_Portal.PlayOneShot(new TargetInfo(originCell, map));
            }
        }

        private void ExecutePendingPiercingShot()
        {
            Map map = parent?.MapHeld;
            IntVec3 originCell = parent?.PositionHeld ?? IntVec3.Invalid;
            if (map == null || !originCell.InBounds(map) || DerFreischutzDefOf.MagicBullet_Request == null)
            {
                return;
            }

            Vector3 targetVec = ResolvePendingTargetWorldPos(map, originCell);
            aimingLeft = targetVec.x < originCell.ToVector3Shifted().x;

            Vector3 start = ComputeMuzzleWorldPos(originCell, targetVec, out Vector3 dir);
            Vector3 edgePos = Projectile_PiercingMagicBulletBase.ComputeMapBoundedEndPoint(map, start, dir, maxRange: -1f);
            IntVec3 destCell = edgePos.ToIntVec3().ClampInsideMap(map);

            if (activeMuzzlePortal != null && !activeMuzzlePortal.Destroyed)
            {
                activeMuzzlePortal.TriggerFireBurst();
                activeMuzzlePortal = null;
            }
            else
            {
                MagicBulletVfxUtility.SpawnPortal(map, start, dir, 1.15f, charging: false, cursedSeventh: pendingIsCursedSeventh);
            }

            if (DerFreischutzDefOf.LC_DerFreischutz_Shoot != null)
            {
                DerFreischutzDefOf.LC_DerFreischutz_Shoot.PlayOneShot(new TargetInfo(originCell, map));
            }

            Color smokeCol = pendingIsCursedSeventh
                ? new Color(0.28f, 0.14f, 0.52f)
                : new Color(0.12f, 0.28f, 0.58f);
            FleckMaker.ThrowDustPuffThick(start, map, 0.85f, smokeCol);

            LocalTargetInfo intended = pendingTargetThing != null && !pendingTargetThing.Destroyed && pendingTargetThing.Spawned && pendingTargetThing.Map == map
                ? new LocalTargetInfo(pendingTargetThing)
                : new LocalTargetInfo(pendingTargetCell.IsValid ? pendingTargetCell : destCell);

            Projectile_MagicBullet proj = (Projectile_MagicBullet)GenSpawn.Spawn(DerFreischutzDefOf.MagicBullet_Request, originCell, map);
            proj.ConfigureShotVisuals(isCursedSeventh: pendingIsCursedSeventh, beamWidth: 0.72f, spawnOriginPortal: false);
            proj.SetExactDestination(edgePos);
            proj.Launch(parent, start, destCell, intended, ProjectileHitFlags.None);
        }

        public override IEnumerable<Gizmo> GetPlatformGizmos()
        {
            if (parent == null || parent.Destroyed || parent.MapHeld == null)
            {
                yield break;
            }

            int cost = PropsFreischutz.requestShotCost;
            int available = PeBoxComp?.CurAmountIndiPebox ?? 0;

            Command_Action reqCmd = new Command_Action
            {
                defaultLabel = "LC_DerFreischutz_RequestShotLabel".Translate(cost),
                defaultDesc = "LC_DerFreischutz_RequestShotDesc".Translate(cost, shotsFired),
                icon = ContentFinder<Texture2D>.Get("UI/CodexEntries/DerFreischutz", reportFailure: false) ?? BaseContent.BadTex,
                action = () =>
                {
                    if (DerFreischutzDefOf.LC_DerFreischutz_Cocking != null && parent.MapHeld != null && parent.PositionHeld.InBounds(parent.MapHeld))
                    {
                        DerFreischutzDefOf.LC_DerFreischutz_Cocking.PlayOneShot(new TargetInfo(parent.PositionHeld, parent.MapHeld));
                    }
                    TargetingParameters tp = new TargetingParameters
                    {
                        canTargetLocations = true,
                        canTargetPawns = true,
                        canTargetBuildings = true,
                        canTargetSelf = false
                    };
                    Find.Targeter.BeginTargeting(tp, target => RequestMagicBulletAtTarget(target));
                }
            };

            if (available < cost)
            {
                reqCmd.Disable("LC_DerFreischutz_NotEnoughPeBox".Translate(cost, available));
            }

            yield return reqCmd;
        }

        public override string GetPlatformInspectString()
        {
            return "LC_DerFreischutz_InspectCounter".Translate(shotsFired);
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref shotsFired, "dfShotsFired", 0);
            Scribe_Values.Look(ref animPhase, "dfAnimPhase", DerFreischutzAnimPhase.Idle);
            Scribe_Values.Look(ref phaseTicksElapsed, "dfPhaseTicksElapsed", 0);
            Scribe_Values.Look(ref pendingTargetCell, "dfPendingTargetCell", IntVec3.Invalid);
            Scribe_References.Look(ref pendingTargetThing, "dfPendingTargetThing");
            Scribe_Values.Look(ref pendingShotFired, "dfPendingShotFired", false);
            Scribe_Values.Look(ref pendingPortalSpawned, "dfPendingPortalSpawned", false);
            Scribe_Values.Look(ref pendingIsCursedSeventh, "dfPendingIsCursedSeventh", false);
            Scribe_Values.Look(ref isBeingStudied, "dfIsBeingStudied", false);
            Scribe_Values.Look(ref aimingLeft, "dfAimingLeft", false);
        }
    }
}
