using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Nexus;

internal static class OyunTara
{
	public class Bulunan
	{
		public string Exe;

		public string Ad;

		public string Yol;

		public string Kaynak;
	}

	public static volatile string Simdi = "";

	public static volatile int Sayi;

	private static readonly Regex Ele = new Regex("unins|setup|install|crash|report|redist|vc_?redist|dxsetup|directx|launcher|helper|update|easyanticheat|^eac|battleye|^be_|prereq|dotnet|cefprocess|webhelper|overlay|server|editor|benchmark|config|settings|^7z|python|crashpad|errorreport|touchup|cleanup|activation|register|patch|repair|uploader|diagnos|vrmonitor|vrserver|vrstartup|tool|sdk|compiler|shadercache|unrealcefsubprocess|bugsplat|dumper|^steam|^gog|^origin|^ea(app|desktop|backgroundservice|connect|link|proxy)|service$|svc$|^upc|^uplay|^epic|anticheat|vanguard|riot ?client|elevate|^dx|^vc|^oalinst|^ue4prereq|^ue5prereq", RegexOptions.IgnoreCase);

	// Oyun listesine yanlışlıkla girmiş oyun-dışı süreçler (servisler, başlatıcılar) için ortak kontrol.
	public static bool NotGame(string exeName)
	{
		string n = exeName ?? "";
		if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			n = n.Substring(0, n.Length - 4);
		}
		if (n.Length == 0)
		{
			return true;
		}
		return Regex.IsMatch(n, "^ea(app|desktop|backgroundservice|connect|link|proxy)|service$|svc$|^steam(webhelper|service)?$|^epicgameslauncher$|^upc$|crashreport|^unins", RegexOptions.IgnoreCase);
	}

	private static readonly Regex Arac = new Regex("^(wallpaper32|wallpaper64|wallpaper_engine|blender|obs64|obs32|soundpad|spacedesk|steamvr|vrchat_launcher|rpgmaker|aseprite|krita|godot.*|unity|unrealeditor|ue4editor|fpsmonitor|msiafterburner|lossless.*scaling|losslessscaling|dock_64|dock_32|mydockfinder|riot client|vgc|vgtray|minecraftlauncher|rtss|msedge)$", RegexOptions.IgnoreCase);

	private static readonly Regex Atla = new Regex("^(windows|\\$recycle\\.bin|system volume information|programdata|recovery|perflogs|msocache|config\\.msi|intel|amd|nvidia|drivers|appdata|node_modules|\\.git|\\.vs|onedrive|windowsapps|common files|microsoft.*|windows .*|reference assemblies|dotnet|windowspowershell|internet explorer|package cache|installer|temp|tmp|cache|caches|logs|python\\d*|anaconda3|miniconda3|jetbrains|android|sdk|msys64|cygwin64|adobe|autodesk|blender foundation|steamworks shared|_commonredist|commonredist|redist|redistributables|directx|support|documentation|docs)$", RegexOptions.IgnoreCase);

	private static readonly Regex OyunKok = new Regex("^(games|oyunlar|oyun|game|steamlibrary|epic games|gog games|gog galaxy|riot games|xboxgames|ea games|electronic arts|origin games|ubisoft|ubisoft game launcher|battle\\.net|rockstar games|bethesda\\.net launcher|amazon games|itch|wargaming\\.net|games library|my games)$", RegexOptions.IgnoreCase);

	public static List<Bulunan> Tara(int sureSn)
	{
		DateTime bitis = DateTime.Now.AddSeconds(sureSn);
		Dictionary<string, Bulunan> sonuc = new Dictionary<string, Bulunan>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> bakilan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Sayi = 0;
		Action<string, string> action = (string klasor, string kaynak) =>
		{
			if (!string.IsNullOrEmpty(klasor) && Directory.Exists(klasor) && bakilan.Add(klasor.TrimEnd('\\')))
			{
				Bulunan bulunan = AnaExe(klasor);
				if (bulunan != null)
				{
					bulunan.Kaynak = kaynak;
					if (!sonuc.ContainsKey(bulunan.Exe))
					{
						sonuc[bulunan.Exe] = bulunan;
						Sayi = sonuc.Count;
					}
				}
			}
		};
		try
		{
			foreach (string item in SteamKutuphaneleri())
			{
				string text = Path.Combine(item, "steamapps");
				Simdi = "Steam · " + item;
				if (!Directory.Exists(text))
				{
					continue;
				}
				string[] files = Directory.GetFiles(text, "appmanifest_*.acf");
				foreach (string path in files)
				{
					try
					{
						string input = File.ReadAllText(path);
						Match match = Regex.Match(input, "\"installdir\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase);
						Match match2 = Regex.Match(input, "\"name\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase);
						if (match.Success)
						{
							string input2 = (match2.Success ? match2.Groups[1].Value : match.Groups[1].Value);
							if (!Regex.IsMatch(input2, "redistributable|steamworks|proton|steam linux runtime|dedicated server|sdk|soundtrack|wallpaper engine|steamvr", RegexOptions.IgnoreCase))
							{
								action(Path.Combine(Path.Combine(text, "common"), match.Groups[1].Value), "Steam");
							}
						}
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Epic\\EpicGamesLauncher\\Data\\Manifests");
			Simdi = "Epic Games";
			if (Directory.Exists(path2))
			{
				string[] files2 = Directory.GetFiles(path2, "*.item");
				foreach (string path3 in files2)
				{
					try
					{
						string input3 = File.ReadAllText(path3);
						Match match3 = Regex.Match(input3, "\"InstallLocation\"\\s*:\\s*\"([^\"]+)\"");
						if (match3.Success)
						{
							action(match3.Groups[1].Value.Replace("\\\\", "\\"), "Epic");
						}
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		string[][] array = new string[5][]
		{
			new string[3] { "SOFTWARE\\WOW6432Node\\GOG.com\\Games", "path", "GOG" },
			new string[3] { "SOFTWARE\\WOW6432Node\\Ubisoft\\Launcher\\Installs", "InstallDir", "Ubisoft" },
			new string[3] { "SOFTWARE\\WOW6432Node\\EA Games", "Install Dir", "EA" },
			new string[3] { "SOFTWARE\\WOW6432Node\\Electronic Arts", "Install Dir", "EA" },
			new string[3] { "SOFTWARE\\WOW6432Node\\Rockstar Games", "InstallFolder", "Rockstar" }
		};
		foreach (string[] array2 in array)
		{
			try
			{
				Simdi = array2[2];
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(array2[0]);
				if (registryKey == null)
				{
					continue;
				}
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string name in subKeyNames)
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
					if (registryKey2 != null)
					{
						string text2 = Convert.ToString(registryKey2.GetValue(array2[1]));
						if (!string.IsNullOrEmpty(text2))
						{
							action(text2, array2[2]);
						}
					}
				}
			}
			catch
			{
			}
		}
		// Minecraft Java'nın oyun klasörü kullanıcı profilindedir; başlatıcı kurulu olmasa da (başka başlatıcılar) bulunur.
		try
		{
			string mc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft\\versions");
			if (!sonuc.ContainsKey(McJava.Name) && Directory.Exists(mc) && Directory.GetDirectories(mc).Length > 0)
			{
				sonuc[McJava.Name] = new Bulunan
				{
					Exe = McJava.Name,
					Ad = "Minecraft (Java)",
					Yol = mc,
					Kaynak = "Klasör"
				};
				Sayi = sonuc.Count;
			}
		}
		catch
		{
		}
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			try
			{
				if (driveInfo.DriveType != DriveType.Fixed || !driveInfo.IsReady)
				{
					continue;
				}
				goto IL_03ef;
			}
			catch
			{
			}
			continue;
			IL_03ef:
			Gez(driveInfo.RootDirectory.FullName, 0, bitis, action, oyunAlani: false);
		}
		Simdi = "";
		List<Bulunan> list = new List<Bulunan>(sonuc.Values);
		list.Sort((Bulunan a, Bulunan b) => string.Compare(a.Ad, b.Ad, StringComparison.OrdinalIgnoreCase));
		return list;
	}

	private static void Gez(string dir, int derinlik, DateTime bitis, Action<string, string> ekle, bool oyunAlani)
	{
		if (DateTime.Now > bitis || derinlik > 4)
		{
			return;
		}
		string[] directories;
		try
		{
			directories = Directory.GetDirectories(dir);
		}
		catch
		{
			return;
		}
		if (derinlik <= 2)
		{
			Simdi = dir;
		}
		string[] array = directories;
		foreach (string text in array)
		{
			string fileName = Path.GetFileName(text);
			if ((derinlik != 0 || !fileName.StartsWith("Program Files", StringComparison.OrdinalIgnoreCase)) && Atla.IsMatch(fileName))
			{
				continue;
			}
			try
			{
				if ((new DirectoryInfo(text).Attributes & (FileAttributes.System | FileAttributes.ReparsePoint)) != 0 && derinlik > 0)
				{
					continue;
				}
			}
			catch
			{
				continue;
			}
			bool flag = OyunKok.IsMatch(fileName);
			if (OyunMu(text))
			{
				ekle(text, (oyunAlani || flag) ? "Klasör" : "Disk");
				continue;
			}
			if (oyunAlani && derinlik <= 3)
			{
				string[] array2 = SafeFiles(text, "*.exe");
				if (array2.Length > 0)
				{
					int sayi = Sayi;
					ekle(text, "Klasör");
					if (Sayi > sayi)
					{
						continue;
					}
				}
			}
			Gez(text, derinlik + 1, bitis, ekle, oyunAlani || flag);
		}
	}

	private static bool OyunMu(string d)
	{
		try
		{
			string[] array = new string[10] { "steam_api64.dll", "steam_api.dll", "UnityPlayer.dll", "GameAssembly.dll", "EOSSDK-Win64-Shipping.dll", "galaxy64.dll", "bink2w64.dll", "fmod.dll", "fmodstudio.dll", "steam_appid.txt" };
			foreach (string path in array)
			{
				if (File.Exists(Path.Combine(d, path)))
				{
					return true;
				}
			}
			if (Directory.Exists(Path.Combine(d, "Engine\\Binaries")))
			{
				return true;
			}
			string[] array2 = SafeFiles(d, "*.exe");
			foreach (string path2 in array2)
			{
				if (Directory.Exists(Path.Combine(d, Path.GetFileNameWithoutExtension(path2) + "_Data")))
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

	private static string[] SafeFiles(string d, string pat)
	{
		try
		{
			return Directory.GetFiles(d, pat);
		}
		catch
		{
			return new string[0];
		}
	}

	private static Bulunan AnaExe(string kok)
	{
		string text = Norm(Path.GetFileName(kok.TrimEnd('\\')));
		if (Regex.IsMatch(text, "^(mydockfinder|wallpaperengine|steamvr|soundpad|blender|lossless.*|fpsmonitor|steamworksshared|spacewar)$"))
		{
			return null;
		}
		string text2 = null;
		double num = -1.0;
		List<string> list = new List<string>();
		Topla(kok, 0, list);
		foreach (string item in list)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
			if (Ele.IsMatch(fileNameWithoutExtension) || Arac.IsMatch(fileNameWithoutExtension))
			{
				continue;
			}
			long length;
			try
			{
				length = new FileInfo(item).Length;
			}
			catch
			{
				continue;
			}
			if (length >= 409600)
			{
				double num2 = Math.Log(length + 1);
				string text3 = Norm(fileNameWithoutExtension);
				if (text3.Length > 2 && text.Length > 2 && (text.Contains(text3) || text3.Contains(text)))
				{
					num2 += 12.0;
				}
				if (fileNameWithoutExtension.EndsWith("-Shipping", StringComparison.OrdinalIgnoreCase))
				{
					num2 += 8.0;
				}
				string text4 = item.ToLowerInvariant();
				if (text4.Contains("\\binaries\\win64\\") || text4.Contains("\\bin\\x64\\") || text4.Contains("\\x64\\"))
				{
					num2 += 3.0;
				}
				if (text4.Contains("\\engine\\"))
				{
					num2 -= 10.0;
				}
				if (num2 > num)
				{
					num = num2;
					text2 = item;
				}
			}
		}
		if (text2 == null)
		{
			return null;
		}
		string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(text2);
		if (Arac.IsMatch(fileNameWithoutExtension2))
		{
			return null;
		}
		string fileName = Path.GetFileName(kok.TrimEnd('\\'));
		if (Regex.IsMatch(fileName, "^(content|live|game|bin|x64|win64)$", RegexOptions.IgnoreCase))
		{
			fileName = Path.GetFileName(Path.GetDirectoryName(kok.TrimEnd('\\')));
		}
		Bulunan bulunan = new Bulunan();
		bulunan.Exe = fileNameWithoutExtension2;
		bulunan.Ad = fileName;
		bulunan.Yol = text2;
		return bulunan;
	}

	private static void Topla(string d, int derinlik, List<string> l)
	{
		if (derinlik > 3 || l.Count > 400)
		{
			return;
		}
		l.AddRange(SafeFiles(d, "*.exe"));
		if (derinlik == 3)
		{
			return;
		}
		string[] directories;
		try
		{
			directories = Directory.GetDirectories(d);
		}
		catch
		{
			return;
		}
		string[] array = directories;
		foreach (string text in array)
		{
			string fileName = Path.GetFileName(text);
			if (!Regex.IsMatch(fileName, "^(_commonredist|commonredist|redist|redistributables|directx|support|__installer|installer|easyanticheat|battleye|crashreport.*|vcredist|dotnet|prerequisites|_redist)$", RegexOptions.IgnoreCase))
			{
				Topla(text, derinlik + 1, l);
			}
		}
	}

	private static string Norm(string s)
	{
		if (s == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static List<string> SteamKutuphaneleri()
	{
		List<string> list = new List<string>();
		string text = null;
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Valve\\Steam");
			if (registryKey != null)
			{
				text = Convert.ToString(registryKey.GetValue("SteamPath"));
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\WOW6432Node\\Valve\\Steam");
				if (registryKey2 != null)
				{
					text = Convert.ToString(registryKey2.GetValue("InstallPath"));
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		text = text.Replace('/', '\\');
		list.Add(text);
		try
		{
			string path = Path.Combine(text, "steamapps\\libraryfolders.vdf");
			if (File.Exists(path))
			{
				foreach (Match item in Regex.Matches(File.ReadAllText(path), "\"path\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase))
				{
					string p = item.Groups[1].Value.Replace("\\\\", "\\");
					if (!list.Exists((string x) => string.Equals(x.TrimEnd('\\'), p.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(p);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}
}
