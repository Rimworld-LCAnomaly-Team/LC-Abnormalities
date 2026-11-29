using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>
    /// E.G.O. 武器“梦乡（Engulfing Dream）”专属白伤声波弹丸：
    /// 飞行时携带柔光紫白梦境光晕与微尘尾迹，命中目标时绽放原版风格 BakuWeaponEffect 白伤催眠声波涟漪。
    /// </summary>
    public class Projectile_VoidDreamEgo : Bullet
    {
        private MaterialPropertyBlock haloProps;
        private int flightTicks;

        protected override void Tick()
        {
            base.Tick();
            if (Destroyed || !Spawned || Map == null)
            {
                return;
            }

            flightTicks++;
            if (flightTicks % 2 == 0)
            {
                FleckMaker.ThrowDustPuffThick(ExactPosition, Map, 0.34f, new Color(0.84f, 0.68f, 1.0f));
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);

            if (VoidDreamMaterials.OrbMat != null)
            {
                haloProps ??= new MaterialPropertyBlock();
                haloProps.SetColor(VoidDreamMaterials.PropColor, new Color(0.82f, 0.58f, 1.0f, 0.88f));
                haloProps.SetColor(VoidDreamMaterials.PropAccentCol, new Color(0.62f, 0.96f, 0.92f, 0.82f));
                haloProps.SetColor(VoidDreamMaterials.PropCoreColor, new Color(1.0f, 0.98f, 1.0f, 1.0f));
                haloProps.SetFloat(VoidDreamMaterials.PropAgeSecs, flightTicks / 60f);
                haloProps.SetFloat(VoidDreamMaterials.PropAlpha, 0.85f);
                haloProps.SetFloat(VoidDreamMaterials.PropIntensity, 1.25f);

                Vector3 p = ExactPosition.Yto0();
                float alt = AltitudeLayer.Projectile.AltitudeFor() - 0.01f;
                Matrix4x4 mat = Matrix4x4.TRS(
                    new Vector3(p.x, alt, p.z),
                    Quaternion.identity,
                    new Vector3(0.76f, 1f, 0.76f));
                Graphics.DrawMesh(MeshPool.plane10, mat, VoidDreamMaterials.OrbMat, 0, null, 0, haloProps);
            }
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            Vector3 pos = hitThing != null ? hitThing.DrawPos : ExactPosition;
            base.Impact(hitThing, blockedByShield);

            if (map != null)
            {
                VoidDreamVfxUtility.SpawnEgoWeaponImpact(map, pos);
            }
        }
    }
}
