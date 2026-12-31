using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

// Ekranın ortasında yalnızca görüntü olan bir nişangâh. Tıklamaları geçirir, odak almaz,
// oyuna / fareye / belleğe dokunmaz. Tam ekran (exclusive) oyunlarda görünmez:
// oyunda "pencereli tam ekran" kullanılmalı.
internal class Crosshair : Form
{
	public static readonly string[] Styles = new string[5] { "Artı", "Boşluklu artı", "Nokta", "Daire + nokta", "T şekli" };

	public int Style;

	public int Size2 = 8;

	public int Thick = 2;

	public int Gap = 3;

	public Color Color2 = Color.FromArgb(0, 255, 0);

	public bool Outline = true;

	private static Crosshair inst;

	private const int WS_EX_LAYERED = 0x80000;

	private const int WS_EX_TRANSPARENT = 0x20;

	private const int WS_EX_TOOLWINDOW = 0x80;

	private const int WS_EX_NOACTIVATE = 0x8000000;

	private const int WS_EX_TOPMOST = 0x8;

	private readonly Timer topTm = new Timer();

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);

	public static bool IsOn => inst != null && !inst.IsDisposed && inst.Visible;

	private Crosshair()
	{
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		TopMost = true;
		BackColor = Color.Magenta;
		TransparencyKey = Color.Magenta;
		DoubleBuffered = true;
		// Bazı oyunlar pencerenin üstüne çıkar: ara ara en üste geri al.
		topTm.Interval = 2000;
		topTm.Tick += (object s, EventArgs e) =>
		{
			try
			{
				SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x13);
			}
			catch
			{
			}
		};
	}

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams cp = base.CreateParams;
			cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_TOPMOST;
			return cp;
		}
	}

	public static void Apply(bool on, int style, int size, int thick, int gap, Color color, bool outline = true, int alpha = 100)
	{
		if (!on)
		{
			if (inst != null && !inst.IsDisposed)
			{
				inst.topTm.Stop();
				inst.Close();
				inst.Dispose();
			}
			inst = null;
			return;
		}
		if (inst == null || inst.IsDisposed)
		{
			inst = new Crosshair();
		}
		inst.Style = style;
		inst.Size2 = Math.Max(2, size);
		inst.Thick = Math.Max(1, thick);
		inst.Gap = Math.Max(0, gap);
		inst.Color2 = color;
		inst.Outline = outline;
		inst.Opacity = Math.Max(0.2, Math.Min(1.0, alpha / 100.0));
		int box = (inst.Size2 + inst.Gap + 4) * 2 + 2;
		Rectangle b = Screen.PrimaryScreen.Bounds;
		inst.Bounds = new Rectangle(b.X + b.Width / 2 - box / 2, b.Y + b.Height / 2 - box / 2, box, box);
		if (!inst.Visible)
		{
			inst.Show();
		}
		inst.topTm.Start();
		inst.Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		// Renk anahtarlı saydamlıkta yumuşatma kenarlarda pembe hale bırakır: keskin çiz.
		g.SmoothingMode = SmoothingMode.None;
		float cx = ClientSize.Width / 2;
		float cy = ClientSize.Height / 2;
		if (Outline)
		{
			Draw(g, cx, cy, Color.Black, 1);
		}
		Draw(g, cx, cy, Color2, 0);
	}

	private void Draw(Graphics g, float cx, float cy, Color c, int grow)
	{
		using SolidBrush br = new SolidBrush(c);
		int t = Thick + grow * 2;
		float h = (float)t / 2f;
		switch (Style)
		{
		case 0:
		case 1:
		{
			int gap = ((Style == 1) ? Gap : 0);
			int len = Size2 + grow;
			g.FillRectangle(br, cx - h, cy - gap - len, t, len + ((Style == 0) ? 0 : grow));
			g.FillRectangle(br, cx - h, cy + gap - ((Style == 0) ? 0 : grow), t, len + ((Style == 0) ? 0 : grow));
			g.FillRectangle(br, cx - gap - len, cy - h, len + ((Style == 0) ? 0 : grow), t);
			g.FillRectangle(br, cx + gap - ((Style == 0) ? 0 : grow), cy - h, len + ((Style == 0) ? 0 : grow), t);
			if (Style == 0)
			{
				g.FillRectangle(br, cx - h, cy - h, t, t);
			}
			break;
		}
		case 2:
			g.FillRectangle(br, cx - h - Thick / 2, cy - h - Thick / 2, t + Thick, t + Thick);
			break;
		case 4:
		{
			// T şekli: üst kol yok (kafa hizası açık kalır).
			int len = Size2 + grow;
			g.FillRectangle(br, cx - h, cy + Gap - grow, t, len + grow);
			g.FillRectangle(br, cx - Gap - len, cy - h, len + grow, t);
			g.FillRectangle(br, cx + Gap - grow, cy - h, len + grow, t);
			break;
		}
		default:
		{
			using (Pen pen = new Pen(c, t))
			{
				float r = Size2 + Gap;
				g.DrawEllipse(pen, cx - r, cy - r, r * 2f, r * 2f);
			}
			g.FillRectangle(br, cx - h, cy - h, t, t);
			break;
		}
		}
	}
}
