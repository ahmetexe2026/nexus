using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Nexus;

public static class HwInfo
{
	public static string CpuName = "";

	public static string CpuVendor = "";

	public static string Maker = "";

	public static string Model = "";

	public static string Board = "";

	public static int Family = -1;

	public static int ModelNo = -1;

	public static bool IsAmd;

	public static bool IsIntel;

	public static List<string> Gpus = new List<string>();

	public static bool HasNvidia;

	public static bool HasAmdGpu;

	public static bool HasIntelGpu;

	public static long VramMb = -1L;

	public static int SmuSet;

	public static bool SmuVerified;

	public static string Aile = "";

	public static bool IsHp;

	// Düşük güçlü (U serisi) işlemci: H serisine göre yazılmış watt sınırları uygulanmaz.
	public static bool LowPower;

	public static bool IsOmen;

	private static bool done;

	private static readonly object lk = new object();

	public static readonly HashSet<string> Sim = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	public static bool SimHas(string k)
	{
		return Sim.Contains(k);
	}

	private static string Rs(RegistryKey k, string n)
	{
		try
		{
			object obj = k?.GetValue(n);
			return (obj == null) ? "" : obj.ToString().Trim();
		}
		catch
		{
			return "";
		}
	}

	public static void Detect()
	{
		lock (lk)
		{
			if (done)
			{
				return;
			}
			done = true;
			try
			{
				using RegistryKey k = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
				CpuName = Rs(k, "ProcessorNameString");
				CpuVendor = Rs(k, "VendorIdentifier");
				string text = Rs(k, "Identifier");
				string[] array = text.Split(' ');
				for (int i = 0; i + 1 < array.Length; i++)
				{
					if (array[i] == "Family" && int.TryParse(array[i + 1], out var result))
					{
						Family = result;
					}
					if (array[i] == "Model" && int.TryParse(array[i + 1], out result))
					{
						ModelNo = result;
					}
				}
			}
			catch
			{
			}
			try
			{
				using RegistryKey k2 = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
				Maker = Rs(k2, "SystemManufacturer");
				Model = Rs(k2, "SystemProductName");
				Board = Rs(k2, "BaseBoardProduct");
			}
			catch
			{
			}
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\{4d36e968-e325-11ce-bfc1-08002be10318}");
				if (registryKey != null)
				{
					string[] subKeyNames = registryKey.GetSubKeyNames();
					foreach (string text2 in subKeyNames)
					{
						if (text2.Length != 4)
						{
							continue;
						}
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text2);
						string text3 = Rs(registryKey2, "DriverDesc");
						if (text3.Length == 0 || text3.IndexOf("Basic", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Remote", StringComparison.OrdinalIgnoreCase) >= 0 || Gpus.Contains(text3))
						{
							continue;
						}
						Gpus.Add(text3);
						long num = -1L;
						try
						{
							object value = registryKey2.GetValue("HardwareInformation.qwMemorySize");
							if (value is long)
							{
								num = (long)value;
							}
							else if (value is byte[] && ((byte[])value).Length >= 8)
							{
								num = BitConverter.ToInt64((byte[])value, 0);
							}
							if (num <= 0)
							{
								value = registryKey2.GetValue("HardwareInformation.MemorySize");
								if (value is int)
								{
									num = (uint)(int)value;
								}
								else if (value is byte[] && ((byte[])value).Length >= 4)
								{
									num = BitConverter.ToUInt32((byte[])value, 0);
								}
							}
						}
						catch
						{
						}
						if (num > 0)
						{
							VramMb = Math.Max(VramMb, num / 1048576);
						}
					}
				}
			}
			catch
			{
			}
			foreach (string gpu in Gpus)
			{
				string text4 = gpu.ToUpperInvariant();
				if (text4.Contains("NVIDIA") || text4.Contains("GEFORCE") || text4.Contains("RTX") || text4.Contains("QUADRO"))
				{
					HasNvidia = true;
				}
				else if (text4.Contains("RADEON") || text4.Contains("AMD"))
				{
					HasAmdGpu = true;
				}
				else if (text4.Contains("INTEL") || text4.Contains("ARC"))
				{
					HasIntelGpu = true;
				}
			}
			IsAmd = CpuVendor == "AuthenticAMD";
			IsIntel = CpuVendor == "GenuineIntel";
			if (SimHas("intel"))
			{
				IsAmd = false;
				IsIntel = true;
				CpuVendor = "GenuineIntel";
				CpuName = "Intel(R) Core(TM) i7-12700H (sim)";
				Family = 6;
				ModelNo = 154;
			}
			if (SimHas("amdold"))
			{
				Family = 23;
				ModelNo = 96;
				CpuName = "AMD Ryzen 7 4800H (sim)";
			}
			if (SimHas("amddesk"))
			{
				Family = 25;
				ModelNo = 33;
				CpuName = "AMD Ryzen 7 5800X (sim)";
			}
			if (SimHas("nonv"))
			{
				HasNvidia = false;
				HasAmdGpu = true;
				Gpus.Clear();
				Gpus.Add("AMD Radeon RX 6600M (sim)");
			}
			if (SimHas("nohp"))
			{
				Maker = "LENOVO (sim)";
				Model = "Legion 5 (sim)";
				Board = "";
			}
			string text5 = Maker.ToUpperInvariant();
			IsHp = text5.Contains("HP") || text5.Contains("HEWLETT");
			IsOmen = IsHp && (Model.ToUpperInvariant().Contains("OMEN") || Model.ToUpperInvariant().Contains("VICTUS"));
			LowPower = Regex.IsMatch(CpuName, "\\b\\d{3,5}U\\b");
			SmuSet = 0;
			SmuVerified = false;
			Aile = (IsIntel ? "Intel" : "");
			if (IsAmd)
			{
				int family = Family;
				int modelNo = ModelNo;
				if (family == 25 && modelNo >= 112 && modelNo <= 127)
				{
					SmuSet = 2;
					SmuVerified = true;
					Aile = ((modelNo >= 117) ? "Hawk Point" : "Phoenix");
				}
				else if (family == 25 && modelNo >= 64 && modelNo <= 79)
				{
					SmuSet = 2;
					Aile = "Rembrandt";
				}
				else if (family == 23 && modelNo == 144)
				{
					SmuSet = 2;
					Aile = "Van Gogh";
				}
				else if (family == 23 && modelNo == 160)
				{
					SmuSet = 2;
					Aile = "Mendocino";
				}
				else if (family == 25 && modelNo == 80)
				{
					SmuSet = 1;
					Aile = "Cezanne";
				}
				else if (family == 23 && (modelNo == 96 || modelNo == 104))
				{
					SmuSet = 1;
					Aile = ((modelNo == 96) ? "Renoir" : "Lucienne");
				}
				else if (family == 23 && (modelNo == 17 || modelNo == 24 || modelNo == 32))
				{
					SmuSet = 1;
					Aile = modelNo switch
					{
						17 => "Raven Ridge", 
						32 => "Dali", 
						_ => "Picasso", 
					};
				}
				else
				{
					Aile = "AMD (aile " + family.ToString("X") + "h model " + modelNo.ToString("X") + "h)";
				}
			}
		}
	}

