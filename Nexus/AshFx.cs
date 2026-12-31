using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Nexus;

internal class AshFx : Form
{
	private struct PT
	{
		public int X;

		public int Y;
	}

	private struct SZ
	{
		public int W;

		public int H;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	private struct BLEND
	{
		public byte Op;

		public byte Flags;

		public byte Alpha;

		public byte Format;
	}

	private struct BIH
	{
		public int Size;

		public int Width;

		public int Height;

		public short Planes;

		public short Bits;

		public int Compression;

		public int SizeImage;

		public int XPel;

		public int YPel;

		public int ClrUsed;

		public int ClrImportant;
	}

	private const float DUR = 1.85f;

	private const int MAXP = 4500;

	private readonly Rectangle area;

	private readonly int ox;

	private readonly int oy;

	private readonly int ww;

	private readonly int wh;

	private readonly Bitmap work;

	private readonly Graphics wg;

	private readonly Color acc;

	private readonly Action done;

	private IntPtr memDC;

	private IntPtr dib;

	private IntPtr oldObj;

	private Bitmap frame;

	private Graphics fg;

	private readonly Stopwatch sw = new Stopwatch();

	private readonly Timer tm = new Timer();

	private readonly Random rnd = new Random();

	private readonly int bs;

	private int[] bx;

	private int[] by;

	private int[] bcol;

	private float[] bth;

	private int burnPtr;

	private readonly PointF impact;

	private readonly float[] px = new float[4500];

	private readonly float[] py = new float[4500];

	private readonly float[] pvx = new float[4500];

	private readonly float[] pvy = new float[4500];

	private readonly float[] plife = new float[4500];

	private readonly float[] pmax = new float[4500];

	private readonly float[] psz = new float[4500];

	private readonly float[] pseed = new float[4500];

	private readonly int[] pcol = new int[4500];

	private int pcount;

	private readonly Dictionary<int, SolidBrush> brushes = new Dictionary<int, SolidBrush>();

	private PointF[] bolt;

	private int boltSeed = -1;

	private float lastT;

