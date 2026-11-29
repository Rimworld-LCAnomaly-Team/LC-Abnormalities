using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打 E.G.O. 碳酸能量弹：飞行沿途拖拽葡萄/樱桃微光气泡，命中时绽放碳酸飞溅特效。</summary>
    public class Projectile_WellCheersSoda : Bullet
    {
        private MaterialPropertyBlock haloProps;
        private int flightTicks;

        protected override void TickInterval(int delta)
        {
            base.TickInterval(delta);
            if (Destroyed || !Spawned || Map == null)
            {
                return;
            }

            flightTicks += delta;
            if (flightTicks % 2 == 0)
            {
                Color puffColor = (flightTicks % 4 == 0)
                    ? new Color(0.74f, 0.42f, 0.98f)
                    : new Color(1.0f, 0.48f, 0.72f);
                FleckMaker.ThrowDustPuffThick(ExactPosition, Map, 0.28f, puffColor);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (WellCheersMaterials.SodaBoltMat != null)
            {
                haloProps ??= new MaterialPropertyBlock();
                haloProps.SetColor(WellCheersMaterials.PropColor, new Color(0.70f, 0.36f, 1.0f, 0.90f));
                haloProps.SetColor(WellCheersMaterials.PropAccentCol, new Color(1.0f, 0.28f, 0.54f, 0.85f));
                haloProps.SetColor(WellCheersMaterials.PropCoreColor, new Color(1.0f, 0.95f, 1.0f, 1.0f));
                haloProps.SetFloat(WellCheersMaterials.PropAgeSecs, flightTicks / 60f);
                haloProps.SetFloat(WellCheersMaterials.PropAlpha, 0.88f);
                haloProps.SetFloat(WellCheersMaterials.PropIntensity, 1.35f);

                Vector3 p = drawLoc.Yto0();
                float alt = AltitudeLayer.Projectile.AltitudeFor() - 0.01f;
                Matrix4x4 mat = Matrix4x4.TRS(new Vector3(p.x, alt, p.z), Quaternion.identity, new Vector3(0.58f, 1f, 0.58f));
                Graphics.DrawMesh(MeshPool.plane10, mat, WellCheersMaterials.SodaBoltMat, 0, null, 0, haloProps);
            }

            base.DrawAt(drawLoc, flip);
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            Vector3 impactPos = (hitThing != null && hitThing.Spawned) ? hitThing.DrawPos.Yto0() : ExactPosition.Yto0();
            bool hitLiving = hitThing is Pawn;

            base.Impact(hitThing, blockedByShield);

            if (map != null)
            {
                WellCheersVfxUtility.SpawnImpactSplash(map, impactPos, hitLiving);
            }
        }
    }
}
