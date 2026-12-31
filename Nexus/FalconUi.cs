using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

// FALCON sekmesinin animasyonlu parçaları. Tek bir zamanlayıcı hepsini sürer ve
// yalnızca sayfa görünürken çalışır (oyunda / tepside işlemci harcamaz).
internal static class FalconAnim
{
	private static readonly Timer tm = new Timer { Interval = 33 };

	private static readonly List<KeyValuePair<Control, Func<bool>>> subs = new List<KeyValuePair<Control, Func<bool>>>();

	public static float T;

	static FalconAnim()
	{
		tm.Tick += (object s, EventArgs e) =>
		{
			T += 0.033f;
			subs.RemoveAll((KeyValuePair<Control, Func<bool>> kv) => kv.Key.IsDisposed);
			foreach (KeyValuePair<Control, Func<bool>> kv in subs)
			{
				Control c = kv.Key;
				if (c.Visible && !c.IsDisposed && (kv.Value == null || kv.Value()))
				{
					c.Invalidate();
				}
			}
		};
	}

	// busy: yalnızca true dönerken yeniden çizilir (null = sürekli).
	public static void Add(Control c, Func<bool> busy = null)
	{
		subs.Add(new KeyValuePair<Control, Func<bool>>(c, busy));
	}

	public static bool Running
	{
		get
		{
			return tm.Enabled;
		}
		set
		{
			if (value != tm.Enabled)
			{
				tm.Enabled = value;
			}
		}
	}
}

// Başlık: solda isim ve canlı değerler, sağda dönen radar / dürbün.
internal class FalconHero : Smooth
{
	public string Fps = "--";

	public string Low = "--";

	public string Stutter = "--";

	public string Src = "Oyun bekleniyor";

	public bool Live;

	private readonly float[] blipA = new float[3] { 0.7f, 2.4f, 4.3f };

	private readonly float[] blipR = new float[3] { 0.45f, 0.75f, 0.3f };

	public FalconHero()
	{
		FalconAnim.Add(this);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		float rad = U.S(14f);
		using (GraphicsPath p = U.RR(r, rad))
		{
			using LinearGradientBrush bg = new LinearGradientBrush(r, U.A(T.Red, 46), T.Card, LinearGradientMode.Horizontal);
			g.FillPath(bg, p);
			using Pen pen = new Pen(U.A(T.Red, 90), 1f);
			g.DrawPath(pen, p);
		}
		float t = FalconAnim.T;
		// Radar
		float cy = (float)Height / 2f;
		float R = (float)Height / 2f - U.S(14f);
		float cx = (float)Width - R - U.S(28f);
		using (Pen ring = new Pen(U.A(T.Red, 70), 1f))
		{
			for (int i = 1; i <= 3; i++)
			{
				float rr = R * (float)i / 3f;
				g.DrawEllipse(ring, cx - rr, cy - rr, rr * 2f, rr * 2f);
			}
			g.DrawLine(ring, cx - R, cy, cx + R, cy);
			g.DrawLine(ring, cx, cy - R, cx, cy + R);
		}
		float sweep = t * 90f % 360f;
		using (GraphicsPath pie = new GraphicsPath())
		{
			pie.AddPie(cx - R, cy - R, R * 2f, R * 2f, sweep - 50f, 50f);
			using PathGradientBrush pb = new PathGradientBrush(pie);
			pb.CenterPoint = new PointF(cx, cy);
			pb.CenterColor = U.A(T.Red, 150);
			pb.SurroundColors = new Color[1] { U.A(T.Red, 0) };
			g.FillPath(pb, pie);
		}
		double sw = (double)sweep * Math.PI / 180.0;
		using (Pen lead = new Pen(U.A(T.Red, 230), 2f))
		{
			g.DrawLine(lead, cx, cy, cx + (float)Math.Cos(sw) * R, cy + (float)Math.Sin(sw) * R);
		}
		for (int j = 0; j < blipA.Length; j++)
		{
			// Tarama çizgisi geçince parlayıp sönen noktalar.
			double d = (sw - (double)blipA[j]) % (Math.PI * 2.0);
			if (d < 0.0)
			{
				d += Math.PI * 2.0;
			}
			int a = (int)(255.0 * Math.Max(0.0, 1.0 - d / 3.0));
			if (a > 0)
			{
				float bx = cx + (float)Math.Cos(blipA[j]) * R * blipR[j];
				float by = cy + (float)Math.Sin(blipA[j]) * R * blipR[j];
				using SolidBrush bb = new SolidBrush(U.A(T.Text, a));
				g.FillEllipse(bb, bx - U.S(3f), by - U.S(3f), U.S(6f), U.S(6f));
			}
		}
		// Ortadaki nişangâh nabzı
		float pulse = 1f + 0.18f * (float)Math.Sin(t * 4f);
		using (Pen cp = new Pen(T.Red, 2f))
		{
			float k = U.S(7f) * pulse;
			g.DrawEllipse(cp, cx - k, cy - k, k * 2f, k * 2f);
		}
		// Yazılar
		float x = U.S(26f);
		U.Txt(g, "FALCON", T.Huge ?? T.H1, T.Text, x - U.S(3f), U.S(14f));
		U.Txt(g, "Akıcılık · nişan · odak", T.Small, T.Sub, x, U.S(64f));
		Chip(g, x, "FPS", Fps, T.Cyan);
		Chip(g, x + U.S(150f), "1% LOW", Low, T.Green);
		Chip(g, x + U.S(300f), "TAKILMA / 10 sn", Stutter, T.Amber);
		float sx = x + U.S(450f);
		float sw2 = cx - R - U.S(16f) - sx;
		if (sw2 > U.S(60f))
		{
			using SolidBrush dot = new SolidBrush(Live ? U.A(T.Green, 128 + (int)(127.0 * Math.Sin(t * 5f))) : T.Dim);
			g.FillEllipse(dot, sx, U.S(99f), U.S(8f), U.S(8f));
			U.TxtBox(g, Src, T.Tiny, T.Sub, new RectangleF(sx + U.S(14f), U.S(94f), sw2 - U.S(14f), U.S(44f)), StringAlignment.Near, StringAlignment.Near);
		}
	}

