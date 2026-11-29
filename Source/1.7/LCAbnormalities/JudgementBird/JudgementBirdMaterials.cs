using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟与正义裁决者专属 GLSL 450 着色器与解包特效材质缓存。</summary>
    [StaticConstructorOnStartup]
    public static class JudgementBirdMaterials
    {
        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropAccentColor = Shader.PropertyToID("_AccentColor");
        public static readonly int PropPaleColor = Shader.PropertyToID("_PaleColor");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropEdgeColor = Shader.PropertyToID("_EdgeColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");
        public static readonly int PropPulse = Shader.PropertyToID("_Pulse");
        public static readonly int PropArcSpan = Shader.PropertyToID("_ArcSpan");

        public static readonly Material PaleFieldMat;
        public static readonly Material ScaleGlowMat;
        public static readonly Material JustitiaSlashMat;

        public static readonly Material GallowsTopMat;
        public static readonly Material GallowsPostMat;
        public static readonly Material GallowsBaseMat;
        public static readonly Material GallowsChainMat;
        public static readonly Material BandageWispMat;
        public static readonly Material GroundShadowMat;

        static JudgementBirdMaterials()
        {
            Shader paleFieldShader = ShaderDatabase.LoadShader("Map/LC_JudgementPaleField") ?? ShaderDatabase.MoteGlow;
            Shader scaleGlowShader = ShaderDatabase.LoadShader("Map/LC_JudgementScaleGlow") ?? ShaderDatabase.MoteGlow;
            Shader slashShader = ShaderDatabase.LoadShader("Map/LC_JustitiaPaleSlash") ?? ShaderDatabase.MoteGlow;

            Texture2D scaleTex = ContentFinder<Texture2D>.Get("Things/VFX/JudgementBird/Unbalanced_Scale", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D gallowsTopTex = ContentFinder<Texture2D>.Get("Things/VFX/JudgementBird/Gallows_Top", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D gallowsPostTex = ContentFinder<Texture2D>.Get("Things/VFX/JudgementBird/Gallows_Post", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D gallowsBaseTex = ContentFinder<Texture2D>.Get("Things/VFX/JudgementBird/Gallows_Base", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D gallowsChainTex = ContentFinder<Texture2D>.Get("Things/VFX/JudgementBird/Gallows_Chain", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D bandageTex = ContentFinder<Texture2D>.Get("Things/VFX/JudgementBird/Bandage_Wisp", reportFailure: false) ?? BaseContent.WhiteTex;
            Texture2D shadowTex = ContentFinder<Texture2D>.Get("Things/Skyfaller/SkyfallerShadowCircle", reportFailure: false) ?? BaseContent.WhiteTex;

            PaleFieldMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = paleFieldShader,
                color = new Color(0.60f, 0.94f, 1.0f, 1.0f)
            });

            ScaleGlowMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = scaleTex,
                shader = scaleGlowShader,
                color = new Color(1.0f, 0.92f, 0.58f, 1.0f)
            });

            JustitiaSlashMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = slashShader,
                color = new Color(0.56f, 0.94f, 1.0f, 1.0f)
            });

            GallowsTopMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = gallowsTopTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            GallowsPostMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = gallowsPostTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            GallowsBaseMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = gallowsBaseTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            GallowsChainMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = gallowsChainTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            BandageWispMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = bandageTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            GroundShadowMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = shadowTex,
                shader = ShaderDatabase.Transparent,
                color = new Color(0f, 0f, 0f, 1f)
            });
        }
    }
}
