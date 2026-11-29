using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>
    /// 头顶大鸟同心圆眼眸标记特效：
    /// 1) 绑定于被魅惑者时，随距离/着魔程度由【金黄 → 橙红 → 猩红】渐变，并牵引细微金光丝线指向大鸟；
    /// 2) 绑定于目灯武器被动易伤目标时，呈现高危闪烁金眸印记。
    /// </summary>
    public class Thing_BigBirdEyeMark : Thing
    {
        private Pawn targetPawn;
        private Pawn sourceBigBird;
        private bool trackEnchantment;
        private int ageTicks;
        private int fixedDurationTicks = 90;
        private bool initialized;
        private MaterialPropertyBlock props;
        private MaterialPropertyBlock beamProps;

        public void InitializeEnchantMark(Pawn victim, Pawn bigBird)
        {
            targetPawn = victim;
            sourceBigBird = bigBird;
            trackEnchantment = true;
            ageTicks = 0;
            initialized = true;
        }

        public void InitializeLampMark(Pawn victim, int duration = 75)
        {
            targetPawn = victim;
            sourceBigBird = null;
            trackEnchantment = false;
            fixedDurationTicks = Mathf.Max(20, duration);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || targetPawn == null || targetPawn.Destroyed || targetPawn.Dead || !targetPawn.Spawned || targetPawn.Map != Map)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (targetPawn.Position.InBounds(Map) && Position != targetPawn.Position)
            {
                Position = targetPawn.Position;
            }

            if (trackEnchantment)
            {
                bool hasHediff = BigBirdDefOf.LC_BigBirdEnchanted != null
                    && (targetPawn.health?.hediffSet?.HasHediff(BigBirdDefOf.LC_BigBirdEnchanted) ?? false);
                if (!hasHediff || sourceBigBird == null || sourceBigBird.Destroyed || sourceBigBird.Dead || !sourceBigBird.Spawned)
                {
                    Destroy();
                    return;
                }

                // Subtle golden hypnotic dust motes drifting off the entranced pawn
                if (ageTicks % 24 == 0)
                {
                    FleckMaker.ThrowDustPuffThick(targetPawn.DrawPos + new Vector3(0f, 0f, 0.35f), Map, 0.55f, new Color(1.0f, 0.82f, 0.25f));
                }
            }
            else if (ageTicks >= fixedDurationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || targetPawn == null || !targetPawn.Spawned || BigBirdMaterials.EyeMarkMat == null)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float danger = 0f;
            float alpha = 1f;
            float size = 1.05f;

            if (trackEnchantment)
            {
                // Stage progression mimicking Lobotomy Corp Yellow -> Orange -> Red as victim nears Big Bird or time passes
                float dist = sourceBigBird != null ? targetPawn.Position.DistanceTo(sourceBigBird.Position) : 10f;
                float distDanger = Mathf.Clamp01(1f - (dist - 2.2f) / 10.5f);
                float timeDanger = Mathf.Clamp01(ageTicks / 320f);
                danger = Mathf.Clamp01(Mathf.Max(distDanger, timeDanger * 0.85f));
                alpha = Mathf.Clamp01(ageTicks / 14f);
                size = Mathf.Lerp(0.95f, 1.32f, danger);
            }
            else
            {
                float t = Mathf.Clamp01(ageTicks / (float)fixedDurationTicks);
                danger = 0.35f + 0.35f * Mathf.Sin(t * Mathf.PI);
                alpha = Mathf.Clamp01(ageTicks / 8f) * Mathf.Pow(1f - t, 1.35f);
                size = Mathf.Lerp(1.25f, 0.88f, t);
            }

            if (alpha <= 0.01f)
            {
                return;
            }

            // Yellow (1.0, 0.88, 0.22) -> Orange (1.0, 0.48, 0.10) -> Crimson (0.95, 0.12, 0.08)
            Color yellow = new Color(1.0f, 0.88f, 0.22f, 1.0f);
            Color orange = new Color(1.0f, 0.48f, 0.10f, 1.0f);
            Color crimson = new Color(0.95f, 0.12f, 0.08f, 1.0f);
            Color markCol = danger < 0.5f
                ? Color.Lerp(yellow, orange, danger * 2f)
                : Color.Lerp(orange, crimson, (danger - 0.5f) * 2f);
            Color rimCol = Color.Lerp(new Color(1.0f, 0.98f, 0.72f, 1.0f), new Color(1.0f, 0.45f, 0.35f, 1.0f), danger);

            Vector3 pawnPos = targetPawn.DrawPos.Yto0();
            float bobZ = 1.08f + 0.08f * Mathf.Sin(ageSecs * (3.6f + danger * 4.0f));
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.06f;

            props ??= new MaterialPropertyBlock();
            props.SetColor(BigBirdMaterials.PropColor, markCol);
            props.SetColor(BigBirdMaterials.PropRimColor, rimCol);
            props.SetFloat(BigBirdMaterials.PropAgeSecs, ageSecs);
            props.SetFloat(BigBirdMaterials.PropAlpha, alpha);
            props.SetFloat(BigBirdMaterials.PropDanger, danger);

            Matrix4x4 eyeMat = Matrix4x4.TRS(
                new Vector3(pawnPos.x, alt, pawnPos.z + bobZ),
                Quaternion.identity,
                new Vector3(size * 0.82f, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, eyeMat, BigBirdMaterials.EyeMarkMat, 0, null, 0, props);

            // Subtle golden-crimson hypnotic lure tether connecting Big Bird's lantern to the enchanted pawn
            if (trackEnchantment && sourceBigBird != null && sourceBigBird.Spawned && BigBirdMaterials.LureBeamMat != null)
            {
                Vector3 birdPos = sourceBigBird.DrawPos.Yto0() + new Vector3(0f, 0f, 0.25f);
                Vector3 victimHead = pawnPos + new Vector3(0f, 0f, 0.55f);
                Vector3 delta = victimHead - birdPos;
                float len = delta.magnitude;
                if (len > 0.6f)
                {
                    Vector3 mid = (birdPos + victimHead) * 0.5f;
                    Quaternion rot = Quaternion.LookRotation(delta / len, Vector3.up);
                    float pulseWidth = 0.09f + 0.04f * Mathf.Sin(ageSecs * 7.0f);

                    beamProps ??= new MaterialPropertyBlock();
                    Color tetherCol = markCol;
                    tetherCol.a = (0.24f + 0.16f * danger) * alpha;
                    beamProps.SetColor(BigBirdMaterials.PropColor, tetherCol);

                    Matrix4x4 beamMat = Matrix4x4.TRS(
                        new Vector3(mid.x, alt - 0.03f, mid.z),
                        rot,
                        new Vector3(pulseWidth, 1f, len));
                    Graphics.DrawMesh(MeshPool.plane10, beamMat, BigBirdMaterials.LureBeamMat, 0, null, 0, beamProps);
                }
            }
        }
    }
}
