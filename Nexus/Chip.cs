using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class Chip : Smooth
{
	public Color Dot = T.Green;

	public void Set(string text, Color dot)
	{
		Text = text;
		Dot = dot;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		U.FillRR(graphics, r, r.Height / 2f, Glass(T.Card));
		U.DrawRR(graphics, r, r.Height / 2f, T.Line, 1f);
		float num = U.S(8f);
		using (SolidBrush brush = new SolidBrush(Dot))
		{
			graphics.FillEllipse(brush, U.S(12f), ((float)Height - num) / 2f, num, num);
		}
		U.TxtBox(graphics, Text ?? "", T.Bold, T.Text, new RectangleF(U.S(26f), 0f, Width - U.S(32f), Height), StringAlignment.Near, StringAlignment.Center);
	}
}