	private bool noPresent;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 134742176;
			return createParams;
		}
	}

	protected override bool ShowWithoutActivation => true;

	[DllImport("user32.dll")]
	private static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref PT pDst, ref SZ size, IntPtr src, ref PT pSrc, int key, ref BLEND b, int flags);

	[DllImport("user32.dll")]
	private static extern IntPtr GetDC(IntPtr h);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(IntPtr h, IntPtr dc);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleDC(IntPtr dc);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateDIBSection(IntPtr dc, ref BIH bi, int usage, out IntPtr bits, IntPtr sec, int off);

	[DllImport("gdi32.dll")]
	private static extern IntPtr SelectObject(IntPtr dc, IntPtr o);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr o);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(IntPtr dc);

	public AshFx(Bitmap snap, Rectangle win, Color accent, Action onDone)
	{
		acc = accent;
		done = onDone;
		Rectangle bounds = Screen.FromRectangle(win).Bounds;
		area = Rectangle.FromLTRB(Math.Max(bounds.Left, win.Left - U.S(160f)), Math.Max(bounds.Top, win.Top - U.S(280f)), Math.Min(bounds.Right, win.Right + U.S(300f)), Math.Min(bounds.Bottom, win.Bottom + U.S(30f)));
		ox = win.Left - area.Left;
		oy = win.Top - area.Top;
		ww = win.Width;
		wh = win.Height;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		TopMost = true;
		Bounds = area;
		work = new Bitmap(ww, wh, PixelFormat.Format32bppPArgb);
		wg = Graphics.FromImage(work);
		wg.DrawImage(snap, 0, 0, ww, wh);
		wg.CompositingMode = CompositingMode.SourceCopy;
		impact = new PointF((float)ww * 0.5f, U.S(22f));
		bs = Math.Max(4, U.S(7f));
		BuildBlocks(snap);
		tm.Interval = 12;
		Timer timer = tm;
		EventHandler value = (object param0, EventArgs param1) =>
		{
			Step();
		};
		timer.Tick += value;
	}

	private void BuildBlocks(Bitmap snap)
	{
		int num = (ww + bs - 1) / bs;
		int num2 = (wh + bs - 1) / bs;
		int num3 = num * num2;
		bx = new int[num3];
		by = new int[num3];
		bcol = new int[num3];
		bth = new float[num3];
		BitmapData bitmapData = snap.LockBits(new Rectangle(0, 0, snap.Width, snap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		int[] array = new int[snap.Width];
		float num4 = 0f;
		for (int i = 0; i < num2; i++)
		{
			int num5 = Math.Min(snap.Height - 1, i * bs + bs / 2);
			Marshal.Copy(new IntPtr(bitmapData.Scan0.ToInt64() + (long)num5 * (long)bitmapData.Stride), array, 0, snap.Width);
			for (int j = 0; j < num; j++)
			{
				int num6 = i * num + j;
				bx[num6] = j * bs;
				by[num6] = i * bs;
				bcol[num6] = array[Math.Min(snap.Width - 1, j * bs + bs / 2)];
				float num7 = (float)bx[num6] - impact.X;
				float num8 = ((float)by[num6] - impact.Y) * 1.15f;
				float num9 = (float)Math.Sqrt(num7 * num7 + num8 * num8);
				bth[num6] = num9;
				if (num9 > num4)
				{
					num4 = num9;
				}
			}
		}
		snap.UnlockBits(bitmapData);
		for (int k = 0; k < num3; k++)
		{
			float num10 = (float)Math.Atan2((float)by[k] - impact.Y, (float)bx[k] - impact.X);
			float num11 = 0.06f * (float)Math.Sin((double)(num10 * 7f) + 1.3) + 0.04f * (float)Math.Sin((double)(num10 * 13f) + 0.4);
			bth[k] = bth[k] / num4 * 0.86f + num11 + (float)rnd.NextDouble() * 0.09f;
		}
		Array.Sort((float[])bth.Clone(), Idx(num3));
		int[] array2 = Idx(num3);
		float[] keys = (float[])bth.Clone();
		Array.Sort(keys, array2);
		int[] array3 = new int[num3];
		int[] array4 = new int[num3];
		int[] array5 = new int[num3];
		for (int l = 0; l < num3; l++)
		{
			array3[l] = bx[array2[l]];
			array4[l] = by[array2[l]];
			array5[l] = bcol[array2[l]];
		}
		bx = array3;
		by = array4;
		bcol = array5;
		bth = keys;
	}

	private static int[] Idx(int n)
	{
		int[] array = new int[n];
		for (int i = 0; i < n; i++)
		{
			array[i] = i;
		}
		return array;
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		InitSurface();
		Render(0f);
		sw.Start();
		tm.Start();
	}

	private void InitSurface()
	{
		IntPtr dC = GetDC(IntPtr.Zero);
		memDC = CreateCompatibleDC(dC);
		ReleaseDC(IntPtr.Zero, dC);
		BIH bi = new BIH
		{
			Size = Marshal.SizeOf(typeof(BIH)),
			Width = area.Width,
			Height = -area.Height,
			Planes = 1,
			Bits = 32
		};
		dib = CreateDIBSection(memDC, ref bi, 0, out var bits, IntPtr.Zero, 0);
		oldObj = SelectObject(memDC, dib);
		frame = new Bitmap(area.Width, area.Height, area.Width * 4, PixelFormat.Format32bppPArgb, bits);
		fg = Graphics.FromImage(frame);
	}

	private float Burn(float t)
	{
		float num = (t - 0.16f) / 1.1f;
		if (num <= 0f)
		{
			return -1f;
		}
		return (float)Math.Pow(Math.Min(1.12f, num), 1.25) * 1.06f;
	}

	private void Step()
	{
		float num = (float)sw.Elapsed.TotalSeconds;
		if (num >= 1.85f)
		{
			tm.Stop();
			Finish();
		}
		else
		{
			Render(num);
		}
	}

	private SolidBrush Brush(int argb)
	{
		if (!brushes.TryGetValue(argb, out var value))
		{
			value = new SolidBrush(Color.FromArgb(argb));
			brushes[argb] = value;
		}
		return value;
	}

	private static int Q(int a, int r, int g, int b)
	{
		return ((a & 0xF0) << 24) | ((r & 0xF0) << 16) | ((g & 0xF0) << 8) | (b & 0xF0);
	}

	private void Render(float t)
	{
		float num = Math.Max(0.001f, Math.Min(0.05f, t - lastT));
		lastT = t;
		float num2 = Burn(t);
		using (SolidBrush brush = new SolidBrush(Color.Transparent))
		{
			while (burnPtr < bth.Length && bth[burnPtr] <= num2)
			{
				int num3 = burnPtr++;
				wg.FillRectangle(brush, bx[num3], by[num3], bs, bs);
				if (pcount < 4500 && rnd.NextDouble() < 0.62)
				{
					int num4 = pcount++;
					px[num4] = (float)(ox + bx[num3]) + (float)bs / 2f;
					py[num4] = (float)(oy + by[num3]) + (float)bs / 2f;
					pvx[num4] = U.S(50 + rnd.Next(170));
					pvy[num4] = -U.S(40 + rnd.Next(200));
					plife[num4] = 0f;
					pmax[num4] = 0.55f + (float)rnd.NextDouble() * 0.75f;
					psz[num4] = (float)bs * (0.5f + (float)rnd.NextDouble() * 0.6f);
					pseed[num4] = (float)rnd.NextDouble() * 20f;
					pcol[num4] = bcol[num3];
				}
			}
		}
		for (int i = 0; i < pcount; i++)
		{
			plife[i] += num;
			if (plife[i] >= pmax[i])
			{
				int num5 = --pcount;
				px[i] = px[num5];
				py[i] = py[num5];
				pvx[i] = pvx[num5];
				pvy[i] = pvy[num5];
				plife[i] = plife[num5];
				pmax[i] = pmax[num5];
				psz[i] = psz[num5];
				pseed[i] = pseed[num5];
				pcol[i] = pcol[num5];
				i--;
			}
			else
			{
				float num6 = (float)Math.Sin(t * 6f + pseed[i]) * (float)U.S(60f);
				pvx[i] += (float)U.S(90f) * num;
				pvy[i] -= (float)U.S(60f) * num;
				px[i] += (pvx[i] + num6) * num;
				py[i] += pvy[i] * num;
			}
		}
		fg.CompositingMode = CompositingMode.SourceCopy;
		fg.Clear(Color.Transparent);
		fg.CompositingMode = CompositingMode.SourceOver;
		fg.SmoothingMode = SmoothingMode.None;
		fg.InterpolationMode = InterpolationMode.NearestNeighbor;
		fg.DrawImageUnscaled(work, ox, oy);
		if (num2 > 0f)
		{
			float num7 = 0.035f;
			for (int j = burnPtr; j < bth.Length && bth[j] <= num2 + num7; j++)
			{
				float num8 = 1f - (bth[j] - num2) / num7;
				int a = (int)(110f + 145f * num8);
				fg.FillRectangle(Brush(Q(a, 255, (int)(120f + 110f * num8), (int)(30f + 60f * num8))), ox + bx[j], oy + by[j], bs, bs);
			}
		}
		for (int k = 0; k < pcount; k++)
		{
			float num9 = plife[k] / pmax[k];
			int num10 = pcol[k];
			int num11 = (num10 >> 16) & 0xFF;
			int num12 = (num10 >> 8) & 0xFF;
			int num13 = num10 & 0xFF;
			int r;
			int g;
			int b;
			if (num9 < 0.15f)
			{
				float num14 = 1f - num9 / 0.15f;
				r = (int)((float)num11 + (float)(255 - num11) * num14);
				g = (int)((float)num12 + (float)(150 - num12) * num14);
				b = (int)((float)num13 + (float)(50 - num13) * num14);
			}
			else
			{
				float num15 = Math.Min(1f, (num9 - 0.15f) / 0.6f);
				int num16 = 70 + (num11 + num12 + num13) / 12;
				r = (int)((float)num11 + (float)(num16 - num11) * num15);
				g = (int)((float)num12 + (float)(num16 - num12) * num15);
				b = (int)((float)num13 + (float)(num16 + 4 - num13) * num15);
			}
			int a2 = (int)(255f * (1f - num9 * num9));
			float num17 = psz[k] * (1f - 0.6f * num9);
			fg.FillRectangle(Brush(Q(a2, r, g, b)), px[k], py[k], num17, num17);
		}
		if (t < 0.42f)
		{
			fg.SmoothingMode = SmoothingMode.AntiAlias;
			int num18 = (int)(t * 40f);
			if (num18 != boltSeed)
			{
				boltSeed = num18;
				bolt = SplashBolt.Make(new PointF((float)ox + impact.X + (float)(rnd.NextDouble() - 0.5) * (float)U.S(120f), 0f), new PointF((float)ox + impact.X, (float)oy + impact.Y), num18);
			}
			float num19 = ((t < 0.06f) ? (t / 0.06f) : Math.Max(0f, 1f - (t - 0.06f) / 0.36f));
			BoltFx.Draw(fg, bolt, acc, num19, U.S(2.8f));
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				float num20 = U.S(90f);
				graphicsPath.AddEllipse((float)ox + impact.X - num20, (float)oy + impact.Y - num20, num20 * 2f, num20 * 2f);
				using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
				pathGradientBrush.CenterColor = Color.FromArgb((int)(200f * num19), 255, 240, 220);
				pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, acc) };
				fg.FillPath(pathGradientBrush, graphicsPath);
			}
			if (t > 0.05f && t < 0.3f)
			{
				float num21 = 1f - (t - 0.05f) / 0.25f;
				fg.SetClip(new Rectangle(ox, oy, ww, wh));
				using (SolidBrush brush2 = new SolidBrush(Color.FromArgb((int)(150f * num21 * num21), 235, 240, 255)))
				{
					fg.FillRectangle(brush2, ox, oy, ww, wh);
				}
				fg.ResetClip();
			}
		}
		fg.Flush();
		Present();
	}

	public static void Shots(string snapPath, string dir)
	{
		using Bitmap bitmap = new Bitmap(snapPath);
		using AshFx ashFx = new AshFx(bitmap, new Rectangle(400, 320, bitmap.Width, bitmap.Height), Color.FromArgb(168, 85, 255), null);
		ashFx.noPresent = true;
		ashFx.InitSurface();
		float[] array = new float[6] { 0.05f, 0.2f, 0.5f, 0.85f, 1.2f, 1.6f };
		int num = 0;
		float num2 = 0f;
		while (num < array.Length)
		{
			ashFx.Render(num2);
			if (num2 >= array[num])
			{
				using (Bitmap bitmap2 = new Bitmap(ashFx.area.Width, ashFx.area.Height))
				{
					using Graphics graphics = Graphics.FromImage(bitmap2);
					graphics.Clear(Color.FromArgb(70, 50, 40));
					graphics.DrawImage(ashFx.frame, 0, 0);
					bitmap2.Save(Path.Combine(dir, "close_" + array[num].ToString("0.00", CultureInfo.InvariantCulture) + ".png"));
				}
				num++;
			}
			num2 += 1f / 60f;
		}
	}

	private void Present()
	{
		if (!noPresent)
		{
			IntPtr dC = GetDC(IntPtr.Zero);
			PT pDst = new PT
			{
				X = area.Left,
				Y = area.Top
			};
			PT pSrc = default;
			SZ size = new SZ
			{
				W = area.Width,
				H = area.Height
			};
			BLEND b = new BLEND
			{
				Op = 0,
				Flags = 0,
				Alpha = byte.MaxValue,
				Format = 1
			};
			UpdateLayeredWindow(Handle, dC, ref pDst, ref size, memDC, ref pSrc, 0, ref b, 2);
			ReleaseDC(IntPtr.Zero, dC);
		}
	}

	private void Finish()
	{
		try
		{
			Close();
		}
		catch
		{
		}
		try
		{
			if (done != null)
			{
				done();
			}
		}
		catch
		{
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			tm.Dispose();
			foreach (SolidBrush value in brushes.Values)
			{
				value.Dispose();
			}
			if (fg != null)
			{
				fg.Dispose();
			}
			if (frame != null)
			{
				frame.Dispose();
			}
			wg.Dispose();
			work.Dispose();
		}
		if (memDC != IntPtr.Zero)
		{
			SelectObject(memDC, oldObj);
			DeleteObject(dib);
			DeleteDC(memDC);
			memDC = IntPtr.Zero;
		}
		base.Dispose(disposing);
	}
}
