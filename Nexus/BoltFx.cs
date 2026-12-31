using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Nexus;

internal static class BoltFx
{
	private static Color Lerp(Color a, Color b, float f)
	{
		return Color.FromArgb((int)((float)(int)a.R + (float)(b.R - a.R) * f), (int)((float)(int)a.G + (float)(b.G - a.G) * f), (int)((float)(int)a.B + (float)(b.B - a.B) * f));
	}

	public static void Draw(Graphics g, PointF[] p, Color acc, float a, float w0)
	{
		if (p == null || p.Length < 2 || a <= 0.01f)
		{
			return;
		}
		a = Math.Min(1f, a);
		SmoothingMode smoothingMode = g.SmoothingMode;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		float[] array = new float[4] { 7f, 3f, 1.5f, 0.6f };
		float[] array2 = new float[4] { 0.14f, 0.35f, 0.85f, 1f };
		Color[] array3 = new Color[4]
		{
			acc,
			acc,
			Lerp(Color.White, acc, 0.35f),
			Color.White
		};
		int num = p.Length - 1;
		for (int i = 0; i < 4; i++)
		{
			int num2 = 6;
			for (int j = 0; j < num2; j++)
			{
				int num3 = j * num / num2;
				int num4 = (j + 1) * num / num2;
				if (num4 > num3)
				{
					float num5 = ((float)j + 0.5f) / (float)num2;
					float width = Math.Max(0.6f, w0 * array[i] * (1f - 0.6f * num5));
					PointF[] array4 = new PointF[num4 - num3 + 1];
					Array.Copy(p, num3, array4, 0, array4.Length);
					using Pen pen = new Pen(Color.FromArgb((int)(255f * array2[i] * a), array3[i]), width);
					pen.LineJoin = LineJoin.Round;
					LineCap startCap = (pen.EndCap = LineCap.Round);
					pen.StartCap = startCap;
					g.DrawLines(pen, array4);
				}
			}
		}
		g.SmoothingMode = smoothingMode;
	}

	public static List<PointF[]> Branches(PointF[] main, int seed, float reach)
	{
		List<PointF[]> list = new List<PointF[]>();
		Random random = new Random(seed);
		int num = 3 + random.Next(3);
		for (int i = 0; i < num; i++)
		{
			int num2 = (int)((double)main.Length * (0.15 + random.NextDouble() * 0.6));
			PointF a = main[Math.Min(main.Length - 2, num2)];
			PointF pointF = main[Math.Min(main.Length - 1, num2 + 3)];
			double num3 = Math.Atan2(pointF.Y - a.Y, pointF.X - a.X) + (double)((random.Next(2) != 0) ? 1 : (-1)) * (0.45 + random.NextDouble() * 0.5);
			float num4 = reach * (0.18f + (float)random.NextDouble() * 0.22f);
			PointF[] array = SplashBolt.Make(b: new PointF(a.X + (float)Math.Cos(num3) * num4, a.Y + (float)Math.Sin(num3) * num4), a: a, seed: seed + i * 13 + 1);
			list.Add(array);
			if (random.NextDouble() < 0.5)
			{
				PointF a2 = array[array.Length / 2];
				double num5 = num3 + ((random.Next(2) == 0) ? (-0.6) : 0.6);
				list.Add(SplashBolt.Make(a2, new PointF(a2.X + (float)Math.Cos(num5) * num4 * 0.5f, a2.Y + (float)Math.Sin(num5) * num4 * 0.5f), seed + i * 13 + 7));
			}
		}
		return list;
	}
}