	private static string Clean(string s, params string[] drop)
	{
		foreach (string pattern in drop)
		{
			s = Regex.Replace(s, pattern, " ", RegexOptions.IgnoreCase);
		}
		return Regex.Replace(s, "\\s+", " ").Trim();
	}

	public static string ShortModel()
	{
		Detect();
		string text = Clean(Model, "\\bby HP\\b", "\\bGaming\\b", "\\bLaptop\\b", "\\bNotebook\\b", "\\bPC\\b", "\\(sim\\)");
		if (text.Length == 0)
		{
			text = Clean(Maker, "\\(sim\\)");
		}
		if (text.Length <= 24)
		{
			return text;
		}
		return text.Substring(0, 24).Trim();
	}

	public static string ShortCpu()
	{
		Detect();
		string text = Clean(CpuName, "\\(R\\)", "\\(TM\\)", "\\bAMD\\b", "\\bIntel\\b", "\\bw/.*$", "\\bwith\\b.*$", "\\b\\d+-Core Processor\\b", "\\bProcessor\\b", "\\bCPU\\b.*$", "\\(sim\\)");
		if (text.Length <= 0)
		{
			return "CPU";
		}
		return text;
	}

	public static string ShortGpu()
	{
		Detect();
		foreach (string gpu in Gpus)
		{
			string text = gpu.ToUpperInvariant();
			if (text.Contains("NVIDIA") || text.Contains("GEFORCE"))
			{
				return Clean(gpu, "\\bNVIDIA\\b", "\\bGeForce\\b", "\\bGPU\\b", "\\(sim\\)");
			}
		}
		if (Gpus.Count <= 0)
		{
			return "GPU";
		}
		return Clean(Gpus[0], "\\(R\\)", "\\(TM\\)", "\\(sim\\)");
	}

	public static string Summary()
	{
		Detect();
		return "İşlemci: " + CpuName + ((Aile.Length > 0) ? (" · " + Aile) : "") + "\r\nBilgisayar: " + (Maker + " " + Model).Trim() + ((Board.Length > 0) ? (" (" + Board + ")") : "") + "\r\nEkran kartı: " + ((Gpus.Count > 0) ? string.Join(" + ", Gpus.ToArray()) : "?") + ((VramMb > 0) ? (" · " + ((double)VramMb / 1024.0).ToString("0.#") + " GB") : "");
	}
}
