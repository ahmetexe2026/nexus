using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Nexus;

public static class Amblem
{
	private const float Tilt = -14f;

	private static void Disk(GraphicsPath into, float cx, float cy, float rx, float ry, float a0, float a1, float wFront, float wBack, float tilt)
	{
		int num = 72;
		PointF[] array = new PointF[num + 1];
		PointF[] array2 = new PointF[num + 1];
		double num2 = (double)tilt * Math.PI / 180.0;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		for (int i = 0; i <= num; i++)
		{
			double num5 = ((double)a0 + (double)(a1 - a0) * (double)i / (double)num) * Math.PI / 180.0;
			double num6 = Math.Max(0.0, Math.Sin(num5));
			double num7 = 0.35 + 0.65 * Math.Abs(Math.Cos(num5));
			float num8 = (float)(((double)wBack + (double)(wFront - wBack) * num6) * (0.55 + 0.45 * num7));
			double num9 = Math.Cos(num5);
			double num10 = Math.Sin(num5);
			double num11 = num9 * (double)(rx + num8 / 2f);
			double num12 = num10 * (double)(ry + num8 / 2f);
			double num13 = num9 * (double)(rx - num8 / 2f);
			double num14 = num10 * (double)(ry - num8 / 2f);
			ref PointF reference = ref array[i];
			reference = new PointF(cx + (float)(num11 * num3 - num12 * num4), cy + (float)(num11 * num4 + num12 * num3));
			ref PointF reference2 = ref array2[i];
			reference2 = new PointF(cx + (float)(num13 * num3 - num14 * num4), cy + (float)(num13 * num4 + num14 * num3));
		}
		PointF[] array3 = new PointF[(num + 1) * 2];
		for (int j = 0; j <= num; j++)
		{
			ref PointF reference3 = ref array3[j];
			reference3 = array[j];
			ref PointF reference4 = ref array3[(num + 1) * 2 - 1 - j];
			reference4 = array2[j];
		}
		into.AddPolygon(array3);
	}

	private static float CoreR(float s)
	{
		return s * 0.165f;
	}

	private static GraphicsPath BackPath(float cx, float cy, float s, float bold)
	{
		GraphicsPath graphicsPath = new GraphicsPath(FillMode.Winding);
		Disk(graphicsPath, cx, cy, s * 0.47f, s * 0.14f, 180f, 360f, s * 0.075f * bold, s * 0.022f * bold, -14f);
		return graphicsPath;
	}

	public static GraphicsPath Path(float cx, float cy, float size, float bold)
	{
		GraphicsPath graphicsPath = new GraphicsPath(FillMode.Winding);
		float num = CoreR(size) + size * 0.022f * bold;
		float width = size * 0.04f * bold;
		using (GraphicsPath graphicsPath2 = new GraphicsPath())
		{
			graphicsPath2.AddEllipse(cx - num, cy - num, num * 2f, num * 2f);
			using (Pen pen = new Pen(Color.Black, width))
			{
				graphicsPath2.Widen(pen);
			}
			graphicsPath.AddPath(graphicsPath2, connect: false);
		}
		using (GraphicsPath graphicsPath3 = new GraphicsPath())
		{
			float num2 = size * 0.27f;
			float num3 = size * 0.245f;
			float num4 = cy - size * 0.02f;
			graphicsPath3.AddArc(cx - num2, num4 - num3, num2 * 2f, num3 * 2f, 205f, 130f);
			Pen pen2 = new Pen(Color.Black, size * 0.034f * bold);
			pen2.StartCap = LineCap.Round;
			pen2.EndCap = LineCap.Round;
			using (Pen pen3 = pen2)
			{
				graphicsPath3.Widen(pen3);
			}
			graphicsPath.AddPath(graphicsPath3, connect: false);
		}
		Disk(graphicsPath, cx, cy, size * 0.47f, size * 0.14f, 0f, 180f, size * 0.075f * bold, size * 0.022f * bold, -14f);
		return graphicsPath;
	}

