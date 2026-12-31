using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;

namespace Nexus;

internal class ThemeTile : Smooth
{
	public static readonly string[] NewThemes = new string[8] { "Ametist", "Volkan", "Şafak", "Tayga", "Yakut", "Pembe Bulut", "Lila Bahçe", "Altın Kum" };

	public int Idx;

	public bool Selected;

	public bool Hover;

	public Color[] Pal;

	private Bitmap cache;

	private static readonly Queue<Action> work = new Queue<Action>();

	private static Thread worker;

	private bool rendering;

	public ThemeTile(int idx, Color[] pal)
	{
		Idx = idx;
		Pal = pal;
		Cursor = Cursors.Hand;
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		Hover = true;
		Invalidate();
		base.OnMouseEnter(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		Hover = false;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && cache != null)
		{
			cache.Dispose();
		}
		base.Dispose(disposing);
	}

	private static void Post(Action a)
	{
		lock (work)
		{
			work.Enqueue(a);
			if (worker != null)
			{
				return;
			}
			Thread thread = new Thread(() =>
			{
				while (true)
				{
					Action action;
					lock (work)
					{
						if (work.Count == 0)
						{
							worker = null;
							break;
						}
						action = work.Dequeue();
					}
					try
					{
						action();
					}
					catch
					{
					}
				}
			});
			thread.IsBackground = true;
			thread.Priority = ThreadPriority.BelowNormal;
			thread.Name = "ThemeTiles";
			worker = thread;
			worker.Start();
		}
	}

	private Bitmap Body()
	{
		if (cache != null && cache.Width == Width && cache.Height == Height)
		{
			return cache;
		}
		if (rendering || Width < 2 || Height < 2)
		{
			return null;
		}
		if (Program.ShotDir != null)
		{
			cache = Draw(Width, Height);
			return cache;
		}
		rendering = true;
		int w = Width;
		int h = Height;
		Post(() =>
		{
			Bitmap b = Draw(w, h);
			try
			{
				BeginInvoke((MethodInvoker)(() =>
				{
					rendering = false;
					if (IsDisposed)
					{
						b.Dispose();
					}
					else
					{
						if (cache != null)
						{
							cache.Dispose();
						}
						cache = b;
						Invalidate();
					}
				}));
			}
			catch
			{
				b.Dispose();
			}
		});
		return null;
	}

	private Bitmap Draw(int w, int h)
	{
		Bitmap bitmap = new Bitmap(Math.Max(1, w), Math.Max(1, h), PixelFormat.Format32bppPArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		RectangleF r = new RectangleF(1f, 1f, w - 3, h - 3);
		float rad = U.S(9f);
		U.FillRR(graphics, r, rad, Pal[0]);
		using GraphicsPath path = U.RR(r, rad);
		graphics.SetClip(path, CombineMode.Intersect);
		ThemeArt.Draw(graphics, r, T.Themes[Idx], Pal[0]);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			using SolidBrush brush = new SolidBrush(Pal[1]);
			graphicsPath.AddRectangle(new RectangleF(r.X - 1f, r.Y - 1f, (float)U.S(22f) + 1.5f, r.Height + 2f));
			graphics.FillPath(brush, graphicsPath);
		}
		using (SolidBrush brush2 = new SolidBrush(Pal[6]))
		{
			graphics.FillRectangle(brush2, r.X + (float)U.S(6f), r.Y + (float)U.S(10f), U.S(10f), U.S(3f));
		}
		U.FillRR(graphics, new RectangleF(r.X + (float)U.S(30f), r.Y + (float)U.S(8f), r.Width - (float)U.S(38f), U.S(16f)), U.S(4f), Pal[2]);
		U.FillRR(graphics, new RectangleF(r.X + (float)U.S(36f), r.Y + (float)U.S(14f), U.S(26f), U.S(4f)), U.S(2f), Pal[6]);
		graphics.ResetClip();
		return bitmap;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		RectangleF rectangleF = new RectangleF(1f, 1f, Width - 3, Height - 3);
		float rad = U.S(9f);
		Bitmap bitmap = Body();
		if (bitmap != null)
		{
			graphics.DrawImageUnscaled(bitmap, 0, 0);
		}
		else
		{
			U.FillRR(graphics, rectangleF, rad, Pal[0]);
		}
		RectangleF r = rectangleF;
		Color c;
		if (Selected)
		{
			c = Pal[6];
		}
		else
		{
			c = (Hover ? U.A(Pal[6], 160) : Pal[3]);
		}
		U.DrawRR(graphics, r, rad, c, Selected ? ((float)U.S(2.5f)) : 1f);
		U.TxtBox(graphics, T.Themes[Idx].Name, T.Bold, Pal[4], new RectangleF(rectangleF.X + (float)U.S(28f), rectangleF.Bottom - (float)U.S(26f), rectangleF.Width - (float)U.S(32f), U.S(20f)), StringAlignment.Near, StringAlignment.Near);
		if (Array.IndexOf(NewThemes, T.Themes[Idx].Name) >= 0 && !Selected)
		{
			U.Pill(graphics, "YENİ", T.Tiny, Pal[6], rectangleF.Right - (float)U.S(5f), rectangleF.Y + (float)U.S(5f));
		}
		if (Selected)
		{
			float num = U.S(16f);
			using (SolidBrush brush = new SolidBrush(Pal[6]))
			{
				graphics.FillEllipse(brush, rectangleF.Right - num - (float)U.S(5f), rectangleF.Bottom - num - (float)U.S(6f), num, num);
			}
			using Pen pen = new Pen(Pal[7], U.S(2f));
			graphics.DrawLines(pen, new PointF[3]
			{
				new PointF(rectangleF.Right - num + (float)U.S(-1f), rectangleF.Bottom - num / 2f - (float)U.S(6f)),
				new PointF(rectangleF.Right - num / 2f - (float)U.S(5f), rectangleF.Bottom - (float)U.S(10f)),
				new PointF(rectangleF.Right - (float)U.S(8f), rectangleF.Bottom - num - (float)U.S(2f))
			});
		}
	}
}
