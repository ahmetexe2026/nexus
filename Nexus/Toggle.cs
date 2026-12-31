using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class Toggle : Smooth
{
	private bool on;

	private bool locked;

	public bool On
	{
		get
		{
			return on;
		}
		set
		{
			on = value;
			Invalidate();
		}
	}

	public bool Locked
	{
		get
		{
			return locked;
		}
		set
		{
			locked = value;
			Cursor = (value ? Cursors.No : Cursors.Hand);
			Invalidate();
		}
	}

	public event EventHandler Changed;

	public Toggle()
	{
		Size = new Size(U.S(44f), U.S(24f));
		Cursor = Cursors.Hand;
	}

	protected override void OnClick(EventArgs e)
	{
		if (!locked)
		{
			on = !on;
			Invalidate();
			if (Changed != null)
			{
				Changed(this, EventArgs.Empty);
			}
			base.OnClick(e);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		RectangleF rectangleF = new RectangleF(1f, 1f, Width - 3, Height - 3);
		bool flag = on && !locked;
		RectangleF r = rectangleF;
		float rad = rectangleF.Height / 2f;
		Color c;
		if (flag)
		{
			c = T.Red;
		}
		else
		{
			c = (locked ? U.A(T.Line, 120) : T.Line);
		}
		U.FillRR(graphics, r, rad, c);
		float num = rectangleF.Height - (float)U.S(6f);
		float num2 = (flag ? (rectangleF.Right - num - (float)U.S(3f)) : (rectangleF.X + (float)U.S(3f)));
		Color color;
		if (flag)
		{
			color = T.OnAccent;
		}
		else
		{
			color = (locked ? T.Dim : T.Sub);
		}
		using (SolidBrush brush = new SolidBrush(color))
		{
			graphics.FillEllipse(brush, num2, rectangleF.Y + (float)U.S(3f), num, num);
		}
		if (locked)
		{
			using (Pen pen = new Pen(T.Card, Math.Max(1f, U.S(1.5f))))
			{
				graphics.DrawLine(pen, num2 + num * 0.28f, rectangleF.Y + (float)U.S(3f) + num * 0.28f, num2 + num * 0.72f, rectangleF.Y + (float)U.S(3f) + num * 0.72f);
			}
		}
	}
}
