using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Horror
{
    public sealed class FigureRig
    {
        private const float EyeGlowEnergy = 0.12f;
        private const float EyeGlowRange = 1.2f;

        private readonly Transform[] joints = new Transform[HushFigure.JointCount];

        public FigureRig(string name, Transform parent, Material lit, Material glow)
        {
            Root = new GameObject(name);
            Root.transform.SetParent(parent, false);
            Dictionary<HushFigureMaterial, Material> materials = new();
            foreach (HushFigureMaterial kind in (HushFigureMaterial[])System.Enum.GetValues(typeof(HushFigureMaterial)))
            {
                bool unlit = kind is HushFigureMaterial.Eyes or HushFigureMaterial.Void;
                Material material = new(unlit ? glow : lit) { color = HushPalette.Figure(kind).ToColor() };
                if (!unlit)
                {
                    material.SetFloat("_Smoothness", kind == HushFigureMaterial.Skin ? 0.35f : 0f);
                    if (kind == HushFigureMaterial.Cloak)
                    {
                        material.SetFloat("_SpecularHighlights", 0f);
                        material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                    }
                }
                materials[kind] = material;
            }

            for (int i = 0; i < joints.Length; i++)
            {
                HushJoint joint = HushFigure.Joints[i];
                joints[i] = new GameObject(joint.Name).transform;
                joints[i].SetParent(i == 0 ? Root.transform : joints[joint.Parent], false);
                joints[i].localPosition = joint.Pivot.ToUnity();
            }

            foreach (HushFigurePart part in HushFigure.Parts)
                AddPart(part, materials[part.Material]);

            GameObject glowNode = new("EyeGlow");
            glowNode.transform.SetParent(joints[HushFigure.Head], false);
            glowNode.transform.localPosition = HushFigure.EyeOffset.ToUnity() + (Vector3.forward * 0.25f);
            Light light = glowNode.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = HushPalette.Eyes.ToColor();
            light.intensity = EyeGlowEnergy;
            light.range = EyeGlowRange;
            light.shadows = LightShadows.None;

            Pose(HushFigureAnimator.Apparition());
        }

        public GameObject Root { get; }

        public void Pose(IReadOnlyList<System.Numerics.Vector3> pose)
        {
            for (int i = 0; i < joints.Length; i++)
                joints[i].localRotation = HushSpace.Euler(pose[i]);
        }

        private void AddPart(HushFigurePart part, Material material)
        {
            PrimitiveType type = part.Shape switch
            {
                HushShape.Box => PrimitiveType.Cube,
                HushShape.Sphere => PrimitiveType.Sphere,
                HushShape.Capsule => PrimitiveType.Capsule,
                _ => PrimitiveType.Cylinder,
            };

            GameObject shape = GameObject.CreatePrimitive(type);
            Object.Destroy(shape.GetComponent<Collider>());
            shape.transform.SetParent(joints[part.Joint], false);
            shape.transform.SetLocalPositionAndRotation(part.Center.ToUnity(), HushSpace.Euler(part.Rotation));
            Vector3 size = HushSpace.Size(part.Size);
            if (type is PrimitiveType.Capsule or PrimitiveType.Cylinder)
                size.y /= 2f;
            shape.transform.localScale = size;
            MeshRenderer renderer = shape.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }
    }
}
