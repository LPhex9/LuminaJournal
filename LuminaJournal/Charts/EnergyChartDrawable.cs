using LuminaJournal.Models;

namespace LuminaJournal.Charts;

public class EnergyChartDrawable : IDrawable
{
    public List<ChartPoint> Data { get; set; } = new();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Data.Count == 0) return;

        float w      = dirtyRect.Width;
        float h      = dirtyRect.Height;
        float padBot = 28f;
        float padTop = 12f;
        float chartH = h - padBot - padTop;
        float slotW  = w / Data.Count;
        float barW   = slotW * 0.5f;

        string[] colors = { "#F97316", "#FACC15", "#FF9500", "#22C55E", "#06B6D4" };

        for (int i = 0; i < Data.Count; i++)
        {
            float barH = Data[i].Value / 5f * chartH;
            float x    = i * slotW + (slotW - barW) / 2f;
            float top  = padTop + chartH - barH;

            canvas.SetFillPaint(
                new LinearGradientPaint
                {
                    StartColor = Color.FromArgb(colors[Math.Clamp(Data[i].Value - 1, 0, 4)]),
                    EndColor   = Color.FromArgb(colors[Math.Clamp(Data[i].Value - 1, 0, 4)]).WithAlpha(0.45f),
                    StartPoint = new Point(0, 0),
                    EndPoint   = new Point(0, 1)
                },
                new RectF(x, top, barW, barH));
            canvas.FillRoundedRectangle(x, top, barW, barH, 6f);

            // Day labels
            canvas.FontSize  = 11f;
            canvas.FontColor = Color.FromArgb("#4A5568");
            canvas.DrawString(Data[i].Label, x, h - padBot + 6, barW, padBot - 6,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }
}
