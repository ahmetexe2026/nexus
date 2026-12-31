using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class FsCover : Form
{
	private const float BOLT = 0.32f;

	private const float FADE = 0.42f;

	private readonly Bitmap img;

	private readonly RectangleF from;

	private readonly RectangleF to;

	private readonly Color acc;

	private readonly Stopwatch sw = new Stopwatch();

	private readonly Timer tm = new Timer();

	private PointF[][] bolts;

	private int boltSeed = -1;

	private float t;

	private Action done;

	public readonly List<double> FrameMs = new List<double>();

	private double lastMs;

	protected override bool ShowWithoutActivation => true;

	public FsCover(Bitmap screenShot, Rectangle screen, Rectangle oldWin, Rectangle newWin, Color accent)
	{
		img = screenShot;
		acc = accent;
		from = new RectangleF(oldWin.X - screen.X, oldWin.Y - screen.Y, oldWin.Width, oldWin.Height);
		to = new RectangleF(newWin.X - screen.X, newWin.Y - screen.Y, newWin.Width, newWin.Height);
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		TopMost = true;
		Bounds = screen;
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		Opacity = 0.999;
		tm.Interval = 10;
		Timer timer = tm;
		EventHandler value = (object param0, EventArgs param1) =>
		{
			Step();
		};
		timer.Tick += value;
	}

	public void Start(Action onDone)
	{
		done = onDone;
		sw.Start();
		tm.Start();
	}

	private static float Ease(float k)
	{
		k = Math.Max(0f, Math.Min(1f, k));
		return k * k * (3f - 2f * k);
	}

	private void Step()
	{
		double totalMilliseconds = sw.Elapsed.TotalMilliseconds;
		FrameMs.Add(totalMilliseconds - lastMs);
		lastMs = totalMilliseconds;
		t = (float)(totalMilliseconds / 1000.0);
		if (t < 0.32f)
		{
			Invalidate();
			return;
		}
		if (t < 0.74f)
		{
			if (bolts != null)
			{
				bolts = null;
				Invalidate();
			}
			float num = (t - 0.32f) / 0.42f;
			try
			{
				Opacity = Math.Max(0.0, 0.999 * (double)(1f - num * num * num * (num * (num * 6f - 15f) + 10f)));
				return;
			}
			catch
			{
				return;
			}
		}
		tm.Stop();
		try
		{
			Close();
		}
		catch
		{
		}
		if (done != null)
		{
			done();
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.CompositingMode = CompositingMode.SourceCopy;
		graphics.DrawImageUnscaled(img, 0, 0);
		graphics.CompositingMode = CompositingMode.SourceOver;
		if (t >= 0.32f)
		{
			return;
		}
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		float num = Ease(t / 0.32f);
		RectangleF rectangleF = new RectangleF(from.X + (to.X - from.X) * num, from.Y + (to.Y - from.Y) * num, from.Width + (to.Width - from.Width) * num, from.Height + (to.Height - from.Height) * num);
		float num2 = ((t < 0.06f) ? (t / 0.06f) : Math.Max(0f, 1f - (t - 0.06f) / 0.26f));
		for (int i = 0; i < 3; i++)
		{
			using Pen pen = new Pen(U.A(acc, (int)(num2 * (float)(120 - i * 35))), U.S(8 + i * 8));
			pen.LineJoin = LineJoin.Round;
			graphics.DrawRectangle(pen, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
		}
		using (Pen pen2 = new Pen(Color.FromArgb((int)(220f * num2), 235, 240, 255), U.S(1.5f)))
		{
			graphics.DrawRectangle(pen2, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
		}
		int num3 = (int)(t * 28f);
		if (num3 != boltSeed || bolts == null)
		{
			boltSeed = num3;
			Random random = new Random(num3);
			bolts = new PointF[2][]
			{
				SplashBolt.Make(new PointF(rectangleF.Left + (float)(random.NextDouble() - 0.5) * (float)U.S(160f), 0f), new PointF(rectangleF.Left, rectangleF.Top), num3),
				SplashBolt.Make(new PointF(rectangleF.Right + (float)(random.NextDouble() - 0.5) * (float)U.S(160f), 0f), new PointF(rectangleF.Right, rectangleF.Top), num3 + 1)
			};
		}
		PointF[][] array = bolts;
		foreach (PointF[] array2 in array)
		{
			if (!(array2[array2.Length - 1].Y < 2f))
			{
				BoltFx.Draw(graphics, array2, acc, num2, U.S(2.2f));
			}
		}
		if (!(t > 0.05f) || !(t < 0.2f))
		{
			return;
		}
		using SolidBrush brush = new SolidBrush(Color.FromArgb((int)(70f * (1f - (t - 0.05f) / 0.15f)), 230, 235, 255));
		graphics.FillRectangle(brush, ClientRectangle);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			tm.Dispose();
			img.Dispose();
		}
		base.Dispose(disposing);
	}
}
