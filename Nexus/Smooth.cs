using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Nexus;

internal class Smooth : Control
{
	public Smooth()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 15 && Prof.On)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			base.WndProc(ref m);
			Prof.Add("boya " + GetType().Name, stopwatch.Elapsed.TotalMilliseconds);
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	protected Graphics Prep(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		if (Parent is ArtPanel { HasArt: not false } artPanel)
		{
			artPanel.PaintUnder(graphics, this);
		}
		else
		{
			graphics.Clear((Parent != null) ? Parent.BackColor : T.Bg);
		}
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		return graphics;
	}

	protected Color Glass(Color fill)
	{
		if (!(Parent is ArtPanel { HasArt: not false }) || Controls.Count > 0 || fill.A < byte.MaxValue || !Cfg.GlassOn)
		{
			return fill;
		}
		return Color.FromArgb(T.IsDark ? 192 : 208, fill);
	}

	protected void PaintCard(Graphics g, Color fill, Color border, float rad)
	{
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		U.FillRR(g, r, rad, Glass(fill));
		U.DrawRR(g, r, rad, border, 1f);
	}
}
