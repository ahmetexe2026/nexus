using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class StatTile : Smooth
{
	private const int N = 60;

	public string Label;

	public string Value = "--";

	public string Unit = "";

	public string Foot = "";

	public Color Accent;

	public float Max = 100f;

	private readonly List<float> hist = new List<float>();

	public StatTile(string label, Color accent, float max)
	{
		Label = label;
		Accent = accent;
		Max = max;
	}

	public void Push(double v, string value, string unit, string foot)
	{
		Value = value;
		Unit = unit;
		Foot = foot;
		if (v >= 0.0)
		{
			hist.Add((float)v);
			if (hist.Count > 60)
			{
				hist.RemoveAt(0);
			}
		}
		Invalidate();
	}

	public void Idle(string value, string foot)
	{
		Value = value;
		Unit = "";
		Foot = foot;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		U.Txt(graphics, Label, T.Tiny, T.Sub, U.S(14f), U.S(12f));
		bool flag = Width < U.S(180f);
		if (Foot.Length > 0)
		{
			if (flag)
			{
				U.TxtBox(graphics, Foot, T.Tiny, T.Dim, new RectangleF(U.S(14f), U.S(64f), Width - U.S(24f), U.S(16f)), StringAlignment.Near, StringAlignment.Near);
			}
			else
			{
				U.TxtBox(graphics, Foot, T.Tiny, T.Dim, new RectangleF(U.S(90f), U.S(12f), Width - U.S(104f), U.S(16f)), StringAlignment.Far, StringAlignment.Near);
			}
		}
		U.Txt(graphics, Value, T.Big, T.Text, U.S(11f), U.S(26f));
		if (Unit.Length > 0)
		{
			float num = graphics.MeasureString(Value, T.Big).Width;
			U.Txt(graphics, Unit, T.Body, T.Sub, (float)U.S(11f) + num - (float)U.S(5f), U.S(40f));
		}
		if (hist.Count <= 1)
		{
			return;
		}
		float num2 = U.S(12f);
		float num3 = Width - U.S(12f);
		float num4 = Height - U.S((Width < U.S(180f)) ? 26 : 40);
		float num5 = Height - U.S(10f);
		float num6 = (num3 - num2) / 59f;
		int num7 = 60 - hist.Count;
		PointF[] array = new PointF[hist.Count];
		for (int i = 0; i < hist.Count; i++)
		{
			float num8 = Math.Max(0f, Math.Min(1f, hist[i] / Max));
			ref PointF reference = ref array[i];
			reference = new PointF(num2 + (float)(num7 + i) * num6, num5 - num8 * (num5 - num4));
		}
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddLines(array);
			graphicsPath.AddLine(array[array.Length - 1].X, array[array.Length - 1].Y, array[array.Length - 1].X, num5);
			graphicsPath.AddLine(array[array.Length - 1].X, num5, array[0].X, num5);
			graphicsPath.CloseFigure();
			using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(num2, num4 - 1f, num3 - num2, num5 - num4 + 2f), U.A(Accent, 70), U.A(Accent, 0), 90f);
			graphics.FillPath(brush, graphicsPath);
		}
		using Pen pen = new Pen(Accent, Math.Max(1.5f, U.K * 1.5f));
		pen.LineJoin = LineJoin.Round;
		graphics.DrawLines(pen, array);
	}
}
