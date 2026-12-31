using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace Nexus;

internal static class StartupApps
{
	private static readonly string[] Heavy = new string[20]
	{
		"curseforge", "overwolf", "autodesk", "adsk", "free download manager", "fdm", "edge", "gemini", "googleupdater", "onedrive",
		"teams", "spotify", "epic", "ea desktop", "origin", "ubisoft", "cortana", "skype", "adobe", "ccleaner"
	};

	private static readonly string[] Keep = new string[8] { "securityhealth", "riot vanguard", "vgtray", "rtkaud", "amdnoise", "omenperformans", "ghost", "nexus" };

	public static List<StartupItem> List()
	{
		List<StartupItem> list = new List<StartupItem>();
		Add(list, Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Run", "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run");
		Add(list, Registry.LocalMachine, "Software\\Microsoft\\Windows\\CurrentVersion\\Run", "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run");
		Add(list, Registry.LocalMachine, "Software\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run", "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32");
		AddFolder(list, Registry.CurrentUser, Environment.SpecialFolder.Startup);
		AddFolder(list, Registry.LocalMachine, Environment.SpecialFolder.CommonStartup);
		return list;
	}

	// Başlat menüsündeki "Başlangıç" klasörü: kısayolla başlayan programlar eskiden listede hiç görünmüyordu.
	private static void AddFolder(List<StartupItem> l, RegistryKey root, Environment.SpecialFolder folder)
	{
		try
		{
			string dir = Environment.GetFolderPath(folder);
			if (dir.Length == 0 || !System.IO.Directory.Exists(dir))
			{
				return;
			}
			const string approved = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder";
			foreach (string file in System.IO.Directory.GetFiles(dir))
			{
				string name = System.IO.Path.GetFileName(file);
				if (name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				StartupItem startupItem = new StartupItem
				{
					Name = name,
					Show = System.IO.Path.GetFileNameWithoutExtension(file),
					Command = file,
					Root = root,
					RunPath = dir,
					ApprovedPath = approved
				};
				Finish(l, startupItem);
			}
		}
		catch
		{
		}
	}

	private static void Add(List<StartupItem> l, RegistryKey root, string run, string approved)
	{
		try
		{
			using RegistryKey registryKey = root.OpenSubKey(run);
			if (registryKey == null)
			{
				return;
			}
			string[] valueNames = registryKey.GetValueNames();
			foreach (string text in valueNames)
			{
				if (text.Length == 0)
				{
					continue;
				}
				StartupItem startupItem = new StartupItem();
				startupItem.Name = text;
				startupItem.Command = Convert.ToString(registryKey.GetValue(text));
				startupItem.Root = root;
				startupItem.RunPath = run;
				startupItem.ApprovedPath = approved;
				Finish(l, startupItem);
			}
		}
		catch
		{
		}
	}

	// Görev Yöneticisi'nin açık / kapalı işaretini ve öneriyi ekler.
	private static void Finish(List<StartupItem> l, StartupItem it)
	{
		it.Enabled = true;
		using (RegistryKey registryKey = it.Root.OpenSubKey(it.ApprovedPath))
		{
			byte[] array = registryKey?.GetValue(it.Name) as byte[];
			if (array != null && array.Length > 0)
			{
				it.Enabled = (array[0] & 1) == 0;
			}
		}
		string text = (it.Name + " " + it.Command).ToLowerInvariant();
		if (Array.Exists(Keep, (string k) => text.Contains(k)))
		{
			it.Hint = "gerekli";
		}
		else if (Array.Exists(Heavy, (string h) => text.Contains(h)))
		{
			it.Hint = "oyunda gereksiz";
		}
		l.Add(it);
	}

	public static bool Set(StartupItem it, bool on)
	{
		try
		{
			byte[] array = new byte[12];
			array[0] = (byte)(on ? 2u : 3u);
			if (!on)
			{
				BitConverter.GetBytes(DateTime.Now.ToFileTimeUtc()).CopyTo(array, 4);
			}
			Vault.RegSet((it.Root == Registry.LocalMachine) ? "HKLM" : "HKCU", it.ApprovedPath, it.Name, array, RegistryValueKind.Binary);
			it.Enabled = on;
			return true;
		}
		catch
		{
			return false;
		}
	}
}
