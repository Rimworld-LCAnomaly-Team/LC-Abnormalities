using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>裁剪只作用于部件自身的绘制网格，保留骨骼中心、子节点和关键帧的原画布坐标。</summary>
    internal sealed class AbnormalityPartMesh
    {
        private static readonly Dictionary<string, Rect> regions = LoadRegions();
        private static readonly Dictionary<(Rect, Vector2), AbnormalityPartMesh> cache = new();

        private readonly Mesh front;
        private readonly Mesh mirror;

        private AbnormalityPartMesh(Rect region, Vector2 size)
        {
            Vector2 extent = new Vector2(region.width * size.x, region.height * size.y);
            float x = (region.center.x - 0.5f) * size.x;
            float z = (0.5f - region.center.y) * size.y;
            front = MakePlane(extent, x, z, false);
            mirror = MakePlane(extent, -x, z, true);
        }

        // 在节点构造时绑定。与原版 MeshSet 共享尺寸，预绘制线程仅选择已建好的网格。
        public static AbnormalityPartMesh Bind(GraphicMeshSet original, string path)
        {
            if (original == null || path.NullOrEmpty() || !regions.TryGetValue(path, out Rect rect))
                return null;

            Vector2 size = MeshPool.GetMetaData(original.MeshAt(Rot4.South)).size;
            lock (cache)
            {
                if (!cache.TryGetValue((rect, size), out AbnormalityPartMesh pair))
                    cache.Add((rect, size), pair = new AbnormalityPartMesh(rect, size));
                return pair;
            }
        }

        public Mesh Select(bool flipped) => flipped ? mirror : front;

        public Mesh Match(Mesh original) =>
            original == null ? null : Select(MeshPool.GetMetaData(original).flipped);

        private static Mesh MakePlane(Vector2 size, float x, float z, bool flipped)
        {
            // 不可挪动 MeshPool 中其他 pawn 正在使用的共享平面。
            Mesh mesh = MeshMakerPlanes.NewPlaneMesh(size, flipped, false, false);
            Vector3[] vertices = mesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
                vertices[i] += new Vector3(x, 0f, z);
            mesh.vertices = vertices;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Dictionary<string, Rect> LoadRegions()
        {
            var result = new Dictionary<string, Rect>(StringComparer.Ordinal);
            using Stream stream = typeof(AbnormalityPartMesh).Assembly
                .GetManifestResourceStream("LCAbnormalities.PartRegions.tsv");
            using var reader = new StreamReader(stream);
            reader.ReadLine(); // 纹理路径、原始宽高、左上角和右下角坐标（像素，右边和下边不包含）
            while (reader.ReadLine() is { } line)
            {
                string[] fields = line.Split('\t');
                int Value(int index) => int.Parse(fields[index], CultureInfo.InvariantCulture);
                float width = Value(1), height = Value(2);
                result.Add(fields[0], Rect.MinMaxRect(Value(3) / width, Value(4) / height,
                    Value(5) / width, Value(6) / height));
            }
            return result;
        }
    }
}
