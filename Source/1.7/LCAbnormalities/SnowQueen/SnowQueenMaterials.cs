using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// F-01-37 冰雪女皇解包视觉特效与自定义 GLSL 450 着色器材质缓存。
    /// </summary>
    [StaticConstructorOnStartup]
    internal static class SnowQueenMaterials
    {
        public static readonly Shader FrostAuraShader;
        public static readonly Shader IceCrystalShader;

        public static readonly Material FrostAuraMat;
        public static readonly Material FirstKissShardMat;
        public static readonly Material FrozenCaptiveMat;
        public static readonly Material RoseSwordMat;
        public static readonly Material DuelFrostFrameMat;
        public static readonly Material DuelIronGateMat;
        public static readonly Material[] IceDeathMats;
        public static readonly Material[] IceShatterMats;
        public static readonly Material[] EnergyFreezeMats;

        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropGlowColor = Shader.PropertyToID("_GlowColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");
        public static readonly int PropUrgency = Shader.PropertyToID("_Urgency");
        public static readonly int PropShimmer = Shader.PropertyToID("_Shimmer");

        static SnowQueenMaterials()
        {
            FrostAuraShader = ShaderDatabase.LoadShader("Map/LC_SnowQueenFrostAura") ?? ShaderDatabase.MoteGlow;
            IceCrystalShader = ShaderDatabase.LoadShader("Map/LC_SnowQueenIceCrystal") ?? ShaderDatabase.Transparent;

            FrostAuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = FrostAuraShader,
                color = new Color(0.45f, 0.90f, 1.0f, 1.0f)
            });

            FirstKissShardMat = CreateTexMat("Things/Pawn/SnowQueen/VFX/FirstKissShard", IceCrystalShader);
            FrozenCaptiveMat = CreateTexMat("Things/Pawn/SnowQueen/VFX/FrozenCaptive", IceCrystalShader);
            RoseSwordMat = CreateTexMat("Things/Pawn/SnowQueen/VFX/RoseSword", ShaderDatabase.Transparent);
            DuelFrostFrameMat = CreateTexMat("Things/Pawn/SnowQueen/VFX/DuelFrostFrame", ShaderDatabase.Transparent);
            DuelIronGateMat = CreateTexMat("Things/Pawn/SnowQueen/VFX/DuelIronGate", ShaderDatabase.Transparent);

            IceDeathMats = new Material[3];
            for (int i = 0; i < IceDeathMats.Length; i++)
            {
                IceDeathMats[i] = CreateTexMat($"Things/Pawn/SnowQueen/VFX/IceDeath_{i + 1}", IceCrystalShader);
            }

            IceShatterMats = new Material[5];
            for (int i = 0; i < IceShatterMats.Length; i++)
            {
                IceShatterMats[i] = CreateTexMat($"Things/Pawn/SnowQueen/VFX/IceShatter_{i + 1}", ShaderDatabase.Transparent);
            }

            EnergyFreezeMats = new Material[6];
            for (int i = 0; i < EnergyFreezeMats.Length; i++)
            {
                EnergyFreezeMats[i] = CreateTexMat($"Things/Pawn/SnowQueen/VFX/EnergyFreeze_{i}", IceCrystalShader);
            }
        }

        private static Material CreateTexMat(string texPath, Shader shader)
        {
            Texture2D tex = ContentFinder<Texture2D>.Get(texPath, reportFailure: false) ?? BaseContent.ClearTex;
            return MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = tex,
                shader = shader ?? ShaderDatabase.Transparent,
                color = Color.white
            });
        }
    }
}
