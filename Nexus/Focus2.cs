using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class Focus2
{
	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr h, IntPtr pid);

	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	private static extern bool AttachThreadInput(uint a, uint b, bool attach);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool IsHungAppWindow(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool BringWindowToTop(IntPtr h);

	[DllImport("user32.dll")]
	private static extern IntPtr SetFocus(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint f);

	public static void Force(IntPtr h)
	{
		try
		{
			SetWindowPos(h, new IntPtr(-1), 0, 0, 0, 0, 67u);
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow == h)
			{
				return;
			}
			// Önce doğrudan dene. Öndeki programın iş parçacığına bağlanmak, o program takılıysa NEXUS'u da donduruyordu (3,5 sn).
			SetForegroundWindow(h);
			if (GetForegroundWindow() == h || (foregroundWindow != IntPtr.Zero && IsHungAppWindow(foregroundWindow)))
			{
				return;
			}
			uint currentThreadId = GetCurrentThreadId();
			uint num = ((!(foregroundWindow == IntPtr.Zero)) ? GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero) : 0u);
			bool flag = num != 0 && num != currentThreadId && AttachThreadInput(currentThreadId, num, attach: true);
			try
			{
				BringWindowToTop(h);
				SetForegroundWindow(h);
				SetFocus(h);
			}
			finally
			{
				if (flag)
				{
					AttachThreadInput(currentThreadId, num, attach: false);
				}
			}
		}
		catch
		{
		}
	}

	[DllImport("user32.dll")]
	private static extern void keybd_event(byte vk, byte scan, uint flags, IntPtr extra);

	public static void Bring(IntPtr h)
	{
		try
		{
			keybd_event(18, 0, 0u, IntPtr.Zero);
			keybd_event(18, 0, 2u, IntPtr.Zero);
			Force(h);
			SetWindowPos(h, new IntPtr(-2), 0, 0, 0, 0, 83u);
		}
		catch
		{
		}
	}
}
