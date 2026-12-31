using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class AegisShield : Smooth
{
	public bool On;

	public bool Charging;

	public int Pct = -1;

	private readonly Timer tm = new Timer
	{
		Interval = 40
	};

	private readonly Stopwatch sw = Stopwatch.StartNew();

	public AegisShield()
	{
		Cursor = Cursors.Hand;
		Timer timer = tm;
		EventHandler value = (object param0, EventArgs param1) =>
		{
			if (Visible && On && FindForm() != null && FindForm().Visible)
			{
				Invalidate();
			}
		};
		timer.Tick += value;
		tm.Start();
	}

	protected override void Dispose(bool d)
	{
		if (d)
		{
			tm.Dispose();
		}
		base.Dispose(d);
	}

	private static GraphicsPath ShieldPath(RectangleF r)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		float num = r.Width;
		float num2 = r.Height;
		float num3 = r.X;
		float num4 = r.Y;
		graphicsPath.AddLine(num3 + num * 0.5f, num4, num3 + num, num4 + num2 * 0.12f);
		graphicsPath.AddBezier(num3 + num, num4 + num2 * 0.12f, num3 + num, num4 + num2 * 0.55f, num3 + num * 0.85f, num4 + num2 * 0.82f, num3 + num * 0.5f, num4 + num2);
		graphicsPath.AddBezier(num3 + num * 0.5f, num4 + num2, num3 + num * 0.15f, num4 + num2 * 0.82f, num3, num4 + num2 * 0.55f, num3, num4 + num2 * 0.12f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		float num = (float)sw.Elapsed.TotalSeconds;
		Color color = Color.FromArgb(240, 185, 60);
		Color color2 = Color.FromArgb(150, 160, 180);
		Color color3 = (On ? color : color2);
		float num2 = (float)Width / 2f;
		float num3 = (float)Height / 2f - (float)U.S(6f);
		float num4 = (float)Math.Min(Width, Height) * 0.47f;
		Pen pen = new Pen(U.A(color3, On ? 110 : 50), U.S(1.5f));
		pen.DashPattern = new float[2] { 2f, 4f };
		using (Pen pen2 = pen)
		{
			graphics.DrawEllipse(pen2, num2 - num4, num3 - num4, num4 * 2f, num4 * 2f);
		}
		for (int i = 0; i < 12; i++)
		{
			double num5 = (double)((float)(i * 30) + (On ? (num * 12f) : 0f)) * Math.PI / 180.0;
			float num6 = num2 + (float)Math.Cos(num5) * num4;
			float num7 = num3 + (float)Math.Sin(num5) * num4;
			float num8 = U.S((i % 3 == 0) ? 5 : 3);
			using SolidBrush brush = new SolidBrush(U.A(color3, On ? 200 : 80));
			graphics.FillPolygon(brush, new PointF[4]
			{
				new PointF(num6, num7 - num8),
				new PointF(num6 + num8 * 0.7f, num7),
				new PointF(num6, num7 + num8),
				new PointF(num6 - num8 * 0.7f, num7)
			});
		}
		if (On)
		{
			using GraphicsPath graphicsPath = new GraphicsPath();
			float num9 = num4 * (0.92f + 0.04f * (float)Math.Sin(num * 2f));
			graphicsPath.AddEllipse(num2 - num9, num3 - num9, num9 * 2f, num9 * 2f);
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = U.A(color, 70);
			pathGradientBrush.SurroundColors = new Color[1] { U.A(color, 0) };
			graphics.FillPath(pathGradientBrush, graphicsPath);
		}
		float num10 = num4 * 1.25f;
		float num11 = num4 * 1.45f;
		RectangleF rectangleF = new RectangleF(num2 - num10 / 2f, num3 - num11 / 2f, num10, num11);
		using (GraphicsPath path = ShieldPath(rectangleF))
		{
			using (LinearGradientBrush brush2 = new LinearGradientBrush(rectangleF, On ? Color.FromArgb(70, 60, 30) : Color.FromArgb(55, 58, 70), On ? Color.FromArgb(25, 22, 18) : Color.FromArgb(25, 27, 34), 90f))
			{
				graphics.FillPath(brush2, path);
			}
			using (Pen pen3 = new Pen(color3, U.S(4f)))
			{
				graphics.DrawPath(pen3, path);
			}
			RectangleF r = RectangleF.Inflate(rectangleF, -U.S(10f), -U.S(10f));
			using (GraphicsPath path2 = ShieldPath(r))
			{
				using Pen pen4 = new Pen(U.A(color3, 120), U.S(1.5f));
				graphics.DrawPath(pen4, path2);
			}
			using SolidBrush brush3 = new SolidBrush(U.A(color3, On ? 40 : 20));
			graphics.FillRectangle(brush3, num2 - (float)U.S(6f), rectangleF.Y + (float)U.S(14f), U.S(12f), num11 - (float)U.S(40f));
		}
		float num12 = num10 * 0.42f;
		float num13 = num11 * 0.26f;
		float num14 = num2 - num12 / 2f;
		float num15 = num3 - num13 / 2f + (float)U.S(4f);
		using (Pen pen5 = new Pen(On ? Color.White : color2, U.S(3f)))
		{
			graphics.DrawRectangle(pen5, num14, num15, num12, num13);
		}
		using (SolidBrush brush4 = new SolidBrush(On ? Color.White : color2))
		{
			graphics.FillRectangle(brush4, num14 + num12, num15 + num13 * 0.3f, U.S(5f), num13 * 0.4f);
		}
		int num16 = Math.Max(0, Math.Min(100, (Pct >= 0) ? Pct : 0));
		Color color4;
		if (num16 >= 50)
		{
			color4 = T.Green;
		}
		else
		{
			color4 = ((num16 >= 20) ? T.Amber : T.Red);
		}
		using (SolidBrush brush5 = new SolidBrush(On ? color4 : U.A(color4, 120)))
		{
			graphics.FillRectangle(brush5, num14 + (float)U.S(4f), num15 + (float)U.S(4f), (num12 - (float)U.S(8f)) * (float)num16 / 100f, num13 - (float)U.S(8f));
		}
		U.TxtBox(graphics, (Pct >= 0) ? ("%" + Pct) : "--", T.Bold, Color.White, new RectangleF(num14, num15, num12, num13), StringAlignment.Center, StringAlignment.Center);
		if (Charging)
		{
			U.TxtBox(graphics, "⚡", T.Bold, color, new RectangleF(num14, num15 - num13 * 0.9f, num12, num13 * 0.8f), StringAlignment.Center, StringAlignment.Center);
		}
		U.TxtBox(graphics, "AEGIS", T.H1, On ? color : T.Sub, new RectangleF(0f, num3 + num11 / 2f - (float)U.S(2f), Width, U.S(30f)), StringAlignment.Center, StringAlignment.Near);
		U.TxtBox(graphics, On ? "KALKAN AKTİF · PİL KORUNUYOR" : "KALKAN İNİK · DOKUN VE KALDIR", T.Tiny, On ? color : T.Dim, new RectangleF(0f, num3 + num11 / 2f + (float)U.S(26f), Width, U.S(16f)), StringAlignment.Center, StringAlignment.Near);
	}
}
