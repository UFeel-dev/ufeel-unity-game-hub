using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public sealed class UnityUiLayer : IUiLayer
    {
        private readonly UiKit kit;
        private readonly PointerInput pointer = new();

        public UnityUiLayer(UiKit kit, Transform owner, string name, UiLayerOrder order, bool hideUnderMenus = true)
            : this(kit, UiCanvas.Create(name, owner, Order(order), hideUnderMenus))
        {
        }

        public UnityUiLayer(UiKit kit, RectTransform canvas)
        {
            this.kit = kit;
            Canvas = canvas;
            Hub = new UnityHubUi(kit, Canvas);
        }

        public System.Numerics.Vector2 Size => UiCanvas.Size.ToNumerics();

        public IUiPointer Mouse => pointer;

        public IHubUi Hub { get; }

        public RectTransform Canvas { get; }

        public static RectTransform Parent(RectTransform root, IUiNode? parent) => parent is UnityUiNode node ? node.Transform : root;

        public IUiNode Group(UiRect rect, bool clip = false, IUiNode? parent = null)
        {
            RectTransform group = UiKit.NewRect("Group", Parent(Canvas, parent));
            if (clip)
                group.gameObject.AddComponent<RectMask2D>();

            return new UnityUiNode(group, rect);
        }

        public IUiBox Solid(UiRect rect, Rgba color, IUiNode? parent = null)
        {
            UiSolidGraphic solid = UiKit.NewRect("Solid", Parent(Canvas, parent)).gameObject.AddComponent<UiSolidGraphic>();
            solid.material = UnityUiMeshCanvas.SharedMaterial;
            solid.raycastTarget = false;
            return new UnityUiTinted(solid, rect, kit) { Color = color };
        }

        public IUiBox Rounded(UiRect rect, Rgba color, float radius, IUiNode? parent = null) => new UnityUiTinted(kit.NewRounded("Rounded", Parent(Canvas, parent), color.ToColor(), radius), rect, kit) { GammaBlend = true, Color = color };

        public IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, IUiNode? parent = null)
        {
            TextMeshProUGUI label = kit.NewText("Text", Parent(Canvas, parent), size, bold, UnityUiTinted.Alignment(align), color.ToColor());
            return new UnityUiTinted(label, rect, kit, bold, align) { GammaBlend = true, Color = color };
        }

        public IUiIcon Icon(UiRect rect, UiIcon icon, Rgba color, IUiNode? parent = null)
        {
            Image image = UiKit.NewImage("Icon", Parent(Canvas, parent), kit.Sprites[icon], color.ToColor());
            image.preserveAspect = true;
            return new UnityUiTinted(image, rect, kit, icon) { GammaBlend = true, Color = color };
        }

        public IUiDrawing Drawing(UiRect rect, IUiNode? parent = null) => new UnityUiDrawing(UiKit.NewRect("Drawing", Parent(Canvas, parent)), rect, kit);

        public IUiMenuList MenuList(UiRect rect, int visibleRows, float rowHeight, float labelSize)
        {
            RectTransform area = UiKit.NewRect("List", Canvas);
            UnityUiNode.Place(area, rect);
            return new UnityUiMenuList(area, new MenuList(kit, area, visibleRows, rowHeight, labelSize) { GammaBlend = true });
        }

        public IUiGazeMarker GazeMarker() => new UnityUiGazeMarker(new GazeMarker(kit, Canvas));

        public IKeyBar KeyBar() => new KeyBar(kit, Canvas);

        public IScrim Scrim(float opacity) => new Scrim(kit, Canvas, Common.GammaBlend.Coverage(opacity, 0f));

        public void Close() => Object.Destroy(Canvas.gameObject);

        private static int Order(UiLayerOrder order) => order switch
        {
            UiLayerOrder.Target => UiCanvas.GameOrder - 1,
            UiLayerOrder.Hud => UiCanvas.GameOrder,
            UiLayerOrder.Screen => UiCanvas.FullScreenGameOrder,
            UiLayerOrder.Gaze => UiCanvas.FullScreenGameOrder + 1,
            UiLayerOrder.Overlay => UiCanvas.FullScreenGameOrder + 2,
            UiLayerOrder.Hands => UiCanvas.SystemOrder + 1,
            _ => UiCanvas.PauseOrder,
        };
    }
}
