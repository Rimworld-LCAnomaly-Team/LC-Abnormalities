using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>焦化少女与 E.G.O. 武器“第四把火”共用的原版序列帧火焰与爆炸特效生成器。</summary>
    public static class ScorchedGirlVfx
    {
        public static void SpawnMuzzleBlast(Vector3 origin, Vector3 directionFlat, Map map)
        {
            if (map == null || !origin.InBounds(map))
            {
                return;
            }

            Vector3 dir = directionFlat.Yto0();
            if (dir.sqrMagnitude < 0.0001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            float angleFlat = dir.AngleFlat();
            Vector3 muzzlePos = origin + dir * 0.62f;

            // FireMuzzle.png 火焰默认朝东 (+X = 90°)，旋转对齐发射方向
            if (ScorchedGirlDefOf.LC_FourthMatch_Muzzle != null)
            {
                FleckCreationData data = FleckMaker.GetDataStatic(muzzlePos, map, ScorchedGirlDefOf.LC_FourthMatch_Muzzle, 1.05f);
                data.rotation = angleFlat - 90f;
                data.velocityAngle = angleFlat;
                data.velocitySpeed = 1.6f;
                map.flecks.CreateFleck(data);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Glow != null)
            {
                FleckCreationData glow = FleckMaker.GetDataStatic(muzzlePos, map, ScorchedGirlDefOf.LC_FourthMatch_Glow, 0.78f);
                glow.rotation = Rand.Range(0f, 360f);
                map.flecks.CreateFleck(glow);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Spark != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    FleckCreationData spark = FleckMaker.GetDataStatic(
                        muzzlePos + new Vector3(Rand.Range(-0.14f, 0.14f), 0f, Rand.Range(-0.14f, 0.14f)),
                        map,
                        ScorchedGirlDefOf.LC_FourthMatch_Spark,
                        Rand.Range(0.55f, 0.95f));
                    spark.rotation = Rand.Range(0f, 360f);
                    spark.rotationRate = Rand.Range(-220f, 220f);
                    spark.velocityAngle = angleFlat + Rand.Range(-32f, 32f);
                    spark.velocitySpeed = Rand.Range(2.4f, 5.2f);
                    map.flecks.CreateFleck(spark);
                }
            }
        }

        public static void SpawnProjectileTrail(Vector3 pos, float travelAngleFlat, Map map)
        {
            if (map == null || !pos.InBounds(map))
            {
                return;
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Spark != null)
            {
                FleckCreationData spark = FleckMaker.GetDataStatic(
                    pos + new Vector3(Rand.Range(-0.12f, 0.12f), 0f, Rand.Range(-0.12f, 0.12f)),
                    map,
                    ScorchedGirlDefOf.LC_FourthMatch_Spark,
                    Rand.Range(0.50f, 0.85f));
                spark.rotation = Rand.Range(0f, 360f);
                spark.rotationRate = Rand.Range(-180f, 180f);
                spark.velocityAngle = travelAngleFlat + 180f + Rand.Range(-35f, 35f);
                spark.velocitySpeed = Rand.Range(0.8f, 2.2f);
                map.flecks.CreateFleck(spark);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Glow != null && Rand.Chance(0.55f))
            {
                FleckCreationData glow = FleckMaker.GetDataStatic(pos, map, ScorchedGirlDefOf.LC_FourthMatch_Glow, 0.48f);
                glow.rotation = Rand.Range(0f, 360f);
                map.flecks.CreateFleck(glow);
            }

            if (Rand.Chance(0.35f))
            {
                FleckMaker.ThrowSmoke(pos, map, Rand.Range(0.55f, 0.9f));
            }
        }

        public static void SpawnFlameExplosion(Vector3 center, Map map, float scale = 1.0f)
        {
            if (map == null || !center.InBounds(map))
            {
                return;
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Glow != null)
            {
                FleckCreationData glow = FleckMaker.GetDataStatic(center, map, ScorchedGirlDefOf.LC_FourthMatch_Glow, 1.45f * scale);
                glow.rotation = Rand.Range(0f, 360f);
                map.flecks.CreateFleck(glow);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_HitRing != null)
            {
                FleckCreationData ring = FleckMaker.GetDataStatic(center, map, ScorchedGirlDefOf.LC_FourthMatch_HitRing, 1.05f * scale);
                ring.rotation = Rand.Range(0f, 360f);
                map.flecks.CreateFleck(ring);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Explosion != null)
            {
                FleckCreationData exp = FleckMaker.GetDataStatic(center, map, ScorchedGirlDefOf.LC_FourthMatch_Explosion, 1.10f * scale);
                exp.rotation = Rand.Range(0f, 360f);
                map.flecks.CreateFleck(exp);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Central != null)
            {
                FleckCreationData central = FleckMaker.GetDataStatic(
                    center + new Vector3(Rand.Range(-0.15f, 0.15f), 0f, Rand.Range(-0.15f, 0.15f)),
                    map,
                    ScorchedGirlDefOf.LC_FourthMatch_Central,
                    1.0f * scale);
                central.rotation = Rand.Range(0f, 360f);
                map.flecks.CreateFleck(central);
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Arc != null)
            {
                int arcCount = scale >= 1.5f ? 4 : 2;
                for (int i = 0; i < arcCount; i++)
                {
                    float ang = i * (360f / arcCount) + Rand.Range(-30f, 30f);
                    Vector3 arcPos = center + Quaternion.AngleAxis(ang, Vector3.up) * Vector3.forward * (0.45f * scale);
                    FleckCreationData arc = FleckMaker.GetDataStatic(arcPos, map, ScorchedGirlDefOf.LC_FourthMatch_Arc, 0.95f * scale);
                    arc.rotation = ang;
                    map.flecks.CreateFleck(arc);
                }
            }

            if (ScorchedGirlDefOf.LC_FourthMatch_Spark != null)
            {
                int sparkCount = scale >= 1.5f ? 12 : 7;
                for (int i = 0; i < sparkCount; i++)
                {
                    float ang = Rand.Range(0f, 360f);
                    FleckCreationData spark = FleckMaker.GetDataStatic(
                        center + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, Rand.Range(-0.25f, 0.25f)),
                        map,
                        ScorchedGirlDefOf.LC_FourthMatch_Spark,
                        Rand.Range(0.75f, 1.25f) * scale);
                    spark.rotation = ang;
                    spark.rotationRate = Rand.Range(-260f, 260f);
                    spark.velocityAngle = ang;
                    spark.velocitySpeed = Rand.Range(2.2f, 5.8f) * Mathf.Sqrt(scale);
                    map.flecks.CreateFleck(spark);
                }
            }

            FleckMaker.ThrowSmoke(center, map, 1.6f * scale);
        }

        public static void SpawnEmberSpark(Vector3 pos, Map map, float scale = 0.65f)
        {
            if (map == null || !pos.InBounds(map) || ScorchedGirlDefOf.LC_FourthMatch_Spark == null)
            {
                return;
            }

            FleckCreationData spark = FleckMaker.GetDataStatic(
                pos + new Vector3(Rand.Range(-0.18f, 0.18f), 0f, Rand.Range(0.05f, 0.28f)),
                map,
                ScorchedGirlDefOf.LC_FourthMatch_Spark,
                scale);
            spark.rotation = Rand.Range(0f, 360f);
            spark.rotationRate = Rand.Range(-150f, 150f);
            spark.velocityAngle = Rand.Range(-35f, 35f);
            spark.velocitySpeed = Rand.Range(0.7f, 1.8f);
            map.flecks.CreateFleck(spark);
        }

        public static void SpawnWarningMark(Vector3 pos, Map map, float scale = 1.0f)
        {
            if (map == null || !pos.InBounds(map) || ScorchedGirlDefOf.LC_ScorchedGirl_Mark == null)
            {
                return;
            }

            FleckCreationData mark = FleckMaker.GetDataStatic(pos + new Vector3(0f, 0f, 0.85f), map, ScorchedGirlDefOf.LC_ScorchedGirl_Mark, scale);
            mark.velocityAngle = 0f;
            mark.velocitySpeed = 0.32f;
            map.flecks.CreateFleck(mark);
        }
    }
}
