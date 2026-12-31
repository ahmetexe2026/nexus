using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;

namespace Nexus;

internal class ArtPanel : Panel
{
	private readonly bool side;

	private static Bitmap cMain;

	private static Bitmap cSide;

	private static int cTheme = -1;

	private static Size cSize;

	private static int renderGen;

	public bool HasArt
	{
		get
		{
			if (T.Theme >= 0 && T.Theme < T.Themes.Length)
			{
				return T.Themes[T.Theme].Art > 0;
			}
			return false;
		}
	}

	public bool ArtReady
	{
		get
		{
			if (HasArt)
			{
				return Global(FindForm(), side) != null;
			}
			return false;
		}
	}

	public static event Action Ready;

	public ArtPanel(int originX, int originY, int canvasW, int canvasH, bool sidebar)
	{
		side = sidebar;
		DoubleBuffered = true;
		SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	public static Bitmap Global(Form f, bool sideVeil)
	{
		Size sz = ((f == null) ? new Size(1, 1) : f.ClientSize);
		if (cTheme != T.Theme || cSize != sz)
		{
			cMain = (cSide = null);
			cTheme = T.Theme;
			cSize = sz;
			renderGen++;
			if (Program.ShotDir != null || (Program.FsTest && Program.PerfFile == null) || f == null || !f.IsHandleCreated)
			{
				Make(sz, T.Themes[T.Theme], T.Bg, T.Side, T.IsDark, out cMain, out cSide);
			}
			else
			{
				int gen = renderGen;
				T.Def d = T.Themes[T.Theme];
				Color bg = T.Bg;
				Color sd = T.Side;
				bool dark = T.IsDark;
				U.Bg((object param0) =>
				{
					Bitmap m;
					Bitmap s2;
					try
					{
						Make(sz, d, bg, sd, dark, out m, out s2);
					}
					catch
					{
						return;
					}
					try
					{
						f.BeginInvoke((MethodInvoker)(() =>
						{
							if (gen != renderGen)
							{
								m.Dispose();
								s2.Dispose();
							}
							else
							{
								cMain = m;
								cSide = s2;
								if (Ready != null)
								{
									Ready();
								}
								f.Invalidate(invalidateChildren: true);
							}
						}));
					}
					catch
					{
					}
				});
			}
		}
		if (!sideVeil)
		{
			return cMain;
		}
		return cSide;
	}

	private static void Make(Size sz, T.Def d, Color bg, Color sd, bool dark, out Bitmap main, out Bitmap side)
	{
		using (Bitmap bitmap = ThemeArt.Render(sz.Width, sz.Height, bg, d))
		{
			main = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppPArgb);
			using Graphics graphics = Graphics.FromImage(main);
			graphics.DrawImageUnscaled(bitmap, 0, 0);
		}
		side = new Bitmap(main.Width, main.Height, PixelFormat.Format32bppPArgb);
		using Graphics graphics2 = Graphics.FromImage(side);
		graphics2.DrawImageUnscaled(main, 0, 0);
		using SolidBrush brush = new SolidBrush(Color.FromArgb(dark ? 175 : 205, sd));
		graphics2.FillRectangle(brush, 0, 0, side.Width, side.Height);
	}

	private Point Origin()
	{
		Form form = FindForm();
		if (form == null || !IsHandleCreated || !form.IsHandleCreated)
		{
			return Location;
		}
		return form.PointToClient(PointToScreen(Point.Empty));
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		Stopwatch stopwatch = (Prof.On ? Stopwatch.StartNew() : null);
		try
		{
			PaintBg(e);
		}
		finally
		{
			if (stopwatch != null)
			{
				Prof.Add("boya ArtPanel (arka plan)", stopwatch.Elapsed.TotalMilliseconds);
			}
		}
	}

	private void PaintBg(PaintEventArgs e)
	{
		if (!HasArt)
		{
			base.OnPaintBackground(e);
			return;
		}
		Point point = Origin();
		Bitmap bitmap = Global(FindForm(), side);
		if (bitmap == null)
		{
			using (SolidBrush brush = new SolidBrush(BackColor))
			{
				e.Graphics.FillRectangle(brush, ClientRectangle);
				return;
			}
		}
		e.Graphics.CompositingMode = CompositingMode.SourceCopy;
		e.Graphics.DrawImage(bitmap, new Rectangle(0, 0, Width, Height), new Rectangle(point.X, point.Y, Width, Height), GraphicsUnit.Pixel);
		e.Graphics.CompositingMode = CompositingMode.SourceOver;
	}

	public void PaintUnder(Graphics g, Control c)
	{
		Point point = Origin();
		Bitmap bitmap = Global(FindForm(), side);
		if (bitmap == null)
		{
			using (SolidBrush brush = new SolidBrush(BackColor))
			{
				g.FillRectangle(brush, 0, 0, c.Width, c.Height);
				return;
			}
		}
		g.DrawImage(bitmap, new Rectangle(0, 0, c.Width, c.Height), new Rectangle(point.X + c.Left, point.Y + c.Top, c.Width, c.Height), GraphicsUnit.Pixel);
	}
}
