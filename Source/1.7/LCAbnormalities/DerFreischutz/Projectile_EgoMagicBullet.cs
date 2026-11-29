using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    public class Projectile_EgoMagicBullet : Projectile_PiercingMagicBulletBase
    {
        public Projectile_EgoMagicBullet()
        {
            configuredBeamWidth = 0.55f;
            spawnOriginPortalOnLaunch = true;
        }

        public override void Launch(
            Thing launcher,
            Vector3 origin,
            LocalTargetInfo usedTarget,
            LocalTargetInfo intendedTarget,
            ProjectileHitFlags hitFlags,
            bool preventFriendlyFire = false,
            Thing equipment = null,
            ThingDef targetCoverDef = null)
        {
            Map map = launcher?.MapHeld;
            LocalTargetInfo aimTarget = intendedTarget.IsValid ? intendedTarget : usedTarget;
            LocalTargetInfo finalTarget = aimTarget;
            Vector3 launchOrigin = origin.Yto0();

            if (map != null)
            {
                Vector3 aimPos = (aimTarget.HasThing && aimTarget.Thing.Spawned
                    ? aimTarget.Thing.DrawPos
                    : aimTarget.CenterVector3).Yto0();
                Vector3 delta = aimPos - launchOrigin;
                float distToAim = delta.magnitude;
                if (distToAim > 0.01f)
                {
                    Vector3 dir = delta / distToAim;
                    // Start the piercing lance cleanly from the rifle muzzle while staying strictly behind close targets
                    float muzzleOffset = Mathf.Min(0.72f, distToAim * 0.45f);
                    launchOrigin += dir * muzzleOffset;

                    float maxRange = equipment?.def?.Verbs?[0]?.range ?? equipmentDef?.Verbs?[0]?.range ?? 44f;
                    Vector3 exactEnd = ComputeMapBoundedEndPoint(map, launchOrigin, dir, maxRange);
                    SetExactDestination(exactEnd);
                    finalTarget = exactEnd.ToIntVec3().ClampInsideMap(map);
                }
            }

            // Portal was already spawned and burst-triggered by Verb_ShootMagicBullet; spawn instant portal only if fired by another verb
            if (launcher is Pawn p && p.equipment?.PrimaryEq?.PrimaryVerb is Verb_ShootMagicBullet)
            {
                spawnOriginPortalOnLaunch = false;
            }

            base.Launch(launcher, launchOrigin, finalTarget, aimTarget, ProjectileHitFlags.None, false, equipment, targetCoverDef);
        }
    }
}
