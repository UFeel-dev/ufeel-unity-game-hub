using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using UnityEngine;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameHub.Horror
{
    public sealed class HushHouse
    {
        private const float FuseRadius = 0.05f;
        private const float FuseLength = 0.22f;
        private const float FuseGlowEnergy = 0.6f;
        private const float FuseGlowRange = 1.2f;
        private const float FuseBoxGlowRange = 2f;
        private const float FuseBoxGlowEnergy = 0.8f;
        private const float CandleRadius = 0.04f;
        private const float CandleHeight = 0.2f;

        private readonly Material lit;
        private readonly Material glow;
        private readonly Dictionary<HushSurface, Material> surfaces = new();
        private readonly Dictionary<HushProp, GameObject> props = new();

        public HushHouse(Transform root, HushLevel level, Material lit, Material glow)
        {
            this.lit = lit;
            this.glow = glow;
            Geometry = new GameObject("Geometry").transform;
            Geometry.SetParent(root, false);
            foreach (HushBox box in level.Boxes)
                AddBox(Geometry, box);

            Transform lights = new GameObject("Lights").transform;
            lights.SetParent(root, false);
            foreach (HushLight light in level.Lights)
                Lights.Add(AddLight(lights, light.Name, light.Position.ToUnity(), light.Color.ToColor(), light.Energy, light.Range, true));

            AddCandle(root, level.Candle.ToUnity());
            foreach (HushProp prop in level.Props)
                props[prop] = AddProp(root, prop);

            Transform fuseBox = props[level.Props.First(prop => prop.Kind == HushInteraction.FuseBox)].transform;
            FuseBoxLight = AddLight(fuseBox, "Glow", new NumericsVector3(0f, HushLevel.FuseBoxGlowHeight, 0.15f).ToUnity(), HushPalette.PowerOff.ToColor(), FuseBoxGlowEnergy, FuseBoxGlowRange, false);
        }

        public Transform Geometry { get; }

        public List<Light> Lights { get; } = new();

        public Light FuseBoxLight { get; }

        public FigureRig Figure(string name, Transform parent) => new(name, parent, lit, glow);

        public void Remove(HushProp prop)
        {
            if (props.Remove(prop, out GameObject? node))
                Object.Destroy(node);
        }

        private Material Lit(Color color, float metallic, float smoothness)
        {
            Material material = new(lit) { color = color };
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private Material Glowing(Color color) => new(glow) { color = color };

        private static GameObject AddShape(Transform parent, PrimitiveType type, Material material, Vector3 position, Vector3 scale, bool solid = false)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            if (!solid)
                Object.Destroy(shape.GetComponent<Collider>());

            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            shape.GetComponent<MeshRenderer>().sharedMaterial = material;
            return shape;
        }

        private static Light AddLight(Transform parent, string name, Vector3 position, Color color, float energy, float range, bool shadows)
        {
            GameObject node = new(name);
            node.transform.SetParent(parent, false);
            node.transform.localPosition = position;
            Light light = node.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = energy;
            light.range = range;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return light;
        }

        private void AddCandle(Transform root, Vector3 position)
        {
            GameObject candle = AddShape(root, PrimitiveType.Cylinder, Glowing(HushPalette.Candle.ToColor()), position, new Vector3(CandleRadius * 2f, CandleHeight / 2f, CandleRadius * 2f));
            candle.name = "Candle";
        }

        private Material Surface(HushSurface surface)
        {
            if (!surfaces.TryGetValue(surface, out Material? material))
            {
                bool metal = surface == HushSurface.Metal;
                material = Lit(HushPalette.Surface(surface).ToColor(), metal ? 0.7f : 0f, metal ? 0.55f : 0.15f);
                surfaces[surface] = material;
            }

            return material;
        }

        private void AddBox(Transform parent, HushBox box)
        {
            GameObject shape = AddShape(parent, PrimitiveType.Cube, Surface(box.Surface), box.Center.ToUnity(), HushSpace.Size(box.Size), true);
            shape.name = box.Name;
        }

        private GameObject AddProp(Transform root, HushProp prop)
        {
            GameObject node = new(prop.Name);
            node.transform.SetLocalPositionAndRotation(prop.Position.ToUnity(), HushSpace.Yaw(prop.Yaw));
            switch (prop.Kind)
            {
                case HushInteraction.Wardrobe:
                    node.transform.SetParent(Geometry, false);
                    foreach (HushBox part in HushLevel.WardrobeParts)
                        AddBox(node.transform, part);
                    return node;
                case HushInteraction.Fuse:
                    Color fuseColor = HushPalette.Fuse.ToColor();
                    GameObject fuse = AddShape(node.transform, PrimitiveType.Cylinder, Glowing(fuseColor), Vector3.zero, new Vector3(FuseRadius * 2f, FuseLength / 2f, FuseRadius * 2f));
                    fuse.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    AddLight(node.transform, "Glow", new Vector3(0f, 0.15f, 0f), fuseColor, FuseGlowEnergy, FuseGlowRange, false);
                    break;
            }

            node.transform.SetParent(root, false);
            return node;
        }
    }
}
