using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class NavItem : Smooth
{
	public bool Selected;

	public bool Hover;

	public string Glyph;

	private static Font glyphFont;

	public NavItem(string text, string glyph)
	{
		Text = text;
		Glyph = glyph;
		Cursor = Cursors.Hand;
		if (glyphFont == null || Math.Abs(glyphFont.Size - 11f * T.FontScale) > 0.01f)
		{
			glyphFont = new Font("Segoe MDL2 Assets", 11f * T.FontScale);
		}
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
		Graphics graphics = Prep(e);
		RectangleF r = new RectangleF(0f, 0f, Width - 1, Height - 1);
		if (Selected || Hover)
		{
			U.FillRR(graphics, r, U.S(8f), Selected ? T.CardHi : U.A(T.CardHi, 140));
		}
		if (Selected)
		{
			using SolidBrush brush = new SolidBrush(T.Red);
			graphics.FillRectangle(brush, 0, U.S(10f), U.S(3f), Height - U.S(20f));
		}
		U.TxtBox(graphics, Glyph, glyphFont, Selected ? T.Red : T.Sub, new RectangleF(U.S(12f), 0f, U.S(26f), Height), StringAlignment.Center, StringAlignment.Center);
		U.TxtBox(graphics, Text, Selected ? T.Bold : T.Body, Selected ? T.Text : T.Sub, new RectangleF(U.S(44f), 0f, Width - U.S(48f), Height), StringAlignment.Near, StringAlignment.Center);
	}
}
