using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class FadeCover : Form
{
	private readonly Bitmap img;

	protected override bool ShowWithoutActivation => true;

	public FadeCover(Bitmap b, Rectangle r)
	{
		img = b;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		Bounds = r;
		Opacity = 0.999;
		DoubleBuffered = true;
		BackColor = T.Bg;
		SetStyle(ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		e.Graphics.DrawImageUnscaled(img, 0, 0);
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			int val = 2;
			Native.DwmSetWindowAttribute(Handle, 33, ref val, 4);
		}
		catch
		{
		}
	}

	public void FadeOut(int ms)
	{
		Stopwatch sw = Stopwatch.StartNew();
		Timer t = new Timer();
		t.Interval = 8;
		t.Tick += (object param0, EventArgs param1) =>
		{
			double num = (double)sw.ElapsedMilliseconds / (double)ms;
			if (num >= 1.0)
			{
				t.Stop();
				t.Dispose();
				Close();
				Dispose();
				img.Dispose();
			}
			else
			{
				double num2 = num * num * num * (num * (num * 6.0 - 15.0) + 10.0);
				Opacity = Math.Max(0.0, 1.0 - num2);
			}
		};
		t.Start();
	}
}
