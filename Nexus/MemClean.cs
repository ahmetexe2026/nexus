using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class MemClean
{
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct TOKPRIV
	{
		public int Count;

		public long Luid;

		public int Attr;
	}

	private static bool privOk;

	public static DateTime Last = DateTime.MinValue;

	[DllImport("ntdll.dll")]
	private static extern int NtSetSystemInformation(int infoClass, ref int info, int length);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(IntPtr h, uint access, out IntPtr token);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string sys, string name, out long luid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(IntPtr tok, bool disableAll, ref TOKPRIV newState, int len, IntPtr prev, IntPtr retLen);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentProcess();

	private static void EnablePriv()
	{
		if (!privOk && OpenProcessToken(GetCurrentProcess(), 40u, out var token))
		{
			TOKPRIV newState = new TOKPRIV
			{
				Count = 1,
				Attr = 2
			};
			if (LookupPrivilegeValue(null, "SeProfileSingleProcessPrivilege", out newState.Luid))
			{
				privOk = AdjustTokenPrivileges(token, disableAll: false, ref newState, 0, IntPtr.Zero, IntPtr.Zero);
			}
		}
	}

	public static bool Purge()
	{
		try
		{
			EnablePriv();
			int info = 4;
			bool flag = NtSetSystemInformation(80, ref info, 4) == 0;
			if (flag)
			{
				Last = DateTime.Now;
			}
			return flag;
		}
		catch
		{
			return false;
		}
	}
}
