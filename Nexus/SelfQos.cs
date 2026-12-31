using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class SelfQos
{
	private struct PPTS
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	[DllImport("kernel32.dll")]
	private static extern bool SetProcessInformation(IntPtr h, int cls, ref PPTS info, int size);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentProcess();

	public static void NoThrottle()
	{
		try
		{
			PPTS info = new PPTS
			{
				Version = 1u,
				ControlMask = 5u,
				StateMask = 0u
			};
			SetProcessInformation(GetCurrentProcess(), 4, ref info, Marshal.SizeOf(typeof(PPTS)));
		}
		catch
		{
		}
	}
}
