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
    /// 小红帽猎杀标记特效（还原解包 eye_hunt_noeye.png + LC_LittleRedHuntMark 自定义着色器）：
    /// 悬停在被雇佣猎杀或暴走锁定的目标头顶，伴随血红收缩准星脉冲。
    /// </summary>
    public class Thing_LittleRedHuntMark : Thing
    {
        private Pawn hunter;
        private Pawn prey;
        private int ageTicks;
        private bool fadingOut;
        private int fadeTicks;
        private const int FadeDuration = 18;
        private bool initialized;

        private MaterialPropertyBlock markProps;

        public Pawn MarkedPrey => prey;

        public void Initialize(Pawn hunterPawn, Pawn targetPrey)
        {
            hunter = hunterPawn;
            prey = targetPrey;
            ageTicks = 0;
            fadingOut = false;
            fadeTicks = 0;
            initialized = true;
        }

        public void Retarget(Pawn newPrey)
        {
            prey = newPrey;
            fadingOut = false;
            fadeTicks = 0;
        }

        public void BeginFadeOut()
        {
            fadingOut = true;
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (!fadingOut)
            {
                if (hunter == null || hunter.Dead || hunter.Destroyed || !hunter.Spawned ||
                    prey == null || prey.Dead || prey.Destroyed || !prey.Spawned || prey.Map != Map)
                {
                    fadingOut = true;
                }
                else
                {
                    CompLittleRedRidingHoodedMercenary comp = hunter.TryGetComp<CompLittleRedRidingHoodedMercenary>();
                    if (comp == null || !comp.Escaped)
                    {
                        fadingOut = true;
                    }
                    else
                    {
                        IntVec3 preyCell = prey.Position.ClampInsideMap(Map);
                        if (preyCell != Position)
                        {
                            Position = preyCell;
                        }
                    }
                }
            }
            else
            {
                fadeTicks++;
                if (fadeTicks >= FadeDuration)
                {
                    Destroy();
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || LittleRedMaterials.HuntMarkMat == null)
            {
                return;
            }

            float openAlpha = Mathf.Clamp01(ageTicks / 14f);
            float closeAlpha = fadingOut ? Mathf.Clamp01(1f - fadeTicks / (float)FadeDuration) : 1f;
            float alpha = openAlpha * closeAlpha;
            if (alpha <= 0.01f)
            {
                return;
            }

            Vector3 anchor = (prey != null && prey.Spawned) ? prey.DrawPos.Yto0() : Position.ToVector3Shifted().Yto0();
            float hoverZ = 1.05f + 0.06f * Mathf.Sin(ageTicks * 0.14f);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.08f;
            float scale = Mathf.Lerp(1.55f, 1.15f, openAlpha);

            markProps ??= new MaterialPropertyBlock();
            markProps.SetColor(LittleRedMaterials.PropColor, new Color(1.0f, 0.14f, 0.16f, 1.0f));
            markProps.SetColor(LittleRedMaterials.PropGoldColor, new Color(1.0f, 0.86f, 0.30f, 1.0f));
            markProps.SetFloat(LittleRedMaterials.PropAgeSecs, ageTicks / 60f);
            markProps.SetFloat(LittleRedMaterials.PropAlpha, alpha * 0.95f);
            markProps.SetFloat(LittleRedMaterials.PropPulse, 1.15f);

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(anchor.x, alt, anchor.z + hoverZ),
                Quaternion.identity,
                new Vector3(scale, 1f, scale));
            Graphics.DrawMesh(MeshPool.plane10, matrix, LittleRedMaterials.HuntMarkMat, 0, null, 0, markProps);
        }
    }
}
