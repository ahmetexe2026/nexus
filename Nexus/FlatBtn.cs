using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class FlatBtn : Smooth
{
	public bool Primary;

	public bool Hover;

	public Color Accent = T.Red;

	public FlatBtn(string text)
	{
		Text = text;
		Cursor = Cursors.Hand;
		Size = new Size(U.S(118f), U.S(32f));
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

	protected override void OnTextChanged(EventArgs e)
	{
		Invalidate();
		base.OnTextChanged(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		Color fill;
		if (Enabled)
		{
			if (Primary)
			{
				fill = (Hover ? ControlPaint.Light(Accent, 0.2f) : Accent);
			}
			else
			{
				fill = (Hover ? T.CardHi : T.Bg);
			}
		}
		else
		{
			fill = T.Card;
		}
		U.FillRR(g, r, U.S(8f), Glass(fill));
		if (!Primary)
		{
			U.DrawRR(g, r, U.S(8f), (Hover && Enabled) ? U.A(Accent, 160) : T.Line, 1f);
		}
		string s = Text;
		Font bold = T.Bold;
		Color c;
		if (Enabled)
		{
			c = (Primary ? T.OnAccent : T.Text);
		}
		else
		{
			c = T.Dim;
		}
		U.TxtBox(g, s, bold, c, r, StringAlignment.Center, StringAlignment.Center);
	}
}