	private void Chip(Graphics g, float x, string k, string v, Color c)
	{
		U.Txt(g, k, T.Tiny, T.Dim, x, U.S(94f));
		U.Txt(g, v, T.H2, c, x - U.S(1f), U.S(108f));
	}
}

// Kare süresi grafiği: çubuklar sağdan sola kayar, takılmalar kırmızı.
internal class FrameGraph : Smooth
{
	public float[] Data = new float[0];

	public FrameGraph()
	{
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Card, T.Line, U.S(10f));
		float pad = U.S(12f);
		RectangleF a = new RectangleF(pad, U.S(30f), (float)Width - pad * 2f, (float)Height - U.S(40f));
		U.Txt(g, "KARE SÜRESİ (ms) · düz ve alçak çizgi = akıcı oyun", T.Tiny, T.Sub, pad, U.S(9f));
		float[] d = Data;
		if (d == null || d.Length < 2)
		{
			U.TxtBox(g, "Oyun açılınca burada canlı akar", T.Small, T.Dim, a, StringAlignment.Center, StringAlignment.Center);
			return;
		}
		float max = 40f;
		foreach (float f in d)
		{
			max = Math.Max(max, Math.Min(f, 120f));
		}
		using (Pen grid = new Pen(U.A(T.Line, 200), 1f))
		{
			grid.DashStyle = DashStyle.Dot;
			float[] array = new float[3] { 8.33f, 16.67f, 33.3f };
			foreach (float ms in array)
			{
				float y = a.Bottom - a.Height * ms / max;
				g.DrawLine(grid, a.X, y, a.Right, y);
				U.Txt(g, ms.ToString("0") + " ms", T.Tiny, T.Dim, a.Right - U.S(40f), y - U.S(14f));
			}
		}
		float[] sorted = (float[])d.Clone();
		Array.Sort(sorted);
		float med = sorted[sorted.Length / 2];
		float lim = Math.Max(25f, med * 2f);
		float bw = a.Width / (float)d.Length;
		using SolidBrush ok = new SolidBrush(U.A(T.Cyan, 190));
		using SolidBrush bad = new SolidBrush(T.Red);
		for (int i = 0; i < d.Length; i++)
		{
			float h = Math.Max(1f, a.Height * Math.Min(d[i], max) / max);
			g.FillRectangle((d[i] > lim) ? bad : ok, a.X + (float)i * bw, a.Bottom - h, Math.Max(1f, bw - 0.6f), h);
		}
	}
}

