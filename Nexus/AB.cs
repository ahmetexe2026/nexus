using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Nexus;

internal static class AB
{
	public const string Exe = "C:\\Program Files (x86)\\MSI Afterburner\\MSIAfterburner.exe";

	public static bool Exists => File.Exists("C:\\Program Files (x86)\\MSI Afterburner\\MSIAfterburner.exe");

	public static bool Running => Process.GetProcessesByName("MSIAfterburner").Length > 0;

	public static void Profile(int n)
	{
		try
		{
			if (Exists)
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo("C:\\Program Files (x86)\\MSI Afterburner\\MSIAfterburner.exe", "-Profile" + n);
				processStartInfo.UseShellExecute = false;
				Process.Start(processStartInfo);
			}
		}
		catch
		{
		}
	}

	public static string StartupOc()
	{
		try
		{
			string path = Path.Combine(Path.GetDirectoryName("C:\\Program Files (x86)\\MSI Afterburner\\MSIAfterburner.exe"), "Profiles");
			if (!Directory.Exists(path))
			{
				return null;
			}
			string[] files = Directory.GetFiles(path, "VEN_10DE*.cfg");
			foreach (string path2 in files)
			{
				bool flag = false;
				bool flag2 = false;
				int result = 0;
				int result2 = 0;
				string[] array = File.ReadAllLines(path2);
				foreach (string text in array)
				{
					string text2 = text.Trim();
					if (text2.StartsWith("["))
					{
						flag = text2.Equals("[Startup]", StringComparison.OrdinalIgnoreCase);
					}
					else if (flag)
					{
						if (text2.StartsWith("CoreClkBoost="))
						{
							int.TryParse(text2.Substring(13), out result);
						}
						else if (text2.StartsWith("MemClkBoost="))
						{
							int.TryParse(text2.Substring(12), out result2);
						}
						else if (text2.StartsWith("VFCurve=") && text2.Length > 20)
						{
							flag2 = true;
						}
					}
				}
				if (result != 0 || result2 != 0)
				{
					return "+" + result / 1000 + " / +" + result2 / 1000 + (flag2 ? " +eğri" : "");
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool AutoStartOn()
	{
		string text = U.Run("schtasks.exe", "/query /tn MSIAfterburner /fo csv /nh");
		if (text.Length > 0 && text.IndexOf("Disabled", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("Devre", StringComparison.OrdinalIgnoreCase) < 0;
		}
		return false;
	}

	public static void Disable()
	{
		if (Running)
		{
			Profile(5);
			Thread.Sleep(2000);
		}
		string[] array = new string[5] { "MSIAfterburner", "RTSS", "RTSSHooksLoader64", "EncoderServer", "EncoderServer64" };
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
		if (AutoStartOn())
		{
			Vault.Touch("task|MSIAfterburner", "acik", "kapali");
		}
		U.Run("schtasks.exe", "/change /tn MSIAfterburner /disable");
	}

	public static void Enable()
	{
		U.Run("schtasks.exe", "/change /tn MSIAfterburner /enable");
		try
		{
			if (Exists)
			{
				Process.Start("C:\\Program Files (x86)\\MSI Afterburner\\MSIAfterburner.exe", "-s");
			}
		}
		catch
		{
		}
	}
}
