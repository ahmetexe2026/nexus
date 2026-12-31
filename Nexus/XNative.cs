using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class XNative
{
	public struct RBINFO
	{
		public int cbSize;

		public long Size;

		public long Items;
	}

	[DllImport("user32.dll")]
	public static extern bool DestroyIcon(IntPtr icon);

	[DllImport("user32.dll")]
	public static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);

	[DllImport("user32.dll")]
	public static extern bool UnregisterHotKey(IntPtr h, int id);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	[DllImport("ntdll.dll")]
	public static extern int NtSetTimerResolution(uint want, bool set, out uint cur);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern int SHQueryRecycleBin(string root, ref RBINFO info);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern int SHEmptyRecycleBin(IntPtr h, string root, uint flags);
}
