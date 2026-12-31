using System.Windows.Forms;

namespace Nexus;

internal class LLabel : Label
{
	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = I18n.L(value);
		}
	}
}