// Kayan vurgulu seçim çubuğu.
internal class ChoiceBar : Smooth
{
	public string[] Items = new string[0];

	public Color[] Swatches;

	private int index;

	private float pos;

	private int hover = -1;

	public event EventHandler Changed;

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = Math.Max(0, Math.Min(Count - 1, value));
			Invalidate();
		}
	}

	private int Count => (Swatches != null) ? Swatches.Length : Items.Length;

	public ChoiceBar()
	{
		FalconAnim.Add(this, () => Math.Abs(pos - (float)index) > 0.001f);
		Cursor = Cursors.Hand;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		int h = (Count == 0) ? (-1) : Math.Min(Count - 1, e.X * Count / Math.Max(1, Width));
		if (h != hover)
		{
			hover = h;
			Invalidate();
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		hover = -1;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnMouseClick(MouseEventArgs e)
	{
		if (Count > 0)
		{
			int i = Math.Min(Count - 1, e.X * Count / Math.Max(1, Width));
			if (i != index)
			{
				index = i;
				this.Changed?.Invoke(this, EventArgs.Empty);
			}
		}
		base.OnMouseClick(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		int n = Count;
		if (n == 0)
		{
			return;
		}
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		U.FillRR(g, r, U.S(8f), T.CardHi);
		float w = r.Width / (float)n;
		pos += ((float)index - pos) * 0.3f;
		if (Math.Abs(pos - (float)index) < 0.01f)
		{
			pos = index;
		}
		RectangleF sel = new RectangleF(r.X + pos * w + U.S(3f), r.Y + U.S(3f), w - U.S(6f), r.Height - U.S(6f));
		U.FillRR(g, sel, U.S(6f), (Swatches != null) ? U.A(T.Text, 40) : T.Red);
		for (int i = 0; i < n; i++)
		{
			RectangleF c = new RectangleF(r.X + (float)i * w, r.Y, w, r.Height);
			if (i == hover && i != index)
			{
				U.FillRR(g, new RectangleF(c.X + U.S(3f), c.Y + U.S(3f), c.Width - U.S(6f), c.Height - U.S(6f)), U.S(6f), U.A(T.Text, 14));
			}
			if (Swatches != null)
			{
				float s = Math.Min(c.Width, c.Height) * 0.45f;
				using SolidBrush b = new SolidBrush(Swatches[i]);
				g.FillEllipse(b, c.X + c.Width / 2f - s / 2f, c.Y + c.Height / 2f - s / 2f, s, s);
			}
			else
			{
				U.TxtBox(g, Items[i], T.Small, (i == index) ? T.OnAccent : T.Sub, c, StringAlignment.Center, StringAlignment.Center);
			}
		}
	}
}

// Nişangâh önizlemesi: sahte bir sahne üzerinde, ayar değişince kısa bir nabız.
internal class CrossPreview : Smooth
{
	public int Style;

	public int Size2 = 8;

	public int Thick = 2;

	public int Gap = 3;

	public Color Color2 = Color.Lime;

	public bool Outline = true;

	public int Alpha = 100;

	private float bump;

	public CrossPreview()
	{
		FalconAnim.Add(this);
	}

	public void Bump()
	{
		bump = 1f;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		using (GraphicsPath p = U.RR(r, U.S(10f)))
		{
			// Gökyüzü / zemin hissi veren sade bir sahne
			using LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(70, 110, 150), Color.FromArgb(150, 130, 95), LinearGradientMode.Vertical);
			g.FillPath(b, p);
			g.SetClip(p);
			using (SolidBrush hill = new SolidBrush(Color.FromArgb(90, 120, 80)))
			{
				g.FillEllipse(hill, r.X - r.Width * 0.2f, r.Y + r.Height * 0.62f, r.Width * 0.9f, r.Height * 0.8f);
				g.FillEllipse(hill, r.X + r.Width * 0.45f, r.Y + r.Height * 0.68f, r.Width * 0.9f, r.Height * 0.8f);
			}
			float sway = (float)Math.Sin(FalconAnim.T * 1.3f) * U.S(18f);
			using (SolidBrush tg = new SolidBrush(Color.FromArgb(60, 40, 40)))
			{
				g.FillRectangle(tg, r.X + r.Width / 2f + sway - U.S(6f), r.Y + r.Height / 2f - U.S(4f), U.S(12f), U.S(30f));
				g.FillEllipse(tg, r.X + r.Width / 2f + sway - U.S(6f), r.Y + r.Height / 2f - U.S(16f), U.S(12f), U.S(12f));
			}
			g.ResetClip();
			using Pen pen = new Pen(T.Line, 1f);
			g.DrawPath(pen, p);
		}
		bump *= 0.85f;
		float k = 1f + bump * 0.6f;
		g.SmoothingMode = SmoothingMode.None;
		float cx = (float)(Width / 2);
		float cy = (float)(Height / 2);
		if (Outline)
		{
			Draw(g, cx, cy, Color.FromArgb(Alpha * 255 / 100, Color.Black), 1, k);
		}
		Draw(g, cx, cy, Color.FromArgb(Alpha * 255 / 100, Color2), 0, k);
	}

	private void Draw(Graphics g, float cx, float cy, Color c, int grow, float k)
	{
		using SolidBrush br = new SolidBrush(c);
		float t = (float)(Thick + grow * 2);
		float h = t / 2f;
		float len = (float)Size2 * k + (float)grow;
		float gap = ((Style == 1) ? ((float)Gap * k) : 0f);
		switch (Style)
		{
		case 0:
		case 1:
			g.FillRectangle(br, cx - h, cy - gap - len, t, len);
			g.FillRectangle(br, cx - h, cy + gap, t, len);
			g.FillRectangle(br, cx - gap - len, cy - h, len, t);
			g.FillRectangle(br, cx + gap, cy - h, len, t);
			break;
		case 2:
			g.FillRectangle(br, cx - h - (float)(Thick / 2), cy - h - (float)(Thick / 2), t + (float)Thick, t + (float)Thick);
			break;
		case 4:
		{
			float tg = (float)Gap * k;
			g.FillRectangle(br, cx - h, cy + tg, t, len);
			g.FillRectangle(br, cx - tg - len, cy - h, len, t);
			g.FillRectangle(br, cx + tg, cy - h, len, t);
			break;
		}
		default:
		{
			using (Pen pen = new Pen(c, t))
			{
				float r = ((float)Size2 + (float)Gap) * k;
				g.DrawEllipse(pen, cx - r, cy - r, r * 2f, r * 2f);
			}
			g.FillRectangle(br, cx - h, cy - h, t, t);
			break;
		}
		}
	}
}

// Başlık şeridi açılırken soldan sağa dolan vurgu çizgili kart.
internal class FCard : Smooth
{
	public string Title = "";

	public string Desc = "";

	public Color Accent = T.Red;

	private float reveal = 1f;

	private DateTime start;

	private int delay;

	public FCard()
	{
		BackColor = T.Card;
		FalconAnim.Add(this, () => reveal < 1f);
	}

	public void Reveal(int delayMs)
	{
		reveal = 0f;
		delay = delayMs;
		start = DateTime.Now;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Card, T.Line, U.S(12f));
		if (reveal < 1f && (DateTime.Now - start).TotalMilliseconds > (double)delay)
		{
			reveal = Math.Min(1f, reveal + (1f - reveal) * 0.18f + 0.01f);
		}
		float ease = 1f - (1f - reveal) * (1f - reveal);
		float w = ((float)Width - U.S(32f)) * ease;
		using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(U.S(16f), 0f, Math.Max(1f, w), 2f), Accent, U.A(Accent, 0), LinearGradientMode.Horizontal))
		{
			g.FillRectangle(b, U.S(16f), U.S(36f), Math.Max(1f, w), U.S(2f));
		}
		U.Txt(g, Title, T.Bold ?? T.Small, U.A(T.Text, 120 + (int)(135f * ease)), U.S(16f), U.S(12f));
		if (Desc.Length > 0)
		{
			U.TxtBox(g, Desc, T.Small, T.Dim, new RectangleF(U.S(16f), U.S(44f), (float)Width - U.S(32f), U.S(36f)), StringAlignment.Near, StringAlignment.Near);
		}
	}
}
