using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟出逃期间随行的“部门大停电”黑森林暗域特效（中央明灯微光 + 暗影中隐现的金色眼眸）。</summary>
    public class Thing_BigBirdBlackoutAura : Thing
    {
        private Pawn owner;
        private int ageTicks;
        private float currentRadius = 9.5f;
        private MaterialPropertyBlock props;

        public void Initialize(Pawn bigBird, float radius = 11.5f)
        {
            owner = bigBird;
            currentRadius = Mathf.Clamp(radius, 6f, 18f);
            ageTicks = 0;
        }

        protected override void Tick()
        {
            ageTicks++;
            if (owner == null || owner.Destroyed || owner.Dead || !owner.Spawned || owner.Map != Map)
            {
                Destroy();
                return;
            }

            CompBigBird comp = (owner as LC_BigBirdPawn)?.BigBirdComp ?? owner.TryGetComp<CompBigBird>();
            if (comp == null || !comp.Escaped)
            {
                Destroy();
                return;
            }

            if (owner.Position.InBounds(Map) && Position != owner.Position)
            {
                Position = owner.Position;
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (owner == null || !owner.Spawned || BigBirdMaterials.BlackoutAuraMat == null)
            {
                return;
            }

            CompBigBird comp = (owner as LC_BigBirdPawn)?.BigBirdComp ?? owner.TryGetComp<CompBigBird>();
            float fadeIn = Mathf.Clamp01(ageTicks / 45f);
            float intensity = (comp != null && (comp.IsPerformingAttract || comp.IsPerformingDeadshot)) ? 1.55f : 1.0f;
            Color eyeTint = (comp != null && comp.IsPerformingDeadshot)
                ? new Color(0.96f, 0.18f, 0.10f, 1.0f)
                : new Color(1.0f, 0.84f, 0.24f, 1.0f);

            props ??= new MaterialPropertyBlock();
            props.SetColor(BigBirdMaterials.PropColor, new Color(0.02f, 0.015f, 0.03f, 0.56f));
            props.SetColor(BigBirdMaterials.PropEyeTint, eyeTint);
            props.SetFloat(BigBirdMaterials.PropAgeSecs, ageTicks / 60f);
            props.SetFloat(BigBirdMaterials.PropAlpha, fadeIn);
            props.SetFloat(BigBirdMaterials.PropIntensity, intensity);

            Vector3 pos = owner.DrawPos.Yto0();
            float alt = AltitudeLayer.Blueprint.AltitudeFor() + 0.02f;
            float size = currentRadius * 2.0f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(pos.x, alt, pos.z),
                Quaternion.identity,
                new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, BigBirdMaterials.BlackoutAuraMat, 0, null, 0, props);
        }
    }
}
