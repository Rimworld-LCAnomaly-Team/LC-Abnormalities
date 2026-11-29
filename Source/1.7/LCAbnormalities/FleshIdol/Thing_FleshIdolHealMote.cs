using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FleshIdol
{
    /// <summary>被血肉偶像神迹治愈的殖民者身上的圣金十字微光特效。</summary>
    public class Thing_FleshIdolHealMote : Thing
    {
        private Pawn targetPawn;
        private Vector3 fallbackPos;
        private int ageTicks;
        private const int DurationTicks = 34;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Pawn healedPawn)
        {
            targetPawn = healedPawn;
            fallbackPos = healedPawn != null ? healedPawn.DrawPos.Yto0() : Vector3.zero;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= DurationTicks)
            {
                Destroy();
                return;
            }

            if (targetPawn != null && targetPawn.Spawned && targetPawn.Map == Map)
            {
                fallbackPos = targetPawn.DrawPos.Yto0();
                if (targetPawn.Position.InBounds(Map) && Position != targetPawn.Position)
                {
                    Position = targetPawn.Position;
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || FleshIdolMaterials.MiracleWaveMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)DurationTicks);
            float alpha = Mathf.Sin(t * Mathf.PI) * 0.88f;
            if (alpha <= 0.01f)
            {
                return;
            }

            props ??= new MaterialPropertyBlock();
            props.SetColor(FleshIdolMaterials.PropColor, new Color(1.0f, 0.88f, 0.48f, 0.92f));
            props.SetColor(FleshIdolMaterials.PropCoreColor, new Color(1.0f, 0.99f, 0.90f, 1.0f));
            props.SetFloat(FleshIdolMaterials.PropProgress, t);
            props.SetFloat(FleshIdolMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(FleshIdolMaterials.PropAlpha, alpha);
            props.SetFloat(FleshIdolMaterials.PropIntensity, 1.25f);
            props.SetFloat(FleshIdolMaterials.PropMode, 0.0f);

            float size = Mathf.Lerp(1.05f, 1.75f, t);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(fallbackPos.x, alt, fallbackPos.z + t * 0.25f),
                Quaternion.identity,
                new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, FleshIdolMaterials.MiracleWaveMat, 0, null, 0, props);
        }
    }
}
