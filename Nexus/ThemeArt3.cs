using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Nexus;

internal static class ThemeArt3
{
	private static Color A(Color c, int a)
	{
		return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c.R, c.G, c.B);
	}

	private static Color Mix(Color a, Color b, float f)
	{
		f = Math.Max(0f, Math.Min(1f, f));
		return Color.FromArgb((int)((float)(int)a.R + (float)(b.R - a.R) * f), (int)((float)(int)a.G + (float)(b.G - a.G) * f), (int)((float)(int)a.B + (float)(b.B - a.B) * f));
	}

	private static void Glow(Graphics g, float cx, float cy, float rx, float ry, Color c, int a)
	{
		if (rx < 1f || ry < 1f)
		{
			return;
		}
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddEllipse(cx - rx, cy - ry, rx * 2f, ry * 2f);
		using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
		pathGradientBrush.CenterColor = A(c, a);
		pathGradientBrush.SurroundColors = new Color[1] { A(c, 0) };
		g.FillPath(pathGradientBrush, graphicsPath);
	}

	private static void Stars(Graphics g, RectangleF r, Random rnd, int n, float maxY, float s)
	{
		for (int i = 0; i < n; i++)
		{
			float x = r.X + (float)rnd.NextDouble() * r.Width;
			float y = r.Y + (float)rnd.NextDouble() * r.Height * maxY;
			float num = (0.5f + (float)(rnd.NextDouble() * rnd.NextDouble()) * 1.6f) * s;
			using SolidBrush brush = new SolidBrush(A(Color.White, 40 + rnd.Next(150)));
			g.FillEllipse(brush, x, y, num * 2f, num * 2f);
		}
	}

	private static PointF P(RectangleF r, float x, float y)
	{
		return new PointF(r.X + r.Width * x, r.Y + r.Height * y);
	}

	public static void Draw(Graphics g, RectangleF r, T.Def d, Color bg)
	{
		float s = Math.Max(0.15f, r.Width / 880f);
		Random rnd = new Random(d.Seed);
		Color accent = d.Accent;
		Color tint = d.Tint;
		switch (d.Art)
		{
		case 17:
			Wave(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 18:
			Fuji(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 19:
			AnimeSky(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 20:
			Bamboo(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 21:
			Tokyo(g, r, s, rnd, accent, tint, bg);
			break;
		case 22:
			Koi(g, r, s, rnd, accent, tint, bg);
			break;
		case 23:
			DragonSky(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 24:
			Scales(g, r, s, rnd, accent, tint, bg);
			break;
		case 25:
			Eye(g, r, s, rnd, accent, tint, bg);
			break;
		case 26:
			FireSky(g, r, s, rnd, accent, tint, bg);
			break;
		case 27:
			Fjord(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 28:
			Blobs(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 29:
			Hex(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 30:
			Diagonal(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 31:
			Topo(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		case 32:
			LowPoly(g, r, s, rnd, accent, tint, bg, d.Dark);
			break;
		}
	}

	private static void Blobs(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		Color[] array = new Color[4]
		{
			ac,
			ti,
			Mix(ac, ti, 0.5f),
			Mix(ac, Color.White, 0.3f)
		};
		for (int i = 0; i < 5; i++)
		{
			Glow(g, r.X + r.Width * (float)rnd.NextDouble(), r.Y + r.Height * (float)rnd.NextDouble(), r.Width * (0.25f + (float)rnd.NextDouble() * 0.25f), r.Height * (0.3f + (float)rnd.NextDouble() * 0.3f), array[i % array.Length], dark ? 55 : 70);
		}
	}

	private static void Hex(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		float num = 22f * s;
		float num2 = num * 1.732f;
		float num3 = num * 1.5f;
		PointF pointF = P(r, 0.2f + (float)rnd.NextDouble() * 0.6f, 0.2f + (float)rnd.NextDouble() * 0.6f);
		float num4 = (float)Math.Sqrt(r.Width * r.Width + r.Height * r.Height) * 0.5f;
		int num5 = 0;
		float num6 = r.Y - num;
		while (num6 < r.Bottom + num)
		{
			for (float num7 = r.X - num2 + (float)(num5 % 2) * num2 / 2f; num7 < r.Right + num2; num7 += num2)
			{
				PointF[] array = new PointF[6];
				for (int i = 0; i < 6; i++)
				{
					double num8 = Math.PI / 6.0 + (double)i * Math.PI / 3.0;
					ref PointF reference = ref array[i];
					reference = new PointF(num7 + (float)Math.Cos(num8) * num * 0.92f, num6 + (float)Math.Sin(num8) * num * 0.92f);
				}
				float num9 = (float)Math.Sqrt((num7 - pointF.X) * (num7 - pointF.X) + (num6 - pointF.Y) * (num6 - pointF.Y)) / num4;
				float num10 = Math.Max(0f, 1f - num9);
				if (rnd.NextDouble() < (double)num10 * 0.35)
				{
					using SolidBrush brush = new SolidBrush(A(ac, (int)(50f * num10)));
					g.FillPolygon(brush, array);
				}
				using Pen pen = new Pen(A(Mix(ti, ac, num10), (int)(18f + 70f * num10 * num10)), Math.Max(0.8f, s));
				g.DrawPolygon(pen, array);
			}
			num6 += num3;
			num5++;
		}
		Glow(g, pointF.X, pointF.Y, r.Width * 0.3f, r.Width * 0.3f, ac, dark ? 45 : 35);
	}

	private static void Diagonal(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		float num = 14f * s;
		using (Pen pen = new Pen(A(ti, dark ? 30 : 45), Math.Max(0.8f, s)))
		{
			for (float num2 = r.X - r.Height; num2 < r.Right; num2 += num)
			{
				g.DrawLine(pen, num2, r.Bottom, num2 + r.Height, r.Y);
			}
		}
		for (int i = 0; i < 4; i++)
		{
			float num3 = r.X + r.Width * (float)rnd.NextDouble();
			float num4 = (float)(8 + rnd.Next(30)) * s;
			using SolidBrush brush = new SolidBrush(A(ac, dark ? (28 + rnd.Next(25)) : (22 + rnd.Next(20))));
			g.FillPolygon(brush, new PointF[4]
			{
				new PointF(num3 - r.Height, r.Bottom),
				new PointF(num3 - r.Height + num4, r.Bottom),
				new PointF(num3 + num4, r.Y),
				new PointF(num3, r.Y)
			});
		}
		Glow(g, r.X + r.Width * 0.85f, r.Y + r.Height * 0.15f, r.Width * 0.35f, r.Height * 0.4f, ac, dark ? 40 : 30);
	}

	private static void Topo(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		for (int i = 0; i < 3; i++)
		{
			PointF pointF = P(r, (float)rnd.NextDouble(), (float)rnd.NextDouble());
			double[] array = new double[3]
			{
				rnd.NextDouble() * 6.0,
				rnd.NextDouble() * 6.0,
				rnd.NextDouble() * 6.0
			};
			for (int j = 1; j <= 12; j++)
			{
				float num = (float)(j * 26) * s;
				PointF[] array2 = new PointF[48];
				for (int k = 0; k < 48; k++)
				{
					double num2 = (double)k * Math.PI * 2.0 / 48.0;
					float num3 = 1f + 0.18f * (float)Math.Sin(num2 * 3.0 + array[0] + (double)j * 0.2) + 0.1f * (float)Math.Sin(num2 * 5.0 + array[1]);
					ref PointF reference = ref array2[k];
					reference = new PointF(pointF.X + (float)Math.Cos(num2) * num * num3, pointF.Y + (float)Math.Sin(num2) * num * num3 * 0.8f);
				}
				Color c = ((j % 4 == 0) ? ac : ti);
				int a;
				if (j % 4 != 0)
				{
					a = (dark ? 26 : 40);
				}
				else
				{
					a = (dark ? 60 : 70);
				}
				using Pen pen = new Pen(A(c, a), Math.Max(0.8f, ((j % 4 == 0) ? 1.4f : 1f) * s));
				g.DrawClosedCurve(pen, array2, 0.5f, FillMode.Alternate);
			}
		}
	}

	private static void LowPoly(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		int num = 9;
		int num2 = 6;
		PointF[,] array = new PointF[num + 1, num2 + 1];
		for (int i = 0; i <= num; i++)
		{
			for (int j = 0; j <= num2; j++)
			{
				float num3 = ((i == 0 || i == num) ? 0f : ((float)(rnd.NextDouble() - 0.5) * r.Width / (float)num * 0.7f));
				float num4 = ((j == 0 || j == num2) ? 0f : ((float)(rnd.NextDouble() - 0.5) * r.Height / (float)num2 * 0.7f));
				ref PointF reference = ref array[i, j];
				reference = new PointF(r.X + r.Width * (float)i / (float)num + num3, r.Y + r.Height * (float)j / (float)num2 + num4);
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				for (int m = 0; m < 2; m++)
				{
					PointF[] points = ((m == 0) ? new PointF[3]
					{
						array[k, l],
						array[k + 1, l],
						array[k, l + 1]
					} : new PointF[3]
					{
						array[k + 1, l],
						array[k + 1, l + 1],
						array[k, l + 1]
					});
					float f = (float)(k + l) / (float)(num + num2) + (float)(rnd.NextDouble() - 0.5) * 0.15f;
					Color c = Mix(Mix(bg, ti, dark ? 0.35f : 0.3f), Mix(bg, ac, dark ? 0.35f : 0.25f), f);
					using SolidBrush brush = new SolidBrush(A(c, dark ? 120 : 110));
					g.FillPolygon(brush, points);
				}
			}
		}
	}

	private static void Wave(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		Color color = Mix(ac, Color.Black, dark ? 0.35f : 0.25f);
		Color color2 = Mix(ac, Color.White, 0.45f);
		Color color3 = (dark ? Color.FromArgb(230, 235, 240) : Color.FromArgb(250, 245, 232));
		using (Pen pen = new Pen(A(dark ? Color.White : Color.Black, 6), 1f))
		{
			for (float num = r.Y; num < r.Bottom; num += 3f * s + 1f)
			{
				g.DrawLine(pen, r.X, num + (float)rnd.NextDouble() * 2f, r.Right, num);
			}
		}
		PointF pointF = P(r, 0.58f, 0.78f);
		PointF pointF2 = P(r, 0.66f, 0.62f);
		PointF pointF3 = P(r, 0.74f, 0.78f);
		using (SolidBrush brush = new SolidBrush(A(color, 200)))
		{
			g.FillPolygon(brush, new PointF[3] { pointF, pointF2, pointF3 });
		}
		using (SolidBrush brush2 = new SolidBrush(color3))
		{
			g.FillPolygon(brush2, new PointF[6]
			{
				new PointF(pointF2.X - (pointF2.X - pointF.X) * 0.35f, pointF2.Y + (pointF.Y - pointF2.Y) * 0.35f),
				pointF2,
				new PointF(pointF2.X + (pointF3.X - pointF2.X) * 0.35f, pointF2.Y + (pointF3.Y - pointF2.Y) * 0.35f),
				P(r, 0.67f, 0.69f),
				P(r, 0.655f, 0.675f),
				P(r, 0.645f, 0.69f)
			});
		}
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddBezier(P(r, -0.02f, 1.02f), P(r, 0.02f, 0.62f), P(r, 0.08f, 0.32f), P(r, 0.3f, 0.14f));
			graphicsPath.AddBezier(P(r, 0.3f, 0.14f), P(r, 0.44f, 0.04f), P(r, 0.56f, 0.18f), P(r, 0.48f, 0.3f));
			graphicsPath.AddBezier(P(r, 0.48f, 0.3f), P(r, 0.42f, 0.26f), P(r, 0.36f, 0.3f), P(r, 0.34f, 0.4f));
			graphicsPath.AddBezier(P(r, 0.34f, 0.4f), P(r, 0.32f, 0.6f), P(r, 0.4f, 0.85f), P(r, 0.5f, 1.02f));
			graphicsPath.CloseFigure();
			using (LinearGradientBrush brush3 = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width * 0.6f, r.Height + 1f), ac, color, 60f))
			{
				g.FillPath(brush3, graphicsPath);
			}
			Region clip = g.Clip;
			g.SetClip(graphicsPath, CombineMode.Intersect);
			for (int i = 0; i < 7; i++)
			{
				float num2 = (float)i * 0.035f;
				using Pen pen2 = new Pen(A(color2, 120 - i * 10), (5f - (float)i * 0.4f) * s);
				g.DrawBezier(pen2, P(r, 0.03f + num2, 0.95f), P(r, 0.06f + num2, 0.62f), P(r, 0.12f + num2, 0.36f), P(r, 0.32f + num2 * 0.4f, 0.2f + num2 * 0.6f));
			}
			g.Clip = clip;
		}
		for (int j = 0; j < 26; j++)
		{
			float t = (float)j / 25f;
			PointF pt = Bez(P(r, 0.3f, 0.14f), P(r, 0.44f, 0.04f), P(r, 0.56f, 0.18f), P(r, 0.48f, 0.3f), t);
			float num3 = (float)(4 + rnd.Next(5)) * s;
			using (SolidBrush brush4 = new SolidBrush(color3))
			{
				g.FillEllipse(brush4, pt.X - num3, pt.Y - num3 * 0.8f, num3 * 2f, num3 * 1.6f);
			}
			using (SolidBrush brush5 = new SolidBrush(color2))
			{
				g.FillEllipse(brush5, pt.X - num3 * 0.5f, pt.Y + num3 * 0.2f, num3, num3 * 0.8f);
			}
			using Pen pen3 = new Pen(color3, 2.2f * s);
			LineCap startCap = (pen3.EndCap = LineCap.Round);
			pen3.StartCap = startCap;
			g.DrawBezier(pen3, pt, new PointF(pt.X + 6f * s, pt.Y + 4f * s), new PointF(pt.X + 10f * s, pt.Y + 12f * s), new PointF(pt.X + 5f * s, pt.Y + 16f * s));
		}
		for (int k = 0; k < 140; k++)
		{
			float x = r.X + r.Width * (0.38f + (float)rnd.NextDouble() * 0.35f);
			float y = r.Y + r.Height * (0.05f + (float)rnd.NextDouble() * 0.45f);
			float num4 = (0.8f + (float)rnd.NextDouble() * 2.2f) * s;
			using SolidBrush brush6 = new SolidBrush(A(color3, 140 + rnd.Next(110)));
			g.FillEllipse(brush6, x, y, num4 * 2f, num4 * 2f);
		}
		using (GraphicsPath graphicsPath2 = new GraphicsPath())
		{
			graphicsPath2.AddBezier(P(r, 0.45f, 1.02f), P(r, 0.55f, 0.8f), P(r, 0.75f, 0.7f), P(r, 1.02f, 0.78f));
			graphicsPath2.AddLine(P(r, 1.02f, 0.78f), P(r, 1.02f, 1.02f));
			graphicsPath2.CloseFigure();
			using SolidBrush brush7 = new SolidBrush(A(ac, 230));
			g.FillPath(brush7, graphicsPath2);
		}
		for (int l = 0; l < 18; l++)
		{
			PointF pointF4 = Bez(P(r, 0.45f, 1.02f), P(r, 0.55f, 0.8f), P(r, 0.75f, 0.7f), P(r, 1.02f, 0.78f), 0.15f + (float)l / 21f);
			float num5 = (float)(3 + rnd.Next(4)) * s;
			using SolidBrush brush8 = new SolidBrush(color3);
			g.FillEllipse(brush8, pointF4.X - num5, pointF4.Y - num5, num5 * 2f, num5 * 1.6f);
		}
	}

	private static PointF Bez(PointF a, PointF b, PointF c, PointF d, float t)
	{
		float num = 1f - t;
		return new PointF(num * num * num * a.X + 3f * num * num * t * b.X + 3f * num * t * t * c.X + t * t * t * d.X, num * num * num * a.Y + 3f * num * num * t * b.Y + 3f * num * t * t * c.Y + t * t * t * d.Y);
	}

	private static void Fuji(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, r.Height * 0.7f + 1f), A(ti, dark ? 120 : 90), A(ac, dark ? 110 : 80), 90f))
		{
			g.FillRectangle(brush, r.X, r.Y, r.Width, r.Height * 0.7f);
		}
		if (dark)
		{
			Stars(g, r, rnd, (int)(r.Width * r.Height / 5000f), 0.4f, s);
		}
		float num = r.Height * 0.16f;
		PointF pointF = P(r, 0.4f, 0.5f);
		Glow(g, pointF.X, pointF.Y, num * 3f, num * 3f, ac, 90);
		using (SolidBrush brush2 = new SolidBrush(A(Mix(ac, Color.White, 0.35f), 220)))
		{
			g.FillEllipse(brush2, pointF.X - num, pointF.Y - num, num * 2f, num * 2f);
		}
		Color a = Mix(bg, Color.Black, dark ? 0.3f : 0.15f);
		PointF[] points = new PointF[4]
		{
			P(r, 0.05f, 0.72f),
			P(r, 0.3f, 0.38f),
			P(r, 0.38f, 0.36f),
			P(r, 0.66f, 0.72f)
		};
		using (SolidBrush brush3 = new SolidBrush(A(Mix(a, ti, 0.25f), 235)))
		{
			g.FillPolygon(brush3, points);
		}
		using (SolidBrush brush4 = new SolidBrush(Color.FromArgb(235, 248, 248, 255)))
		{
			g.FillPolygon(brush4, new PointF[9]
			{
				P(r, 0.255f, 0.44f),
				P(r, 0.3f, 0.38f),
				P(r, 0.38f, 0.36f),
				P(r, 0.43f, 0.43f),
				P(r, 0.4f, 0.42f),
				P(r, 0.37f, 0.45f),
				P(r, 0.34f, 0.42f),
				P(r, 0.3f, 0.46f),
				P(r, 0.28f, 0.43f)
			});
		}
		using (LinearGradientBrush brush5 = new LinearGradientBrush(new RectangleF(r.X, r.Y + r.Height * 0.72f, r.Width, r.Height * 0.28f + 1f), A(Mix(ac, bg, 0.4f), 200), A(bg, 230), 90f))
		{
			g.FillRectangle(brush5, r.X, r.Y + r.Height * 0.72f, r.Width, r.Height * 0.28f);
		}
		for (int i = 0; i < 16; i++)
		{
			float num2 = r.Y + r.Height * (0.74f + (float)i * 0.016f);
			float num3 = num * (1.8f - (float)i * 0.08f);
			using Pen pen = new Pen(A(Mix(ac, Color.White, 0.4f), 150 - i * 8), 1.4f * s);
			g.DrawLine(pen, pointF.X - num3 / 2f + (float)rnd.NextDouble() * 6f * s, num2, pointF.X + num3 / 2f, num2);
		}
		Color c = Mix(ac, Color.Black, 0.35f);
		float num4 = r.X + r.Width * 0.8f;
		float num5 = r.Y + r.Height * 0.4f;
		float num6 = r.Width * 0.16f;
		float num7 = r.Height * 0.38f;
		using (SolidBrush brush6 = new SolidBrush(A(c, 245)))
		{
			g.FillRectangle(brush6, num4 - num6 * 0.38f, num5, num6 * 0.07f, num7);
			g.FillRectangle(brush6, num4 + num6 * 0.31f, num5, num6 * 0.07f, num7);
			g.FillRectangle(brush6, num4 - num6 * 0.48f, num5 + num7 * 0.12f, num6 * 0.96f, num7 * 0.045f);
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddBezier(num4 - num6 * 0.62f, num5 - num7 * 0.06f, num4 - num6 * 0.2f, num5 + num7 * 0.01f, num4 + num6 * 0.2f, num5 + num7 * 0.01f, num4 + num6 * 0.62f, num5 - num7 * 0.06f);
			graphicsPath.AddLine(num4 + num6 * 0.62f, num5 - num7 * 0.06f, num4 + num6 * 0.56f, num5 + num7 * 0.03f);
			graphicsPath.AddBezier(num4 + num6 * 0.56f, num5 + num7 * 0.03f, num4 + num6 * 0.2f, num5 + num7 * 0.07f, num4 - num6 * 0.2f, num5 + num7 * 0.07f, num4 - num6 * 0.56f, num5 + num7 * 0.03f);
			graphicsPath.CloseFigure();
			g.FillPath(brush6, graphicsPath);
		}
		for (int j = 0; j < 8; j++)
		{
			float num8 = r.X + r.Width * (0.45f + (float)rnd.NextDouble() * 0.3f);
			float num9 = r.Y + r.Height * (0.15f + (float)rnd.NextDouble() * 0.2f);
			float num10 = (float)(4 + rnd.Next(4)) * s;
			using Pen pen2 = new Pen(A(c, 170), 1.3f * s);
			g.DrawLines(pen2, new PointF[3]
			{
				new PointF(num8 - num10, num9 - num10 * 0.4f),
				new PointF(num8, num9),
				new PointF(num8 + num10, num9 - num10 * 0.4f)
			});
		}
	}

	private static void AnimeSky(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, r.Height + 1f), A(dark ? Mix(ti, Color.Black, 0.3f) : Mix(ti, ac, 0.25f), 200), A(bg, 30), 90f))
		{
			g.FillRectangle(brush, r);
		}
		Glow(g, r.X + r.Width * 0.82f, r.Y + r.Height * 0.12f, r.Width * 0.25f, r.Width * 0.25f, dark ? ac : Color.FromArgb(255, 250, 220), dark ? 80 : 150);
		Color c = (dark ? Mix(ac, Color.White, 0.6f) : Color.White);
		Color c2 = (dark ? Mix(ti, Color.Black, 0.2f) : Mix(ti, ac, 0.18f));
		for (int i = 0; i < 6; i++)
		{
			float num = r.X + r.Width * (0.05f + (float)rnd.NextDouble() * 0.9f);
			float num2 = r.Y + r.Height * (0.3f + (float)rnd.NextDouble() * 0.55f);
			float num3 = (float)(40 + rnd.Next(55)) * s;
			for (int j = 0; j < 9; j++)
			{
				float num4 = (float)(rnd.NextDouble() - 0.5) * num3 * 2.4f;
				float num5 = (0f - (float)rnd.NextDouble()) * num3 * 0.8f;
				float num6 = num3 * (0.45f + (float)rnd.NextDouble() * 0.45f);
				using (SolidBrush brush2 = new SolidBrush(A(c2, dark ? 150 : 200)))
				{
					g.FillEllipse(brush2, num + num4 - num6, num2 + num5 - num6 * 0.8f + num6 * 0.15f, num6 * 2f, num6 * 1.7f);
				}
				using SolidBrush brush3 = new SolidBrush(A(c, dark ? 120 : 245));
				g.FillEllipse(brush3, num + num4 - num6 * 0.95f, num2 + num5 - num6 * 0.85f, num6 * 1.9f, num6 * 1.5f);
			}
			using SolidBrush brush4 = new SolidBrush(A(c2, dark ? 120 : 160));
			g.FillRectangle(brush4, num - num3 * 1.6f, num2 + num3 * 0.15f, num3 * 3.2f, num3 * 0.12f);
		}
		for (int k = 0; k < 6; k++)
		{
			float num7 = r.X + r.Width * (0.2f + (float)rnd.NextDouble() * 0.5f);
			float num8 = r.Y + r.Height * (0.1f + (float)rnd.NextDouble() * 0.2f);
			float num9 = (float)(4 + rnd.Next(3)) * s;
			using Pen pen = new Pen(A(dark ? Color.White : Mix(ac, Color.Black, 0.4f), 170), 1.2f * s);
			g.DrawLines(pen, new PointF[3]
			{
				new PointF(num7 - num9, num8 - num9 * 0.5f),
				new PointF(num7, num8),
				new PointF(num7 + num9, num8 - num9 * 0.5f)
			});
		}
	}

	private static void Bamboo(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		for (int i = 0; i < 4; i++)
		{
			using SolidBrush brush = new SolidBrush(A(dark ? Mix(ac, Color.White, 0.3f) : Color.White, dark ? 14 : 40));
			float num = r.X + r.Width * (0.15f + (float)i * 0.22f);
			g.FillPolygon(brush, new PointF[4]
			{
				new PointF(num, r.Y),
				new PointF(num + r.Width * 0.06f, r.Y),
				new PointF(num + r.Width * 0.18f, r.Bottom),
				new PointF(num + r.Width * 0.08f, r.Bottom)
			});
		}
		for (int j = 0; j < 3; j++)
		{
			Color color = Mix(Mix(ti, ac, 0.4f), dark ? Color.Black : Color.White, dark ? (0.55f - (float)j * 0.18f) : (0.5f - (float)j * 0.15f));
			int num2 = 7 + j * 2;
			for (int k = 0; k < num2; k++)
			{
				float num3 = (float)(6 + j * 4 + rnd.Next(4)) * s;
				float num4 = r.X + (float)rnd.NextDouble() * r.Width;
				float num5 = (float)(rnd.NextDouble() - 0.5) * 20f * s;
				using (GraphicsPath graphicsPath = new GraphicsPath())
				{
					graphicsPath.AddPolygon(new PointF[4]
					{
						new PointF(num4 + num5, r.Y - 5f),
						new PointF(num4 + num5 + num3, r.Y - 5f),
						new PointF(num4 + num3, r.Bottom + 5f),
						new PointF(num4, r.Bottom + 5f)
					});
					using LinearGradientBrush brush2 = new LinearGradientBrush(new RectangleF(num4, r.Y, num3 + Math.Abs(num5) + 1f, r.Height), Mix(color, Color.White, 0.2f), color, 0f);
					g.FillPath(brush2, graphicsPath);
				}
				for (float num6 = r.Y + (float)rnd.NextDouble() * 60f * s; num6 < r.Bottom; num6 += (float)(50 + rnd.Next(40)) * s)
				{
					float num7 = (num6 - r.Y) / r.Height;
					float num8 = num4 + num5 * (1f - num7);
					using Pen pen = new Pen(Mix(color, Color.Black, 0.35f), 1.6f * s);
					g.DrawLine(pen, num8 - 1f, num6, num8 + num3 + 1f, num6);
				}
				if (!(rnd.NextDouble() < 0.6))
				{
					continue;
				}
				for (int l = 0; l < 5; l++)
				{
					float dy = r.Y + r.Height * (float)rnd.NextDouble() * 0.6f;
					float dx = num4 + num3 / 2f;
					GraphicsState gstate = g.Save();
					g.TranslateTransform(dx, dy);
					g.RotateTransform(-30 + rnd.Next(100) * ((rnd.Next(2) == 0) ? 1 : (-1)));
					using (SolidBrush brush3 = new SolidBrush(A(Mix(ac, color, 0.4f), 170)))
					{
						g.FillEllipse(brush3, 0f, -2.5f * s, (float)(22 + rnd.Next(12)) * s, 5f * s);
					}
					g.Restore(gstate);
				}
			}
		}
	}

	private static void Tokyo(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg)
	{
		Glow(g, r.X + r.Width * 0.5f, r.Y + r.Height * 0.55f, r.Width * 0.4f, r.Height * 0.35f, ac, 50);
		float num = r.X + r.Width * 0.5f;
		float num2 = r.Y + r.Height * 0.55f;
		Color[] array = new Color[5]
		{
			ac,
			Color.FromArgb(0, 230, 255),
			Color.FromArgb(255, 60, 170),
			Color.FromArgb(255, 200, 60),
			Color.FromArgb(140, 110, 255)
		};
		for (int i = 0; i < 2; i++)
		{
			float num3 = ((i == 0) ? r.X : r.Right);
			for (int j = 0; j < 6; j++)
			{
				float num4 = (float)j / 6f;
				float num5 = (float)(j + 1) / 6f;
				float num6 = num3 + (num - num3) * num4 * 0.85f;
				float num7 = num3 + (num - num3) * num5 * 0.85f;
				float num8 = r.Y + (num2 - r.Y) * num4 * 0.7f;
				float num9 = r.Y + (num2 - r.Y) * num5 * 0.7f;
				float num10 = r.Bottom - (r.Bottom - num2) * num4 * 0.9f;
				float y = r.Bottom - (r.Bottom - num2) * num5 * 0.9f;
				using (SolidBrush brush = new SolidBrush(A(Mix(bg, ti, 0.25f + (float)j * 0.04f), 235)))
				{
					g.FillPolygon(brush, new PointF[4]
					{
						new PointF(num6, num8 - 40f * s),
						new PointF(num7, num9 - 20f * s),
						new PointF(num7, y),
						new PointF(num6, num10)
					});
				}
				Color c = array[rnd.Next(array.Length)];
				float num11 = num6 + (num7 - num6) * 0.4f;
				float num12 = Math.Abs(num7 - num6) * 0.18f + 2f;
				float num13 = num8 + (num10 - num8) * 0.15f;
				float num14 = (num10 - num8) * 0.45f;
				Glow(g, num11 + num12 / 2f, num13 + num14 / 2f, num12 * 2.5f, num14 * 0.7f, c, 60);
				using (SolidBrush brush2 = new SolidBrush(A(c, 220)))
				{
					g.FillRectangle(brush2, num11, num13, num12, num14);
				}
				using (Pen pen = new Pen(A(Color.White, 200), Math.Max(1f, num12 * 0.12f)))
				{
					for (float num15 = num13 + num12 * 0.5f; num15 < num13 + num14 - num12 * 0.4f; num15 += num12 * 0.9f)
					{
						g.DrawLine(pen, num11 + num12 * 0.25f, num15, num11 + num12 * 0.75f, num15);
					}
				}
				for (int k = 0; k < 6; k++)
				{
					if (rnd.NextDouble() < 0.5)
					{
						using SolidBrush brush3 = new SolidBrush(A(array[rnd.Next(array.Length)], 90));
						g.FillRectangle(brush3, num6 + (num7 - num6) * (0.1f + (float)rnd.NextDouble() * 0.7f), num8 + (num10 - num8) * (0.65f + (float)rnd.NextDouble() * 0.25f), 4f * s, 3f * s);
					}
				}
			}
		}
		for (int l = 0; l < 40; l++)
		{
			float num16 = r.X + r.Width * (0.2f + (float)rnd.NextDouble() * 0.6f);
			float num17 = num2 + (r.Bottom - num2) * (0.2f + (float)rnd.NextDouble() * 0.8f);
			using Pen pen2 = new Pen(A(array[rnd.Next(array.Length)], 60), 2f * s);
			g.DrawLine(pen2, num16, num17, num16, num17 + (float)(10 + rnd.Next(30)) * s);
		}
		using Pen pen3 = new Pen(A(Color.White, 25), 1f);
		for (int m = 0; m < 120; m++)
		{
			float num18 = r.X + (float)rnd.NextDouble() * r.Width;
			float num19 = r.Y + (float)rnd.NextDouble() * r.Height;
			g.DrawLine(pen3, num18, num19, num18 - 3f * s, num19 + 14f * s);
		}
	}

	private static void Koi(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg)
	{
		Glow(g, r.X + r.Width * 0.6f, r.Y + r.Height * 0.4f, r.Width * 0.5f, r.Height * 0.4f, ti, 70);
		for (int i = 0; i < 10; i++)
		{
			float num = r.X + (float)rnd.NextDouble() * r.Width;
			float num2 = r.Y + (float)rnd.NextDouble() * r.Height;
			for (int j = 1; j <= 3; j++)
			{
				using Pen pen = new Pen(A(Color.White, 40 - j * 10), 1.2f * s);
				g.DrawEllipse(pen, num - (float)(j * 14) * s, num2 - (float)(j * 6) * s, (float)(j * 28) * s, (float)(j * 12) * s);
			}
		}
		for (int k = 0; k < 6; k++)
		{
			float num3 = r.X + (float)rnd.NextDouble() * r.Width;
			float num4 = r.Y + (float)rnd.NextDouble() * r.Height;
			float num5 = (float)(18 + rnd.Next(20)) * s;
			using (SolidBrush brush = new SolidBrush(A(Color.FromArgb(60, 150, 80), 190)))
			{
				g.FillPie(brush, num3 - num5, num4 - num5 * 0.8f, num5 * 2f, num5 * 1.6f, 20 + rnd.Next(40), 310f);
			}
			using Pen pen2 = new Pen(A(Color.FromArgb(30, 90, 50), 160), 1f);
			g.DrawEllipse(pen2, num3 - num5, num4 - num5 * 0.8f, num5 * 2f, num5 * 1.6f);
		}
		for (int l = 0; l < 6; l++)
		{
			float dx = r.X + r.Width * (0.1f + (float)rnd.NextDouble() * 0.8f);
			float dy = r.Y + r.Height * (0.15f + (float)rnd.NextDouble() * 0.7f);
			float num6 = (float)(14 + rnd.Next(10)) * s;
			GraphicsState gstate = g.Save();
			g.TranslateTransform(dx, dy);
			g.RotateTransform(rnd.Next(360));
			Color color = ((l % 3 == 0) ? Color.FromArgb(245, 245, 240) : Mix(ac, Color.FromArgb(255, 120, 40), 0.5f));
			using (SolidBrush brush2 = new SolidBrush(A(Color.Black, 40)))
			{
				g.FillEllipse(brush2, 0f - num6 + 3f * s, (0f - num6) * 0.35f + 4f * s, num6 * 2f, num6 * 0.7f);
			}
			using (SolidBrush brush3 = new SolidBrush(color))
			{
				g.FillEllipse(brush3, 0f - num6, (0f - num6) * 0.35f, num6 * 2f, num6 * 0.7f);
			}
			using (SolidBrush brush4 = new SolidBrush(A(color, 200)))
			{
				g.FillPolygon(brush4, new PointF[4]
				{
					new PointF((0f - num6) * 0.9f, 0f),
					new PointF((0f - num6) * 1.6f, (0f - num6) * 0.45f),
					new PointF((0f - num6) * 1.4f, 0f),
					new PointF((0f - num6) * 1.6f, num6 * 0.45f)
				});
			}
			using (SolidBrush brush5 = new SolidBrush(A(Color.FromArgb(220, 60, 30), 220)))
			{
				g.FillEllipse(brush5, (0f - num6) * 0.2f, (0f - num6) * 0.22f, num6 * 0.6f, num6 * 0.3f);
				g.FillEllipse(brush5, num6 * 0.4f, (0f - num6) * 0.1f, num6 * 0.35f, num6 * 0.25f);
			}
			g.Restore(gstate);
		}
		for (int m = 0; m < 14; m++)
		{
			float x = r.X + (float)rnd.NextDouble() * r.Width;
			float y = r.Y + (float)rnd.NextDouble() * r.Height;
			float num7 = (float)(3 + rnd.Next(3)) * s;
			using SolidBrush brush6 = new SolidBrush(A(Color.FromArgb(255, 190, 210), 170));
			g.FillEllipse(brush6, x, y, num7 * 2f, num7 * 1.3f);
		}
	}

	private static void Dragon(Graphics g, float cx, float cy, float sz, Color c, float flip)
	{
		GraphicsState gstate = g.Save();
		g.TranslateTransform(cx, cy);
		g.ScaleTransform(flip * sz / 100f, sz / 100f);
		using (SolidBrush brush = new SolidBrush(c))
		{
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddBezier(-40, 8, -10, 0, 20, -2, 45, -12);
			graphicsPath.AddLine(45, -12, 58, -16);
			graphicsPath.AddLine(58, -16, 64, -12);
			graphicsPath.AddLine(64, -12, 56, -8);
			graphicsPath.AddBezier(56, -8, 30, 4, 0, 14, -40, 14);
			graphicsPath.CloseFigure();
			g.FillPath(brush, graphicsPath);
			using (Pen pen = new Pen(c, 5f))
			{
				pen.EndCap = LineCap.Round;
				g.DrawBezier(pen, -38f, 11f, -70f, 14f, -90f, 30f, -120f, 18f);
			}
			g.FillPolygon(brush, new PointF[3]
			{
				new PointF(-120f, 18f),
				new PointF(-130f, 10f),
				new PointF(-127f, 24f)
			});
			PointF pointF = new PointF(0f, 2f);
			PointF[] array = new PointF[3]
			{
				new PointF(-30f, -70f),
				new PointF(5f, -80f),
				new PointF(35f, -62f)
			};
			g.FillPolygon(brush, new PointF[7]
			{
				pointF,
				array[0],
				new PointF(-18f, -42f),
				array[1],
				new PointF(14f, -40f),
				array[2],
				new PointF(18f, -6f)
			});
			using (Pen pen2 = new Pen(c, 3f))
			{
				PointF[] array2 = array;
				foreach (PointF pt in array2)
				{
					g.DrawLine(pen2, pointF, pt);
				}
			}
			using SolidBrush brush2 = new SolidBrush(Color.FromArgb(c.A * 3 / 5, c));
			g.FillPolygon(brush2, new PointF[4]
			{
				new PointF(10f, 4f),
				new PointF(30f, -48f),
				new PointF(48f, -40f),
				new PointF(30f, -4f)
			});
		}
		g.Restore(gstate);
	}

	private static void DragonSky(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, r.Height + 1f), A(ti, dark ? 150 : 120), A(Mix(ac, bg, 0.5f), dark ? 120 : 90), 90f))
		{
			g.FillRectangle(brush, r);
		}
		if (dark)
		{
			Stars(g, r, rnd, (int)(r.Width * r.Height / 3500f), 0.6f, s);
		}
		float num = r.Height * 0.14f;
		PointF pointF = P(r, 0.72f, 0.26f);
		Glow(g, pointF.X, pointF.Y, num * 3f, num * 3f, dark ? Color.FromArgb(230, 235, 255) : ac, 70);
		using (SolidBrush brush2 = new SolidBrush(A(dark ? Color.FromArgb(235, 238, 250) : Mix(ac, Color.White, 0.5f), 220)))
		{
			g.FillEllipse(brush2, pointF.X - num, pointF.Y - num, num * 2f, num * 2f);
		}
		Color color = (dark ? Mix(bg, Color.Black, 0.4f) : Mix(ti, Color.Black, 0.55f));
		Dragon(g, pointF.X - num * 0.2f, pointF.Y + num * 0.1f, num * 1.6f, A(color, 245), -1f);
		for (int i = 0; i < 3; i++)
		{
			Dragon(g, r.X + r.Width * (0.15f + (float)i * 0.17f), r.Y + r.Height * (0.18f + (float)rnd.NextDouble() * 0.12f), (float)(14 + rnd.Next(10)) * s, A(color, 150), (i % 2 == 0) ? 1 : (-1));
		}
		for (int j = 0; j < 6; j++)
		{
			float num2 = r.X + r.Width * (0.05f + (float)j * 0.17f + (float)rnd.NextDouble() * 0.05f);
			float num3 = r.Width * (0.05f + (float)rnd.NextDouble() * 0.05f);
			float num4 = r.Height * (0.25f + (float)rnd.NextDouble() * 0.3f);
			using SolidBrush brush3 = new SolidBrush(A(Mix(color, ti, 0.15f * (float)(j % 3)), 235));
			g.FillPolygon(brush3, new PointF[6]
			{
				new PointF(num2, r.Bottom),
				new PointF(num2 + num3 * 0.1f, r.Bottom - num4 * 0.7f),
				new PointF(num2 + num3 * 0.35f, r.Bottom - num4),
				new PointF(num2 + num3 * 0.7f, r.Bottom - num4 * 0.92f),
				new PointF(num2 + num3, r.Bottom - num4 * 0.5f),
				new PointF(num2 + num3 * 1.1f, r.Bottom)
			});
		}
		using LinearGradientBrush brush4 = new LinearGradientBrush(new RectangleF(r.X, r.Y + r.Height * 0.86f, r.Width, r.Height * 0.14f + 1f), A(Mix(ac, bg, 0.5f), 200), A(bg, 240), 90f);
		g.FillRectangle(brush4, r.X, r.Y + r.Height * 0.86f, r.Width, r.Height * 0.14f);
	}

	private static void Scales(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg)
	{
		float num = 34f * s;
		float num2 = 26f * s;
		int num3 = 0;
		float num4 = r.Y - num2;
		while (num4 < r.Bottom + num2)
		{
			for (float num5 = r.X - num + (float)(num3 % 2) * num / 2f; num5 < r.Right + num; num5 += num)
			{
				float num6 = (num4 - r.Y) / Math.Max(1f, r.Height);
				Color a = Mix(Mix(ti, ac, 0.35f + 0.3f * (float)Math.Sin(num5 * 0.01f + num4 * 0.013f)), bg, 0.35f + 0.3f * num6);
				using GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddArc(num5, num4, num, num2 * 2f, 0f, 180f);
				graphicsPath.CloseFigure();
				using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(num5, num4 + num2 * 0.5f, num, num2 * 1.6f), Mix(a, Color.White, 0.18f), Mix(a, Color.Black, 0.35f), 90f))
				{
					g.FillPath(brush, graphicsPath);
				}
				using Pen pen = new Pen(A(Mix(ac, Color.White, 0.4f), 70), 1.1f * s);
				g.DrawArc(pen, num5 + num * 0.1f, num4 + num2 * 0.3f, num * 0.8f, num2 * 1.5f, 200f, 140f);
			}
			num4 += num2 * 0.6f;
			num3++;
		}
		for (int i = 0; i < 6; i++)
		{
			Glow(g, r.X + (float)rnd.NextDouble() * r.Width, r.Y + (float)rnd.NextDouble() * r.Height, 40f * s, 40f * s, Color.White, 40);
		}
	}

	private static void Eye(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg)
	{
		Scales(g, r, s, rnd, Mix(ac, bg, 0.6f), Mix(ti, bg, 0.3f), bg);
		using (SolidBrush brush = new SolidBrush(A(bg, 120)))
		{
			g.FillRectangle(brush, r);
		}
		PointF centerPoint = P(r, 0.7f, 0.48f);
		float num = r.Width * 0.34f;
		float num2 = r.Height * 0.26f;
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddBezier(centerPoint.X - num / 2f, centerPoint.Y, centerPoint.X - num * 0.2f, centerPoint.Y - num2 * 0.75f, centerPoint.X + num * 0.2f, centerPoint.Y - num2 * 0.75f, centerPoint.X + num / 2f, centerPoint.Y);
		graphicsPath.AddBezier(centerPoint.X + num / 2f, centerPoint.Y, centerPoint.X + num * 0.2f, centerPoint.Y + num2 * 0.75f, centerPoint.X - num * 0.2f, centerPoint.Y + num2 * 0.75f, centerPoint.X - num / 2f, centerPoint.Y);
		graphicsPath.CloseFigure();
		Glow(g, centerPoint.X, centerPoint.Y, num * 0.8f, num2 * 1.2f, ac, 90);
		using (PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath))
		{
			pathGradientBrush.CenterPoint = centerPoint;
			pathGradientBrush.CenterColor = Mix(ac, Color.FromArgb(255, 240, 160), 0.5f);
			pathGradientBrush.SurroundColors = new Color[1] { Mix(ac, Color.Black, 0.4f) };
			g.FillPath(pathGradientBrush, graphicsPath);
		}
		Region clip = g.Clip;
		g.SetClip(graphicsPath, CombineMode.Intersect);
		for (int i = 0; i < 60; i++)
		{
			double num3 = (double)i * Math.PI * 2.0 / 60.0;
			using Pen pen = new Pen(A(Mix(ac, Color.Black, 0.3f), 90), 1.2f * s);
			g.DrawLine(pen, centerPoint.X + (float)Math.Cos(num3) * num2 * 0.12f, centerPoint.Y + (float)Math.Sin(num3) * num2 * 0.12f, centerPoint.X + (float)Math.Cos(num3) * num * 0.5f, centerPoint.Y + (float)Math.Sin(num3) * num2 * 0.6f);
		}
		using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(245, 8, 8, 10)))
		{
			g.FillEllipse(brush2, centerPoint.X - num * 0.045f, centerPoint.Y - num2 * 0.48f, num * 0.09f, num2 * 0.96f);
		}
		using (SolidBrush brush3 = new SolidBrush(A(Color.White, 170)))
		{
			g.FillEllipse(brush3, centerPoint.X - num * 0.2f, centerPoint.Y - num2 * 0.3f, num * 0.08f, num2 * 0.12f);
		}
		g.Clip = clip;
		using Pen pen2 = new Pen(A(Color.Black, 200), 4f * s);
		g.DrawPath(pen2, graphicsPath);
	}

	private static void FireSky(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg)
	{
		Glow(g, r.X + r.Width * 0.5f, r.Bottom, r.Width * 0.7f, r.Height * 0.6f, ac, 110);
		Glow(g, r.X + r.Width * 0.2f, r.Bottom, r.Width * 0.3f, r.Height * 0.4f, Color.FromArgb(255, 200, 60), 80);
		for (int i = 0; i < 22; i++)
		{
			float num = r.X + (float)rnd.NextDouble() * r.Width;
			float num2 = r.Height * (0.15f + (float)rnd.NextDouble() * 0.35f);
			float num3 = (float)(20 + rnd.Next(30)) * s;
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddBezier(num - num3 / 2f, r.Bottom, num - num3 / 2f, r.Bottom - num2 * 0.5f, num + num3 * 0.3f, r.Bottom - num2 * 0.6f, num + (float)(rnd.NextDouble() - 0.5) * num3, r.Bottom - num2);
			graphicsPath.AddBezier(num + (float)(rnd.NextDouble() - 0.5) * num3, r.Bottom - num2, num + num3 * 0.1f, r.Bottom - num2 * 0.5f, num + num3 / 2f, r.Bottom - num2 * 0.4f, num + num3 / 2f, r.Bottom);
			graphicsPath.CloseFigure();
			using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(num - num3, r.Bottom - num2 - 1f, num3 * 2f, num2 + 2f), A(Color.FromArgb(255, 230, 120), 0), A(ac, 150), 90f);
			g.FillPath(brush, graphicsPath);
		}
		for (int j = 0; j < 80; j++)
		{
			float x = r.X + (float)rnd.NextDouble() * r.Width;
			float y = r.Y + (float)rnd.NextDouble() * r.Height;
			float num4 = (0.8f + (float)rnd.NextDouble() * 2f) * s;
			using SolidBrush brush2 = new SolidBrush(Color.FromArgb(80 + rnd.Next(150), 255, 150 + rnd.Next(90), 50));
			g.FillEllipse(brush2, x, y, num4 * 2f, num4 * 2f);
		}
		Color c = Mix(bg, Color.Black, 0.5f);
		PointF pointF = P(r, 0.3f, 0.28f);
		Dragon(g, pointF.X, pointF.Y, r.Height * 0.22f, A(c, 240), 1f);
		PointF pointF2 = new PointF(pointF.X + r.Height * 0.22f * 0.62f, pointF.Y - r.Height * 0.22f * 0.14f);
		using GraphicsPath graphicsPath2 = new GraphicsPath();
		graphicsPath2.AddPolygon(new PointF[3]
		{
			pointF2,
			new PointF(pointF2.X + r.Width * 0.35f, pointF2.Y - r.Height * 0.08f),
			new PointF(pointF2.X + r.Width * 0.38f, pointF2.Y + r.Height * 0.12f)
		});
		using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath2);
		pathGradientBrush.CenterPoint = new PointF(pointF2.X + r.Width * 0.12f, pointF2.Y + r.Height * 0.01f);
		pathGradientBrush.CenterColor = Color.FromArgb(220, 255, 230, 140);
		pathGradientBrush.SurroundColors = new Color[3]
		{
			A(ac, 0),
			A(ac, 0),
			A(ac, 0)
		};
		g.FillPath(pathGradientBrush, graphicsPath2);
	}

	private static void Fjord(Graphics g, RectangleF r, float s, Random rnd, Color ac, Color ti, Color bg, bool dark)
	{
		if (dark)
		{
			Stars(g, r, rnd, (int)(r.Width * r.Height / 4000f), 0.4f, s);
			for (float num = r.X; num < r.Right; num += 3f * s)
			{
				float num2 = (num - r.X) / r.Width;
				float num3 = r.Y + r.Height * (0.18f + 0.06f * (float)Math.Sin(num2 * 7f));
				float num4 = r.Height * (0.12f + 0.05f * (float)Math.Sin(num2 * 11f + 1f));
				using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(num, num3 - num4, 4f, num4 + 1f), A(ac, 0), A(ac, 40), 90f);
				g.FillRectangle(brush, num, num3 - num4, 3f * s + 0.5f, num4);
			}
		}
		Color a = (dark ? Mix(bg, ti, 0.3f) : Mix(ti, Color.Black, 0.25f));
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				List<PointF> list = new List<PointF>();
				float num5 = ((i == 0) ? r.X : r.Right);
				float num6 = ((i == 0) ? (r.X + r.Width * (0.38f + (float)j * 0.08f)) : (r.Right - r.Width * (0.38f + (float)j * 0.08f)));
				list.Add(new PointF(num5, r.Bottom));
				for (int k = 0; k <= 8; k++)
				{
					float num7 = (float)k / 8f;
					list.Add(new PointF(num5 + (num6 - num5) * num7, r.Y + r.Height * (0.25f + (float)j * 0.1f + num7 * num7 * 0.45f) + (float)(rnd.NextDouble() - 0.5) * 18f * s));
				}
				list.Add(new PointF(num6, r.Y + r.Height * 0.78f));
				list.Add(new PointF(num6, r.Bottom));
				using (SolidBrush brush2 = new SolidBrush(A(Mix(a, bg, (float)j * 0.25f), 240 - j * 30)))
				{
					g.FillPolygon(brush2, list.ToArray());
				}
				using Pen pen = new Pen(A(Color.White, dark ? 70 : 140), 2f * s);
				g.DrawLines(pen, list.GetRange(1, 5).ToArray());
			}
		}
		using (LinearGradientBrush brush3 = new LinearGradientBrush(new RectangleF(r.X, r.Y + r.Height * 0.75f, r.Width, r.Height * 0.25f + 1f), A(Mix(ac, bg, 0.55f), 210), A(bg, 240), 90f))
		{
			g.FillRectangle(brush3, r.X, r.Y + r.Height * 0.75f, r.Width, r.Height * 0.25f);
		}
		for (int l = 0; l < 3; l++)
		{
			float num8 = r.X + r.Width * (0.3f + (float)l * 0.17f);
			float num9 = r.Y + r.Height * (0.8f + (float)l * 0.04f);
			float num10 = (float)(60 - l * 10) * s;
			Color c = Mix(bg, Color.Black, 0.5f);
			using SolidBrush brush4 = new SolidBrush(A(c, 240));
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddBezier(num8 - num10 / 2f, num9 - num10 * 0.12f, num8 - num10 * 0.3f, num9 + num10 * 0.12f, num8 + num10 * 0.3f, num9 + num10 * 0.12f, num8 + num10 / 2f, num9 - num10 * 0.12f);
			graphicsPath.AddLine(num8 + num10 / 2f, num9 - num10 * 0.12f, num8 - num10 / 2f, num9 - num10 * 0.12f);
			g.FillPath(brush4, graphicsPath);
			using (Pen pen2 = new Pen(A(c, 240), 2.4f * s))
			{
				g.DrawBezier(pen2, num8 + num10 / 2f, num9 - num10 * 0.12f, num8 + num10 * 0.56f, num9 - num10 * 0.25f, num8 + num10 * 0.62f, num9 - num10 * 0.3f, num8 + num10 * 0.56f, num9 - num10 * 0.34f);
				g.DrawLine(pen2, num8, num9 - num10 * 0.12f, num8, num9 - num10 * 0.65f);
			}
			RectangleF rect = new RectangleF(num8 - num10 * 0.25f, num9 - num10 * 0.6f, num10 * 0.5f, num10 * 0.42f);
			using (SolidBrush brush5 = new SolidBrush(A(Mix(ac, Color.White, 0.3f), 230)))
			{
				g.FillRectangle(brush5, rect);
			}
			using SolidBrush brush6 = new SolidBrush(A(Mix(ac, Color.Black, 0.3f), 230));
			for (int m = 0; m < 3; m++)
			{
				g.FillRectangle(brush6, rect.X + rect.Width * (0.15f + (float)m * 0.3f), rect.Y, rect.Width * 0.12f, rect.Height);
			}
		}
	}
}
