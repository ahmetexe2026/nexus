using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class FsToggle : Smooth
{
	public bool Hover;

	public bool Full;

	public FsToggle(bool full)
	{
		Full = full;
		Cursor = Cursors.Hand;
		Size = new Size(U.S(34f), U.S(30f));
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
		if (Hover)
		{
			U.FillRR(graphics, r, U.S(8f), T.CardHi);
		}
		Color color = (Hover ? T.Red : T.Sub);
		float num = (float)Width / 2f;
		float num2 = (float)Height / 2f;
		float num3 = U.S(7f);
		float num4 = U.S(4f);
		using Pen pen = new Pen(color, Math.Max(1.5f, U.K * 1.6f));
		LineCap startCap = (pen.EndCap = LineCap.Round);
		pen.StartCap = startCap;
		float[] array = new float[4] { -1f, 1f, 1f, -1f };
		float[] array2 = new float[4] { -1f, -1f, 1f, 1f };
		for (int i = 0; i < 4; i++)
		{
			float num5 = num + array[i] * (Full ? (num3 - num4) : num3);
			float num6 = num2 + array2[i] * (Full ? (num3 - num4) : num3);
			float num7 = (Full ? array[i] : (0f - array[i]));
			float num8 = (Full ? array2[i] : (0f - array2[i]));
			graphics.DrawLine(pen, num5, num6, num5 + num7 * num4, num6);
			graphics.DrawLine(pen, num5, num6, num5, num6 + num8 * num4);
		}
	}
}
