using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Nexus;

internal static class CharArt
{
	private const int TW = 256;

	private const int TH = 144;

	private static readonly object lk = new object();

	private static readonly Dictionary<string, Bitmap> thumbs = new Dictionary<string, Bitmap>();

	public static string Dir => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "anime");

	private static Bitmap Load(string file)
	{
		try
		{
			string path = Path.Combine(Dir, file);
			if (!File.Exists(path))
			{
				return null;
			}
			using FileStream stream = File.OpenRead(path);
			using Image original = Image.FromStream(stream);
			return new Bitmap(original);
		}
		catch
		{
			return null;
		}
	}

	private static Bitmap Thumb(string file)
	{
		lock (lk)
		{
			if (thumbs.TryGetValue(file, out var value))
			{
				return value;
			}
		}
		Bitmap bitmap = null;
		using (Bitmap bitmap2 = Load(file))
		{
			if (bitmap2 != null)
			{
				bitmap = new Bitmap(256, 144, PixelFormat.Format32bppPArgb);
				using Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				Cover(graphics, new RectangleF(0f, 0f, 256f, 144f), bitmap2);
			}
		}
		lock (lk)
		{
			thumbs[file] = bitmap;
			return bitmap;
		}
	}

	private static void Cover(Graphics g, RectangleF r, Image im)
	{
		float num = Math.Max(r.Width / (float)im.Width, r.Height / (float)im.Height);
		float num2 = (float)im.Width * num;
		float num3 = (float)im.Height * num;
		g.DrawImage(im, r.X + (r.Width - num2) / 2f, r.Y + (r.Height - num3) / 2f, num2, num3);
	}

	private static void Veil(Graphics g, RectangleF r, T.Def d, Color bg, int a)
	{
		using SolidBrush brush = new SolidBrush(Color.FromArgb(a, bg));
		g.FillRectangle(brush, r);
	}

	public static void Draw(Graphics g, RectangleF r, T.Def d, Color bg)
	{
		InterpolationMode interpolationMode = g.InterpolationMode;
		g.InterpolationMode = InterpolationMode.HighQualityBicubic;
		try
		{
			if (r.Width <= 512f)
			{
				Bitmap bitmap = Thumb(d.Img);
				if (bitmap != null)
				{
					lock (bitmap)
					{
						Cover(g, r, bitmap);
					}
					Veil(g, r, d, bg, d.Dark ? 30 : 40);
				}
				return;
			}
			using (Bitmap bitmap2 = Load(d.Img))
			{
				if (bitmap2 == null)
				{
					return;
				}
				Cover(g, r, bitmap2);
			}
			Veil(g, r, d, bg, d.Dark ? 95 : 120);
		}
		finally
		{
			g.InterpolationMode = interpolationMode;
		}
	}

	public static Bitmap Render(int w, int h, Color bg, T.Def d)
	{
		w = Math.Max(1, w);
		h = Math.Max(1, h);
		Bitmap bitmap = new Bitmap(w, h);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(bg);
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		using (Bitmap bitmap2 = Load(d.Img))
		{
			if (bitmap2 != null)
			{
				Cover(graphics, new RectangleF(0f, 0f, w, h), bitmap2);
			}
		}
		Veil(graphics, new RectangleF(0f, 0f, w, h), d, bg, d.Dark ? 95 : 120);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddEllipse((float)(-w) * 0.2f, (float)(-h) * 0.25f, (float)w * 1.4f, (float)h * 1.5f);
		using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
		pathGradientBrush.CenterColor = Color.FromArgb(0, 0, 0, 0);
		pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(d.Dark ? 120 : 50, d.Dark ? Color.Black : bg) };
		pathGradientBrush.FocusScales = new PointF(0.6f, 0.6f);
		graphics.FillPath(pathGradientBrush, graphicsPath);
		return bitmap;
	}
}
