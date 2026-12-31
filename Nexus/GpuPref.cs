using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace Nexus;

internal static class GpuPref
{
	private const string Key = "Software\\Microsoft\\DirectX\\UserGpuPreferences";

	public static int Get(string exe)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\DirectX\\UserGpuPreferences");
			string text = ((registryKey == null) ? null : Convert.ToString(registryKey.GetValue(exe)));
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			int num = text.IndexOf("GpuPreference=", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				return 0;
			}
			return text[num + 14] switch
			{
				'2' => 2, 
				'1' => 1, 
				_ => 0, 
			};
		}
		catch
		{
			return 0;
		}
	}

	public static bool Set(string exe, int pref)
	{
		try
		{
			// Windows aynı değerde başka alanlar da tutar (AppStatus, SwapEffectUpgradeEnable, AutoHDREnable...).
			// Sadece GpuPreference alanı değiştirilir, diğerleri korunur.
			string old = "";
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(Key))
			{
				old = Convert.ToString(registryKey?.GetValue(exe)) ?? "";
			}
			string next = Vault.WithPref("S:" + old, pref);
			if (next == "-")
			{
				Vault.RegDelete("HKCU", Key, exe);
			}
			else
			{
				Vault.RegSet("HKCU", Key, exe, next.Substring(2), RegistryValueKind.String);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string WallpaperEngine()
	{
		string[] array = new string[2] { "wallpaper64", "wallpaper32" };
		foreach (string processName in array)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				foreach (Process process in processesByName)
				{
					using (process)
					{
						string fileName = process.MainModule.FileName;
						if (File.Exists(fileName))
						{
							return fileName;
						}
					}
				}
			}
			catch
			{
			}
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Valve\\Steam");
			string text = ((registryKey == null) ? null : Convert.ToString(registryKey.GetValue("SteamPath")));
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = Path.Combine(text.Replace('/', '\\'), "steamapps\\common\\wallpaper_engine\\wallpaper64.exe");
				if (File.Exists(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
