using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Nexus;

internal static class Sys
{
	private const string IFEO_CS2 = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\cs2.exe\\PerfOptions";

	private const string GPU_KEY = "Software\\Microsoft\\DirectX\\UserGpuPreferences";

	private const string LsApp = "AD2F1837.OMENLightStudio_v10z8vjag6ke6!AD2F1837.OMENLightStudio";

	public const string TaskName = "NEXUS_Baslangic";

	public const string OldTaskName = "GHOST_Baslangic";

	private static readonly string[,] Cs2Comp = new string[16, 2]
	{
		{ "fullscreen", "1" },
		{ "coop_fullscreen", "0" },
		{ "refreshrate_numerator", "240" },
		{ "refreshrate_denominator", "1" },
		{ "msaa_samples", "4" },
		{ "r_csgo_cmaa_enable", "0" },
		{ "videocfg_shadow_quality", "1" },
		{ "videocfg_dynamic_shadows", "1" },
		{ "videocfg_texture_detail", "1" },
		{ "videocfg_particle_detail", "0" },
		{ "videocfg_ao_detail", "0" },
		{ "videocfg_hdr_detail", "3" },
		{ "shaderquality", "0" },
		{ "r_texturefilteringquality", "3" },
		{ "videocfg_parallax_detail", "0" },
		{ "videocfg_fsr_detail", "0" }
	};

	private static readonly string[] OghProcs = new string[7] { "OmenCommandCenterBackground", "OmenCap", "omenmqtt", "OmenInstallMonitor", "OMEN Command Center", "OmenOverlay", "OmenCommandCenter" };

	private static readonly string[] OmenTaskPrefixes = new string[4] { "\\OmenOverlay", "\\OmenInstallMonitor", "\\LightStudioHelper", "\\OmenCommandCenter" };

	private static readonly string[] OldTasks = new string[2] { "VictusMiniControl_AdminBoot", "MiniOmenHub_AdminBoot" };

