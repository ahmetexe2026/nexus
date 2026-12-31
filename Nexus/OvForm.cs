using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Nexus;

internal class OvForm : Form
{
	public bool NoAct;

	protected override bool ShowWithoutActivation => NoAct;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 128;
			return createParams;
		}
	}

	public OvForm()
	{
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		BackColor = T.Card;
		ForeColor = T.Text;
		TopMost = true;
		KeyPreview = true;
		DoubleBuffered = true;
		Opacity = 0.0;
	}

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint f);

	public void KeepTop()
	{
		try
		{
			SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 83u);
		}
		catch
		{
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			int val = 2;
			Native.DwmSetWindowAttribute(Handle, 33, ref val, 4);
		}
		catch
		{
		}
		try
		{
			int val2 = T.Line.R | (T.Line.G << 8) | (T.Line.B << 16);
			Native.DwmSetWindowAttribute(Handle, 34, ref val2, 4);
		}
		catch
		{
		}
	}
}
