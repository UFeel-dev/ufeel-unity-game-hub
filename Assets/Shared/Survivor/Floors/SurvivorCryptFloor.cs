using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorCryptFloor : SurvivorFloor
    {
        public static readonly Rgba Ground = new(0.03f, 0.03f, 0.036f);

        private const float RowHeight = 64f;
        private const float RowOffset = -20f;
        private const float Slot = 128f;
        private const float AisleSlot = 200f;
        private const float AisleHalf = 70f;
        private const float BandHalf = 84f;
        private const float LedgerOffset = 154f;
        private const float LedgerSpacing = 430f;
        private const float GrateSpacing = 1100f;
        private const float PoolCell = 16f;
        private const float RubbleSpacing = 1500f;
        private const float GallerySpacing = 1400f;
        private const float GalleryJitter = 200f;
        private const float ColumnSpacing = 2000f;
        private const float ColumnJitter = 400f;

        private static readonly Rgba StoneLow = new(0.1f, 0.097f, 0.11f);
        private static readonly Rgba StoneHigh = new(0.125f, 0.12f, 0.133f);
        private static readonly Rgba AisleLow = new(0.12f, 0.116f, 0.128f);
        private static readonly Rgba AisleHigh = new(0.14f, 0.135f, 0.148f);
        private static readonly Rgba Carving = new(0.05f, 0.05f, 0.06f, 0.85f);
        private static readonly Rgba Water = new(0.015f, 0.03f, 0.04f, 0.25f);
        private static readonly Rgba DeepWater = new(0.015f, 0.03f, 0.04f, 0.4f);
        private static readonly Rgba Mineral = new(0.7f, 0.72f, 0.68f, 0.12f);
        private static readonly Rgba Algae = new(0.2f, 0.34f, 0.24f, 0.7f);
        private static readonly Rgba BoneColor = new(0.72f, 0.69f, 0.6f, 0.7f);

        private readonly SurvivorFloorNoise low;
        private readonly SurvivorFloorNoise ripple;

        public SurvivorCryptFloor(int seed)
            : base(seed)
        {
            low = Noise(3, 380f);
            ripple = Noise(4, 120f);
        }

        public override void Paint(SurvivorFloorPainter painter, SurvivorRect chunk, SurvivorFloorLayer layer)
        {
            switch (layer)
            {
                case SurvivorFloorLayer.Base:
                    PaintStones(painter, chunk);
                    PaintAisles(painter, chunk);
                    break;
                case SurvivorFloorLayer.Surface:
                    PaintPools(painter, chunk);
                    break;
                case SurvivorFloorLayer.Structure:
                    PaintBorders(painter, chunk);
                    PaintGrates(painter, chunk);
                    PaintLedgers(painter, chunk);
                    PaintRubble(painter, chunk);
                    break;
                case SurvivorFloorLayer.Detail:
                    Scatter(chunk, 22f, 10f, 5, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        float sunk = Sunk(point);
                        if (sunk > 0.62f && sunk < 0.68f && random.Chance(0.6f))
                        {
                            int dots = random.Range(3, 9);
                            for (int i = 0; i < dots; i++)
                                painter.Circle(point + random.Spread(10f), random.Range(1f, 2.2f), Algae);
                        }
                    });
                    Scatter(chunk, 140f, 50f, 6, (Vector2 point, ref SurvivorFloorRandom random) =>
                    {
                        if (Sunk(point) > 0.72f && random.Chance(0.35f))
                            Ripples(painter, point);
                    });
                    break;
            }
        }

        public override void PaintSanctuary(SurvivorFloorPainter painter)
        {
            SurvivorFloorRandom random = Random(21);
            painter.Circle(Vector2.Zero, 524f, new Rgba(0.05f, 0.05f, 0.06f));
            float[] rings = { 112f, 196f, 280f, 364f, 448f };
            for (int ring = 0; ring < rings.Length - 1; ring++)
                Flagstones(painter, rings[ring], rings[ring + 1], ref random);

            for (int k = 0; k < 24; k++)
                painter.Sector(Vector2.Zero, 450f, 470f, k * SurvivorMath.Tau / 24f, (k + 1) * SurvivorMath.Tau / 24f, new Rgba(0.135f, 0.13f, 0.145f));
            Span<Vector2> diamond = stackalloc Vector2[4];
            const int motifs = 96;
            for (int k = 0; k < motifs; k++)
            {
                Vector2 along = SurvivorMath.FromAngle(k * SurvivorMath.Tau / motifs);
                Vector2 across = new(-along.Y, along.X);
                Vector2 center = along * 460f;
                diamond[0] = center - (across * 6f);
                diamond[1] = center - (along * 3.5f);
                diamond[2] = center + (across * 6f);
                diamond[3] = center + (along * 3.5f);
                painter.Outline(diamond, new Rgba(0.07f, 0.07f, 0.08f, 0.8f), 1.2f);
            }

            Flagstones(painter, 472f, 520f, ref random);
            Seal(painter);
            for (int k = 0; k < 8; k++)
                painter.Candle(SurvivorMath.FromAngle((k + 0.5f) * SurvivorMath.Tau / 8f) * 405f, 130f, random.Seed());
        }

        private static void Flagstones(SurvivorFloorPainter painter, float inner, float outer, ref SurvivorFloorRandom random)
        {
            float middle = (inner + outer) / 2f;
            int count = Math.Max(6, (int)MathF.Round(SurvivorMath.Tau * middle / 140f));
            float start = random.Angle();
            float gap = 1.5f / middle;
            for (int k = 0; k < count; k++)
            {
                float from = start + ((k + (random.Range(-0.18f, 0.18f) * (k == 0 ? 0f : 1f))) * SurvivorMath.Tau / count);
                float to = start + ((k + 1) * SurvivorMath.Tau / count);
                Rgba tone = SurvivorFloorPainter.Mix(StoneLow, StoneHigh, random.Value());
                painter.Sector(Vector2.Zero, inner + 1.5f, outer - 1.5f, from + gap, to - gap, tone);
                Vector2 rim = SurvivorMath.FromAngle(from + gap);
                Vector2 end = SurvivorMath.FromAngle(to - gap);
                painter.Segment(rim * (outer - 2.5f), end * (outer - 2.5f), SurvivorFloorPainter.Lift(tone, 0.03f, 0.6f), 1f);
                if (random.Chance(0.12f))
                    painter.Crack(SurvivorMath.FromAngle(SurvivorFloorPainter.Lerp(from, to, 0.5f)) * (inner + 6f), random.Angle(), random.Range(2, 5), ref random, new Rgba(0.02f, 0.02f, 0.025f, 0.85f), 1.5f);
            }
        }

        private static void Seal(SurvivorFloorPainter painter)
        {
            painter.Circle(Vector2.Zero, 108f, new Rgba(0.15f, 0.145f, 0.16f));
            painter.Canvas.Arc(Vector2.Zero, 84f, 0f, SurvivorMath.Tau, 64, Carving, 3f, true);
            painter.Canvas.Arc(Vector2.Zero, 96f, 0f, SurvivorMath.Tau, 64, new Rgba(Carving, 0.5f), 1.5f, true);
            Span<Vector2> diamond = stackalloc Vector2[4];
            diamond[0] = new Vector2(0f, -42f);
            diamond[1] = new Vector2(28f, 0f);
            diamond[2] = new Vector2(0f, 42f);
            diamond[3] = new Vector2(-28f, 0f);
            painter.Outline(diamond, Carving, 3f);
            for (int k = 0; k < 4; k++)
            {
                Vector2 direction = SurvivorMath.FromAngle((k * SurvivorMath.Pi / 2f) + (SurvivorMath.Pi / 4f));
                painter.Segment(direction * 52f, direction * 74f, Carving, 2.5f);
            }
        }

        private float Gallery(int index) => index == 0 ? 0f : (index * GallerySpacing) + (((SurvivorFloorRandom.Unit(index, Seed, 71) * 2f) - 1f) * GalleryJitter);

        private float Column(int band, int index)
        {
            float jitter = ((SurvivorFloorRandom.Unit(index, band, Seed + 73) * 2f) - 1f) * ColumnJitter;
            return ColumnShift(band) + (index * ColumnSpacing) + jitter;
        }

        private float ColumnShift(int band) => SurvivorFloorRandom.Unit(band, Seed, 79) * ColumnSpacing;

        private int BandAt(float y)
        {
            int index = SurvivorMath.FloorToInt(y / GallerySpacing) - 1;
            while (Gallery(index) <= y)
                index++;

            return index;
        }

        private float BandTop(int band) => Gallery(band - 1);

        private float BandBottom(int band) => Gallery(band);

        private static float Closest(float first, float second, float value) => MathF.Abs(first - value) <= MathF.Abs(second - value) ? first : second;

        private float NearestGallery(float y)
        {
            int band = BandAt(y);
            return Closest(BandTop(band), BandBottom(band), y);
        }

        private float NearestColumn(int band, float x)
        {
            int index = SurvivorMath.FloorToInt((x - ColumnShift(band)) / ColumnSpacing);
            return Closest(Column(band, index), Column(band, index + 1), x);
        }

        private static float Offsets(float offset) => MathF.Min(MathF.Abs(offset), MathF.Min(MathF.Abs(offset - LedgerOffset), MathF.Abs(offset + LedgerOffset)));

        private float Gap(Vector2 point) => MathF.Min(Offsets(point.Y - NearestGallery(point.Y)), Offsets(point.X - NearestColumn(BandAt(point.Y), point.X)));

        private static bool Overlaps(float from, float to, float center, out float bandFrom, out float bandTo)
        {
            bandFrom = center - BandHalf;
            bandTo = center + BandHalf;
            return from < bandTo && to > bandFrom;
        }

        private bool InRow(float from, float to, out float bandFrom, out float bandTo) => Overlaps(from, to, NearestGallery((from + to) / 2f), out bandFrom, out bandTo);

        private bool InColumn(float from, float to, int band, out float bandFrom, out float bandTo) => Overlaps(from, to, NearestColumn(band, (from + to) / 2f), out bandFrom, out bandTo);

        private float Sunk(Vector2 point)
        {
            float fade = Math.Clamp((Gap(point) - 70f) / 260f, 0f, 1f);
            float sanctuary = Math.Clamp((point.Length() - 650f) / 250f, 0f, 1f);
            float value = low.At(point) + ((ripple.At(point) - 0.5f) * 0.15f);
            return value * (0.6f + (0.4f * MathF.Min(fade, sanctuary)));
        }

        private void PaintStones(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            int firstRow = (int)MathF.Floor((chunk.Position.Y - RowOffset - (RowHeight / 2f)) / RowHeight);
            int lastRow = (int)MathF.Ceiling((chunk.End.Y - RowOffset) / RowHeight);
            for (int row = firstRow; row <= lastRow; row++)
            {
                float top = (row * RowHeight) + RowOffset;
                if (!chunk.HasPoint(new Vector2(chunk.Position.X, top + (RowHeight / 2f))))
                    continue;

                float stoneTop = top + 1.5f;
                float stoneBottom = top + RowHeight - 1.5f;
                if (InRow(stoneTop, stoneBottom, out float bandTop, out float bandBottom))
                {
                    if (stoneTop < bandTop && stoneBottom > bandTop)
                        stoneBottom = bandTop;
                    else if (stoneBottom > bandBottom && stoneTop < bandBottom)
                        stoneTop = bandBottom;
                    else
                        continue;
                }

                if (stoneBottom - stoneTop < 8f)
                    continue;

                int band = BandAt((stoneTop + stoneBottom) / 2f);

                int shift = (int)(SurvivorFloorRandom.Hash(row, Seed, 3) % 128u);
                int firstSlot = (int)MathF.Floor((chunk.Position.X - shift) / Slot) - 1;
                int lastSlot = (int)MathF.Ceiling((chunk.End.X - shift) / Slot) + 1;
                for (int slot = firstSlot; slot <= lastSlot; slot++)
                {
                    float left = Boundary(slot, row, shift, Slot) + 1.5f;
                    float right = Boundary(slot + 1, row, shift, Slot) - 1.5f;
                    if (!chunk.HasPoint(new Vector2((left + right) / 2f, top + (RowHeight / 2f))))
                        continue;

                    SurvivorFloorRandom random = new(slot, row, Seed + 5);
                    bool trimmed = stoneTop > top + 2f || stoneBottom < top + RowHeight - 2f;
                    if (InColumn(left, right, band, out float bandLeft, out float bandRight))
                    {
                        if (left < bandLeft)
                            Stone(painter, new Vector2(left, stoneTop), new Vector2(bandLeft - left, stoneBottom - stoneTop), true, ref random);

                        if (right > bandRight)
                            Stone(painter, new Vector2(bandRight, stoneTop), new Vector2(right - bandRight, stoneBottom - stoneTop), true, ref random);
                    }
                    else
                    {
                        Stone(painter, new Vector2(left, stoneTop), new Vector2(right - left, stoneBottom - stoneTop), trimmed, ref random);
                    }
                }
            }
        }

        private float Boundary(int slot, int row, int shift, float spacing)
        {
            return shift + (slot * spacing) + (((SurvivorFloorRandom.Unit(slot, row, Seed + 9) * 2f) - 1f) * spacing * 0.23f);
        }

        private static void Stone(SurvivorFloorPainter painter, Vector2 position, Vector2 size, bool trimmed, ref SurvivorFloorRandom random)
        {
            if (size.X < 8f || size.Y < 8f)
                return;

            Rgba tone = SurvivorFloorPainter.Mix(StoneLow, StoneHigh, random.Value());
            if (trimmed)
                painter.Canvas.Rect(new UiRect(position, size), tone);
            else
                painter.Polygon(painter.Chipped(position, size, ref random, 6f), tone);

            painter.Segment(position + new Vector2(2f, 1.5f), position + new Vector2(size.X - 3f, 1.5f), SurvivorFloorPainter.Lift(tone, 0.03f, 0.6f), 1f);
            if (random.Chance(0.1f))
                painter.Crack(position + new Vector2(3f, random.Range(10f, MathF.Max(11f, size.Y - 10f))), random.Range(-0.4f, 0.4f), random.Range(3, 7), ref random, new Rgba(0.02f, 0.02f, 0.025f, 0.85f), 1.5f);
        }

        private void PaintAisles(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            foreach (float center in Galleries(chunk, BandHalf))
                AisleStones(painter, chunk, center, false, float.NegativeInfinity, float.PositiveInfinity);

            ForColumns(chunk, BandHalf, (center, top, bottom) => AisleStones(painter, chunk, center, true, top + AisleHalf, bottom - AisleHalf));
        }

        private IEnumerable<float> Galleries(SurvivorRect chunk, float margin)
        {
            for (int index = BandAt(chunk.Position.Y - margin); Gallery(index) < chunk.End.Y + margin; index++)
                yield return Gallery(index);
        }

        private void ForColumns(SurvivorRect chunk, float margin, Action<float, float, float> action)
        {
            for (int band = BandAt(chunk.Position.Y - margin); band <= BandAt(chunk.End.Y + margin); band++)
            {
                int first = SurvivorMath.FloorToInt((chunk.Position.X - margin - ColumnJitter - ColumnShift(band)) / ColumnSpacing);
                int last = SurvivorMath.CeilToInt((chunk.End.X + margin + ColumnJitter - ColumnShift(band)) / ColumnSpacing);
                for (int index = first; index <= last; index++)
                {
                    float center = Column(band, index);
                    if (center + margin > chunk.Position.X && center - margin < chunk.End.X)
                        action(center, BandTop(band), BandBottom(band));
                }
            }
        }

        private void AisleStones(SurvivorFloorPainter painter, SurvivorRect chunk, float center, bool vertical, float low, float high)
        {
            const float laneSize = AisleHalf * 2f / 3f;
            float from = MathF.Max(low, vertical ? chunk.Position.Y : chunk.Position.X);
            float to = MathF.Min(high, vertical ? chunk.End.Y : chunk.End.X);
            if (to <= from)
                return;

            int lane0 = SurvivorMath.RoundToInt(center) * (vertical ? 7 : 3);
            for (int lane = 0; lane < 3; lane++)
            {
                float across = center - AisleHalf + (lane * laneSize);
                int shift = (int)(SurvivorFloorRandom.Hash(lane0 + lane, Seed, 11) % 200u);
                int firstSlot = (int)MathF.Floor((from - shift) / AisleSlot) - 1;
                int lastSlot = (int)MathF.Ceiling((to - shift) / AisleSlot) + 1;
                for (int slot = firstSlot; slot <= lastSlot; slot++)
                {
                    float start = MathF.Max(low, Boundary(slot, lane0 + lane, shift, AisleSlot) + 1.5f);
                    float end = MathF.Min(high, Boundary(slot + 1, lane0 + lane, shift, AisleSlot) - 1.5f);
                    float middle = (start + end) / 2f;
                    Vector2 anchor = vertical ? new Vector2(across + (laneSize / 2f), middle) : new Vector2(middle, across + (laneSize / 2f));
                    if (!chunk.HasPoint(anchor))
                        continue;

                    SurvivorFloorRandom random = new(slot, lane0 + lane, Seed + 13);
                    Rgba tone = SurvivorFloorPainter.Mix(AisleLow, AisleHigh, random.Value());
                    AisleStone(painter, across, start, end, laneSize, tone, vertical);
                }
            }

            Rgba sheen = new(0.22f, 0.21f, 0.22f, 0.07f);
            if (vertical)
            {
                painter.Canvas.Rect(new UiRect(center - 30f, from, 60f, to - from), sheen);
                painter.Canvas.Rect(new UiRect(center - 55f, from, 110f, to - from), sheen);
            }
            else
            {
                painter.Canvas.Rect(new UiRect(from, center - 30f, to - from, 60f), sheen);
                painter.Canvas.Rect(new UiRect(from, center - 55f, to - from, 110f), sheen);
            }
        }

        private static void AisleStone(SurvivorFloorPainter painter, float across, float start, float end, float laneSize, Rgba tone, bool vertical)
        {
            UiRect rect = vertical ? new UiRect(across + 1.5f, start, laneSize - 3f, end - start) : new UiRect(start, across + 1.5f, end - start, laneSize - 3f);
            if (rect.Width > 4f && rect.Height > 4f)
                painter.Canvas.Rect(rect, tone);
        }

        private void PaintBorders(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            Span<Vector2> diamond = stackalloc Vector2[4];
            foreach (float center in Galleries(chunk, BandHalf))
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    float edge = side < 0f ? center - BandHalf + 2f : center + AisleHalf + 2f;
                    if (edge + 10f <= chunk.Position.Y || edge >= chunk.End.Y)
                        continue;

                    int band = BandAt(center + side);
                    for (float x = Snap(chunk.Position.X, 26f); x < chunk.End.X; x += 26f)
                    {
                        if (!InColumn(x, x + 26f, band, out float cutFrom, out float cutTo))
                        {
                            BorderPiece(painter, diamond, new Vector2(x, edge), 26f, false);
                            continue;
                        }

                        if (x < cutFrom)
                            BorderPiece(painter, diamond, new Vector2(x, edge), cutFrom - x, false);

                        if (x + 26f > cutTo)
                            BorderPiece(painter, diamond, new Vector2(cutTo, edge), x + 26f - cutTo, false);
                    }
                }
            }

            ForColumns(chunk, BandHalf, (center, top, bottom) =>
            {
                Span<Vector2> points = stackalloc Vector2[4];
                foreach (float edge in new[] { center - BandHalf + 2f, center + AisleHalf + 2f })
                {
                    if (edge + 10f <= chunk.Position.X || edge >= chunk.End.X)
                        continue;

                    float low = top + AisleHalf + 2f;
                    float high = bottom - AisleHalf - 2f;
                    for (float y = Snap(chunk.Position.Y, 26f); y < chunk.End.Y; y += 26f)
                    {
                        float from = MathF.Max(y, low);
                        float to = MathF.Min(y + 26f, high);
                        if (to - from > 2f)
                            BorderPiece(painter, points, new Vector2(edge, from), to - from, true);
                    }
                }
            });
        }

        private static void BorderPiece(SurvivorFloorPainter painter, Span<Vector2> diamond, Vector2 corner, float length, bool vertical)
        {
            Vector2 size = vertical ? new Vector2(10f, length) : new Vector2(length, 10f);
            painter.Canvas.Rect(new UiRect(corner, size), new Rgba(0.135f, 0.13f, 0.145f));
            if (length < 25f)
                return;

            Diamond(diamond, corner + (size / 2f), vertical);
            painter.Outline(diamond, new Rgba(0.07f, 0.07f, 0.08f, 0.8f), 1.2f);
        }

        private static float Snap(float value, float step) => MathF.Ceiling(value / step) * step;

        private static void Diamond(Span<Vector2> points, Vector2 center, bool vertical)
        {
            Vector2 along = vertical ? new Vector2(0f, 6f) : new Vector2(6f, 0f);
            Vector2 across = vertical ? new Vector2(3.5f, 0f) : new Vector2(0f, 3.5f);
            points[0] = center - along;
            points[1] = center - across;
            points[2] = center + along;
            points[3] = center + across;
        }

        private void PaintGrates(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            foreach (float center in Galleries(chunk, 0f))
            {
                if (center < chunk.Position.Y)
                    continue;

                for (float x = Snap(chunk.Position.X - (GrateSpacing / 2f), GrateSpacing) + (GrateSpacing / 2f); x < chunk.End.X; x += GrateSpacing)
                {
                    Vector2 point = new(x, center);
                    if (chunk.HasPoint(point) && !InColumn(x - 120f, x + 120f, BandAt(center - 1f), out _, out _) && !InColumn(x - 120f, x + 120f, BandAt(center + 1f), out _, out _) && !NearSanctuary(point, 60f))
                        Grate(painter, point, 0f);
                }
            }

            ForColumns(chunk, 0f, (center, top, bottom) =>
            {
                for (float y = Snap(chunk.Position.Y - (GrateSpacing / 2f), GrateSpacing) + (GrateSpacing / 2f); y < chunk.End.Y; y += GrateSpacing)
                {
                    Vector2 point = new(center, y);
                    if (chunk.HasPoint(point) && y - top > BandHalf + 120f && bottom - y > BandHalf + 120f && !NearSanctuary(point, 60f))
                        Grate(painter, point, SurvivorMath.Pi / 2f);
                }
            });
        }

        private static void Grate(SurvivorFloorPainter painter, Vector2 center, float rotation)
        {
            IUiCanvas canvas = painter.Canvas;
            canvas.PushTransform(center, rotation, Vector2.One);
            painter.SoftBlob(new Vector2(30f, 4f), 36f, (int)center.X, new Rgba(0.18f, 0.12f, 0.08f, 0.22f), 3, 0.4f);
            canvas.Rect(new UiRect(-26f, -15f, 52f, 30f), new Rgba(0.02f, 0.02f, 0.025f));
            for (int k = 0; k < 6; k++)
            {
                float x = -22f + (k * 8.8f);
                canvas.Line(new Vector2(x, -14f), new Vector2(x, 14f), new Rgba(0.2f, 0.17f, 0.15f), 2.5f);
            }

            canvas.Rect(new UiRect(-26f, -15f, 52f, 30f), new Rgba(0.22f, 0.19f, 0.16f), false, 2.5f);
            canvas.PopTransform();
        }

        private void PaintLedgers(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            const float margin = LedgerOffset + 60f;
            foreach (float center in Galleries(chunk, margin))
            {
                for (float x = Snap(chunk.Position.X - LedgerSpacing, LedgerSpacing); x < chunk.End.X + LedgerSpacing; x += LedgerSpacing)
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        SurvivorFloorRandom random = new(SurvivorMath.RoundToInt(x), SurvivorMath.RoundToInt(center) + side, Seed + 29);
                        Vector2 point = new(x + random.Range(-40f, 40f), center + (side * LedgerOffset));
                        if (chunk.HasPoint(point) && random.Chance(0.7f) && !InColumn(point.X - 220f, point.X + 220f, BandAt(center + side), out _, out _) && !NearSanctuary(point, 160f))
                            Ledger(painter, point, 0f, side, ref random);
                    }
                }
            }

            ForColumns(chunk, margin, (center, top, bottom) =>
            {
                for (float y = Snap(chunk.Position.Y - LedgerSpacing, LedgerSpacing); y < chunk.End.Y + LedgerSpacing; y += LedgerSpacing)
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        SurvivorFloorRandom random = new(SurvivorMath.RoundToInt(center) + side, SurvivorMath.RoundToInt(y), Seed + 31);
                        Vector2 point = new(center + (side * LedgerOffset), y + random.Range(-40f, 40f));
                        if (chunk.HasPoint(point) && random.Chance(0.7f) && point.Y - top > 300f && bottom - point.Y > 300f && !NearSanctuary(point, 160f))
                            Ledger(painter, point, SurvivorMath.Pi / 2f, -side, ref random);
                    }
                }
            });
        }

        private static void Ledger(SurvivorFloorPainter painter, Vector2 center, float rotation, int side, ref SurvivorFloorRandom random)
        {
            const float width = 190f;
            const float height = 104f;
            bool worn = random.Chance(0.33f);
            float ink = worn ? 0.4f : 0.85f;
            IUiCanvas canvas = painter.Canvas;
            canvas.PushTransform(center, rotation, Vector2.One);
            Vector2 corner = new(-width / 2f, -height / 2f);
            painter.Polygon(painter.Chipped(corner, new Vector2(width, height), ref random, 3f), new Rgba(0.15f, 0.145f, 0.16f));
            canvas.Rect(new UiRect(corner + new Vector2(8f, 8f), new Vector2(width - 16f, height - 16f)), new Rgba(0.06f, 0.06f, 0.07f, ink), false, 2f);
            Span<Vector2> diamond = stackalloc Vector2[4];
            diamond[0] = new Vector2(corner.X + 22f, 0f);
            diamond[2] = new Vector2(corner.X + 50f, 0f);
            diamond[1] = new Vector2(corner.X + 36f, -14f);
            diamond[3] = new Vector2(corner.X + 36f, 14f);
            painter.Outline(diamond, new Rgba(Carving, ink), 2f);
            for (int k = 0; k < 3; k++)
            {
                float y = -20f + (k * 18f);
                canvas.Line(new Vector2(corner.X + 66f, y), new Vector2(corner.X + width - 24f - ((k % 2) * 30f), y), new Rgba(Carving, ink * 0.95f), 2.5f);
            }

            if (!worn)
            {
                Vector2 candle = new(corner.X + width - 26f, side < 0 ? corner.Y - 16f : -corner.Y + 22f);
                canvas.PopTransform();
                Vector2 world = center + candle.Rotated(rotation);
                painter.Candle(world, 130f, random.Seed());
                painter.SoftBlob(world + new Vector2(2f, 9f), 11f, random.Seed(), new Rgba(0.85f, 0.8f, 0.65f, 0.5f), 3, 0.6f);
                return;
            }

            canvas.PopTransform();
        }

        private void PaintPools(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            int columns = (int)MathF.Ceiling(chunk.Size.X / PoolCell);
            int rows = (int)MathF.Ceiling(chunk.Size.Y / PoolCell);
            float[,] values = new float[columns + 1, rows + 1];
            bool any = false;
            for (int y = 0; y <= rows; y++)
            {
                for (int x = 0; x <= columns; x++)
                {
                    values[x, y] = Sunk(chunk.Position + new Vector2(MathF.Min(x * PoolCell, chunk.Size.X), MathF.Min(y * PoolCell, chunk.Size.Y)));
                    any |= values[x, y] > 0.64f;
                }
            }

            if (!any)
                return;

            SurvivorFloorContour.Fill(painter, chunk, values, PoolCell, 0.66f, Water);
            SurvivorFloorContour.Fill(painter, chunk, values, PoolCell, 0.7f, DeepWater);
            SurvivorFloorContour.Edge(painter, chunk, values, PoolCell, 0.665f, Mineral, 4f);
        }

        private static void Ripples(SurvivorFloorPainter painter, Vector2 point)
        {
            IUiCanvas canvas = painter.Canvas;
            canvas.PushTransform(point, 0f, new Vector2(1f, 0.66f));
            for (int k = 0; k < 3; k++)
                canvas.Arc(Vector2.Zero, 6f + (k * 7f), 0f, SurvivorMath.Tau, 24, new Rgba(0.5f, 0.6f, 0.65f, 0.22f - (k * 0.06f)), 1f);

            canvas.PopTransform();
        }

        private void PaintRubble(SurvivorFloorPainter painter, SurvivorRect chunk)
        {
            for (int y = SurvivorMath.FloorToInt(chunk.Position.Y / RubbleSpacing); y * RubbleSpacing < chunk.End.Y; y++)
            {
                for (int x = SurvivorMath.FloorToInt(chunk.Position.X / RubbleSpacing); x * RubbleSpacing < chunk.End.X; x++)
                {
                    SurvivorFloorRandom cell = new(x, y, Seed + 23);
                    Vector2 center = (new Vector2(x + 0.5f, y + 0.5f) * RubbleSpacing) + new Vector2(cell.Range(-400f, 400f), cell.Range(-400f, 400f));
                    if (chunk.HasPoint(center) && cell.Chance(0.4f) && !NearSanctuary(center, 300f) && Gap(center) > 220f && Sunk(center) < 0.6f)
                        PaintRubble(painter, center);
                }
            }
        }

        private void PaintRubble(SurvivorFloorPainter painter, Vector2 center)
        {
            SurvivorFloorRandom random = new(SurvivorMath.RoundToInt(center.X), SurvivorMath.RoundToInt(center.Y), Seed + 37);
            float radius = random.Range(55f, 80f);
            painter.SoftBlob(center, radius * 1.2f, random.Seed(), new Rgba(0f, 0f, 0f, 0.4f), 4, 0.85f);
            int pieces = random.Range(6, 9);
            float start = random.Angle();
            Span<Vector2> piece = stackalloc Vector2[4];
            for (int k = 0; k < pieces; k++)
            {
                float a0 = start + (k * SurvivorMath.Tau / pieces);
                float a1 = start + ((k + 1) * SurvivorMath.Tau / pieces);
                piece[0] = center + random.Spread(6f);
                piece[1] = center + (SurvivorMath.FromAngle(a0) * radius * random.Range(0.8f, 1.05f));
                piece[2] = center + (SurvivorMath.FromAngle((a0 + a1) / 2f) * radius * random.Range(0.85f, 1.1f));
                piece[3] = center + (SurvivorMath.FromAngle(a1) * radius * random.Range(0.8f, 1.05f));
                Vector2 middle = (piece[0] + piece[1] + piece[2] + piece[3]) / 4f;
                Vector2 tilt = random.Spread(3f);
                for (int i = 0; i < 4; i++)
                    piece[i] = middle + ((piece[i] - middle) * 0.86f) + tilt;

                Rgba tone = SurvivorFloorPainter.Mix(new Rgba(0.075f, 0.072f, 0.085f), StoneHigh, random.Value());
                painter.Polygon(piece, tone);
                painter.Segment(piece[1], piece[2], SurvivorFloorPainter.Lift(tone, 0.05f, 0.7f), 1.2f);
            }

            int stones = random.Range(8, 14);
            for (int i = 0; i < stones; i++)
            {
                Vector2 offset = SurvivorMath.FromAngle(random.Angle()) * random.Range(radius * 1.05f, radius * 1.8f);
                painter.Pebble(center + offset, random.Range(2f, 5f), random.Seed(), new Rgba(0.25f, 0.24f, 0.27f, 0.85f));
            }

            if (random.Chance(0.6f))
                painter.Bone(center + (SurvivorMath.FromAngle(random.Angle()) * radius * 1.4f), random.Angle(), BoneColor);
        }
    }
}
