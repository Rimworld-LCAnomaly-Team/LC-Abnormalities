using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 小红帽跨房回旋飞镰投掷体（对应脑叶公司 RedHoodThrowedAxe + Attack_axe_throw）：
    /// 展开的赤红弯镰高速自旋飞向目标并在沿途切裂敌方单位，抵达顶点后沿回旋轨迹飞回小红帽手中！
    /// </summary>
    public class Thing_LittleRedThrownSickle : Thing
    {
        private Pawn owner;
        private Vector3 exactPos;
        private Vector3 apexPos;
        private float flightSpeed = 0.42f; // cells per tick (~25.2 cells/sec)
        private float damageAmount = 22f;
        private bool ownerIsHired;
        private bool returning;
        private float spinAngleDeg;
        private int ageTicks;
        private const int MaxLifetimeTicks = 135;
        private bool initialized;

        private readonly HashSet<int> hitOutbound = new HashSet<int>();
        private readonly HashSet<int> hitReturn = new HashSet<int>();

        public void Initialize(Pawn thrower, Vector3 startPos, Vector3 targetPos, float damage, bool isHired)
        {
            owner = thrower;
            exactPos = startPos.Yto0();
            Vector3 delta = (targetPos.Yto0() - exactPos);
            float dist = delta.magnitude;
            Vector3 dir = dist > 0.05f ? (delta / dist) : Vector3.right;
            // Overshoot target slightly by 1.5 cells so the sickle visibly carves through the prey before booming back
            float reach = Mathf.Clamp(dist + 1.5f, 4.5f, 16.0f);
            apexPos = exactPos + dir * reach;
            damageAmount = Mathf.Max(8f, damage);
            ownerIsHired = isHired;
            returning = false;
            spinAngleDeg = 0f;
            ageTicks = 0;
            hitOutbound.Clear();
            hitReturn.Clear();
            initialized = true;
        }

        private void NotifyReturnAndDestroy()
        {
            if (owner != null && !owner.Destroyed)
            {
                owner.TryGetComp<CompLittleRedRidingHoodedMercenary>()?.NotifyThrownSickleReturned();
            }

            if (!Destroyed)
            {
                Destroy();
            }
        }

        protected override void Tick()
        {
            if (!initialized || Map == null)
            {
                NotifyReturnAndDestroy();
                return;
            }

            ageTicks++;
            spinAngleDeg = (spinAngleDeg + 34f) % 360f;

            if (ageTicks >= MaxLifetimeTicks || owner == null || owner.Dead || owner.Destroyed || !owner.Spawned)
            {
                NotifyReturnAndDestroy();
                return;
            }

            Vector3 dest = returning ? owner.DrawPos.Yto0() : apexPos;
            Vector3 toDest = dest - exactPos;
            float dist = toDest.magnitude;

            if (!returning && dist <= flightSpeed * 1.15f)
            {
                exactPos = apexPos;
                returning = true;
                // Dramatic crimson vortex slash at turnaround apex
                LittleRedVfxUtility.SpawnSlash(Map, exactPos, Rand.Range(0f, 360f), 2.1f, flipSweep: false, berserk: true, lifeTicks: 14, spanRad: 3.1f);
            }
            else if (returning && dist <= 0.85f)
            {
                NotifyReturnAndDestroy();
                return;
            }
            else if (dist > 0.001f)
            {
                float curSpeed = returning ? flightSpeed * 1.18f : flightSpeed;
                exactPos += (toDest / dist) * Mathf.Min(curSpeed, dist);
            }

            IntVec3 cell = exactPos.ToIntVec3().ClampInsideMap(Map);
            if (cell != Position)
            {
                Position = cell;
            }

            // Spawn trailing crimson crescent whoosh rings every 5 ticks
            if (ageTicks % 5 == 0)
            {
                LittleRedVfxUtility.SpawnSlash(Map, exactPos, spinAngleDeg, 1.55f, flipSweep: (ageTicks % 10 == 0), berserk: false, lifeTicks: 9, spanRad: 2.35f);
            }

            // Carve enemies within 1.35 cells of spinning sickle
            HashSet<int> hitSet = returning ? hitReturn : hitOutbound;
            IReadOnlyList<Pawn> pawns = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn candidate = pawns[i];
                if (candidate == null || candidate == owner || candidate.Dead || candidate.Destroyed || !candidate.Spawned)
                {
                    continue;
                }

                if (hitSet.Contains(candidate.thingIDNumber))
                {
                    continue;
                }

                bool canHit = (ownerIsHired || (owner.Faction != null && owner.Faction.IsPlayer))
                    ? candidate.HostileTo(owner)
                    : ((candidate.RaceProps?.Humanlike ?? false) || candidate.HostileTo(owner));
                if (!canHit)
                {
                    continue;
                }

                if ((candidate.DrawPos.Yto0() - exactPos).sqrMagnitude <= 1.45f * 1.45f)
                {
                    hitSet.Add(candidate.thingIDNumber);
                    float dmg = returning ? damageAmount * 0.80f : damageAmount;
                    candidate.TakeDamage(new DamageInfo(
                        LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                        dmg,
                        0.50f,
                        instigator: owner));

                    LittleRedVfxUtility.SpawnSlash(Map, candidate.DrawPos.Yto0(), Rand.Range(0f, 360f), 1.85f, flipSweep: returning, berserk: false, lifeTicks: 13);
                    LittleRedVfxUtility.SpawnImpactBurst(Map, candidate.DrawPos.Yto0(), 1.0f, berserk: false);
                    LCAbnormalitiesHelper.PlaySoundAt(Rand.Bool ? LittleRedDefOf.LC_LittleRed_Atk1 : LittleRedDefOf.LC_LittleRed_Atk2, candidate);
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || LittleRedMaterials.ThrownSickleMat == null)
            {
                return;
            }

            float alt = AltitudeLayer.Projectile.AltitudeFor() + 0.04f;
            Quaternion rot = Quaternion.AngleAxis(spinAngleDeg, Vector3.up);
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                rot,
                new Vector3(1.45f, 1f, 1.45f));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LittleRedMaterials.ThrownSickleMat, 0);
        }
    }
}
