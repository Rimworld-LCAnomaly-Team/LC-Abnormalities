using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// 魔弹主动技能「魔弹齐射」效果处理器：
    /// 第 1 拍射出冥蓝贯穿主魔弹穿过目标沿线（严格跳过友军）；
    /// 第 14 tick 于目标左右侧翼开启双座紫黑厄运魔门；
    /// 第 28 tick 从双翼魔门交叉贯射两条诅咒黑伤光束交汇穿透目标区域。
    /// </summary>
    public class CompAbilityEffect_MagicBulletBarrage : CompAbilityEffect
    {
        public new CompProperties_AbilityMagicBulletBarrage Props => (CompProperties_AbilityMagicBulletBarrage)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);

            Pawn caster = parent?.pawn;
            Pawn victim = target.Pawn;
            if (caster == null || caster.Dead || !caster.Spawned)
            {
                return;
            }

            Map map = caster.MapHeld;
            if (map == null)
            {
                return;
            }

            Vector3 casterPos = caster.DrawPos.Yto0();
            Vector3 anchorPos = victim != null && victim.Spawned ? victim.DrawPos.Yto0() : target.CenterVector3.Yto0();
            Vector3 dir = (anchorPos - casterPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos);
            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == MagicBulletWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, MagicBulletWeaponAnimHandler.ClipSkillSalvo, 92, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(MagicBulletWeaponAnimHandler.WeaponDefName);
            Vector3 muzzle = casterPos + dir * 0.72f;
            Vector3 mainEnd = ComputeMapBoundedEndPoint(map, muzzle, dir, Props.beamRange);

            TargetInfo loc = new TargetInfo(caster.PositionHeld, map);
            DerFreischutzDefOf.LC_DerFreischutz_Shoot?.PlayOneShot(loc);
            DerFreischutzDefOf.LC_DerFreischutz_Shot?.PlayOneShot(loc);

            FireAllySafePiercingBeam(
                map,
                caster,
                victim,
                muzzle,
                mainEnd,
                beamWidth: 0.72f,
                corridorWidth: 0.95f,
                dmgRange: Props.mainDamageRange,
                armorPen: Props.armorPenetration,
                weaponDef: weaponDef,
                cursedSeventh: false,
                stunTicks: 30);

            if (DerFreischutzDefOf.LC_MagicBulletSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(DerFreischutzDefOf.LC_MagicBulletSkillRunnerFX, caster.PositionHeld, map) is Thing_MagicBulletSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, dir, Props.portalDamageRange, Props.armorPenetration, weaponDef);
                }
            }
        }

        internal static Vector3 ComputeMapBoundedEndPoint(Map map, Vector3 origin, Vector3 dir, float maxDist)
        {
            if (map == null)
            {
                return origin + dir * maxDist;
            }

            float minX = 0.5f;
            float maxX = map.Size.x - 0.5f;
            float minZ = 0.5f;
            float maxZ = map.Size.z - 0.5f;

            float tMax = Mathf.Max(1f, maxDist);
            if (Mathf.Abs(dir.x) > 1e-4f)
            {
                float tx = dir.x > 0f ? (maxX - origin.x) / dir.x : (minX - origin.x) / dir.x;
                if (tx > 0f)
                {
                    tMax = Mathf.Min(tMax, tx);
                }
            }
            if (Mathf.Abs(dir.z) > 1e-4f)
            {
                float tz = dir.z > 0f ? (maxZ - origin.z) / dir.z : (minZ - origin.z) / dir.z;
                if (tz > 0f)
                {
                    tMax = Mathf.Min(tMax, tz);
                }
            }

            Vector3 res = origin + dir * Mathf.Max(0.5f, tMax);
            res.x = Mathf.Clamp(res.x, minX, maxX);
            res.z = Mathf.Clamp(res.z, minZ, maxZ);
            return res;
        }

        internal static void FireAllySafePiercingBeam(
            Map map,
            Pawn caster,
            Pawn primaryTarget,
            Vector3 start,
            Vector3 end,
            float beamWidth,
            float corridorWidth,
            FloatRange dmgRange,
            float armorPen,
            ThingDef weaponDef,
            bool cursedSeventh,
            int stunTicks)
        {
            if (map == null || caster == null)
            {
                return;
            }

            Vector3 a = start.Yto0();
            Vector3 b = end.Yto0();
            Vector3 seg = b - a;
            float len = seg.magnitude;
            if (len < 0.05f)
            {
                return;
            }

            Vector3 dir = seg / len;
            float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
            MagicBulletVfxUtility.SpawnBeam(map, a, b, beamWidth, cursedSeventh ? 210f : 195f, cursedSeventh);

            DamageDef blackDef = LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage;
            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn foe = candidates[i];
                if (foe == null || foe == caster || foe.Dead || foe.Destroyed || !foe.Spawned)
                {
                    continue;
                }
                if (foe != primaryTarget && !foe.HostileTo(caster))
                {
                    continue;
                }

                Vector3 p = foe.DrawPos.Yto0();
                float proj = Vector3.Dot(p - a, dir);
                if (proj < -0.6f || proj > len + 0.6f)
                {
                    continue;
                }

                Vector3 closest = a + dir * Mathf.Clamp(proj, 0f, len);
                if ((p - closest).sqrMagnitude <= corridorWidth * corridorWidth)
                {
                    MagicBulletVfxUtility.SpawnHitBurst(map, foe.DrawPos, dir, beamWidth * 1.10f, cursedSeventh);
                    IntVec3 hitCell = foe.Position.ClampInsideMap(map);
                    if (hitCell.InBounds(map))
                    {
                        DerFreischutzDefOf.LC_DerFreischutz_PierceHit?.PlayOneShot(new TargetInfo(hitCell, map));
                    }

                    foe.TakeDamage(new DamageInfo(blackDef, dmgRange.RandomInRange, armorPen, yaw, caster, weapon: weaponDef));
                    if (!foe.Dead && stunTicks > 0)
                    {
                        foe.stances?.stunner?.StunFor(stunTicks, caster, addBattleLog: false);
                    }
                }
            }
        }

        public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest) => Valid(target);

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            Pawn pawn = target.Pawn;
            if (pawn == null || pawn.Dead)
            {
                if (throwMessages && pawn != null)
                {
                    Messages.Message("LC_EgoSkill_TargetMustBeAlive".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
                }
                return false;
            }

            if (parent?.pawn != null && pawn.Faction != null && pawn.Faction == parent.pawn.Faction)
            {
                if (throwMessages)
                {
                    Messages.Message("LC_EgoSkill_CannotTargetAlly".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
                }
                return false;
            }

            return true;
        }

        public override bool AICanTargetNow(LocalTargetInfo target)
        {
            return Valid(target, false) && parent?.pawn != null && target.Pawn.HostileTo(parent.pawn);
        }
    }
}
