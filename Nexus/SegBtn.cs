using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class SegBtn : Smooth
{
	public string Title;

	public string Sub;

	public string Badge;

	public Color Accent;

	public bool Selected;

	public bool Hover;

	public SegBtn(string title, string sub, Color accent)
	{
		Title = title;
		Sub = sub;
		Accent = accent;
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

	protected override void OnEnabledChanged(EventArgs e)
	{
		Invalidate();
		base.OnEnabledChanged(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		RectangleF r = new RectangleF(1f, 1f, Width - 3, Height - 3);
		float rad = U.S(9f);
		Color c;
		if (Selected)
		{
			c = U.A(Accent, 40);
		}
		else
		{
			c = ((Hover && Enabled) ? T.CardHi : T.Bg);
		}
		U.FillRR(g, r, rad, c);
		float rad2 = U.S(9f);
		Color c2;
		if (Selected)
		{
			c2 = Accent;
		}
		else
		{
			c2 = ((Hover && Enabled) ? U.A(Accent, 130) : T.Line);
		}
		U.DrawRR(g, r, rad2, c2, Selected ? ((float)U.S(2f)) : 1f);
		Color c3;
		if (Enabled)
		{
			c3 = (Selected ? T.Text : T.Sub);
		}
		else
		{
			c3 = T.Dim;
		}
		U.Txt(g, Title, T.Bold, c3, U.S(14f), U.S(10f));
		if (!string.IsNullOrEmpty(Badge))
		{
			U.Pill(g, Badge, T.Tiny, T.Green, Width - U.S(10f), U.S(8f));
		}
		if (!string.IsNullOrEmpty(Sub))
		{
			U.TxtBox(g, Sub, T.Small, Selected ? Accent : T.Dim, new RectangleF(U.S(14f), U.S(30f), Width - U.S(24f), Height - U.S(32f)), StringAlignment.Near, StringAlignment.Near);
		}
	}
}
