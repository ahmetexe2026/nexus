using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal static class ThemeArt2
{
	private static Color A(Color c, int a)
	{
		return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c.R, c.G, c.B);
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
			using SolidBrush brush = new SolidBrush(A(Color.White, 40 + rnd.Next(130)));
			g.FillEllipse(brush, x, y, num * 2f, num * 2f);
		}
	}

	public static void Draw(Graphics g, RectangleF r, T.Def d, Color bg)
	{
		float num = Math.Max(0.15f, r.Width / 880f);
		Random random = new Random(d.Seed);
		Color accent = d.Accent;
		Color tint = d.Tint;
		switch (d.Art)
		{
		case 9:
		{
			Stars(g, r, random, (int)(r.Width * r.Height / 2600f), 0.7f, num);
			for (int l = 0; l < 3; l++)
			{
				Color c = l switch
				{
					1 => Color.FromArgb(60, 220, 200), 
					0 => accent, 
					_ => Color.FromArgb(150, 90, 240), 
				};
				float num6 = r.Y + r.Height * (0.18f + (float)l * 0.1f);
				float num7 = r.Height * 0.08f;
				for (float num8 = r.X; num8 < r.Right; num8 += Math.Max(2f, 3f * num))
				{
					float num9 = (num8 - r.X) / r.Width;
					float num10 = num6 + num7 * (float)Math.Sin((double)num9 * Math.PI * (2.2 + (double)l * 0.7) + (double)l);
					float num11 = r.Height * (0.12f + 0.08f * (float)Math.Sin(num9 * 9f + (float)(l * 2)));
					using LinearGradientBrush brush3 = new LinearGradientBrush(new RectangleF(num8, num10 - num11, 4f, num11 + 1f), A(c, 0), A(c, 46 - l * 8), 90f);
					g.FillRectangle(brush3, num8, num10 - num11, Math.Max(2f, 3f * num) + 0.5f, num11);
				}
			}
			List<PointF> list = new List<PointF>();
			list.Add(new PointF(r.X, r.Bottom));
			List<PointF> list2 = list;
			for (int m = 0; m <= 12; m++)
			{
				list2.Add(new PointF(r.X + r.Width * (float)m / 12f, r.Y + r.Height * (0.78f + ((m % 2 == 0) ? (-0.08f) : 0.04f) + (float)random.NextDouble() * 0.05f)));
			}
			list2.Add(new PointF(r.Right, r.Bottom));
			using SolidBrush brush4 = new SolidBrush(Color.FromArgb(200, Math.Max(0, bg.R - 4), Math.Max(0, bg.G - 3), Math.Max(0, bg.B - 4)));
			g.FillPolygon(brush4, list2.ToArray());
			break;
		}
		case 10:
		{
			Stars(g, r, random, (int)(r.Width * r.Height / 5000f), 0.5f, num);
			float num16 = Math.Min(r.Width, r.Height) * 0.06f;
			Glow(g, r.X + r.Width * 0.82f, r.Y + r.Height * 0.16f, num16 * 3f, num16 * 3f, Color.FromArgb(200, 210, 255), 40);
			using (SolidBrush brush7 = new SolidBrush(Color.FromArgb(80, 225, 230, 255)))
			{
				g.FillEllipse(brush7, r.X + r.Width * 0.82f - num16, r.Y + r.Height * 0.16f - num16, num16 * 2f, num16 * 2f);
			}
			Glow(g, r.X + r.Width * 0.5f, r.Bottom, r.Width * 0.7f, r.Height * 0.35f, accent, 45);
			for (int num17 = 0; num17 < 2; num17++)
			{
				float num18 = r.X - 5f * num;
				Color color = ((num17 == 0) ? A(tint, 45) : Color.FromArgb(235, Math.Max(0, bg.R - 3), Math.Max(0, bg.G - 3), Math.Max(0, bg.B - 2)));
				float num19;
				for (; num18 < r.Right; num18 += num19 + (float)((num17 == 0) ? (-4) : 2) * num)
				{
					num19 = (float)(18 + random.Next(34)) * num;
					float num20 = r.Height * ((num17 == 0) ? (0.25f + (float)random.NextDouble() * 0.25f) : (0.12f + (float)random.NextDouble() * 0.22f));
					RectangleF rect = new RectangleF(num18, r.Bottom - num20, num19, num20 + 1f);
					using (SolidBrush brush8 = new SolidBrush(color))
					{
						g.FillRectangle(brush8, rect);
					}
					if (num17 != 1)
					{
						continue;
					}
					for (float num21 = rect.Y + 6f * num; num21 < rect.Bottom - 6f * num; num21 += 9f * num)
					{
						for (float num22 = rect.X + 4f * num; num22 < rect.Right - 5f * num; num22 += 7f * num)
						{
							if (random.NextDouble() < 0.22)
							{
								using SolidBrush brush9 = new SolidBrush((random.NextDouble() < 0.3) ? A(accent, 170) : Color.FromArgb(150, 255, 220, 140));
								g.FillRectangle(brush9, num22, num21, 3f * num, 4f * num);
							}
						}
					}
				}
			}
			break;
		}
		case 11:
		{
			using (Font font = new Font("Consolas", Math.Max(6f, 11f * num), FontStyle.Bold, GraphicsUnit.Pixel))
			{
				float num45 = 13f * num;
				float num46 = 14f * num;
				for (float num47 = r.X; num47 < r.Right; num47 += num45)
				{
					if (random.NextDouble() < 0.35)
					{
						continue;
					}
					float num48 = r.Y + (float)random.NextDouble() * r.Height * 1.1f;
					int num49 = 6 + random.Next(18);
					for (int num50 = 0; num50 < num49; num50++)
					{
						float num51 = num48 - (float)num50 * num46;
						if (!(num51 < r.Y - num46) && !(num51 > r.Bottom))
						{
							int num52 = ((num50 == 0) ? 200 : ((int)(120f * (1f - (float)num50 / (float)num49))));
							Color color2 = ((num50 == 0) ? Color.FromArgb(num52, 220, 255, 220) : A(accent, num52));
							using SolidBrush brush17 = new SolidBrush(color2);
							g.DrawString("01アイウエオカキクケコサシスセソ<>{}#$%&*"[random.Next("01アイウエオカキクケコサシスセソ<>{}#$%&*".Length)].ToString(), font, brush17, num47, num51);
						}
					}
				}
			}
			Glow(g, r.X + r.Width * 0.5f, r.Bottom, r.Width * 0.6f, r.Height * 0.3f, accent, 25);
			break;
		}
		case 12:
		{
			Stars(g, r, random, (int)(r.Width * r.Height / 4000f), 0.45f, num);
			Glow(g, r.X + r.Width * 0.3f, r.Y + r.Height * 0.3f, r.Width * 0.5f, r.Height * 0.3f, accent, 25);
			for (int num23 = 0; num23 < 3; num23++)
			{
				List<PointF> list5 = new List<PointF>();
				list5.Add(new PointF(r.X, r.Bottom));
				List<PointF> list6 = list5;
				float num24 = r.Y + r.Height * (0.62f + (float)num23 * 0.1f);
				int num25 = 5 + num23 * 2;
				for (int num26 = 0; num26 <= num25; num26++)
				{
					float x = r.X + r.Width * (float)num26 / (float)num25;
					float y = ((num26 % 2 == 1) ? (num24 - r.Height * (0.22f - (float)num23 * 0.05f) * (0.7f + (float)random.NextDouble() * 0.5f)) : num24);
					list6.Add(new PointF(x, y));
				}
				list6.Add(new PointF(r.Right, r.Bottom));
				PointF[] array3 = list6.ToArray();
				using (SolidBrush brush10 = new SolidBrush(A(Color.FromArgb((tint.R + bg.R) / 2, (tint.G + bg.G) / 2, (tint.B + bg.B) / 2), 70 + num23 * 60)))
				{
					g.FillPolygon(brush10, array3);
				}
				for (int num27 = 1; num27 < array3.Length - 1; num27++)
				{
					if (!(array3[num27].Y >= num24))
					{
						PointF pointF2 = array3[num27 - 1];
						PointF pointF3 = array3[num27];
						PointF pointF4 = array3[num27 + 1];
						float num28 = 0.28f;
						PointF pointF5 = new PointF(pointF3.X + (pointF2.X - pointF3.X) * num28, pointF3.Y + (pointF2.Y - pointF3.Y) * num28);
						PointF pointF6 = new PointF(pointF3.X + (pointF4.X - pointF3.X) * num28, pointF3.Y + (pointF4.Y - pointF3.Y) * num28);
						using SolidBrush brush11 = new SolidBrush(Color.FromArgb(120 + num23 * 30, 235, 245, 255));
						g.FillPolygon(brush11, new PointF[5]
						{
							pointF3,
							pointF6,
							new PointF((pointF3.X + pointF6.X) / 2f, pointF6.Y - 3f * num),
							new PointF((pointF3.X + pointF5.X) / 2f, pointF5.Y + 2f * num),
							pointF5
						});
					}
				}
			}
			for (int num29 = 0; num29 < 70; num29++)
			{
				float x2 = r.X + (float)random.NextDouble() * r.Width;
				float y2 = r.Y + (float)random.NextDouble() * r.Height;
				float num30 = (0.8f + (float)random.NextDouble() * 1.6f) * num;
				using SolidBrush brush12 = new SolidBrush(Color.FromArgb(60 + random.Next(120), 255, 255, 255));
				g.FillEllipse(brush12, x2, y2, num30 * 2f, num30 * 2f);
			}
			break;
		}
		case 13:
		{
			Stars(g, r, random, (int)(r.Width * r.Height / 2000f), 1f, num);
			float num38 = Math.Min(r.Width, r.Height) * 0.22f;
			float num39 = r.X + r.Width * 0.8f;
			float num40 = r.Y + r.Height * 0.72f;
			Glow(g, num39, num40, num38 * 2.2f, num38 * 2.2f, accent, 40);
			GraphicsState gstate2 = g.Save();
			g.TranslateTransform(num39, num40);
			g.RotateTransform(-18f);
			using (Pen pen3 = new Pen(A(accent, 60), Math.Max(1f, 9f * num)))
			{
				g.DrawArc(pen3, (0f - num38) * 1.9f, (0f - num38) * 0.45f, num38 * 3.8f, num38 * 0.9f, 180f, 180f);
			}
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				graphicsPath.AddEllipse(0f - num38, 0f - num38, num38 * 2f, num38 * 2f);
				using (PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath))
				{
					pathGradientBrush.CenterPoint = new PointF((0f - num38) * 0.35f, (0f - num38) * 0.4f);
					pathGradientBrush.CenterColor = A(ControlPaint.Light(accent, 0.2f), 190);
					pathGradientBrush.SurroundColors = new Color[1] { A(tint, 150) };
					g.FillPath(pathGradientBrush, graphicsPath);
				}
				g.SetClip(graphicsPath);
				for (int num41 = 0; num41 < 5; num41++)
				{
					using SolidBrush brush15 = new SolidBrush(Color.FromArgb(22, 0, 0, 0));
					g.FillRectangle(brush15, 0f - num38, 0f - num38 + num38 * 0.35f * (float)num41 + num38 * 0.1f, num38 * 2f, num38 * 0.14f);
				}
				g.ResetClip();
			}
			using (Pen pen4 = new Pen(A(accent, 110), Math.Max(1f, 9f * num)))
			{
				g.DrawArc(pen4, (0f - num38) * 1.9f, (0f - num38) * 0.45f, num38 * 3.8f, num38 * 0.9f, 0f, 180f);
			}
			g.Restore(gstate2);
			float num42 = num38 * 0.12f;
			float num43 = r.X + r.Width * 0.6f;
			float num44 = r.Y + r.Height * 0.5f;
			Glow(g, num43 + num42, num44 + num42, num42 * 2.5f, num42 * 2.5f, accent, 30);
			using SolidBrush brush16 = new SolidBrush(A(ControlPaint.Light(tint, 0.5f), 60));
			g.FillEllipse(brush16, num43, num44, num42 * 2f, num42 * 2f);
			break;
		}
		case 14:
		{
			Glow(g, r.X + r.Width * 0.78f, r.Y + r.Height * 0.2f, r.Width * 0.2f, r.Width * 0.2f, Color.FromArgb(255, 210, 120), 110);
			using (SolidBrush brush5 = new SolidBrush(Color.FromArgb(160, 255, 235, 190)))
			{
				g.FillEllipse(brush5, r.X + r.Width * 0.78f - 30f * num, r.Y + r.Height * 0.2f - 30f * num, 60f * num, 60f * num);
			}
			for (int n = 0; n < 4; n++)
			{
				List<PointF> list3 = new List<PointF>();
				list3.Add(new PointF(r.X, r.Bottom));
				List<PointF> list4 = list3;
				float num12 = r.Y + r.Height * (0.55f + (float)n * 0.12f);
				float num13 = r.Height * (0.08f - (float)n * 0.012f);
				float num14 = (float)n * 1.9f;
				for (float num15 = r.X; num15 <= r.Right + 4f; num15 += Math.Max(2f, 6f * num))
				{
					list4.Add(new PointF(num15, num12 - num13 * (float)Math.Sin((double)((num15 - r.X) / r.Width) * Math.PI * (double)(1.4f + (float)n * 0.5f) + (double)num14)));
				}
				list4.Add(new PointF(r.Right, r.Bottom));
				Color c2 = Color.FromArgb(225 - n * 12, 175 - n * 15, 110 - n * 15);
				using SolidBrush brush6 = new SolidBrush(A(c2, 50 + n * 25));
				g.FillPolygon(brush6, list4.ToArray());
			}
			break;
		}
		case 15:
		{
			Glow(g, r.X + r.Width * 0.2f, r.Y + r.Height * 0.25f, r.Width * 0.25f, r.Width * 0.25f, Color.FromArgb(255, 220, 200), 120);
			for (int num31 = 0; num31 < 3; num31++)
			{
				List<PointF> list7 = new List<PointF>();
				list7.Add(new PointF(r.X, r.Bottom));
				List<PointF> list8 = list7;
				float num32 = r.Y + r.Height * (0.6f + (float)num31 * 0.12f);
				for (float num33 = r.X; num33 <= r.Right + 4f; num33 += Math.Max(2f, 6f * num))
				{
					list8.Add(new PointF(num33, num32 - r.Height * 0.07f * (float)Math.Sin((double)((num33 - r.X) / r.Width) * Math.PI * (double)(1.2f + (float)num31 * 0.6f) + (double)num31)));
				}
				list8.Add(new PointF(r.Right, r.Bottom));
				using SolidBrush brush13 = new SolidBrush(A((num31 == 2) ? accent : tint, 40 + num31 * 30));
				g.FillPolygon(brush13, list8.ToArray());
			}
			for (int num34 = 0; num34 < 140; num34++)
			{
				float num35 = r.X + (float)random.NextDouble() * r.Width;
				float num36 = r.Y + r.Height * (0.8f + (float)random.NextDouble() * 0.2f);
				float num37 = (float)(10 + random.Next(14)) * num;
				using (Pen pen2 = new Pen(Color.FromArgb(90, 110, 150, 90), Math.Max(0.6f, num)))
				{
					g.DrawLine(pen2, num35, num36, num35 + 2f * num, num36 - num37);
				}
				using SolidBrush brush14 = new SolidBrush(A(accent, 110));
				g.FillEllipse(brush14, num35 + 1f * num, num36 - num37 - 5f * num, 3f * num, 7f * num);
			}
			break;
		}
		case 16:
		{
			Glow(g, r.X + r.Width * 0.85f, r.Y + r.Height * 0.15f, r.Width * 0.3f, r.Height * 0.4f, accent, 40);
			PointF[] array = new PointF[3]
			{
				new PointF(r.X, r.Y + r.Height * 0.06f),
				new PointF(r.X + r.Width * 0.18f, r.Y + r.Height * 0.12f),
				new PointF(r.X + r.Width * 0.34f, r.Y + r.Height * 0.08f)
			};
			using (Pen pen = new Pen(Color.FromArgb(130, 110, 70, 80), Math.Max(1f, 5f * num)))
			{
				LineCap startCap = (pen.EndCap = LineCap.Round);
				pen.StartCap = startCap;
				g.DrawCurve(pen, array);
			}
			PointF[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				PointF pointF = array2[i];
				for (int j = 0; j < 12; j++)
				{
					float num2 = pointF.X + (float)(random.NextDouble() - 0.5) * 60f * num;
					float num3 = pointF.Y + (float)(random.NextDouble() - 0.5) * 40f * num;
					float num4 = (float)(4 + random.Next(4)) * num;
					using SolidBrush brush = new SolidBrush(A(accent, 90 + random.Next(80)));
					g.FillEllipse(brush, num2 - num4, num3 - num4, num4 * 2f, num4 * 2f);
				}
			}
			for (int k = 0; k < 60; k++)
			{
				float dx = r.X + (float)random.NextDouble() * r.Width;
				float dy = r.Y + (float)random.NextDouble() * r.Height;
				float num5 = (float)(3 + random.Next(5)) * num;
				GraphicsState gstate = g.Save();
				g.TranslateTransform(dx, dy);
				g.RotateTransform(random.Next(360));
				using (SolidBrush brush2 = new SolidBrush(A(accent, 40 + random.Next(70))))
				{
					g.FillEllipse(brush2, 0f - num5, (0f - num5) * 0.5f, num5 * 2f, num5);
				}
				g.Restore(gstate);
			}
			break;
		}
		default:
			ThemeArt3.Draw(g, r, d, bg);
			break;
		}
	}
}
