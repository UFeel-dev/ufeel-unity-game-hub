using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Matrix3x2 = System.Numerics.Matrix3x2;
using NumericsVector2 = System.Numerics.Vector2;

namespace GameHub.Common
{
    public sealed class UnityUiMeshCanvas : UiMeshCanvas
    {
        private const int MaxVertices = 60000;
        private const float AdditiveAlpha = 0.002f;
        private const string ShaderResource = "UiPremultiplied";
        private const int BatchLife = 120;

        private static readonly Dictionary<(int Size, int Outline, int Color), Material> Outlines = new();
        private static Material? sharedMaterial;

        private readonly RectTransform root;
        private readonly UiKit kit;
        private readonly List<UiMeshGraphic> meshes = new();
        private readonly List<TextMeshProUGUI> labels = new();
        private readonly List<Vector3> vertices = new();
        private readonly List<Color32> colors = new();
        private readonly List<Vector4> shading = new();
        private readonly List<int> triangles = new();
        private readonly Dictionary<UiMeshBatch, (Mesh Mesh, int Frame)> batches = new();
        private readonly List<UiMeshBatch> stale = new();
        private readonly TextMeshProUGUI measure;
        private int[] remap = Array.Empty<int>();
        private int[] stamps = Array.Empty<int>();
        private int stamp;
        private int usedMeshes;
        private int usedLabels;
        private int sibling;
        private int frame;

        public UnityUiMeshCanvas(RectTransform root, UiKit kit)
        {
            this.root = root;
            this.kit = kit;
            measure = kit.NewText("Measure", root, UiType.Small, true, TextAlignmentOptions.BaselineLeft, Color.clear);
        }

        public static Material SharedMaterial
        {
            get
            {
                if (sharedMaterial == null)
                    sharedMaterial = new Material(Resources.Load<Shader>(ShaderResource)) { name = ShaderResource };

                return sharedMaterial;
            }
        }

        public override NumericsVector2 MeasureText(string text, int fontSize)
        {
            measure.fontSize = fontSize;
            Vector2 size = measure.GetPreferredValues(text);
            return new NumericsVector2(size.x, size.y);
        }

        protected override void OnBegin()
        {
            usedMeshes = 0;
            usedLabels = 0;
            sibling = 0;
            Clear();
            frame++;
            foreach (KeyValuePair<UiMeshBatch, (Mesh Mesh, int Frame)> entry in batches)
            {
                if (frame - entry.Value.Frame > BatchLife)
                    stale.Add(entry.Key);
            }

            foreach (UiMeshBatch batch in stale)
            {
                UnityEngine.Object.Destroy(batches[batch].Mesh);
                batches.Remove(batch);
            }

            stale.Clear();
        }

        protected override bool CanDrawBatch(Matrix3x2 transform, Rgba modulate)
        {
            return modulate == Rgba.White && MathF.Abs(transform.M11 - transform.M22) < 0.0001f && MathF.Abs(transform.M12 + transform.M21) < 0.0001f;
        }

        protected override void DrawBatch(UiMeshBatch batch, Matrix3x2 transform, Rgba modulate)
        {
            FinishMesh();
            stamp++;
            if (!batches.TryGetValue(batch, out (Mesh Mesh, int Frame) entry))
                entry.Mesh = Bake(batch);

            batches[batch] = (entry.Mesh, frame);
            UiMeshGraphic graphic = NextMesh();
            graphic.Show(entry.Mesh);
            float angle = MathF.Atan2(transform.M12, transform.M11) * Mathf.Rad2Deg;
            float scale = MathF.Sqrt((transform.M11 * transform.M11) + (transform.M12 * transform.M12));
            Place(graphic.rectTransform, new Vector2(transform.M31, -transform.M32), -angle, scale);
        }

        protected override void OnEnd()
        {
            FinishMesh();
            for (int i = usedMeshes; i < meshes.Count; i++)
                meshes[i].enabled = false;

            for (int i = usedLabels; i < labels.Count; i++)
                labels[i].enabled = false;
        }

        protected override void Submit(ReadOnlySpan<NumericsVector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order)
        {
            if (remap.Length < mesh.Length)
            {
                remap = new int[mesh.Length * 2];
                stamps = new int[mesh.Length * 2];
            }

            stamp++;
            for (int i = 0; i + 2 < order.Length; i += 3)
            {
                if (vertices.Count + 3 > MaxVertices)
                {
                    FinishMesh();
                    stamp++;
                }

                for (int corner = 0; corner < 3; corner++)
                {
                    int index = order[i + corner];
                    if (stamps[index] != stamp)
                    {
                        stamps[index] = stamp;
                        remap[index] = vertices.Count;
                        Rgba shade = shades[index];
                        vertices.Add(new Vector3(mesh[index].X, -mesh[index].Y, 0f));
                        float straight = shade.A > AdditiveAlpha ? 1f / shade.A : 1f;
                        colors.Add(new Color32(255, 255, 255, 255));
                        shading.Add(new Vector4(shade.A, shade.R * straight, shade.G * straight, shade.B * straight));
                    }

                    triangles.Add(remap[index]);
                }
            }
        }

