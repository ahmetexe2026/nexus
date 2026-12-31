using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Nexus;

internal class AegisLock : Control
{
	private Bitmap snap;

	private float k;

	private float outT = -1f;

	private readonly Timer tm = new Timer
	{
		Interval = 33
	};

	private readonly Stopwatch sw = Stopwatch.StartNew();

	private Stopwatch an;

	private bool dirIn;

	private MethodInvoker done;

	private readonly FlatBtn b1;

	private readonly FlatBtn b2;

	public bool Leaving => outT >= 0f;

	private RectangleF CardRect
	{
		get
		{
			float num = U.S(560f);
			float num2 = U.S(330f);
			return new RectangleF(((float)Width - num) / 2f, ((float)Height - num2) / 2f - (float)U.S(10f), num, num2);
		}
	}

	public event EventHandler GoBattery;

	public event EventHandler Continue;

	public AegisLock()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		Cursor = Cursors.No;
		b1 = new FlatBtn(I18n.L("Pil sayfasına git"));
		b1.Size = new Size(U.S(200f), U.S(40f));
		b2 = new FlatBtn(I18n.L("Anladım, devam et"));
		b2.Size = new Size(U.S(220f), U.S(40f));
		b2.Primary = true;
		FlatBtn flatBtn = b1;
		EventHandler value = (object param0, EventArgs param1) =>
		{
			if (GoBattery != null)
			{
				GoBattery(this, EventArgs.Empty);
			}
		};
		flatBtn.Click += value;
		b2.Click += (object param0, EventArgs param1) =>
		{
			if (Continue != null)
			{
				Continue(this, EventArgs.Empty);
			}
		};
		Controls.Add(b1);
		Controls.Add(b2);
		tm.Tick += (object param0, EventArgs param1) =>
		{
			Step();
		};
	}

	protected override void Dispose(bool d)
	{
		if (d)
		{
			tm.Dispose();
			if (snap != null)
			{
				snap.Dispose();
			}
		}
		base.Dispose(d);
	}

	public void SetSnap(Bitmap b)
	{
		if (snap != null)
		{
			snap.Dispose();
		}
		snap = b;
		Invalidate();
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		RectangleF cardRect = CardRect;
		b1.Location = new Point((int)(cardRect.X + cardRect.Width / 2f - (float)U.S(212f)), (int)(cardRect.Bottom - (float)U.S(60f)));
		b2.Location = new Point((int)(cardRect.X + cardRect.Width / 2f + (float)U.S(4f)), (int)(cardRect.Bottom - (float)U.S(60f)));
	}

	public void AnimIn()
	{
		outT = -1f;
		dirIn = true;
		an = Stopwatch.StartNew();
		FlatBtn flatBtn = b1;
		bool visible = (b2.Visible = false);
		flatBtn.Visible = visible;
		tm.Start();
	}

	public void AnimOut(MethodInvoker after)
	{
		done = after;
		dirIn = false;
		outT = 0f;
		an = Stopwatch.StartNew();
		FlatBtn flatBtn = b1;
		bool visible = (b2.Visible = false);
		flatBtn.Visible = visible;
		tm.Start();
	}

	private void Step()
	{
		if (an != null)
		{
			double totalMilliseconds = an.Elapsed.TotalMilliseconds;
			if (dirIn)
			{
				k = (float)Math.Min(1.0, totalMilliseconds / 320.0);
				if (k >= 1f)
				{
					an = null;
					FlatBtn flatBtn = b1;
					bool visible = (b2.Visible = true);
					flatBtn.Visible = visible;
					OnResize(EventArgs.Empty);
				}
			}
			else
			{
				outT = (float)Math.Min(1.0, totalMilliseconds / 480.0);
				k = 1f - outT;
				if (outT >= 1f)
				{
					an = null;
					tm.Stop();
					outT = -1f;
					MethodInvoker methodInvoker = done;
					done = null;
					methodInvoker?.Invoke();
					return;
				}
			}
		}
		if (!Visible)
		{
			if (!dirIn && an != null)
			{
				an = null;
				outT = -1f;
				tm.Stop();
				MethodInvoker methodInvoker2 = done;
				done = null;
				methodInvoker2?.Invoke();
			}
			else
			{
				tm.Stop();
			}
		}
		else
		{
			Invalidate();
		}
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);
		if (Visible)
		{
			tm.Start();
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		if (snap != null)
		{
			graphics.DrawImageUnscaled(snap, 0, 0);
		}
		else
		{
			graphics.Clear(T.Bg);
		}
		float num = (float)sw.Elapsed.TotalSeconds;
		float num2 = 1f - (float)Math.Pow(1f - k, 3.0);
		int alpha = (int)(153f * num2);
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, 8, 6, 12)))
		{
			graphics.FillRectangle(brush, ClientRectangle);
		}
		Color color = Color.FromArgb((int)(210f * num2), 245, 190, 30);
		Color color2 = Color.FromArgb((int)(210f * num2), 20, 18, 16);
		float num3 = U.S(16f);
		float num4 = U.S(22f);
		float num5 = num * (float)U.S(30f) % (num4 * 2f);
		float[] array = new float[2]
		{
			0f,
			(float)Height - num3
		};
		foreach (float num6 in array)
		{
			using (SolidBrush brush2 = new SolidBrush(color2))
			{
				graphics.FillRectangle(brush2, 0f, num6, Width, num3);
			}
			graphics.SetClip(new RectangleF(0f, num6, Width, num3));
			using (SolidBrush brush3 = new SolidBrush(color))
			{
				for (float num7 = (0f - num4) * 2f + num5; num7 < (float)Width + num4; num7 += num4 * 2f)
				{
					graphics.FillPolygon(brush3, new PointF[4]
					{
						new PointF(num7, num6 + num3),
						new PointF(num7 + num4, num6 + num3),
						new PointF(num7 + num4 + num3, num6),
						new PointF(num7 + num3, num6)
					});
				}
			}
			graphics.ResetClip();
		}
		RectangleF cardRect = CardRect;
		cardRect.Offset(0f, (float)(-U.S(30f)) * ((outT > 0f) ? outT : 0f) + (float)U.S(18f) * (1f - num2) * (float)(dirIn ? 1 : 0));
		U.FillRR(graphics, cardRect, U.S(16f), Color.FromArgb((int)(238f * num2), T.Card));
		using (Pen pen = new Pen(Color.FromArgb((int)(220f * num2), 230, 60, 60), U.S(2f)))
		{
			U.DrawRR(graphics, cardRect, U.S(16f), pen.Color, U.S(2f));
		}
		float num8 = 1f + 0.04f * (float)Math.Sin((double)num * 3.2);
		float num9 = ((outT > 0f) ? (1f + outT * 0.7f) : 1f);
		float num10 = (float)U.S(46f) * num8 * num9;
		float num11 = cardRect.X + cardRect.Width / 2f;
		float num12 = cardRect.Y + (float)U.S(72f);
		int num13 = (int)(255f * num2);
		using (SolidBrush brush4 = new SolidBrush(Color.FromArgb(num13 / 4, 230, 50, 50)))
		{
			graphics.FillEllipse(brush4, num11 - num10 * 1.35f, num12 - num10 * 1.35f, num10 * 2.7f, num10 * 2.7f);
		}
		U.TxtBox(graphics, "AI", T.H1, Color.FromArgb((int)((double)num13 * 0.55), 200, 200, 210), new RectangleF(num11 - num10, num12 - num10, num10 * 2f, num10 * 2f), StringAlignment.Center, StringAlignment.Center);
		using (Pen pen2 = new Pen(Color.FromArgb(num13, 235, 55, 55), U.S(8f)))
		{
			graphics.DrawEllipse(pen2, num11 - num10, num12 - num10, num10 * 2f, num10 * 2f);
			float num14 = num10 * 0.7071f;
			graphics.DrawLine(pen2, num11 - num14, num12 - num14, num11 + num14, num12 + num14);
		}
		Color c = Color.FromArgb(num13, 255, 255, 255);
		Color c2 = Color.FromArgb(num13, 190, 190, 200);
		U.TxtBox(graphics, I18n.L("NEXUS × AI kullanılamaz"), T.H1, c, new RectangleF(cardRect.X, num12 + num10 + (float)U.S(12f), cardRect.Width, U.S(32f)), StringAlignment.Center, StringAlignment.Near);
		U.TxtBox(graphics, I18n.L("Pil koruma yapay zekâsı NEXUS × AEGIS açık. İkisi aynı anda çalışırsa birbirinin ayarlarını bozar; bu yüzden AI kilitli."), T.Small, c2, new RectangleF(cardRect.X + (float)U.S(30f), num12 + num10 + (float)U.S(48f), cardRect.Width - (float)U.S(60f), U.S(40f)), StringAlignment.Center, StringAlignment.Near);
		U.TxtBox(graphics, I18n.L("\"Devam et\" AEGIS'i kapatır ve AI'yi kullanılabilir yapar."), T.Tiny, Color.FromArgb(num13, 245, 190, 30), new RectangleF(cardRect.X, cardRect.Bottom - (float)U.S(84f), cardRect.Width, U.S(18f)), StringAlignment.Center, StringAlignment.Near);
	}
}
