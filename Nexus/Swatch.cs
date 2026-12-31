using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class Swatch : Smooth
{
	public Color C;

	public bool Hover;

	public Swatch(Color c)
	{
		C = c;
		Cursor = Cursors.Hand;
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

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		RectangleF r = new RectangleF(2f, 2f, Width - 5, Height - 5);
		U.FillRR(g, r, U.S(8f), C);
		U.DrawRR(g, r, U.S(8f), Hover ? Color.White : U.A(Color.White, 40), Hover ? 2f : 1f);
	}
}
