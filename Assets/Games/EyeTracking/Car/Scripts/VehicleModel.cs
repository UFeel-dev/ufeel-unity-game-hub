using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Car
{
    public sealed class VehicleModel
    {
        private const string SmoothnessProperty = "_Smoothness";
        private const string EmissionProperty = "_EmissionColor";
        private const string EmissionKeyword = "_EMISSION";

        private readonly Transform[] frontWheels;

        public VehicleModel(Transform vehicle)
        {
            MeshRenderer box = vehicle.GetComponent<MeshRenderer>();
            box.enabled = false;
            Dictionary<CarMaterial, Material> materials = ((CarMaterial[])Enum.GetValues(typeof(CarMaterial))).ToDictionary(kind => kind, kind => Tint(box.sharedMaterial, kind));

            Transform root = new GameObject("Model").transform;
            root.SetParent(vehicle, false);
            root.localScale = new Vector3(1f / CarModel.HullSize.X, 1f / CarModel.HullSize.Y, 1f / CarModel.HullSize.Z);
            Add(root, CarModel.Body, materials);

            Transform[] wheels = CarModel.Wheels.Select(position =>
            {
                Transform wheel = new GameObject("Wheel").transform;
                wheel.SetParent(root, false);
                wheel.localPosition = new Vector3(position.X, position.Y, -position.Z);
                Add(wheel, CarModel.Wheel, materials);
                return wheel;
            }).ToArray();
            frontWheels = wheels.Take(2).ToArray();
        }

        public void Steer(float amount)
        {
            Quaternion rotation = Quaternion.Euler(0f, Mathf.Clamp(amount, -1f, 1f) * CarModel.MaxSteerAngle, 0f);
            foreach (Transform wheel in frontWheels)
                wheel.localRotation = rotation;
        }

        private static void Add(Transform parent, IReadOnlyList<CarModelPart> parts, IReadOnlyDictionary<CarMaterial, Material> materials)
        {
            foreach (CarModelPart part in parts)
                parent.AddSolid(part.Mesh, materials[part.Material]);
        }

        private static Material Tint(Material source, CarMaterial kind)
        {
            Color color = CarModel.Color(kind).ToColor();
            Material material = new(source) { name = kind.ToString(), color = color };
            material.SetFloat(SmoothnessProperty, CarModel.Smoothness(kind));
            if (CarModel.Glows(kind))
            {
                material.EnableKeyword(EmissionKeyword);
                material.SetColor(EmissionProperty, color * 1.5f);
            }

            return material;
        }
    }
}