        protected override void DrawText(Matrix3x2 transform, NumericsVector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor)
        {
            FinishMesh();
            stamp++;
            TextMeshProUGUI label = NextLabel();
            label.text = text;
            label.fontSize = fontSize;
            label.color = GammaBlend.Apply(color.ToColor());
            label.fontSharedMaterial = outlineSize > 0 ? Outline(label.font, fontSize, outlineSize, outlineColor) : label.font.material;

            NumericsVector2 position = NumericsVector2.Transform(baseline, transform);
            float angle = MathF.Atan2(transform.M12, transform.M11) * Mathf.Rad2Deg;
            float scale = MathF.Sqrt((transform.M11 * transform.M11) + (transform.M12 * transform.M12));
            RectTransform rect = label.rectTransform;
            rect.anchoredPosition = new Vector2(position.X, -position.Y);
            rect.localRotation = Quaternion.Euler(0f, 0f, -angle);
            rect.localScale = new Vector3(scale, scale, 1f);
        }


        private static Material Outline(TMP_FontAsset font, int fontSize, int outlineSize, Rgba color)
        {
            Color32 tint = color.ToColor();
            (int, int, int) key = (fontSize, outlineSize, tint.r | (tint.g << 8) | (tint.b << 16) | (tint.a << 24));
            if (Outlines.TryGetValue(key, out Material? material) && material != null)
                return material;

            material = new Material(font.material) { name = "UiOutline" };
            material.EnableKeyword(ShaderUtilities.Keyword_Outline);
            material.SetFloat(ShaderUtilities.ID_OutlineWidth, Mathf.Clamp(outlineSize * 2f / Mathf.Max(1, fontSize), 0f, 0.5f));
            material.SetColor(ShaderUtilities.ID_OutlineColor, tint);
            Outlines[key] = material;
            return material;
        }

        private void Clear()
        {
            vertices.Clear();
            colors.Clear();
            shading.Clear();
            triangles.Clear();
        }

        private static Mesh Bake(UiMeshBatch batch)
        {
            Vector3[] points = new Vector3[batch.Vertices.Length];
            Color32[] tints = new Color32[points.Length];
            Vector4[] tones = new Vector4[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                Rgba shade = batch.Shades[i];
                float straight = shade.A > AdditiveAlpha ? 1f / shade.A : 1f;
                points[i] = new Vector3(batch.Vertices[i].X, -batch.Vertices[i].Y, 0f);
                tints[i] = new Color32(255, 255, 255, 255);
                tones[i] = new Vector4(shade.A, shade.R * straight, shade.G * straight, shade.B * straight);
            }

            Mesh mesh = new() { name = "UiBatch" };
            if (points.Length > 65535)
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

            mesh.SetVertices(points);
            mesh.SetColors(tints);
            mesh.SetUVs(0, tones);
            mesh.SetTriangles(batch.Indices.ToArray(), 0, true);
            mesh.UploadMeshData(false);
            return mesh;
        }

        private static void Place(RectTransform rect, Vector2 position, float angle, float scale)
        {
            if (rect.anchoredPosition != position)
                rect.anchoredPosition = position;

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            if (rect.localRotation != rotation)
                rect.localRotation = rotation;

            Vector3 size = new(scale, scale, 1f);
            if (rect.localScale != size)
                rect.localScale = size;
        }

        private void FinishMesh()
        {
            if (triangles.Count == 0)
                return;

            UiMeshGraphic graphic = NextMesh();
            Place(graphic.rectTransform, Vector2.zero, 0f, 1f);
            graphic.SetMesh(vertices, colors, shading, triangles);
            Clear();
        }

        private UiMeshGraphic NextMesh()
        {
            if (usedMeshes == meshes.Count)
            {
                RectTransform rect = UiKit.NewRect("Mesh", root);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = new Vector2(0f, 1f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                UiMeshGraphic created = rect.gameObject.AddComponent<UiMeshGraphic>();
                created.raycastTarget = false;
                created.material = SharedMaterial;
                meshes.Add(created);
            }

            UiMeshGraphic graphic = meshes[usedMeshes++];
            graphic.enabled = true;
            Order(graphic.transform);
            return graphic;
        }

        private TextMeshProUGUI NextLabel()
        {
            if (usedLabels == labels.Count)
            {
                TextMeshProUGUI created = kit.NewText("Text", root, UiType.Small, true, TextAlignmentOptions.BaselineLeft, Color.white);
                RectTransform rect = created.rectTransform;
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 0.5f);
                rect.sizeDelta = Vector2.zero;
                labels.Add(created);
            }

            TextMeshProUGUI label = labels[usedLabels++];
            label.enabled = true;
            Order(label.transform);
            return label;
        }

        private void Order(Transform child)
        {
            if (child.GetSiblingIndex() != sibling)
                child.SetSiblingIndex(sibling);

            sibling++;
        }
    }
}
