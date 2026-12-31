using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class LangBtn : Smooth
{
	public string Code;

	public string Label;

	public bool Selected;

	public bool Hover;

	public LangBtn(string code, string label)
	{
		Code = code;
		Label = label;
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
		Graphics graphics = Prep(e);
		RectangleF r = new RectangleF(1f, 1f, Width - 3, Height - 3);
		float rad = U.S(8f);
		Color c;
		if (Selected)
		{
			c = U.A(T.Red, 40);
		}
		else
		{
			c = (Hover ? T.CardHi : T.Bg);
		}
		U.FillRR(graphics, r, rad, c);
		float rad2 = U.S(8f);
		Color c2;
		if (Selected)
		{
			c2 = T.Red;
		}
		else
		{
			c2 = (Hover ? U.A(T.Red, 130) : T.Line);
		}
		U.DrawRR(graphics, r, rad2, c2, Selected ? ((float)U.S(2f)) : 1f);
		float num = U.S(13f);
		float num2 = U.S(19f);
		Diller.Flag(graphics, Code, new RectangleF(U.S(12f), ((float)Height - num) / 2f, num2, num));
		using Font font = new Font("Segoe UI", 9f * T.FontScale, Selected ? FontStyle.Bold : FontStyle.Regular);
		using SolidBrush brush = new SolidBrush(Selected ? T.Text : T.Sub);
		StringFormat stringFormat = new StringFormat();
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Trimming = StringTrimming.EllipsisCharacter;
		stringFormat.FormatFlags = StringFormatFlags.NoWrap;
		using StringFormat format = stringFormat;
		graphics.DrawString(Label, font, brush, new RectangleF(U.S(40f), 0f, Width - U.S(46f), Height), format);
	}
}
