using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class ProfileCard : Smooth
{
	private static Font glyph;

	public GameProfile P;

	public bool Selected;

	public bool Active;

	public bool Hover;

	public bool AiOff;

	public bool Locked;

	public ProfileCard(GameProfile p)
	{
		P = p;
		Cursor = Cursors.Hand;
		if (glyph == null || Math.Abs(glyph.Size - 15f * T.FontScale) > 0.01f)
		{
			glyph = new Font("Segoe MDL2 Assets", 15f * T.FontScale);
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
		RectangleF r = new RectangleF(1f, 1f, Width - 3, Height - 3);
		float rad = U.S(11f);
		U.FillRR(graphics, r, rad, (Hover && !Selected) ? T.CardHi : T.Card);
		if (Selected)
		{
			using (GraphicsPath path = U.RR(r, rad))
			{
				using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1f, r.Width + 1f, r.Height + 2f), U.A(P.Accent, 60), U.A(P.Accent, 0), 0f);
				graphics.FillPath(brush, path);
			}
			U.DrawRR(graphics, r, rad, P.Accent, U.S(2f));
		}
		else
		{
			U.DrawRR(graphics, r, rad, Hover ? U.A(P.Accent, 140) : T.Line, 1f);
		}
		U.TxtBox(graphics, P.Glyph, glyph, P.Accent, new RectangleF(U.S(14f), U.S(12f), U.S(28f), U.S(28f)), StringAlignment.Center, StringAlignment.Center);
		U.Txt(graphics, P.Name, T.CardTitle, T.Text, U.S(48f), U.S(10f));
		U.Txt(graphics, P.Tag, T.Tiny, P.Accent, U.S(50f), U.S(34f));
		U.TxtBox(graphics, P.Desc, T.Small, T.Sub, new RectangleF(U.S(14f), U.S(54f), Width - U.S(26f), Height - U.S(58f)), StringAlignment.Near, StringAlignment.Near);
		if (Locked)
		{
			using (SolidBrush brush2 = new SolidBrush(U.A(T.Card, 150)))
			{
				graphics.FillRectangle(brush2, 2, 2, Width - 4, Height - 4);
			}
			U.Pill(graphics, P.Ai ? "AI KAPALI" : "AI YÖNETİYOR", T.Tiny, T.Dim, Width - U.S(12f), U.S(12f));
		}
		else if (Active)
		{
			U.Pill(graphics, "AKTİF", T.Tiny, T.Green, Width - U.S(12f), U.S(12f));
		}
		else if (Selected)
		{
			U.Pill(graphics, "VARSAYILAN", T.Tiny, P.Accent, Width - U.S(12f), U.S(12f));
		}
		else if (P.Ai)
		{
			U.Pill(graphics, AiOff ? "AI KAPALI" : "ÖNERİLEN", T.Tiny, AiOff ? T.Dim : T.Green, Width - U.S(12f), U.S(12f));
		}
	}
}
