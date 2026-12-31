using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class Gauge : Smooth
{
	public string Label = "";

	public string Foot = "";

	public string Unit = "RPM";

	public double Value = -1.0;

	public double Max = 6000.0;

	public Color Accent = T.Cyan;

	public void Set(double v, string foot)
	{
		Value = v;
		Foot = foot;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		U.Txt(graphics, Label, T.Tiny, T.Sub, U.S(16f), U.S(12f));
		float num = Math.Min(Width - U.S(60f), Height - U.S(56f));
		RectangleF rect = new RectangleF(((float)Width - num) / 2f, U.S(38f), num, num);
		float num2 = U.S(10f);
		using (Pen pen = new Pen(T.Line, num2))
		{
			LineCap startCap = (pen.EndCap = LineCap.Round);
			pen.StartCap = startCap;
			graphics.DrawArc(pen, rect, 135f, 270f);
		}
		double num3 = ((Value < 0.0) ? 0.0 : Math.Max(0.0, Math.Min(1.0, Value / Max)));
		if (num3 > 0.005)
		{
			using Pen pen2 = new Pen(Accent, num2);
			LineCap startCap2 = (pen2.EndCap = LineCap.Round);
			pen2.StartCap = startCap2;
			graphics.DrawArc(pen2, rect, 135f, (float)(270.0 * num3));
		}
		string s = ((Value < 0.0) ? "--" : Value.ToString("0"));
		U.TxtBox(graphics, s, T.Huge, T.Text, new RectangleF(rect.X, rect.Y + rect.Height * 0.28f, rect.Width, U.S(44f)), StringAlignment.Center, StringAlignment.Near);
		U.TxtBox(graphics, Unit, T.Tiny, T.Sub, new RectangleF(rect.X, rect.Y + rect.Height * 0.28f + (float)U.S(44f), rect.Width, U.S(16f)), StringAlignment.Center, StringAlignment.Near);
		U.TxtBox(graphics, Foot, T.Small, T.Dim, new RectangleF(U.S(10f), Height - U.S(26f), Width - U.S(20f), U.S(18f)), StringAlignment.Center, StringAlignment.Near);
	}
}
