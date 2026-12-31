using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class ModeCard : Smooth
{
	public Mode M;

	public bool Active;

	public bool Hover;

	public bool Busy;

	public bool Locked;

	public string AiLine;

	public ModeCard(Mode m)
	{
		M = m;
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
		float rad = U.S(12f);
		U.FillRR(graphics, r, rad, (Hover && !Active) ? T.CardHi : T.Card);
		if (Active)
		{
			using (GraphicsPath path = U.RR(r, rad))
			{
				using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1f, r.Width, r.Height + 2f), U.A(M.Accent, 70), U.A(M.Accent, 0), 90f);
				graphics.FillPath(brush, path);
			}
			U.DrawRR(graphics, r, rad, M.Accent, U.S(2f));
		}
		else
		{
			U.DrawRR(graphics, r, rad, Hover ? U.A(M.Accent, 140) : T.Line, 1f);
		}
		int num = U.S(18f);
		int num2 = U.S(40f);
		for (int i = 0; i < 4; i++)
		{
			int num3 = U.S(8 + i * 5);
			using SolidBrush brush2 = new SolidBrush((i < M.Level) ? M.Accent : U.A(T.Dim, 80));
			graphics.FillRectangle(brush2, num + i * U.S(9f), num2 - num3, U.S(5f), num3);
		}
		if (Active)
		{
			string s;
			if (Busy)
			{
				s = "UYGULANIYOR";
			}
			else
			{
				s = (Locked ? "AI SEÇTİ" : "AKTİF");
			}
			U.Pill(graphics, s, T.Tiny, M.Accent, Width - U.S(14f), U.S(16f));
		}
		else if (Locked)
		{
			U.Pill(graphics, "AI KİLİTLİ", T.Tiny, T.Dim, Width - U.S(14f), U.S(16f));
		}
		U.Txt(graphics, M.Name, T.CardTitle, T.Text, U.S(15f), U.S(50f));
		U.Txt(graphics, M.Tag, T.Tiny, M.Accent, U.S(17f), U.S(78f));
		U.TxtBox(graphics, M.Desc, T.Small, T.Sub, new RectangleF(U.S(17f), U.S(98f), Width - U.S(32f), U.S(46f)), StringAlignment.Near, StringAlignment.Near);
		using (Pen pen = new Pen(T.Line))
		{
			graphics.DrawLine(pen, U.S(17f), Height - U.S(34f), Width - U.S(17f), Height - U.S(34f));
		}
		if (Active && !string.IsNullOrEmpty(AiLine))
		{
			using (SolidBrush brush3 = new SolidBrush(U.A(M.Accent, 40)))
			{
				graphics.FillRectangle(brush3, U.S(10f), Height - U.S(33f), Width - U.S(20f), U.S(26f));
			}
			U.TxtBox(graphics, AiLine, T.Tiny, M.Accent, new RectangleF(U.S(17f), Height - U.S(27f), Width - U.S(30f), U.S(16f)), StringAlignment.Near, StringAlignment.Near);
		}
		else
		{
			U.TxtBox(graphics, M.Spec, T.Tiny, T.Dim, new RectangleF(U.S(17f), Height - U.S(27f), Width - U.S(30f), U.S(16f)), StringAlignment.Near, StringAlignment.Near);
		}
	}
}
