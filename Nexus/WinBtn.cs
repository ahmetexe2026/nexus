using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class WinBtn : Smooth
{
	public bool Close;

	public bool Hover;

	public WinBtn(bool close)
	{
		Close = close;
		Size = new Size(U.S(46f), U.S(36f));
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
		if (Hover)
		{
			using SolidBrush brush = new SolidBrush(Close ? Color.FromArgb(232, 17, 35) : T.CardHi);
			graphics.FillRectangle(brush, ClientRectangle);
		}
		float num = (float)Width / 2f;
		float num2 = (float)Height / 2f;
		float num3 = U.S(5f);
		using Pen pen = new Pen((Hover && Close) ? Color.White : T.Sub, Math.Max(1f, U.K));
		if (Close)
		{
			graphics.DrawLine(pen, num - num3, num2 - num3, num + num3, num2 + num3);
			graphics.DrawLine(pen, num - num3, num2 + num3, num + num3, num2 - num3);
		}
		else
		{
			graphics.DrawLine(pen, num - num3, num2, num + num3, num2);
		}
	}
}
