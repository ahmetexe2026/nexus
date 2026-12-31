using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class Card : Smooth
{
	public string Title = "";

	public string Desc = "";

	public Color TitleColor = T.Sub;

	public Card()
	{
		BackColor = T.Card;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Card, T.Line, U.S(10f));
		if (Title.Length > 0)
		{
			U.Txt(g, Title, T.Tiny, TitleColor, U.S(16f), U.S(12f));
		}
		if (Desc.Length > 0)
		{
			U.TxtBox(g, Desc, T.Small, T.Dim, new RectangleF(U.S(16f), U.S(28f), Width - U.S(32f), U.S(34f)), StringAlignment.Near, StringAlignment.Near);
		}
	}
}
