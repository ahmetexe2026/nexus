using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class BgGovernor
{
	private struct PPTS
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	private struct IOC
	{
		public ulong ReadOps;

		public ulong WriteOps;

		public ulong OtherOps;

		public ulong ReadBytes;

		public ulong WriteBytes;

		public ulong OtherBytes;
	}

	private const uint QUERY_LIMITED = 4096u;

	private const uint SET_INFO = 512u;

	private const uint NORMAL = 32u;

	private const uint BELOW = 16384u;

	private static readonly HashSet<string> never = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"System", "Idle", "Registry", "Memory Compression", "smss", "csrss", "wininit", "winlogon", "services", "lsass",
		"svchost", "dwm", "explorer", "sihost", "ctfmon", "fontdrvhost", "audiodg", "ShellExperienceHost", "StartMenuExperienceHost", "SearchHost",
		"TextInputHost", "RuntimeBroker", "taskhostw", "dllhost", "conhost", "WindowsTerminal", "OpenConsole", "LockApp", "SecurityHealthSystray", "SecurityHealthService",
		"MsMpEng", "NisSrv", "SgrmBroker", "WUDFHost", "spoolsv", "nvcontainer", "NVDisplay.Container", "nvsphelper64", "NVIDIA Overlay", "obs64",
		"Discord", "Spotify", "steam", "steamwebhelper", "EpicGamesLauncher", "Battle.net", "NEXUS", "GHOST", "OmenPerformans", "Taskmgr", "mmc",
		"powershell", "pwsh", "cmd", "claude", "node", "Code", "devenv", "msbuild", "csc", "java",
		// Kısayolla arka planda başlayıp hemen ekrana gelen araçlar: yavaşlatılırsa ilk ekran alıntısı kaçar.
		"SnippingTool", "ScreenClippingHost", "ScreenSketch", "ShareX", "Greenshot", "Lightshot", "PickerHost", "ApplicationFrameHost",
		"SystemSettings", "Widgets", "WidgetService", "PhoneExperienceHost", "CrossDeviceService", "Gozcu",
		"javaw", "python", "pythonw"
	};

	// Arka planda saatlerce iş yapan programlar (render, dışa aktarma, derleme, sıkıştırma). Verimli modda Windows bunları
	// 2,5 GHz'e sabitliyor; 30.12.2026'da Maya böyle yavaşlatılmış bulundu. Fişe takılıyken hiç dokunulmaz.
	private static readonly HashSet<string> work = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"AfterFX", "aerender", "AfterFXLib", "Adobe Premiere Pro", "Adobe Media Encoder", "AMEEncodingHost", "dynamiclinkmanager", "Photoshop", "Illustrator", "Adobe Audition", "CEPHtmlEngine",
		"3dsmax", "3dsmaxbatch", "3dsmaxcmd", "maya", "mayabatch", "Render", "vray", "vrayspawner", "V-Ray GPU", "kick", "arnold", "blender", "Cinema 4D", "houdini", "hython", "ZBrush", "Substance 3D Painter",
		"Cascadeur", "acad", "accoreconsole", "SLDWORKS", "Fusion360", "Unity", "UnityShaderCompiler", "UnrealEditor", "ShaderCompileWorker", "godot",
		"Resolve", "HandBrake", "HandBrakeCLI", "ffmpeg", "OBS", "WinRAR", "7zG", "7zFM", "7z", "ISCC", "cl", "link", "dotnet", "VBCSCompiler", "cargo", "rustc"
	};

	private static readonly Dictionary<int, ulong> lastIo = new Dictionary<int, ulong>();

	// İşlem başına toplam işlemci süresi (100 ns).
	private static readonly Dictionary<int, long> lastCpu = new Dictionary<int, long>();

	// Yavaşlatılan programlar: işlem numarası -> ad.
	private static readonly Dictionary<int, string> throttled = new Dictionary<int, string>();

	private static DateTime lastT = DateTime.MinValue;

	private static readonly object lk = new object();

	public static int Count;

	[DllImport("kernel32.dll")]
	private static extern bool SetProcessInformation(IntPtr h, int cls, ref PPTS info, int size);

	[DllImport("kernel32.dll")]
	private static extern bool GetProcessIoCounters(IntPtr h, out IOC c);

	[DllImport("kernel32.dll")]
	private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(IntPtr h);

	[DllImport("kernel32.dll")]
	private static extern bool GetProcessTimes(IntPtr h, out long create, out long exit, out long kernel, out long user);

	[DllImport("kernel32.dll")]
	private static extern bool SetPriorityClass(IntPtr h, uint pc);

	[DllImport("kernel32.dll")]
	private static extern uint GetPriorityClass(IntPtr h);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out int pid);

	private static bool Eco(int pid, bool on, bool lowPrio)
	{
		IntPtr intPtr = OpenProcess(4608u, inherit: false, pid);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			PPTS info = new PPTS
			{
				Version = 1u,
				ControlMask = (on ? 1u : 0u),
				StateMask = (on ? 1u : 0u)
			};
			bool result = SetProcessInformation(intPtr, 4, ref info, Marshal.SizeOf(typeof(PPTS)));
			if (lowPrio)
			{
				uint priorityClass = GetPriorityClass(intPtr);
				if (on && priorityClass == 32)
				{
					SetPriorityClass(intPtr, 16384u);
				}
				else if (!on && priorityClass == 16384)
				{
					SetPriorityClass(intPtr, 32u);
				}
			}
			return result;
		}
		finally
		{
			CloseHandle(intPtr);
		}
	}

	[DllImport("kernel32.dll")]
	private static extern bool GetProcessInformation(IntPtr h, int cls, ref PPTS info, int size);

	private static readonly HashSet<int> cleared = new HashSet<int>();

	// NEXUS zorla kapatıldıysa verimli modda kalmış iş programını bir kez serbest bırak.
	private static void ClearStale(int pid)
	{
		IntPtr intPtr = OpenProcess(QUERY_LIMITED, inherit: false, pid);
		if (intPtr == IntPtr.Zero)
		{
			return;
		}
		bool eco;
		try
		{
			PPTS info = new PPTS { Version = 1u };
			eco = GetProcessInformation(intPtr, 4, ref info, Marshal.SizeOf(typeof(PPTS))) && (info.ControlMask & info.StateMask & 1) == 1;
		}
		finally
		{
			CloseHandle(intPtr);
		}
		if (eco)
		{
			Eco(pid, on: false, lowPrio: true);
		}
	}

	private static ulong Io(int pid, out long cpu)
	{
		cpu = 0L;
		IntPtr intPtr = OpenProcess(4096u, inherit: false, pid);
		if (intPtr == IntPtr.Zero)
		{
			return 0uL;
		}
		try
		{
			if (GetProcessTimes(intPtr, out var _, out var _, out var kernel, out var user))
			{
				cpu = kernel + user;
			}
			IOC c;
			return GetProcessIoCounters(intPtr, out c) ? (c.ReadBytes + c.WriteBytes + c.OtherBytes) : 0;
		}
		finally
		{
			CloseHandle(intPtr);
		}
	}

	public static void Tick(HashSet<string> keep, bool battery)
	{
		lock (lk)
		{
			int pid = 0;
			try
			{
				GetWindowThreadProcessId(XNative.GetForegroundWindow(), out pid);
			}
			catch
			{
			}
			string value = "";
			try
			{
				if (pid > 0)
				{
					using Process process = Process.GetProcessById(pid);
					value = process.ProcessName;
				}
			}
			catch
			{
			}
			int num = 0;
			try
			{
				using Process process2 = Process.GetCurrentProcess();
				num = process2.SessionId;
			}
			catch
			{
			}
			double num2 = Math.Max(0.5, (DateTime.Now - lastT).TotalSeconds);
			lastT = DateTime.Now;
			HashSet<int> hashSet = new HashSet<int>();
			Process[] processes;
			try
			{
				processes = Process.GetProcesses();
			}
			catch
			{
				return;
			}
			Process[] array = processes;
			foreach (Process process3 in array)
			{
				try
				{
					int id = process3.Id;
					hashSet.Add(id);
					string processName = process3.ProcessName;
					bool flag = process3.SessionId == num && id != pid && !processName.Equals(value, StringComparison.OrdinalIgnoreCase) && !never.Contains(processName) && !keep.Contains(processName) && id > 8;
					bool heavy = work.Contains(processName);
					if (heavy && !battery)
					{
						flag = false;
						if (process3.SessionId == num && cleared.Add(id))
						{
							ClearStale(id);
						}
					}
					long cpu = 0L;
					ulong num3 = (flag ? Io(id, out cpu) : 0);
					bool flag2 = false;
					if (flag && lastIo.TryGetValue(id, out var value2) && num3 >= value2)
					{
						flag2 = (double)(num3 - value2) / num2 > 262144.0;
					}
					// Yeni görülen program en az bir tur izlenir; çalışan program (bir çekirdeğin üçte birinden fazlası) yavaşlatılmaz.
					// Pilde bu ayrıcalık yalnızca iş programlarınındır.
					bool seen = lastCpu.TryGetValue(id, out var cpu0);
					bool busy = seen && (double)(cpu - cpu0) / 1E7 / num2 >= 0.35 && (heavy || !battery);
					if (flag)
					{
						lastIo[id] = num3;
						lastCpu[id] = cpu;
					}
					bool flag3 = flag && seen && !flag2 && !busy;
					bool flag4 = throttled.ContainsKey(id);
					if (flag3 && !flag4)
					{
						Eco(id, on: true, lowPrio: true);
						throttled[id] = processName;
					}
					else if (!flag3 && flag4)
					{
						Eco(id, on: false, lowPrio: true);
						throttled.Remove(id);
					}
				}
				catch
				{
				}
				process3.Dispose();
			}
			foreach (int item in new List<int>(throttled.Keys))
			{
				if (!hashSet.Contains(item))
				{
					throttled.Remove(item);
				}
			}
			foreach (int item2 in new List<int>(lastIo.Keys))
			{
				if (!hashSet.Contains(item2))
				{
					lastIo.Remove(item2);
					lastCpu.Remove(item2);
				}
			}
			Count = throttled.Count;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern bool QueryFullProcessImageName(IntPtr h, int flags, System.Text.StringBuilder name, ref int size);

	// Tek işlemin adı, işlem listesini taramadan (Process.ProcessName ~9 ms, bu ~0,02 ms).
	public static string NameOf(int pid)
	{
		IntPtr intPtr = OpenProcess(QUERY_LIMITED, inherit: false, pid);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		try
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder(1024);
			int size = sb.Capacity;
			return QueryFullProcessImageName(intPtr, 0, sb, ref size) ? System.IO.Path.GetFileNameWithoutExtension(sb.ToString()) : null;
		}
		finally
		{
			CloseHandle(intPtr);
		}
	}

	public static void Fg()
	{
		lock (lk)
		{
			if (throttled.Count == 0)
			{
				return;
			}
			int pid = 0;
			try
			{
				GetWindowThreadProcessId(XNative.GetForegroundWindow(), out pid);
			}
			catch
			{
			}
			if (pid <= 0)
			{
				return;
			}
			// Adlar saklanır: her program için Process.GetProcessById bütün işlem listesini yeniden okuyordu
			// (60 program = 3 sn'de bir 550 ms işlemci, 30.12.2026'da ölçüldü).
			string value = NameOf(pid);
			if (value == null)
			{
				return;
			}
			foreach (KeyValuePair<int, string> item in new List<KeyValuePair<int, string>>(throttled))
			{
				if (item.Key == pid || item.Value.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					Eco(item.Key, on: false, lowPrio: true);
					throttled.Remove(item.Key);
				}
			}
			Count = throttled.Count;
		}
	}

	public static void RestoreAll()
	{
		lock (lk)
		{
			foreach (int item in new List<int>(throttled.Keys))
			{
				try
				{
					Eco(item, on: false, lowPrio: true);
				}
				catch
				{
				}
			}
			throttled.Clear();
			Count = 0;
		}
	}
}
