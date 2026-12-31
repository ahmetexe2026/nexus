using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class ScanSpinner : Smooth
{
	public string Line = "";

	public int Found;

	private readonly Timer tm = new Timer
	{
		Interval = 16
	};

	private readonly Stopwatch sw = new Stopwatch();

	public ScanSpinner()
	{
		Timer timer = tm;
		EventHandler value = (object param0, EventArgs param1) =>
		{
			Invalidate();
		};
		timer.Tick += value;
	}

	public void Start()
	{
		sw.Restart();
		tm.Start();
	}

	public void Stop()
	{
		tm.Stop();
		sw.Stop();
	}

	protected override void Dispose(bool d)
	{
		if (d)
		{
			tm.Dispose();
		}
		base.Dispose(d);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		U.FillRR(graphics, new RectangleF(0f, 0f, Width - 1, Height - 1), U.S(10f), T.Card);
		float num = (float)sw.Elapsed.TotalSeconds;
		float num2 = U.S(26f);
		float num3 = U.S(56f);
		float num4 = (float)Height / 2f;
		using (Pen pen = new Pen(U.A(T.Line, 200), U.S(4f)))
		{
			graphics.DrawEllipse(pen, num3 - num2, num4 - num2, num2 * 2f, num2 * 2f);
		}
		float sweepAngle = 70f + 60f * (float)Math.Sin((double)num * 2.4);
		Pen pen2 = new Pen(T.Red, U.S(4f));
		pen2.StartCap = LineCap.Round;
		pen2.EndCap = LineCap.Round;
		using (Pen pen3 = pen2)
		{
			graphics.DrawArc(pen3, num3 - num2, num4 - num2, num2 * 2f, num2 * 2f, num * 300f % 360f, sweepAngle);
		}
		float num5 = (float)U.S(7f) + (float)U.S(3f) * (float)Math.Sin(num * 4f);
		using (SolidBrush brush = new SolidBrush(U.A(T.Red, 200)))
		{
			graphics.FillEllipse(brush, num3 - num5 / 2f, num4 - num5 / 2f, num5, num5);
		}
		float num6 = num3 + num2 + (float)U.S(24f);
		U.Txt(graphics, I18n.L("Oyunlar taranıyor") + new string('.', 1 + (int)((double)num * 2.5) % 3), T.Bold, T.Text, num6, num4 - (float)U.S(30f));
		U.Txt(graphics, Found + " " + I18n.L("oyun bulundu"), T.Small, T.Red, num6, num4 - (float)U.S(6f));
		string text = Line ?? "";
		if (text.Length > 90)
		{
			text = "…" + text.Substring(text.Length - 89);
		}
		using (SolidBrush brush2 = new SolidBrush(T.Dim))
		{
			graphics.DrawString(text, T.Small, brush2, num6, num4 + (float)U.S(14f));
		}
		float num7 = (float)Width - num6 - (float)U.S(24f);
		float num8 = num6;
		float num9 = num4 + (float)U.S(40f);
		U.FillRR(graphics, new RectangleF(num8, num9, num7, U.S(4f)), U.S(2f), U.A(T.Line, 200));
		float num10 = num * 0.6f % 1f;
		float num11 = num7 * 0.28f;
		float num12 = num8 - num11 + (num7 + num11) * num10;
		RectangleF r = RectangleF.Intersect(new RectangleF(num12, num9, num11, U.S(4f)), new RectangleF(num8, num9, num7, U.S(4f)));
		if (r.Width > 1f)
		{
			U.FillRR(graphics, r, U.S(2f), T.Red);
		}
	}
}
