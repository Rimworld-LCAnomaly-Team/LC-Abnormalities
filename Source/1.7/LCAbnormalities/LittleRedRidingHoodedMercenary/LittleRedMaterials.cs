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
    /// <summary>小红帽雇佣兵与赤红疤痕 E.G.O. 专属自定义 GLSL 450 着色器与解包特效材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class LittleRedMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropTipColor = Shader.PropertyToID("_TipColor");
        public static readonly int PropGoldColor = Shader.PropertyToID("_GoldColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropArcSpan = Shader.PropertyToID("_ArcSpan");
        public static readonly int PropSpread = Shader.PropertyToID("_Spread");
        public static readonly int PropBerserk = Shader.PropertyToID("_Berserk");
        public static readonly int PropPulse = Shader.PropertyToID("_Pulse");

        public static readonly Material SlashMat;
        public static readonly Material ShotgunBlastMat;
        public static readonly Material HuntMarkMat;
        public static readonly Material ThrownSickleMat;
        public static readonly Material DeadPoseMat;

        static LittleRedMaterials()
        {
            Shader slashShader = ShaderDatabase.LoadShader("Map/LC_LittleRedSlash") ?? ShaderDatabase.Transparent;
            Shader blastShader = ShaderDatabase.LoadShader("Map/LC_LittleRedShotgunBlast") ?? ShaderDatabase.MoteGlow;
            Shader markShader = ShaderDatabase.LoadShader("Map/LC_LittleRedHuntMark") ?? ShaderDatabase.Transparent;

            Texture2D huntMarkTex = ContentFinder<Texture2D>.Get("Things/VFX/LittleRedRidingHoodedMercenary/LittleRed_HuntMark", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D thrownSickleTex = ContentFinder<Texture2D>.Get("Things/VFX/LittleRedRidingHoodedMercenary/LittleRed_ThrownSickle", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D deadPoseTex = ContentFinder<Texture2D>.Get("Things/VFX/LittleRedRidingHoodedMercenary/LittleRed_DeadPose", reportFailure: false) ?? BaseContent.WhiteTex;

            SlashMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = slashShader,
                color = new Color(0.95f, 0.09f, 0.14f, 1.0f)
            });

            ShotgunBlastMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = blastShader,
                color = new Color(1.0f, 0.24f, 0.14f, 1.0f)
            });

            HuntMarkMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = huntMarkTex,
                shader = markShader,
                color = new Color(1.0f, 0.16f, 0.16f, 1.0f)
            });

            ThrownSickleMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = thrownSickleTex,
                shader = ShaderDatabase.Cutout,
                color = Color.white
            });

            DeadPoseMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = deadPoseTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });
        }
    }
}