	public static string FindCs2()
	{
		List<string> list = new List<string>();
		try
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", null);
			if (value != null)
			{
				string text = Convert.ToString(value).Replace('/', '\\');
				list.Add(text);
				string path = Path.Combine(text, "steamapps\\libraryfolders.vdf");
				if (File.Exists(path))
				{
					foreach (Match item in Regex.Matches(File.ReadAllText(path), "\"path\"\\s+\"([^\"]+)\""))
					{
						list.Add(item.Groups[1].Value.Replace("\\\\", "\\"));
					}
				}
			}
		}
		catch
		{
		}
		list.Add("C:\\Program Files (x86)\\Steam");
		foreach (string item2 in list)
		{
			try
			{
				string text2 = Path.Combine(item2, "steamapps\\common\\Counter-Strike Global Offensive\\game\\bin\\win64\\cs2.exe");
				if (File.Exists(text2))
				{
					return text2;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static string Cs2VideoPath()
	{
		try
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", null);
			string path = ((value != null) ? Convert.ToString(value).Replace('/', '\\') : "C:\\Program Files (x86)\\Steam");
			string path2 = Path.Combine(path, "userdata");
			string result = null;
			DateTime dateTime = DateTime.MinValue;
			if (Directory.Exists(path2))
			{
				string[] directories = Directory.GetDirectories(path2);
				foreach (string path3 in directories)
				{
					string text = Path.Combine(path3, "730\\local\\cfg\\cs2_video.txt");
					if (File.Exists(text) && File.GetLastWriteTime(text) > dateTime)
					{
						result = text;
						dateTime = File.GetLastWriteTime(text);
					}
				}
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	private static string Cs2Get(string txt, string key)
	{
		Match match = Regex.Match(txt, "\"setting\\." + Regex.Escape(key) + "\"\\s+\"([^\"]*)\"");
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value;
	}

	public static bool Cs2Competitive(string path)
	{
		string txt = File.ReadAllText(path);
		for (int i = 0; i < Cs2Comp.GetLength(0); i++)
		{
			string text = Cs2Comp[i, 0];
			if (!text.StartsWith("refreshrate") && !(text == "coop_fullscreen") && Cs2Get(txt, text) != Cs2Comp[i, 1])
			{
				return false;
			}
		}
		return true;
	}

	public static string Cs2Summary(string path)
	{
		string txt = File.ReadAllText(path);
		return Cs2Get(txt, "defaultres") + "x" + Cs2Get(txt, "defaultresheight") + " · MSAA " + Cs2Get(txt, "msaa_samples") + "x · gölge " + Cs2Get(txt, "videocfg_shadow_quality");
	}

	public static void Cs2ApplyCompetitive(string path)
	{
		string text = path + ".omenbak";
		if (!File.Exists(text))
		{
			File.Copy(path, text);
		}
		string text2 = File.ReadAllText(path);
		for (int i = 0; i < Cs2Comp.GetLength(0); i++)
		{
			string text3 = Cs2Comp[i, 0];
			string text4 = Cs2Comp[i, 1];
			string pattern = "(\"setting\\." + Regex.Escape(text3) + "\"\\s+\")[^\"]*(\")";
			if (Regex.IsMatch(text2, pattern))
			{
				text2 = Regex.Replace(text2, pattern, "${1}" + text4 + "${2}");
				continue;
			}
			int num = text2.LastIndexOf('}');
			if (num > 0)
			{
				text2 = text2.Substring(0, num) + "\t\"setting." + text3 + "\"\t\t\"" + text4 + "\"\n" + text2.Substring(num);
			}
		}
		File.WriteAllText(path, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static bool Cs2RestoreBackup(string path)
	{
		string text = path + ".omenbak";
		if (!File.Exists(text))
		{
			return false;
		}
		File.Copy(text, path, overwrite: true);
		File.Delete(text);
		return true;
	}

	public static bool Cs2HighPriority()
	{
		return ReadDword(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\cs2.exe\\PerfOptions", "CpuPriorityClass", 0) == 3;
	}

	public static void SetCs2HighPriority(bool on)
	{
		if (on)
		{
			WriteDword(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\cs2.exe\\PerfOptions", "CpuPriorityClass", 3);
			WriteDword(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\cs2.exe\\PerfOptions", "IoPriority", 3);
			return;
		}
		Vault.RegDelete("HKLM", IFEO_CS2, "CpuPriorityClass");
		Vault.RegDelete("HKLM", IFEO_CS2, "IoPriority");
	}

	public static bool GpuPrefHigh(string exe)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\DirectX\\UserGpuPreferences");
			if (registryKey == null)
			{
				return false;
			}
			string[] valueNames = registryKey.GetValueNames();
			foreach (string text in valueNames)
			{
				if (string.Equals(text, exe, StringComparison.OrdinalIgnoreCase) && Convert.ToString(registryKey.GetValue(text)).Contains("GpuPreference=2"))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static void SetGpuPref(string exe, bool high)
	{
		GpuPref.Set(exe, high ? 2 : 0);
	}

	public static int ReadDword(RegistryKey root, string path, string name, int def)
	{
		try
		{
			using RegistryKey registryKey = root.OpenSubKey(path);
			if (registryKey == null)
			{
				return def;
			}
			object value = registryKey.GetValue(name);
			return (value == null) ? def : Convert.ToInt32(value);
		}
		catch
		{
			return def;
		}
	}

	public static void WriteDword(RegistryKey root, string path, string name, int v)
	{
		try
		{
			Vault.RegSet((root == Registry.LocalMachine) ? "HKLM" : "HKCU", path, name, v, RegistryValueKind.DWord);
		}
		catch
		{
		}
	}

	public static bool GameModeOn()
	{
		return ReadDword(Registry.CurrentUser, "Software\\Microsoft\\GameBar", "AutoGameModeEnabled", 1) == 1;
	}

	public static void SetGameMode(bool on)
	{
		WriteDword(Registry.CurrentUser, "Software\\Microsoft\\GameBar", "AutoGameModeEnabled", on ? 1 : 0);
	}

	public static bool DvrOff()
	{
		return ReadDword(Registry.CurrentUser, "System\\GameConfigStore", "GameDVR_Enabled", 1) == 0;
	}

	public static void SetDvrOff(bool off)
	{
		WriteDword(Registry.CurrentUser, "System\\GameConfigStore", "GameDVR_Enabled", (!off) ? 1 : 0);
		WriteDword(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\GameDVR", "AppCaptureEnabled", (!off) ? 1 : 0);
	}

	public static bool ThrottleOff(string exe)
	{
		return U.Run("powercfg.exe", "/powerthrottling list").IndexOf(exe, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	public static void SetThrottleOff(string exe, bool off)
	{
		U.Run("powercfg.exe", "/powerthrottling " + (off ? "disable" : "reset") + " /path \"" + exe + "\"");
	}

	public static void GpuClockReset()
	{
		string text = U.Smi();
		if (text != null)
		{
			U.Run(text, "-rgc");
			U.Run(text, "-rmc");
		}
	}

	public static bool HagsOn()
	{
		return ReadDword(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", "HwSchMode", 2) == 2;
	}

	public static void SetHags(bool on)
	{
		WriteDword(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", "HwSchMode", (!on) ? 1 : 2);
	}

	public static bool HvciOn()
	{
		return ReadDword(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity", "Enabled", 0) == 1;
	}

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
	private static extern bool SpiPtr(uint a, uint b, IntPtr c, uint d);

	// Ayar değil, şu an gerçekten çalışan durum (yeniden başlatma bekleyen değişikliği ayırt etmek için).
	public static bool? HvciRunning()
	{
		try
		{
			using System.Management.ManagementObjectSearcher searcher = new System.Management.ManagementObjectSearcher("root\\Microsoft\\Windows\\DeviceGuard", "SELECT SecurityServicesRunning FROM Win32_DeviceGuard");
			foreach (System.Management.ManagementObject item in searcher.Get())
			{
				if (item["SecurityServicesRunning"] is uint[] running)
				{
					return Array.IndexOf(running, 2u) >= 0;
				}
				return false;
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool AimOn()
	{
		try
		{
			string text = Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Mouse", "MouseSensitivity", "10"));
			string text2 = Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Keyboard", "KeyboardDelay", "1"));
			return !MouseAccelOn() && text == "10" && text2 == "0";
		}
		catch
		{
			return false;
		}
	}

	public static void SetAim(bool on)
	{
		SetMouseAccel(!on);
		try
		{
			Vault.RegSet("HKCU", "Control Panel\\Mouse", "MouseSensitivity", "10", RegistryValueKind.String);
			SpiPtr(113u, 0u, new IntPtr(10), 3u);
			Vault.RegSet("HKCU", "Control Panel\\Keyboard", "KeyboardDelay", on ? "0" : "1", RegistryValueKind.String);
			Vault.RegSet("HKCU", "Control Panel\\Keyboard", "KeyboardSpeed", "31", RegistryValueKind.String);
			SpiPtr(23u, (!on) ? 1u : 0u, IntPtr.Zero, 3u);
			SpiPtr(11u, 31u, IntPtr.Zero, 3u);
			Vault.RegSet("HKCU", "Control Panel\\Accessibility\\StickyKeys", "Flags", on ? "506" : "510", RegistryValueKind.String);
			Vault.RegSet("HKCU", "Control Panel\\Accessibility\\Keyboard Response", "Flags", on ? "122" : "126", RegistryValueKind.String);
			Vault.RegSet("HKCU", "Control Panel\\Accessibility\\ToggleKeys", "Flags", on ? "58" : "62", RegistryValueKind.String);
		}
		catch
		{
		}
	}

	// Geri alınan fare / klavye değerlerini oturum kapatmadan etkinleştirir.
	public static void ApplyInputFromRegistry()
	{
		int M(string name, int def) => int.TryParse(Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Mouse", name, def)), out var v) ? v : def;
		int K(string name, int def) => int.TryParse(Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Keyboard", name, def)), out var v) ? v : def;
		Native.SystemParametersInfo(4, 0, new int[3] { M("MouseThreshold1", 6), M("MouseThreshold2", 10), M("MouseSpeed", 1) }, 3);
		SpiPtr(113u, 0u, new IntPtr(M("MouseSensitivity", 10)), 3u);
		SpiPtr(23u, (uint)K("KeyboardDelay", 1), IntPtr.Zero, 3u);
		SpiPtr(11u, (uint)K("KeyboardSpeed", 31), IntPtr.Zero, 3u);
	}

	public static bool MouseAccelOn()
	{
		try
		{
			return Convert.ToString(Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Mouse", "MouseSpeed", "1")) != "0";
		}
		catch
		{
			return false;
		}
	}

	public static void SetMouseAccel(bool on)
	{
		try
		{
			Vault.RegSet("HKCU", "Control Panel\\Mouse", "MouseSpeed", on ? "1" : "0", RegistryValueKind.String);
			Vault.RegSet("HKCU", "Control Panel\\Mouse", "MouseThreshold1", on ? "6" : "0", RegistryValueKind.String);
			Vault.RegSet("HKCU", "Control Panel\\Mouse", "MouseThreshold2", on ? "10" : "0", RegistryValueKind.String);
			int[] vparam;
			if (on)
			{
				vparam = new int[3] { 6, 10, 1 };
			}
			else
			{
				int[] array = new int[3];
				vparam = array;
			}
			Native.SystemParametersInfo(4, 0, vparam, 3);
		}
		catch
		{
		}
	}

	public static bool Refresh(out int cur, out int max)
	{
		cur = (max = 0);
		try
		{
			Native.DEVMODE dm = new Native.DEVMODE
			{
				dmSize = (short)Marshal.SizeOf(typeof(Native.DEVMODE))
			};
			if (!Native.EnumDisplaySettings(null, -1, ref dm))
			{
				return false;
			}
			cur = dm.dmDisplayFrequency;
			int dmPelsWidth = dm.dmPelsWidth;
			int dmPelsHeight = dm.dmPelsHeight;
			int num = 0;
			while (true)
			{
				Native.DEVMODE dm2 = new Native.DEVMODE
				{
					dmSize = dm.dmSize
				};
				if (!Native.EnumDisplaySettings(null, num, ref dm2))
				{
					break;
				}
				if (dm2.dmPelsWidth == dmPelsWidth && dm2.dmPelsHeight == dmPelsHeight && dm2.dmDisplayFrequency > max)
				{
					max = dm2.dmDisplayFrequency;
				}
				num++;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static int wantHz;

	private static readonly object hzLock = new object();

	// Ekran modu değişimi 2 sn sürebiliyor (bütün pencereler haber alır): arayüzden çağrılınca arka planda yapılır.
	public static void SetRefreshAsync(int hz)
	{
		Interlocked.Exchange(ref wantHz, hz);
		U.Bg((object param0) =>
		{
			lock (hzLock)
			{
				int num = Interlocked.Exchange(ref wantHz, 0);
				if (num > 0)
				{
					SetRefresh(num);
				}
			}
		});
	}

	public static bool SetRefresh(int hz)
	{
		if (Refresh(out var before, out var _))
		{
			Vault.Touch("hz", before.ToString(), hz.ToString());
		}
		return ApplyHz(hz);
	}

	public static bool ApplyHz(int hz)
	{
		Native.DEVMODE dm = new Native.DEVMODE
		{
			dmSize = (short)Marshal.SizeOf(typeof(Native.DEVMODE))
		};
		if (!Native.EnumDisplaySettings(null, -1, ref dm))
		{
			return false;
		}
		dm.dmDisplayFrequency = hz;
		dm.dmFields = 4194304;
		return Native.ChangeDisplaySettings(ref dm, 1) == 0;
	}

	public static bool OghInstalled()
	{
		return U.Ps("(Get-AppxPackage AD2F1837.OMENCommandCenter).PackageFullName").Trim().Length > 0;
	}

	public static bool OghServiceOn()
	{
		return ReadDword(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\HPOmenCap", "Start", 4) != 4;
	}

	private static void NoteOmenService()
	{
		int start = ReadDword(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\HPOmenCap", "Start", -1);
		if (start >= 0)
		{
			Vault.Touch("svc|HPOmenCap", "D:" + start, "D:4");
		}
	}

	public static void RemoveOgh()
	{
		NoteOmenService();
		string[] oghProcs = OghProcs;
		foreach (string processName in oghProcs)
		{
			Process[] processesByName = Process.GetProcessesByName(processName);
			foreach (Process process in processesByName)
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				process.Dispose();
			}
		}
		U.Ps("Get-AppxPackage AD2F1837.OMENCommandCenter | Remove-AppxPackage");
		string[] array = U.Run("schtasks.exe", "/query /fo csv /nh").Split('\n');
		foreach (string input in array)
		{
			Match match = Regex.Match(input, "^\"(\\\\(OmenOverlay|OmenInstallMonitor)[^\"]*)\"");
			if (match.Success)
			{
				U.Run("schtasks.exe", "/delete /tn \"" + match.Groups[1].Value + "\" /f");
			}
		}
		U.Run("sc.exe", "stop HPOmenCap");
		U.Run("sc.exe", "config HPOmenCap start= disabled");
	}

	public static bool LightStudioPresent()
	{
		if (Process.GetProcessesByName("LightStudioHelper").Length > 0 || Process.GetProcessesByName("LightStudio-background").Length > 0)
		{
			return true;
		}
		return U.Ps("(Get-AppxPackage AD2F1837.OMENLightStudio).PackageFullName").Trim().Length > 0;
	}

	public static bool LightStudioRunning()
	{
		if (Process.GetProcessesByName("LightStudio-background").Length <= 0)
		{
			return Process.GetProcessesByName("LightStudioHelper").Length > 0;
		}
		return true;
	}

	public static void RemoveLightStudio()
	{
		PauseLightStudio();
		Vault.Touch("task|LightStudioHelper", "acik", "kapali");
		U.Run("schtasks.exe", "/change /tn LightStudioHelper /disable");
		U.Ps("Get-AppxPackage AD2F1837.OMENLightStudio | Remove-AppxPackage");
	}

	public static bool PauseLightStudio()
	{
		bool flag = false;
		string[] array = new string[3] { "LightStudio-ui", "LightStudio-background", "LightStudioHelper" };
		foreach (string processName in array)
		{
			Process[] processesByName = Process.GetProcessesByName(processName);
			foreach (Process process in processesByName)
			{
				flag = true;
				try
				{
					process.Kill();
				}
				catch
				{
				}
				process.Dispose();
			}
		}
		if (flag)
		{
			U.Run("schtasks.exe", "/end /tn LightStudioHelper");
		}
		return flag;
	}

	public static void ResumeLightStudio()
	{
		U.Run("schtasks.exe", "/run /tn LightStudioHelper");
		if (Process.GetProcessesByName("LightStudio-background").Length > 0)
		{
			return;
		}
		try
		{
			Process.Start("explorer.exe", "shell:AppsFolder\\AD2F1837.OMENLightStudio_v10z8vjag6ke6!AD2F1837.OMENLightStudio");
		}
		catch
		{
			return;
		}
		for (int i = 0; i < 30; i++)
		{
			Thread.Sleep(500);
			Process[] processesByName = Process.GetProcessesByName("LightStudio-ui");
			bool flag = Process.GetProcessesByName("LightStudio-background").Length > 0;
			if (processesByName.Length > 0 && flag)
			{
				Thread.Sleep(1500);
				Process[] array = processesByName;
				foreach (Process process in array)
				{
					try
					{
						process.CloseMainWindow();
					}
					catch
					{
					}
					process.Dispose();
				}
				break;
			}
			Process[] array2 = processesByName;
			foreach (Process process2 in array2)
			{
				process2.Dispose();
			}
		}
	}

	private static List<string> OmenTasks()
	{
		List<string> list = new List<string>();
		string[] array = U.Run("schtasks.exe", "/query /fo csv /nh").Split('\n');
		foreach (string input in array)
		{
			Match match = Regex.Match(input, "^\"(\\\\[^\"]+)\"");
			if (!match.Success)
			{
				continue;
			}
			string[] omenTaskPrefixes = OmenTaskPrefixes;
			foreach (string value in omenTaskPrefixes)
			{
				if (match.Groups[1].Value.StartsWith(value, StringComparison.OrdinalIgnoreCase) && !list.Contains(match.Groups[1].Value))
				{
					list.Add(match.Groups[1].Value);
				}
			}
		}
		return list;
	}

	public static int OmenLeftovers()
	{
		int num = 0;
		string s = U.Ps("(Get-AppxPackage AD2F1837.OMEN* | Measure-Object).Count").Trim();
		if (int.TryParse(s, out var result))
		{
			num += result;
		}
		if (OghServiceOn())
		{
			num++;
		}
		num += OmenTasks().Count;
		string[] oghProcs = OghProcs;
		foreach (string processName in oghProcs)
		{
			if (Process.GetProcessesByName(processName).Length > 0)
			{
				num++;
				break;
			}
		}
		return num;
	}

	public static void RemoveAllOmen()
	{
		NoteOmenService();
		PauseLightStudio();
		string[] oghProcs = OghProcs;
		foreach (string processName in oghProcs)
		{
			Process[] processesByName = Process.GetProcessesByName(processName);
			foreach (Process process in processesByName)
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				process.Dispose();
			}
		}
		U.Ps("Get-AppxPackage AD2F1837.OMEN* | Remove-AppxPackage");
		foreach (string item in OmenTasks())
		{
			U.Run("schtasks.exe", "/delete /tn \"" + item + "\" /f");
		}
		U.Run("sc.exe", "stop HPOmenCap");
		U.Run("sc.exe", "config HPOmenCap start= disabled");
	}

	public static void RestoreOgh()
	{
		U.Run("sc.exe", "config HPOmenCap start= auto");
		U.Run("sc.exe", "start HPOmenCap");
		try
		{
			Process.Start("ms-windows-store://search/?query=OMEN%20Gaming%20Hub");
		}
		catch
		{
		}
	}

	public static bool OldFound()
	{
		string[] oldTasks = OldTasks;
		foreach (string text in oldTasks)
		{
			U.Run("schtasks.exe", "/query /tn \"" + text + "\"", 4000, out var exit);
			if (exit == 0)
			{
				return true;
			}
		}
		if (U.Run("powercfg.exe", "/list").ToLowerInvariant().Contains("a0a0a0a0-1111-4111-8111"))
		{
			return true;
		}
		string[] array = new string[2] { "VictusMiniControl", "MiniOmenHub" };
		foreach (string processName in array)
		{
			if (Process.GetProcessesByName(processName).Length > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static void CleanupOld()
	{
		string[] array = new string[2] { "VictusMiniControl", "MiniOmenHub" };
		foreach (string processName in array)
		{
			Process[] processesByName = Process.GetProcessesByName(processName);
			foreach (Process process in processesByName)
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				process.Dispose();
			}
		}
		Process[] processesByName2 = Process.GetProcessesByName("LibreHardwareMonitor");
		foreach (Process process2 in processesByName2)
		{
			try
			{
				if (process2.MainModule.FileName.StartsWith("C:\\VictusTools", StringComparison.OrdinalIgnoreCase))
				{
					process2.Kill();
				}
			}
			catch
			{
			}
			process2.Dispose();
		}
		string[] oldTasks = OldTasks;
		foreach (string text in oldTasks)
		{
			U.Run("schtasks.exe", "/delete /tn \"" + text + "\" /f");
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			if (registryKey != null)
			{
				registryKey.DeleteValue("VictusMiniControl", throwOnMissingValue: false);
				registryKey.DeleteValue("MiniOmenHub", throwOnMissingValue: false);
			}
		}
		catch
		{
		}
		string input = U.Run("powercfg.exe", "/list").ToLowerInvariant();
		foreach (Match item in Regex.Matches(input, "a0a0a0a0-1111-4111-8111-[0-9a-f]{12}"))
		{
			U.Run("powercfg.exe", "/delete " + item.Value);
		}
		PowerCtl.RepairBalanced();
	}

	// Eski adlı (GHOST_Baslangic) görev varsa yeni adla (NEXUS.exe'yi gösterecek şekilde) yeniden kur.
	public static void MigrateTask()
	{
		// Yalnızca kurulu sürüm görevi taşır; derleme klasöründen açılan bir kopya görevi kendine yönlendirmesin.
		if (!Application.ExecutablePath.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			U.Run("schtasks.exe", "/query /tn \"" + OldTaskName + "\"", 4000, out var exit);
			if (exit == 0)
			{
				SetStartup(on: true);
			}
		}
		catch
		{
		}
	}

	public static bool StartupOn()
	{
		U.Run("schtasks.exe", "/query /tn \"" + TaskName + "\"", 4000, out var exit);
		return exit == 0;
	}

	public static bool SetStartup(bool on)
	{
		if (!on)
		{
			U.Run("schtasks.exe", "/delete /tn \"" + TaskName + "\" /f");
			U.Run("schtasks.exe", "/delete /tn \"" + OldTaskName + "\" /f");
			return true;
		}
		string text = SecurityElement.Escape(WindowsIdentity.GetCurrent().Name);
		string text2 = SecurityElement.Escape(Application.ExecutablePath);
		string contents = "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n  <RegistrationInfo><Description>NEXUS - oturum acilisinda tepside baslar</Description></RegistrationInfo>\r\n  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>" + text + "</UserId><Delay>PT5S</Delay></LogonTrigger></Triggers>\r\n  <Principals><Principal id=\"Author\"><UserId>" + text + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>\r\n  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>false</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings><AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><Hidden>false</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>4</Priority></Settings>\r\n  <Actions Context=\"Author\"><Exec><Command>" + text2 + "</Command><Arguments>--tray</Arguments></Exec></Actions>\r\n</Task>\r\n";
		string text3 = Path.Combine(Path.GetTempPath(), "NEXUS_task.xml");
		try
		{
			File.WriteAllText(text3, contents, Encoding.Unicode);
			U.Run("schtasks.exe", "/create /tn \"" + TaskName + "\" /xml \"" + text3 + "\" /f", 8000, out var exit);
			if (exit == 0)
			{
				U.Run("schtasks.exe", "/delete /tn \"" + OldTaskName + "\" /f");
			}
			return exit == 0;
		}
		catch
		{
			return false;
		}
		finally
		{
			try
			{
				File.Delete(text3);
			}
			catch
			{
			}
		}
	}
}
