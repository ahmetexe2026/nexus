using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Nexus;

internal static class ThemeArt
{
	private static Color A(Color c, int a)
	{
		return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c.R, c.G, c.B);
	}

	private static Color Mix(Color a, Color b, float f)
	{
		return Color.FromArgb((int)((float)(int)a.R + (float)(b.R - a.R) * f), (int)((float)(int)a.G + (float)(b.G - a.G) * f), (int)((float)(int)a.B + (float)(b.B - a.B) * f));
	}

	public static Bitmap Render(int w, int h, Color bg, T.Def d)
	{
		if (d.Img != null)
		{
			return CharArt.Render(w, h, bg, d);
		}
		w = Math.Max(1, w);
		h = Math.Max(1, h);
		Bitmap bitmap = new Bitmap(w, h);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, w, h + 1), Mix(bg, d.Accent, d.Dark ? 0.1f : 0.06f), bg, 90f))
		{
			graphics.FillRectangle(brush, 0, 0, w, h);
		}
		int num = Math.Max(1, w / 2);
		int num2 = Math.Max(1, h / 2);
		using (Bitmap image = new Bitmap(num, num2))
		{
			using (Graphics graphics2 = Graphics.FromImage(image))
			{
				graphics2.SmoothingMode = SmoothingMode.AntiAlias;
				graphics2.Clear(Color.Transparent);
				Draw(graphics2, new RectangleF(0f, 0f, num, num2), d, bg);
			}
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
			graphics.DrawImage(image, new Rectangle(0, 0, w, h), 0, 0, num, num2, GraphicsUnit.Pixel);
		}
		using (Bitmap image2 = new Bitmap(w, h))
		{
			using (Graphics graphics3 = Graphics.FromImage(image2))
			{
				graphics3.SmoothingMode = SmoothingMode.AntiAlias;
				Draw(graphics3, new RectangleF(0f, 0f, w, h), d, bg);
			}
			using ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.SetColorMatrix(new ColorMatrix
			{
				Matrix33 = 0.35f
			});
			graphics.DrawImage(image2, new Rectangle(0, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel, imageAttributes);
		}
		using (LinearGradientBrush brush2 = new LinearGradientBrush(new Rectangle(0, h / 2, w, h / 2 + 1), Color.FromArgb(0, bg), Color.FromArgb(d.Dark ? 120 : 90, Mix(bg, d.Tint, 0.15f)), 90f))
		{
			graphics.FillRectangle(brush2, 0, h / 2, w, h - h / 2);
		}
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse((float)(-w) * 0.2f, (float)(-h) * 0.25f, (float)w * 1.4f, (float)h * 1.5f);
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = Color.FromArgb(0, 0, 0, 0);
			pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(d.Dark ? 110 : 40, d.Dark ? Color.Black : bg) };
			pathGradientBrush.FocusScales = new PointF(0.6f, 0.6f);
			graphics.FillPath(pathGradientBrush, graphicsPath);
		}
		Random random = new Random(d.Art * 31 + 7);
		int num3 = w * h / 90;
		using SolidBrush solidBrush = new SolidBrush(Color.FromArgb(d.Dark ? 9 : 7, 255, 255, 255));
		using SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(d.Dark ? 12 : 6, 0, 0, 0));
		for (int i = 0; i < num3; i++)
		{
			graphics.FillRectangle((random.Next(2) == 0) ? solidBrush : solidBrush2, random.Next(w), random.Next(h), 1, 1);
		}
		return bitmap;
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

	public static void Draw(Graphics g, RectangleF r, T.Def d, Color bg)
	{
		if (d.Art <= 0)
		{
			return;
		}
		if (d.Img != null)
		{
			CharArt.Draw(g, r, d, bg);
			return;
		}
		GraphicsState gstate = g.Save();
		if (((d.Seed >> 3) & 1) == 1 && d.Art != 11)
		{
			g.TranslateTransform(2f * r.X + r.Width, 0f);
			g.ScaleTransform(-1f, 1f);
		}
		try
		{
			DrawCore(g, r, d, bg);
		}
		finally
		{
			g.Restore(gstate);
		}
	}

	private static void DrawCore(Graphics g, RectangleF r, T.Def d, Color bg)
	{
		if (d.Art <= 0)
		{
			return;
		}
		float num = Math.Max(0.15f, r.Width / 880f);
		Random random = new Random(d.Seed);
		Color accent = d.Accent;
		Color tint = d.Tint;
		switch (d.Art)
		{
		case 1:
		{
			float num23 = r.Y + r.Height * 0.7f;
			using (LinearGradientBrush brush9 = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, num23 - r.Y + 1f), A(accent, 0), A(accent, 40), 90f))
			{
				g.FillRectangle(brush9, r.X, r.Y, r.Width, num23 - r.Y);
			}
			for (int num24 = 0; num24 < 70; num24++)
			{
				float x3 = r.X + (float)random.NextDouble() * r.Width;
				float y3 = r.Y + (float)random.NextDouble() * (num23 - r.Y) * 0.8f;
				float num25 = (0.6f + (float)random.NextDouble() * 1.4f) * num;
				using SolidBrush brush10 = new SolidBrush(A(Color.White, 40 + random.Next(90)));
				g.FillEllipse(brush10, x3, y3, num25 * 2f, num25 * 2f);
			}
			float num26 = Math.Min(r.Width, r.Height) * 0.17f;
			float num27 = r.X + r.Width * 0.78f;
			float num28 = num23 - num26 * 0.35f;
			Glow(g, num27, num28, num26 * 2.2f, num26 * 2.2f, accent, 60);
			Region clip = g.Clip;
			g.SetClip(new RectangleF(r.X, r.Y, r.Width, num23 - r.Y), CombineMode.Intersect);
			using (LinearGradientBrush brush11 = new LinearGradientBrush(new RectangleF(num27 - num26, num28 - num26, num26 * 2f, num26 * 2f + 1f), Color.FromArgb(150, 255, 210, 70), A(accent, 150), 90f))
			{
				g.FillEllipse(brush11, num27 - num26, num28 - num26, num26 * 2f, num26 * 2f);
			}
			for (int num29 = 0; num29 < 6; num29++)
			{
				float y4 = num28 + num26 * (0.05f + (float)num29 * 0.16f);
				float height = Math.Max(1f, num26 * (0.03f + (float)num29 * 0.018f));
				using SolidBrush brush12 = new SolidBrush(bg);
				g.FillRectangle(brush12, num27 - num26, y4, num26 * 2f, height);
			}
			g.Clip = clip;
			using Pen pen2 = new Pen(A(accent, 70), Math.Max(1f, 1.3f * num));
			g.DrawLine(pen2, r.X, num23, r.Right, num23);
			for (int num30 = 1; num30 <= 9; num30++)
			{
				float num31 = (float)num30 / 9f;
				float num32 = num23 + (r.Bottom - num23) * num31 * num31;
				g.DrawLine(pen2, r.X, num32, r.Right, num32);
			}
			float num33 = r.X + r.Width * 0.5f;
			for (int num34 = -14; num34 <= 14; num34++)
			{
				g.DrawLine(pen2, num33 + (float)num34 * r.Width * 0.012f, num23, num33 + (float)num34 * r.Width * 0.11f, r.Bottom);
			}
			break;
		}
		case 2:
		{
			Glow(g, r.X + r.Width * 0.75f, r.Y + r.Height * 0.25f, r.Width * 0.38f, r.Height * 0.3f, accent, 55);
			Glow(g, r.X + r.Width * 0.62f, r.Y + r.Height * 0.38f, r.Width * 0.3f, r.Height * 0.18f, Color.FromArgb(90, 140, 255), 45);
			Glow(g, r.X + r.Width * 0.15f, r.Y + r.Height * 0.85f, r.Width * 0.3f, r.Height * 0.22f, tint, 50);
			int num5 = (int)(r.Width * r.Height / 1800f);
			for (int l = 0; l < num5; l++)
			{
				float x = r.X + (float)random.NextDouble() * r.Width;
				float y = r.Y + (float)random.NextDouble() * r.Height;
				float num6 = (0.4f + (float)(random.NextDouble() * random.NextDouble()) * 1.8f) * num;
				using SolidBrush brush4 = new SolidBrush(A(Color.White, 30 + random.Next(140)));
				g.FillEllipse(brush4, x, y, num6 * 2f, num6 * 2f);
			}
			for (int m = 0; m < 7; m++)
			{
				float num7 = r.X + (float)random.NextDouble() * r.Width;
				float num8 = r.Y + (float)random.NextDouble() * r.Height;
				float num9 = (float)(5 + random.Next(6)) * num;
				using (Pen pen = new Pen(A(Color.White, 120), Math.Max(0.6f, num)))
				{
					g.DrawLine(pen, num7 - num9, num8, num7 + num9, num8);
					g.DrawLine(pen, num7, num8 - num9, num7, num8 + num9);
				}
				Glow(g, num7, num8, num9 * 0.8f, num9 * 0.8f, Color.White, 120);
			}
			break;
		}
		case 3:
		{
			float num41 = Math.Min(r.Width, r.Height) * 0.1f;
			float num42 = r.X + r.Width * 0.8f;
			float num43 = r.Y + r.Height * 0.2f;
			Glow(g, num42, num43, num41 * 3f, num41 * 3f, Color.FromArgb(255, 200, 220), 45);
			using (SolidBrush brush14 = new SolidBrush(Color.FromArgb(70, 255, 236, 242)))
			{
				g.FillEllipse(brush14, num42 - num41, num43 - num41, num41 * 2f, num41 * 2f);
			}
			PointF[] array2 = new PointF[4]
			{
				new PointF(r.Right, r.Y + r.Height * 0.05f),
				new PointF(r.X + r.Width * 0.82f, r.Y + r.Height * 0.1f),
				new PointF(r.X + r.Width * 0.66f, r.Y + r.Height * 0.08f),
				new PointF(r.X + r.Width * 0.55f, r.Y + r.Height * 0.16f)
			};
			using (Pen pen5 = new Pen(Color.FromArgb(150, 50, 25, 40), Math.Max(1f, 5f * num)))
			{
				LineCap startCap = (pen5.EndCap = LineCap.Round);
				pen5.StartCap = startCap;
				g.DrawCurve(pen5, array2);
			}
			using (Pen pen6 = new Pen(Color.FromArgb(150, 50, 25, 40), Math.Max(1f, 2.5f * num)))
			{
				g.DrawCurve(pen6, new PointF[3]
				{
					array2[1],
					new PointF(r.X + r.Width * 0.78f, r.Y + r.Height * 0.24f),
					new PointF(r.X + r.Width * 0.72f, r.Y + r.Height * 0.3f)
				});
				g.DrawCurve(pen6, new PointF[3]
				{
					array2[2],
					new PointF(r.X + r.Width * 0.62f, r.Y + r.Height * 0.02f),
					new PointF(r.X + r.Width * 0.57f, r.Y)
				});
			}
			PointF[] array3 = new PointF[5]
			{
				array2[1],
				array2[2],
				array2[3],
				new PointF(r.X + r.Width * 0.72f, r.Y + r.Height * 0.3f),
				new PointF(r.X + r.Width * 0.6f, r.Y + r.Height * 0.03f)
			};
			for (int num44 = 0; num44 < array3.Length; num44++)
			{
				PointF pointF = array3[num44];
				for (int num45 = 0; num45 < 9; num45++)
				{
					float num46 = pointF.X + (float)(random.NextDouble() - 0.5) * 50f * num;
					float num47 = pointF.Y + (float)(random.NextDouble() - 0.5) * 36f * num;
					float num48 = (float)(3 + random.Next(4)) * num;
					using SolidBrush brush15 = new SolidBrush(A(accent, 110 + random.Next(90)));
					g.FillEllipse(brush15, num46 - num48, num47 - num48, num48 * 2f, num48 * 2f);
				}
			}
			for (int num49 = 0; num49 < 46; num49++)
			{
				float dx = r.X + (float)random.NextDouble() * r.Width;
				float dy = r.Y + (float)random.NextDouble() * r.Height;
				float num50 = (float)(3 + random.Next(4)) * num;
				GraphicsState gstate = g.Save();
				g.TranslateTransform(dx, dy);
				g.RotateTransform(random.Next(360));
				using (SolidBrush brush16 = new SolidBrush(A(accent, 45 + random.Next(80))))
				{
					g.FillEllipse(brush16, 0f - num50, (0f - num50) * 0.55f, num50 * 2f, num50 * 1.1f);
				}
				g.Restore(gstate);
			}
			break;
		}
		case 4:
		{
			for (int num51 = 0; num51 < 4; num51++)
			{
				using SolidBrush brush17 = new SolidBrush(A(Color.White, 8));
				float num52 = r.X + r.Width * (0.15f + (float)num51 * 0.22f);
				g.FillPolygon(brush17, new PointF[4]
				{
					new PointF(num52, r.Y),
					new PointF(num52 + r.Width * 0.05f, r.Y),
					new PointF(num52 + r.Width * 0.16f, r.Y + r.Height * 0.65f),
					new PointF(num52 + r.Width * 0.08f, r.Y + r.Height * 0.65f)
				});
			}
			for (int num53 = 0; num53 < 5; num53++)
			{
				float num54 = r.Y + r.Height * (0.55f + (float)num53 * 0.09f);
				float num55 = (float)(10 + num53 * 3) * num;
				float num56 = r.Width / (1.3f + (float)num53 * 0.35f);
				float num57 = (float)num53 * 1.7f;
				List<PointF> list4 = new List<PointF>();
				for (float num58 = r.X; num58 <= r.Right + 4f; num58 += Math.Max(2f, 6f * num))
				{
					list4.Add(new PointF(num58, num54 + num55 * (float)Math.Sin((double)((num58 - r.X) / num56) * Math.PI * 2.0 + (double)num57)));
				}
				list4.Add(new PointF(r.Right, r.Bottom));
				list4.Add(new PointF(r.X, r.Bottom));
				using SolidBrush brush18 = new SolidBrush(A(accent, 14 + num53 * 9));
				g.FillPolygon(brush18, list4.ToArray());
			}
			for (int num59 = 0; num59 < 18; num59++)
			{
				float x5 = r.X + (float)random.NextDouble() * r.Width;
				float y6 = r.Y + r.Height * (0.6f + (float)random.NextDouble() * 0.4f);
				float num60 = (float)(2 + random.Next(5)) * num;
				using Pen pen7 = new Pen(A(Color.White, 50), Math.Max(0.6f, num));
				g.DrawEllipse(pen7, x5, y6, num60 * 2f, num60 * 2f);
			}
			break;
		}
		case 5:
		{
			for (int n = 0; n < 50; n++)
			{
				float x2 = r.X + (float)random.NextDouble() * r.Width;
				float y2 = r.Y + (float)random.NextDouble() * r.Height * 0.45f;
				float num10 = (0.5f + (float)random.NextDouble()) * num;
				using SolidBrush brush5 = new SolidBrush(A(Color.White, 40 + random.Next(80)));
				g.FillEllipse(brush5, x2, y2, num10 * 2f, num10 * 2f);
			}
			float num11 = Math.Min(r.Width, r.Height) * 0.05f;
			Glow(g, r.X + r.Width * 0.18f, r.Y + r.Height * 0.16f, num11 * 3f, num11 * 3f, Color.FromArgb(220, 255, 230), 50);
			using (SolidBrush brush6 = new SolidBrush(Color.FromArgb(90, 230, 255, 235)))
			{
				g.FillEllipse(brush6, r.X + r.Width * 0.18f - num11, r.Y + r.Height * 0.16f - num11, num11 * 2f, num11 * 2f);
			}
			int[] array = new int[3] { 28, 45, 70 };
			for (int num12 = 0; num12 < 3; num12++)
			{
				List<PointF> list = new List<PointF>();
				list.Add(new PointF(r.X, r.Bottom));
				List<PointF> list2 = list;
				float num13 = r.Y + r.Height * (0.5f + (float)num12 * 0.12f);
				for (int num14 = 0; num14 <= 10; num14++)
				{
					list2.Add(new PointF(r.X + r.Width * (float)num14 / 10f, num13 - (float)random.NextDouble() * r.Height * (0.2f - (float)num12 * 0.04f) * ((num14 % 2 == 0) ? 1f : 0.35f)));
				}
				list2.Add(new PointF(r.Right, r.Bottom));
				using SolidBrush brush7 = new SolidBrush(A(accent, array[num12]));
				g.FillPolygon(brush7, list2.ToArray());
			}
			Color color = Color.FromArgb(170, Math.Max(0, bg.R - 6), Math.Max(0, bg.G - 4), Math.Max(0, bg.B - 6));
			for (float num15 = r.X - 10f * num; num15 < r.Right; num15 += (float)(14 + random.Next(16)) * num)
			{
				float num16 = (float)(40 + random.Next(60)) * num;
				float num17 = num16 * 0.32f;
				float num18 = r.Bottom + 2f;
				using SolidBrush brush8 = new SolidBrush(color);
				for (int num19 = 0; num19 < 3; num19++)
				{
					float num20 = num18 - num16 * (0.35f + (float)num19 * 0.3f);
					g.FillPolygon(brush8, new PointF[3]
					{
						new PointF(num15, num20 - num16 * 0.35f),
						new PointF(num15 - num17 * (1f - (float)num19 * 0.2f), num20 + num16 * 0.1f),
						new PointF(num15 + num17 * (1f - (float)num19 * 0.2f), num20 + num16 * 0.1f)
					});
				}
			}
			break;
		}
		case 6:
		{
			Glow(g, r.X + r.Width * 0.1f, r.Bottom, r.Width * 0.45f, r.Height * 0.45f, Color.FromArgb(255, 90, 20), 75);
			Glow(g, r.X + r.Width * 0.85f, r.Bottom, r.Width * 0.4f, r.Height * 0.35f, accent, 70);
			Glow(g, r.X + r.Width * 0.6f, r.Y, r.Width * 0.35f, r.Height * 0.18f, Color.FromArgb(255, 60, 0), 30);
			for (int num35 = 0; num35 < 9; num35++)
			{
				List<PointF> list3 = new List<PointF>();
				float num36 = r.X + (float)random.NextDouble() * r.Width;
				float num37 = r.Bottom - (float)random.NextDouble() * r.Height * 0.3f;
				list3.Add(new PointF(num36, num37));
				for (int num38 = 0; num38 < 8; num38++)
				{
					num36 += (float)(random.NextDouble() - 0.5) * 70f * num;
					num37 -= (float)random.NextDouble() * 40f * num;
					list3.Add(new PointF(num36, num37));
				}
				using (Pen pen3 = new Pen(A(accent, 30), Math.Max(2f, 7f * num)))
				{
					pen3.LineJoin = LineJoin.Round;
					g.DrawLines(pen3, list3.ToArray());
				}
				using Pen pen4 = new Pen(Color.FromArgb(120, 255, 170, 60), Math.Max(0.8f, 1.6f * num));
				pen4.LineJoin = LineJoin.Round;
				g.DrawLines(pen4, list3.ToArray());
			}
			for (int num39 = 0; num39 < 40; num39++)
			{
				float x4 = r.X + (float)random.NextDouble() * r.Width;
				float y5 = r.Y + (float)random.NextDouble() * r.Height;
				float num40 = (0.8f + (float)random.NextDouble() * 1.6f) * num;
				using SolidBrush brush13 = new SolidBrush(Color.FromArgb(60 + random.Next(120), 255, 140 + random.Next(80), 40));
				g.FillEllipse(brush13, x4, y5, num40 * 2f, num40 * 2f);
			}
			break;
		}
		case 7:
		{
			Glow(g, r.X + r.Width * 0.85f, r.Y + r.Height * 0.1f, r.Width * 0.4f, r.Height * 0.4f, accent, 35);
			for (int num21 = 0; num21 < 30; num21++)
			{
				float cx = r.X + (float)random.NextDouble() * r.Width;
				float cy = r.Y + (float)random.NextDouble() * r.Height;
				float num22 = (float)(14 + random.Next(80)) * num;
				Color color2;
				if (random.Next(3) != 0)
				{
					color2 = ((random.Next(2) == 0) ? accent : Color.FromArgb(160, 120, 255));
				}
				else
				{
					color2 = Color.White;
				}
				Glow(g, cx, cy, num22, num22, color2, (color2 == Color.White) ? 120 : (34 + random.Next(26)));
			}
			break;
		}
		case 8:
		{
			using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, r.Height * 0.6f + 1f), A(accent, 45), A(accent, 0), 90f))
			{
				g.FillRectangle(brush, r.X, r.Y, r.Width, r.Height * 0.6f);
			}
			Glow(g, r.X + r.Width * 0.86f, r.Y + r.Height * 0.08f, r.Width * 0.22f, r.Width * 0.22f, Color.FromArgb(255, 230, 140), 90);
			for (int i = 0; i < 7; i++)
			{
				float num2 = r.X + (float)random.NextDouble() * r.Width;
				float num3 = r.Y + r.Height * (0.08f + (float)random.NextDouble() * 0.8f);
				float num4 = (float)(30 + random.Next(40)) * num;
				using (SolidBrush brush2 = new SolidBrush(A(tint, 40)))
				{
					for (int j = 0; j < 5; j++)
					{
						g.FillEllipse(brush2, num2 + (float)(j - 2) * num4 * 0.55f - num4 * 0.5f, num3 - num4 * 0.35f + (float)(j % 2) * num4 * 0.12f + num4 * 0.12f, num4, num4 * 0.7f);
					}
				}
				using SolidBrush brush3 = new SolidBrush(Color.FromArgb(235, 255, 255, 255));
				for (int k = 0; k < 5; k++)
				{
					g.FillEllipse(brush3, num2 + (float)(k - 2) * num4 * 0.55f - num4 * 0.5f, num3 - num4 * 0.35f - ((k == 2) ? (num4 * 0.25f) : 0f) + (float)(k % 2) * num4 * 0.12f, num4, num4 * 0.7f);
				}
			}
			break;
		}
		default:
			ThemeArt2.Draw(g, r, d, bg);
			break;
		}
	}
}
