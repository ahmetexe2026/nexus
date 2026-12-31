using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class DarkColors : ProfessionalColorTable
{
	public override Color ToolStripDropDownBackground => T.Card;

	public override Color ImageMarginGradientBegin => T.Card;

	public override Color ImageMarginGradientMiddle => T.Card;

	public override Color ImageMarginGradientEnd => T.Card;

	public override Color MenuBorder => T.Line;

	public override Color MenuItemBorder => T.Line;

	public override Color MenuItemSelected => T.CardHi;

	public override Color SeparatorDark => T.Line;

	public override Color SeparatorLight => T.Card;

	public override Color CheckBackground => U.A(T.Red, 60);

	public override Color CheckSelectedBackground => U.A(T.Red, 90);
}