	public static void Draw(Graphics g, float cx, float cy, float size, Color c)
	{
		SmoothingMode smoothingMode = g.SmoothingMode;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		float bold = ((size < 24f) ? 1.5f : 1f);
		using (SolidBrush brush = new SolidBrush(c))
		{
			using (GraphicsPath path = BackPath(cx, cy, size, bold))
			{
				using GraphicsPath graphicsPath = new GraphicsPath();
				float num = CoreR(size) + size * 0.02f;
				graphicsPath.AddEllipse(cx - num, cy - num, num * 2f, num * 2f);
				using Region region = new Region(path);
				region.Exclude(graphicsPath);
				g.FillRegion(brush, region);
			}
			using GraphicsPath path2 = Path(cx, cy, size, bold);
			g.FillPath(brush, path2);
		}
		g.SmoothingMode = smoothingMode;
	}

	private static Color Mix(Color a, Color b, float k)
	{
		return Color.FromArgb(255, (int)((float)(int)a.R + (float)(b.R - a.R) * k), (int)((float)(int)a.G + (float)(b.G - a.G) * k), (int)((float)(int)a.B + (float)(b.B - a.B) * k));
	}

	private static void FillDoppler(Graphics g, GraphicsPath p, Color c)
	{
		RectangleF bounds = p.GetBounds();
		using LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new RectangleF(bounds.X - 1f, bounds.Y, bounds.Width + 2f, bounds.Height), c, c, 0f);
		ColorBlend colorBlend = new ColorBlend(3);
		colorBlend.Colors = new Color[3]
		{
			Mix(c, Color.White, 0.7f),
			c,
			Mix(c, Color.Black, 0.3f)
		};
		colorBlend.Positions = new float[3] { 0f, 0.5f, 1f };
		linearGradientBrush.InterpolationColors = colorBlend;
		g.FillPath(linearGradientBrush, p);
	}

	public static void DrawFancy(Graphics g, float cx, float cy, float size, Color c)
	{
		SmoothingMode smoothingMode = g.SmoothingMode;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			float num = size * 0.58f;
			graphicsPath.AddEllipse(cx - num, cy - num, num * 2f, num * 2f);
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = Color.FromArgb(90, c);
			pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, c) };
			g.FillPath(pathGradientBrush, graphicsPath);
		}
		using (GraphicsPath p = BackPath(cx, cy, size, 1f))
		{
			FillDoppler(g, p, Mix(c, Color.Black, 0.15f));
		}
		float num2 = CoreR(size) + size * 0.01f;
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 5, 4, 9)))
		{
			g.FillEllipse(brush, cx - num2, cy - num2, num2 * 2f, num2 * 2f);
		}
		using (GraphicsPath p2 = Path(cx, cy, size, 1f))
		{
			FillDoppler(g, p2, c);
		}
		float num3 = CoreR(size) + size * 0.004f;
		using (Pen pen = new Pen(Color.FromArgb(170, 255, 255, 255), Math.Max(1f, size * 0.008f)))
		{
			g.DrawEllipse(pen, cx - num3, cy - num3, num3 * 2f, num3 * 2f);
		}
		g.SmoothingMode = smoothingMode;
	}

	public static Bitmap IconBitmap(int s, Color fg, Color bg)
	{
		Bitmap bitmap = new Bitmap(s, s);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.Clear(Color.Transparent);
			float num = (float)s * 0.22f;
			float num2 = num * 2f;
			float num3 = s - 1;
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				graphicsPath.AddArc(0f, 0f, num2, num2, 180f, 90f);
				graphicsPath.AddArc(num3 - num2, 0f, num2, num2, 270f, 90f);
				graphicsPath.AddArc(num3 - num2, num3 - num2, num2, num2, 0f, 90f);
				graphicsPath.AddArc(0f, num3 - num2, num2, num2, 90f, 90f);
				graphicsPath.CloseFigure();
				using SolidBrush brush = new SolidBrush(bg);
				graphics.FillPath(brush, graphicsPath);
			}
			if (s >= 48)
			{
				DrawFancy(graphics, (float)s / 2f, (float)s / 2f, (float)s * 0.98f, fg);
			}
			else
			{
				Draw(graphics, (float)s / 2f, (float)s / 2f, (float)s * 1.04f, fg);
			}
		}
		return bitmap;
	}
}
