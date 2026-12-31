using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class DriveBar : Smooth
{
	public new string Name = "";

	public long Total;

	public long Free;

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Card, T.Line, U.S(10f));
		double num = ((Total > 0) ? (1.0 - (double)Free / (double)Total) : 0.0);
		Color c;
		if (num > 0.9)
		{
			c = T.Red;
		}
		else
		{
			c = ((num > 0.75) ? T.Amber : T.Green);
		}
		U.Txt(g, Name, T.Bold, T.Text, U.S(14f), U.S(10f));
		U.TxtBox(g, Cleaner.Size(Free) + " boş / " + Cleaner.Size(Total), T.Small, T.Sub, new RectangleF(U.S(14f), U.S(10f), Width - U.S(28f), U.S(18f)), StringAlignment.Far, StringAlignment.Near);
		RectangleF r = new RectangleF(U.S(14f), U.S(36f), Width - U.S(28f), U.S(10f));
		U.FillRR(g, r, r.Height / 2f, T.Line);
		if (num > 0.0)
		{
			U.FillRR(g, new RectangleF(r.X, r.Y, (float)((double)r.Width * num), r.Height), r.Height / 2f, c);
		}
		U.Txt(g, "%" + (num * 100.0).ToString("0") + " dolu", T.Tiny, c, U.S(14f), U.S(50f));
	}
}
