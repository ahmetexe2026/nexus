using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class ThemeToggle : Smooth
{
	public bool Hover;

	public bool Busy;

	public float Spin;

	public ThemeToggle()
	{
		Cursor = Cursors.Hand;
		Size = new Size(U.S(34f), U.S(30f));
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

	public void Play(Action done)
	{
		if (Busy)
		{
			return;
		}
		Busy = true;
		Stopwatch sw = Stopwatch.StartNew();
		Timer t = new Timer();
		t.Interval = 10;
		t.Tick += (object param0, EventArgs param1) =>
		{
			float num = Math.Min(1f, (float)sw.ElapsedMilliseconds / 450f);
			Spin = num * num * (3f - 2f * num);
			Invalidate();
			if (num >= 1f)
			{
				t.Stop();
				t.Dispose();
				Busy = false;
				done();
			}
		};
		t.Start();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		RectangleF r = new RectangleF(1f, 1f, Width - 3, Height - 3);
		if (Hover || Busy)
		{
			U.FillRR(graphics, r, U.S(8f), T.CardHi);
		}
		float num = (float)Width / 2f;
		float num2 = (float)Height / 2f;
		Color c = ((Hover || Busy) ? T.Red : T.Sub);
		graphics.TranslateTransform(num, num2);
		graphics.RotateTransform(-360f * Spin);
		float num3 = 1f - 0.45f * (float)Math.Sin((double)Spin * Math.PI);
		graphics.ScaleTransform(num3, num3);
		graphics.TranslateTransform(0f - num, 0f - num2);
		bool moon = ((Spin < 0.5f) ? T.IsDark : (!T.IsDark));
		DrawIcon(graphics, num, num2, c, moon);
	}

	private void DrawIcon(Graphics g, float cx, float cy, Color c, bool moon)
	{
		float num = U.S(7f);
		if (moon)
		{
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				graphicsPath.AddEllipse(cx - num, cy - num, num * 2f, num * 2f);
				Region region = new Region(graphicsPath);
				using (GraphicsPath graphicsPath2 = new GraphicsPath())
				{
					graphicsPath2.AddEllipse(cx - num + (float)U.S(5f), cy - num - (float)U.S(4f), num * 2f, num * 2f);
					region.Exclude(graphicsPath2);
				}
				using (SolidBrush brush = new SolidBrush(c))
				{
					g.FillRegion(brush, region);
				}
				region.Dispose();
				return;
			}
		}
		float num2 = U.S(4.5f);
		using (SolidBrush brush2 = new SolidBrush(c))
		{
			g.FillEllipse(brush2, cx - num2, cy - num2, num2 * 2f, num2 * 2f);
		}
		using Pen pen = new Pen(c, Math.Max(1.5f, U.K * 1.6f));
		LineCap startCap = (pen.EndCap = LineCap.Round);
		pen.StartCap = startCap;
		for (int i = 0; i < 8; i++)
		{
			double num3 = (double)i * Math.PI / 4.0;
			g.DrawLine(pen, cx + (float)Math.Cos(num3) * (float)U.S(7f), cy + (float)Math.Sin(num3) * (float)U.S(7f), cx + (float)Math.Cos(num3) * (float)U.S(10f), cy + (float)Math.Sin(num3) * (float)U.S(10f));
		}
	}
}
