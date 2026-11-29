using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    /// <summary>
    /// T-09-78 癫狂研究员的笔记视觉特效材质缓存：
    /// 包含收容基座（KitCreatureContainer）、活体笔记本（GLSL Core）、癫狂符文光环（GLSL Aura）及 12 块解包爆裂血肉块（Gut_0..11）。
    /// </summary>
    [StaticConstructorOnStartup]
    internal static class ResearcherNoteMaterials
    {
        public static readonly Shader CoreShader;
        public static readonly Shader AuraShader;

        public static readonly Material ContainerMat;
        public static readonly Material NotebookMat;
        public static readonly Material AuraMat;
        public static readonly Material[] GutMats;

        public static readonly int PropColor = Shader.PropertyToID("_Color");
        public static readonly int PropCoreColor = Shader.PropertyToID("_CoreColor");
        public static readonly int PropGlowColor = Shader.PropertyToID("_GlowColor");
        public static readonly int PropProgress = Shader.PropertyToID("_Progress");
        public static readonly int PropAgeSecs = Shader.PropertyToID("_AgeSecs");
        public static readonly int PropAlpha = Shader.PropertyToID("_Alpha");
        public static readonly int PropIntensity = Shader.PropertyToID("_Intensity");
        public static readonly int PropMode = Shader.PropertyToID("_Mode");
        public static readonly int PropDangerAmt = Shader.PropertyToID("_DangerAmt");
        public static readonly int PropReadyAmt = Shader.PropertyToID("_ReadyAmt");

        private static readonly MaterialPropertyBlock ContainerBlock = new MaterialPropertyBlock();
        private static readonly MaterialPropertyBlock NoteBlock = new MaterialPropertyBlock();
        private static readonly MaterialPropertyBlock PedestalAuraBlock = new MaterialPropertyBlock();

        static ResearcherNoteMaterials()
        {
            CoreShader = ShaderDatabase.LoadShader("Map/LC_ResearcherNoteCore") ?? ShaderDatabase.Transparent;
            AuraShader = ShaderDatabase.LoadShader("Map/LC_ResearcherNoteAura") ?? ShaderDatabase.MoteGlow;

            Texture2D containerTex = ContentFinder<Texture2D>.Get("Things/Building/NotesFromCrazedResearcher/NotesFromCrazedResearcher_Container", reportFailure: false)
                ?? ContentFinder<Texture2D>.Get("Things/Building/NotesFromCrazedResearcher/NotesFromCrazedResearcher_Empty", reportFailure: false)
                ?? BaseContent.ClearTex;
            ContainerMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = containerTex,
                shader = ShaderDatabase.Transparent,
                color = Color.white
            });

            Texture2D noteTex = ContentFinder<Texture2D>.Get("Things/Building/NotesFromCrazedResearcher/NotesFromCrazedResearcher", reportFailure: false)
                ?? BaseContent.ClearTex;
            NotebookMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = noteTex,
                shader = CoreShader,
                color = Color.white
            });

            AuraMat = MaterialPool.MatFrom(new MaterialRequest
            {
                mainTex = BaseContent.WhiteTex,
                shader = AuraShader,
                color = new Color(0.45f, 0.95f, 0.42f, 1.0f)
            });

            GutMats = new Material[12];
            for (int i = 0; i < GutMats.Length; i++)
            {
                Texture2D gutTex = ContentFinder<Texture2D>.Get($"Things/Building/NotesFromCrazedResearcher/Guts/Gut_{i}", reportFailure: false)
                    ?? BaseContent.ClearTex;
                GutMats[i] = MaterialPool.MatFrom(new MaterialRequest
                {
                    mainTex = gutTex,
                    shader = ShaderDatabase.Transparent,
                    color = Color.white
                });
            }
        }

        /// <summary>绘制收容平台上的原版工具收容仓与悬浮活体笔记本动态。</summary>
        public static void DrawContainedContainer(Vector3 drawLoc, float baseY, float ageSecs, bool isEquipped, float dangerAmt, float readyAmt)
        {
            // 1. 地面幽光环（在仓基座下微弱脉动）
            Color auraColor = dangerAmt >= 0.45f
                ? new Color(0.95f, 0.22f, 0.28f, isEquipped ? 0.55f : 0.35f)
                : (readyAmt > 0.5f
                    ? new Color(0.28f, 0.96f, 0.72f, 0.48f)
                    : new Color(0.45f, 0.95f, 0.42f, isEquipped ? 0.24f : 0.42f));

            PedestalAuraBlock.Clear();
            PedestalAuraBlock.SetColor(PropColor, auraColor);
            PedestalAuraBlock.SetColor(PropCoreColor, new Color(0.92f, 1.0f, 0.85f, 0.8f));
            PedestalAuraBlock.SetFloat(PropProgress, isEquipped ? dangerAmt : 0.2f);
            PedestalAuraBlock.SetFloat(PropAgeSecs, ageSecs);
            PedestalAuraBlock.SetFloat(PropAlpha, isEquipped ? 0.42f : 0.72f);
            PedestalAuraBlock.SetFloat(PropIntensity, 1.15f);
            PedestalAuraBlock.SetFloat(PropMode, 0f);

            Vector3 auraPos = new Vector3(drawLoc.x, baseY - 0.002f, drawLoc.z);
            Matrix4x4 auraMtx = Matrix4x4.TRS(auraPos, Quaternion.identity, new Vector3(1.95f, 1f, 1.95f));
            Graphics.DrawMesh(MeshPool.plane10, auraMtx, AuraMat, 0, null, 0, PedestalAuraBlock);

            // 2. 工具异想体玻璃金属收容仓底座
            ContainerBlock.Clear();
            ContainerBlock.SetColor(PropColor, isEquipped ? new Color(0.82f, 0.88f, 0.86f, 0.92f) : Color.white);
            Vector3 containerPos = new Vector3(drawLoc.x, baseY + 0.004f, drawLoc.z + 0.06f);
            Matrix4x4 containerMtx = Matrix4x4.TRS(containerPos, Quaternion.identity, new Vector3(1.80f, 1f, 1.80f));
            Graphics.DrawMesh(MeshPool.plane10, containerMtx, ContainerMat, 0, null, 0, ContainerBlock);

            // 3. 若笔记尚在收容仓内，绘制柔和悬浮晃动与书页微光的笔记本体
            if (!isEquipped)
            {
                float hoverZ = Mathf.Sin(ageSecs * 2.1f) * 0.055f;
                float tiltAngle = Mathf.Sin(ageSecs * 1.45f) * 4.5f;
                float noteScale = 1.04f + Mathf.Sin(ageSecs * 3.0f) * 0.025f;

                NoteBlock.Clear();
                NoteBlock.SetColor(PropColor, Color.white);
                NoteBlock.SetColor(PropGlowColor, new Color(0.45f, 0.95f, 0.42f, 1.0f));
                NoteBlock.SetFloat(PropAgeSecs, ageSecs);
                NoteBlock.SetFloat(PropDangerAmt, 0f);
                NoteBlock.SetFloat(PropReadyAmt, 0f);

                Vector3 notePos = new Vector3(drawLoc.x, baseY + 0.014f, drawLoc.z + 0.08f + hoverZ);
                Matrix4x4 noteMtx = Matrix4x4.TRS(notePos, Quaternion.AngleAxis(tiltAngle, Vector3.up), new Vector3(noteScale, 1f, noteScale));
                Graphics.DrawMesh(MeshPool.plane10, noteMtx, NotebookMat, 0, null, 0, NoteBlock);
            }
        }
    }
}
