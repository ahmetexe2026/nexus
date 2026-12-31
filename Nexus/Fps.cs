using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Nexus;

internal static class Fps
{
	private const uint FILE_MAP_READ = 4u;

	private const int MAX_PATH = 260;

	public const string RtssExe = "C:\\Program Files (x86)\\RivaTuner Statistics Server\\RTSS.exe";

	public static string LastSrc = "";

	public static string LastName = "";

	public static bool Running;

	private static int lastPid;

	private static readonly int selfPid = Process.GetCurrentProcess().Id;

	private static int startTried;

	private static int nPid;

	private static string nName = "";

	public static bool RtssInstalled
	{
		get
		{
			try
			{
				return File.Exists("C:\\Program Files (x86)\\RivaTuner Statistics Server\\RTSS.exe");
			}
			catch
			{
				return false;
			}
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr OpenFileMapping(uint access, bool inherit, string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr MapViewOfFile(IntPtr h, uint access, uint offHigh, uint offLow, UIntPtr bytes);

	[DllImport("kernel32.dll")]
	private static extern bool UnmapViewOfFile(IntPtr p);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(IntPtr h);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

	public static void EnsureRtss()
	{
		if (Interlocked.Exchange(ref startTried, 1) != 0)
		{
			return;
		}
		U.Bg((object param0) =>
		{
			try
			{
				if (File.Exists("C:\\Program Files (x86)\\RivaTuner Statistics Server\\RTSS.exe"))
				{
					Process[] processesByName = Process.GetProcessesByName("RTSS");
					bool flag = processesByName.Length > 0;
					Process[] array = processesByName;
					foreach (Process process in array)
					{
						process.Dispose();
					}
					if (!flag)
					{
						Process.Start(new ProcessStartInfo("C:\\Program Files (x86)\\RivaTuner Statistics Server\\RTSS.exe")
						{
							UseShellExecute = true,
							WindowStyle = ProcessWindowStyle.Minimized,
							WorkingDirectory = Path.GetDirectoryName("C:\\Program Files (x86)\\RivaTuner Statistics Server\\RTSS.exe")
						});
					}
				}
			}
			catch
			{
			}
		});
	}

	public static int Foreground()
	{
		int num = 0;
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != IntPtr.Zero && GetWindowThreadProcessId(foregroundWindow, out var pid) != 0)
			{
				num = (int)pid;
			}
		}
		catch
		{
		}
		if (num != 0 && num != selfPid)
		{
			lastPid = num;
		}
		FpsEtw.Start();
		int num2 = FpsEtw.ForPid(lastPid);
		if (num2 > 0)
		{
			LastName = PName(lastPid);
			Running = true;
			LastSrc = "Windows ölçümü";
			return num2;
		}
		int num3 = ForPid(lastPid);
		if (num3 > 0)
		{
			LastSrc = "RivaTuner";
			return num3;
		}
		int num4 = BusiestGame(out var pid2);
		if (num4 > 0)
		{
			LastName = PName(pid2);
			LastSrc = "Windows ölçümü";
			return num4;
		}
		return num3;
	}

	private static readonly Regex notGame = new Regex("^(dwm|explorer|brave|chrome|msedge|msedgewebview2|firefox|opera|discord|spotify|wallpaper64|wallpaper32|steamwebhelper|obs64|claude|whatsapp.*|nvidia overlay|GHOST|NEXUS)$", RegexOptions.IgnoreCase);

	// En çok kare üreten, masaüstü programı olmayan süreç (duvar kâğıdı oyun sanılıyordu).
	public static int BusiestGame(out int pid)
	{
		foreach (System.Collections.Generic.KeyValuePair<int, int> item in FpsEtw.Top())
		{
			string name = PName(item.Key);
			if (name.Length > 0 && !notGame.IsMatch(name))
			{
				pid = item.Key;
				return item.Value;
			}
		}
		pid = 0;
		return -1;
	}

	private static string PName(int pid)
	{
		if (pid == nPid)
		{
			return nName;
		}
		string result = "";
		try
		{
			using Process process = Process.GetProcessById(pid);
			result = process.ProcessName;
		}
		catch
		{
		}
		nPid = pid;
		nName = result;
		return result;
	}

	public static int ForPid(int pid)
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		Running = false;
		try
		{
			intPtr = OpenFileMapping(4u, inherit: false, "RTSSSharedMemoryV2");
			if (intPtr == IntPtr.Zero)
			{
				return -1;
			}
			intPtr2 = MapViewOfFile(intPtr, 4u, 0u, 0u, UIntPtr.Zero);
			if (intPtr2 == IntPtr.Zero)
			{
				return -1;
			}
			uint num = (uint)Marshal.ReadInt32(intPtr2, 0);
			uint num2 = (uint)Marshal.ReadInt32(intPtr2, 4);
			if (num != 1381258067 || num2 < 131072)
			{
				return -1;
			}
			Running = true;
			int num3 = Marshal.ReadInt32(intPtr2, 8);
			int num4 = Marshal.ReadInt32(intPtr2, 12);
			int num5 = Marshal.ReadInt32(intPtr2, 16);
			if (num3 < 288 || num5 <= 0 || num5 > 4096 || num4 <= 0)
			{
				return -1;
			}
			int num6 = -1;
			uint num7 = 0u;
			string lastName = "";
			for (int i = 0; i < num5; i++)
			{
				IntPtr intPtr3 = new IntPtr(intPtr2.ToInt64() + num4 + (long)i * (long)num3);
				int num8 = Marshal.ReadInt32(intPtr3, 0);
				if (num8 == 0)
				{
					continue;
				}
				int num9 = 264;
				uint num10 = (uint)Marshal.ReadInt32(intPtr3, num9 + 4);
				uint num11 = (uint)Marshal.ReadInt32(intPtr3, num9 + 8);
				uint num12 = (uint)Marshal.ReadInt32(intPtr3, num9 + 12);
				uint num13 = (uint)Marshal.ReadInt32(intPtr3, num9 + 16);
				int num14 = -1;
				if (num11 > num10 && num12 != 0)
				{
					num14 = (int)Math.Round(1000.0 * (double)num12 / (double)(num11 - num10));
				}
				else if (num13 != 0)
				{
					num14 = (int)Math.Round(1000000.0 / (double)num13);
				}
				if (num14 >= 0)
				{
					if (num8 == pid)
					{
						LastName = ReadName(intPtr3);
						return num14;
					}
					if (num11 >= num7)
					{
						num7 = num11;
						num6 = num14;
						lastName = ReadName(intPtr3);
					}
				}
			}
			if (num6 >= 0)
			{
				uint tickCount = (uint)Environment.TickCount;
				if (tickCount - num7 < 2000)
				{
					LastName = lastName;
					return num6;
				}
			}
			LastName = "";
			return -1;
		}
		catch
		{
			return -1;
		}
		finally
		{
			if (intPtr2 != IntPtr.Zero)
			{
				UnmapViewOfFile(intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				CloseHandle(intPtr);
			}
		}
	}

	public static bool Osd(string text)
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		try
		{
			intPtr = OpenFileMapping(983071u, inherit: false, "RTSSSharedMemoryV2");
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			intPtr2 = MapViewOfFile(intPtr, 983071u, 0u, 0u, UIntPtr.Zero);
			if (intPtr2 == IntPtr.Zero)
			{
				return false;
			}
			uint num = (uint)Marshal.ReadInt32(intPtr2, 0);
			uint num2 = (uint)Marshal.ReadInt32(intPtr2, 4);
			if (num != 1381258067 || num2 < 131072)
			{
				return false;
			}
			int num3 = Marshal.ReadInt32(intPtr2, 20);
			int num4 = Marshal.ReadInt32(intPtr2, 24);
			int num5 = Marshal.ReadInt32(intPtr2, 28);
			if (num3 < 512 || num4 <= 0 || num5 <= 0 || num5 > 64)
			{
				return false;
			}
			bool flag = num2 >= 131079 && num3 >= 4608;
			for (int i = 0; i < 2 && (i != 1 || text != null); i++)
			{
				for (int j = 0; j < num5; j++)
				{
					IntPtr e = new IntPtr(intPtr2.ToInt64() + num4 + (long)j * (long)num3);
					string text2 = Marshal.PtrToStringAnsi(new IntPtr(e.ToInt64() + 256)) ?? "";
					if ((i == 0) ? (text2 != "NEXUS") : (text2.Length != 0))
					{
						continue;
					}
					if (text == null)
					{
						Fill(e, 0, 256, null);
						Fill(e, 256, 256, null);
						if (flag)
						{
							Fill(e, 512, 4096, null);
						}
					}
					else
					{
						if (i == 1)
						{
							Fill(e, 256, 256, "NEXUS");
						}
						if (flag)
						{
							Fill(e, 512, 4096, text);
							Fill(e, 0, 256, null);
						}
						else
						{
							Fill(e, 0, 256, text);
						}
					}
					Marshal.WriteInt32(intPtr2, 32, Marshal.ReadInt32(intPtr2, 32) + 1);
					return true;
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (intPtr2 != IntPtr.Zero)
			{
				UnmapViewOfFile(intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				CloseHandle(intPtr);
			}
		}
	}

	private static void Fill(IntPtr e, int at, int len, string s)
	{
		byte[] array = new byte[len];
		if (s != null)
		{
			byte[] bytes = Encoding.Default.GetBytes(s);
			Array.Copy(bytes, array, Math.Min(bytes.Length, len - 1));
		}
		Marshal.Copy(array, 0, new IntPtr(e.ToInt64() + at), len);
	}

	private static string ReadName(IntPtr e)
	{
		byte[] array = new byte[260];
		Marshal.Copy(new IntPtr(e.ToInt64() + 4), array, 0, 260);
		int num = Array.IndexOf(array, (byte)0);
		if (num < 0)
		{
			num = 260;
		}
		string text = Encoding.Default.GetString(array, 0, num);
		try
		{
			text = Path.GetFileNameWithoutExtension(text);
		}
		catch
		{
		}
		return text;
	}
}
