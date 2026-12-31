using System.Windows.Forms;

namespace Nexus;

internal static class GhostBox
{
	public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
	{
		using GhostBoxForm ghostBoxForm = new GhostBoxForm(text, caption, buttons, icon);
		if (owner is Control { Visible: not false })
		{
			return ghostBoxForm.ShowDialog(owner);
		}
		ghostBoxForm.StartPosition = FormStartPosition.CenterScreen;
		return ghostBoxForm.ShowDialog();
	}

	public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons)
	{
		return Show(owner, text, caption, buttons, MessageBoxIcon.Asterisk);
	}

	public static bool Ask(IWin32Window owner, string caption, string text, string yes, string no, MessageBoxIcon icon)
	{
		using GhostBoxForm ghostBoxForm = new GhostBoxForm(text, caption, MessageBoxButtons.YesNo, icon, yes, no);
		Control control = owner as Control;
		if (control == null || !control.Visible)
		{
			ghostBoxForm.StartPosition = FormStartPosition.CenterScreen;
		}
		return ((control != null && control.Visible) ? ghostBoxForm.ShowDialog(owner) : ghostBoxForm.ShowDialog()) == DialogResult.Yes;
	}

	public static DialogResult Show(IWin32Window owner, string text, string caption)
	{
		return Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}
}
