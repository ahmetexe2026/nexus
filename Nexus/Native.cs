using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Nexus;

internal static class Native
{
	public struct MEMSTAT
	{
		public uint dwLength;

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;
	}

	public struct DEVMODE
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;

		public short dmSpecVersion;

		public short dmDriverVersion;

		public short dmSize;

		public short dmDriverExtra;

		public int dmFields;

		public int dmPositionX;

		public int dmPositionY;

		public int dmDisplayOrientation;

		public int dmDisplayFixedOutput;

		public short dmColor;

		public short dmDuplex;

		public short dmYResolution;

		public short dmTTOption;

		public short dmCollate;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;

		public short dmLogPixels;

		public int dmBitsPerPel;

		public int dmPelsWidth;

		public int dmPelsHeight;

		public int dmDisplayFlags;

		public int dmDisplayFrequency;

		public int dmICMMethod;

		public int dmICMIntent;

		public int dmMediaType;

		public int dmDitherType;

		public int dmReserved1;

		public int dmReserved2;

		public int dmPanningWidth;

		public int dmPanningHeight;
	}

	public struct RECT
	{
		public int L;

		public int T;

		public int R;

		public int B;
	}

	public struct MONINFO
	{
		public int cbSize;

		public RECT rcMonitor;

		public RECT rcWork;

		public uint dwFlags;
	}

	[DllImport("powrprof.dll")]
	public static extern uint PowerWriteACValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerWriteDCValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerSetActiveScheme(IntPtr root, ref Guid scheme);

	[DllImport("powrprof.dll")]
	public static extern uint PowerSetActiveOverlayScheme(ref Guid overlay);

	[DllImport("powrprof.dll")]
	public static extern uint PowerSetUserConfiguredACPowerMode(ref Guid mode);

	[DllImport("powrprof.dll")]
	public static extern uint PowerSetUserConfiguredDCPowerMode(ref Guid mode);

	[DllImport("kernel32.dll")]
	public static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

	[DllImport("kernel32.dll")]
	public static extern bool GlobalMemoryStatusEx(ref MEMSTAT m);

	[DllImport("user32.dll")]
	public static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	public static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);

	[DllImport("dwmapi.dll")]
	public static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);

	[DllImport("user32.dll")]
	public static extern bool SystemParametersInfo(int action, int param, int[] vparam, int winIni);

	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	public static extern bool EnumDisplaySettings(string dev, int mode, ref DEVMODE dm);

	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	public static extern int ChangeDisplaySettings(ref DEVMODE dm, int flags);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

	[DllImport("user32.dll")]
	public static extern IntPtr GetShellWindow();

	[DllImport("user32.dll")]
	public static extern bool GetWindowRect(IntPtr h, out RECT r);

	[DllImport("user32.dll")]
	public static extern IntPtr MonitorFromWindow(IntPtr h, uint flags);

	[DllImport("user32.dll")]
	public static extern bool GetMonitorInfo(IntPtr mon, ref MONINFO mi);

	public static string Foreground(out bool fullscreen)
	{
		fullscreen = false;
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow == IntPtr.Zero || foregroundWindow == GetShellWindow())
			{
				return null;
			}
			GetWindowThreadProcessId(foregroundWindow, out var pid);
			if (pid == 0)
			{
				return null;
			}
			// Korumalı işlemde (bazı oyunlar) ad kısa yoldan okunamazsa eski yöntem kullanılır.
			string processName = BgGovernor.NameOf((int)pid);
			if (processName == null)
			{
				using Process process = Process.GetProcessById((int)pid);
				processName = process.ProcessName;
			}
			MONINFO mi = new MONINFO
			{
				cbSize = Marshal.SizeOf(typeof(MONINFO))
			};
			if (GetWindowRect(foregroundWindow, out var r) && GetMonitorInfo(MonitorFromWindow(foregroundWindow, 2u), ref mi))
			{
				fullscreen = r.L <= mi.rcMonitor.L && r.T <= mi.rcMonitor.T && r.R >= mi.rcMonitor.R && r.B >= mi.rcMonitor.B;
			}
			return processName;
		}
		catch
		{
			return null;
		}
	}

	public static void DragWindow(Form f)
	{
		ReleaseCapture();
		SendMessage(f.Handle, 161, (IntPtr)2, IntPtr.Zero);
	}
}
