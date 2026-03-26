using LuminaJournal.Models;

namespace LuminaJournal.Charts;

public class MoodChartDrawable : IDrawable
{
    public List<ChartPoint> Data { get; set; } = new();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Data.Count == 0) return;

        float w       = dirtyRect.Width;
        float h       = dirtyRect.Height;
        float padBot  = 28f;
        float padTop  = 12f;
        float chartH  = h - padBot - padTop;

        // ── Grid lines ──────────────────────────────────────────────────────
        canvas.StrokeColor = Color.FromArgb("#1E2D42");
        canvas.StrokeSize  = 1f;
        for (int v = 1; v <= 5; v++)
        {
            float y = padTop + chartH - (v - 1) / 4f * chartH;
            canvas.DrawLine(0, y, w, y);
        }

        float step = Data.Count > 1 ? w / (Data.Count - 1) : w / 2f;

        // ── Collect points ───────────────────────────────────────────────────
        var pts = Data.Select((p, i) =>
            new PointF(i * step, padTop + chartH - (p.Value - 1) / 4f * chartH)).ToList();

        if (pts.Count >= 2)
        {
            // Filled area
            var fill = new PathF();
            fill.MoveTo(pts[0].X, padTop + chartH);
            fill.LineTo(pts[0].X, pts[0].Y);
            for (int j = 1; j < pts.Count; j++)
            {
                float cpX = (pts[j - 1].X + pts[j].X) / 2f;
                fill.CurveTo(cpX, pts[j - 1].Y, cpX, pts[j].Y, pts[j].X, pts[j].Y);
            }
            fill.LineTo(pts[^1].X, padTop + chartH);
            fill.Close();

            canvas.SetFillPaint(
                new LinearGradientPaint
                {
                    StartColor = Color.FromArgb("#60F5A623"),
                    EndColor   = Color.FromArgb("#00F5A623"),
                    StartPoint = new Point(0, 0),
                    EndPoint   = new Point(0, 1)
                },
                new RectF(0, padTop, w, chartH));
            canvas.FillPath(fill);

            // Stroke line
            var line = new PathF();
            line.MoveTo(pts[0].X, pts[0].Y);
            for (int j = 1; j < pts.Count; j++)
            {
                float cpX = (pts[j - 1].X + pts[j].X) / 2f;
                line.CurveTo(cpX, pts[j - 1].Y, cpX, pts[j].Y, pts[j].X, pts[j].Y);
            }
            canvas.StrokeColor = Color.FromArgb("#F5A623");
            canvas.StrokeSize  = 2.5f;
            canvas.DrawPath(line);
        }

        // ── Dots ─────────────────────────────────────────────────────────────
        string[] moodColors = { "#EF4444", "#F97316", "#FACC15", "#22C55E", "#06B6D4" };
        for (int i = 0; i < pts.Count; i++)
        {
            canvas.FillColor = Color.FromArgb("#080C14");
            canvas.FillCircle(pts[i].X, pts[i].Y, 6f);
            canvas.FillColor = Color.FromArgb(moodColors[Data[i].Value - 1]);
            canvas.FillCircle(pts[i].X, pts[i].Y, 5f);
        }

        // ── Day labels ───────────────────────────────────────────────────────
        canvas.FontSize   = 11f;
        canvas.FontColor  = Color.FromArgb("#4A5568");
        for (int i = 0; i < Data.Count; i++)
        {
            float x = i * step;
            canvas.DrawString(Data[i].Label, x - 16, h - padBot + 6, 32, padBot - 6,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }
}
