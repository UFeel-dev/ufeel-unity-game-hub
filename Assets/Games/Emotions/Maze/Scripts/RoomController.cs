using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameHub.Maze
{
    public class RoomController : MonoBehaviour
    {
        private const float FloorTint = 0.2f;
        private const float EmblemSize = 5f;
        private const float EmblemLift = 0.02f;
        private const float EmblemOpacity = 0.9f;
        private const float LampDiameter = 1.6f;
        private const float LampThickness = 0.06f;

        private static readonly Color ColumnTint = new(0.62f, 0.62f, 0.64f, 1f);

        [Header("Doors")]
        [SerializeField] private DoorFog northDoor;
        [SerializeField] private DoorFog southDoor;
        [SerializeField] private DoorFog eastDoor;
        [SerializeField] private DoorFog westDoor;

        [Header("Walls")]
        [SerializeField] private Transform northWall;
        [SerializeField] private Transform southWall;
        [SerializeField] private Transform eastWall;
        [SerializeField] private Transform westWall;

        [Header("Floor and ceiling")]
        [SerializeField] private Renderer floor;
        [SerializeField] private Renderer roof;

        [Header("Lamp")]
        [SerializeField] private Color lampColor = new(1f, 0.92f, 0.8f, 1f);
        [SerializeField, Min(0f)] private float lampIntensity = 1.6f;
        [SerializeField, Min(0f)] private float lampRange = 14f;

        private MazeIcons icons;
        private MazeLook look;
        private Renderer? emblem;

        private float FloorTop => floor.transform.localPosition.y + (floor.transform.localScale.y / 2f);

        private float CeilingBottom => roof.transform.localPosition.y - (roof.transform.localScale.y / 2f);

        public MazeLook CreateLook()
        {
            return new MazeLook(floor.sharedMaterial, northWall.GetComponent<Renderer>().sharedMaterial, roof.sharedMaterial);
        }

        public void Setup(MazeGrid grid, MazeRoom coordinates, MazeIcons iconSet, MazeLook roomLook)
        {
            icons = iconSet;
            look = roomLook;
            look.Paint(roof, look.Ceiling, Tiling(roof.transform.localScale.x, roof.transform.localScale.z, MazeLook.CeilingTile), Color.white);

            List<Direction> doorways = new(MazeGrid.Directions.Length);
            foreach (Direction direction in MazeGrid.Directions)
            {
                Passage? passage = grid.PassageAt(coordinates, direction);
                DoorFog door = DoorOf(direction);
                if (passage == null)
                {
                    door.gameObject.SetActive(false);
                    continue;
                }

                doorways.Add(direction);
                door.Setup(passage.Emotion, passage.Kind, passage.CanTraverseFrom(coordinates));
            }

            BuildWalls(grid.LayoutOf(coordinates), doorways);
            AddLamp();

            RoomKind kind = grid.KindOf(coordinates);
            ShowKind(kind == RoomKind.Trap ? RoomKind.Normal : kind);
        }

        public void ShowKind(RoomKind kind)
        {
            Color? tint = RoomKindStyle.ColorOf(kind)?.ToColor();
            Color floorTint = tint.HasValue ? Color.Lerp(Color.white, tint.Value, FloorTint) : Color.white;
            look.Paint(floor, look.Floor, Tiling(floor.transform.localScale.x, floor.transform.localScale.z, MazeLook.FloorTile), floorTint);

            Sprite? icon = icons.Of(kind);
            if (icon == null || !tint.HasValue)
            {
                if (emblem != null)
                    emblem.gameObject.SetActive(false);
                return;
            }

            emblem ??= CreateEmblem();
            emblem.gameObject.SetActive(true);
            emblem.material.mainTexture = icon.texture;
            emblem.material.color = Theme.Fade(tint.Value, EmblemOpacity);
        }

        public DoorFog DoorOf(Direction direction)
        {
            return direction switch
            {
                Direction.North => northDoor,
                Direction.South => southDoor,
                Direction.East => eastDoor,
                _ => westDoor,
            };
        }

        private static Vector2 Tiling(float width, float height, float tile)
        {
            return new Vector2(width / tile, height / tile);
        }

        private void OnDestroy()
        {
            if (emblem != null)
                Destroy(emblem.material);
        }

        private Renderer CreateEmblem()
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Emblem";
            Destroy(quad.GetComponent<Collider>());

            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = new Vector3(floor.transform.localPosition.x, FloorTop + EmblemLift, floor.transform.localPosition.z);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            quad.transform.localScale = new Vector3(EmblemSize, EmblemSize, 1f);

            Renderer renderer = quad.GetComponent<Renderer>();
            renderer.sharedMaterial = northDoor.GetComponent<Renderer>().sharedMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return renderer;
        }

        private void AddLamp()
        {
            GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = "Lamp";
            Destroy(disc.GetComponent<Collider>());
            disc.transform.SetParent(transform, false);
            disc.transform.localPosition = new Vector3(0f, CeilingBottom - (LampThickness / 2f), 0f);
            disc.transform.localScale = new Vector3(LampDiameter, LampThickness / 2f, LampDiameter);
            Renderer renderer = disc.GetComponent<Renderer>();
            renderer.sharedMaterial = look.Lamp;
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            Light lamp = new GameObject("LampLight").AddComponent<Light>();
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = new Vector3(0f, CeilingBottom - 0.6f, 0f);
            lamp.type = LightType.Point;
            lamp.color = lampColor;
            lamp.intensity = lampIntensity;
            lamp.range = lampRange;
            lamp.shadows = LightShadows.None;
        }

        private void BuildWalls(RoomLayout layout, List<Direction> doorways)
        {
            foreach (Transform wall in new[] { northWall, southWall, eastWall, westWall })
                wall.gameObject.SetActive(false);

            foreach (RoomBlock shape in RoomWalls.Build(layout, doorways))
            {
                Transform block = Instantiate(northWall, transform);
                block.name = "Wall";
                block.gameObject.SetActive(true);
                block.localPosition = new Vector3(shape.Center.X, northWall.localPosition.y, shape.Center.Y);
                block.localRotation = Quaternion.Euler(0f, -shape.Angle * Mathf.Rad2Deg, 0f);
                block.localScale = new Vector3(shape.Length, northWall.localScale.y, shape.Depth);
                look.Paint(block.GetComponent<Renderer>(), look.Wall, new Vector2(shape.Length / MazeLook.WallTile, 1f), shape.IsColumn ? ColumnTint : Color.white);
            }
        }
    }
}
