using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class ListRow : Smooth
{
	public string Title;

	public string Sub;

	public new string Right;

	public Color RightColor = T.Text;

	public int TextLeft = 14;

	public ListRow(string title, string sub)
	{
		Title = title;
		Sub = sub;
		BackColor = T.Card;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Bg, T.Line, U.S(8f));
		float num = U.S(TextLeft);
		float num2 = Width - U.S(10f);
		foreach (Control control in Controls)
		{
			if ((float)control.Left > num)
			{
				num2 = Math.Min(num2, control.Left - U.S(10f));
			}
		}
		if (!string.IsNullOrEmpty(Sub))
		{
			U.TxtBox(g, Title, T.Bold, T.Text, new RectangleF(num, U.S(3f), num2 - num - (float)U.S(90f), U.S(18f)), StringAlignment.Near, StringAlignment.Near);
			U.TxtBox(g, Sub, T.Small, T.Dim, new RectangleF(num, U.S(20f), num2 - num - (float)U.S(90f), U.S(16f)), StringAlignment.Near, StringAlignment.Near);
		}
		else
		{
			U.TxtBox(g, Title, T.Bold, T.Text, new RectangleF(num, 0f, num2 - num - (float)U.S(90f), Height), StringAlignment.Near, StringAlignment.Center);
		}
		if (!string.IsNullOrEmpty(Right))
		{
			U.TxtBox(g, Right, T.Bold, RightColor, new RectangleF(num2 - (float)U.S(140f), 0f, U.S(140f), Height), StringAlignment.Far, StringAlignment.Center);
		}
	}
}
