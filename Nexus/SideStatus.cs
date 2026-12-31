using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class SideStatus : Smooth
{
	public string ModeName = "-";

	public string Line1 = "";

	public string Line2 = "";

	public Color ModeColor = T.Sub;

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Card, T.Line, U.S(10f));
		U.Txt(g, "AKTİF MOD", T.Tiny, T.Sub, U.S(14f), U.S(12f));
		U.Txt(g, ModeName, T.H2, ModeColor, U.S(13f), U.S(28f));
		U.Txt(g, Line1, T.Tiny, T.Dim, U.S(14f), U.S(56f));
		U.Txt(g, Line2, T.Tiny, T.Dim, U.S(14f), U.S(72f));
	}
}
