using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.OldBeliefAndPromise
{
    /// <summary>T-09-97 古老的信念与承诺：解包多部件材质与 GLSL 450 预言灵光着色器缓存。</summary>
    [StaticConstructorOnStartup]
    public static class OldBeliefMaterials
    {
        private const string PartsPrefix = "Things/Building/OldBeliefAndPromise/Parts/";

        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");

        public static readonly Material OracleAuraMat;
        public static readonly Material TetherBeamMat;

        public static readonly Material Line1Mat;
        public static readonly Material Line2Mat;
        public static readonly Material Line3Mat;

        public static readonly Material LizardUpDefaultMat;
        public static readonly Material LizardUpDoingMat;
        public static readonly Material LizardUpSuccessMat;
        public static readonly Material LizardUpEyeMat;

        public static readonly Material LizardDownDefaultMat;
        public static readonly Material LizardDownDoingMat;
        public static readonly Material LizardDownSuccessMat;
        public static readonly Material LizardDownEyeMat;

        public static readonly Material BallDefaultMat;
        public static readonly Material BallDoingMat;
        public static readonly Material BallSuccessMat;
        public static readonly Material BallDoingLightMat;
        public static readonly Material BallSuccessLightMat;
        public static readonly Material BallSuccessLightSmallMat;
        public static readonly Material SuccessLightMat;
        public static readonly Material Reflected1Mat;
        public static readonly Material Reflected2Mat;
        public static readonly Material Dark1Mat;
        public static readonly Material Dark2Mat;
        public static readonly Material[] DistortionMats;

        public static readonly Material MarbleSuccessMat;
        public static readonly Material MarbleDarkMat;

        static OldBeliefMaterials()
        {
            Shader oracleShader = ShaderDatabase.LoadShader("Map/LC_OldBeliefOracleAura") ?? ShaderDatabase.MoteGlow;
            OracleAuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = oracleShader,
                color = new Color(0.22f, 0.80f, 1.0f, 1.0f)
            });

            TetherBeamMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = ShaderDatabase.MoteGlow,
                color = new Color(0.32f, 0.85f, 1.0f, 0.45f)
            });

            Line1Mat = LoadPartMat("Line1", ShaderDatabase.Transparent);
            Line2Mat = LoadPartMat("Line2", ShaderDatabase.Transparent);
            Line3Mat = LoadPartMat("Line3", ShaderDatabase.Transparent);

            LizardUpDefaultMat = LoadPartMat("Lizard_Up_Default", ShaderDatabase.Transparent);
            LizardUpDoingMat = LoadPartMat("Lizard_Up_Doing", ShaderDatabase.Transparent);
            LizardUpSuccessMat = LoadPartMat("Lizard_Up_Success", ShaderDatabase.Transparent);
            LizardUpEyeMat = LoadPartMat("Lizard_Up_Eye", ShaderDatabase.Transparent);

            LizardDownDefaultMat = LoadPartMat("Lizard_Down_Default", ShaderDatabase.Transparent);
            LizardDownDoingMat = LoadPartMat("Lizard_Down_Doing", ShaderDatabase.Transparent);
            LizardDownSuccessMat = LoadPartMat("Lizard_Down_Success", ShaderDatabase.Transparent);
            LizardDownEyeMat = LoadPartMat("Lizard_Down_Eye", ShaderDatabase.Transparent);

            BallDefaultMat = LoadPartMat("Ball_Default", ShaderDatabase.Transparent);
            BallDoingMat = LoadPartMat("Ball_Doing", ShaderDatabase.Transparent);
            BallSuccessMat = LoadPartMat("Ball_Success", ShaderDatabase.Transparent);

            BallDoingLightMat = LoadPartMat("Ball_Doing_Light", ShaderDatabase.MoteGlow);
            BallSuccessLightMat = LoadPartMat("Ball_Success_Light", ShaderDatabase.MoteGlow);
            BallSuccessLightSmallMat = LoadPartMat("Ball_Success_Light_Small", ShaderDatabase.MoteGlow);
            SuccessLightMat = LoadPartMat("Success_Light", ShaderDatabase.MoteGlow);

            Reflected1Mat = LoadPartMat("Reflected_1", ShaderDatabase.MoteGlow);
            Reflected2Mat = LoadPartMat("Reflected_2", ShaderDatabase.MoteGlow);
            Dark1Mat = LoadPartMat("Dark_1", ShaderDatabase.Transparent);
            Dark2Mat = LoadPartMat("Dark_2", ShaderDatabase.Transparent);

            DistortionMats = new[]
            {
                LoadPartMat("Distortion_1", ShaderDatabase.Transparent),
                LoadPartMat("Distortion_2", ShaderDatabase.Transparent),
                LoadPartMat("Distortion_3", ShaderDatabase.Transparent)
            };

            MarbleSuccessMat = LoadPartMat("Marble_Success", ShaderDatabase.Transparent);
            MarbleDarkMat = LoadPartMat("Marble_Dark", ShaderDatabase.Transparent);
        }

        private static Material LoadPartMat(string partName, Shader shader)
        {
            Texture2D tex = ContentFinder<Texture2D>.Get(PartsPrefix + partName, reportFailure: false) ?? BaseContent.WhiteTex;
            return MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = tex,
                shader = shader,
                color = Color.white
            });
        }
    }
}
