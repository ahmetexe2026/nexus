using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Xml;

namespace Nexus;

internal static class FrameGen
{
	private static readonly string[] Competitive = new string[16]
	{
		"cs2", "csgo", "valorant", "valorant-win64-shipping", "r5apex", "fortniteclient-win64-shipping", "overwatch", "rainbowsix", "leagueoflegends", "league of legends",
		"dota2", "pubg", "tslgame", "cod", "cod22", "marvelrivals"
	};

	public static string LastMsg = "";

	public static string LsExe
	{
		get
		{
			string[] array = new string[2] { "C:\\Program Files (x86)\\Steam\\steamapps\\common\\Lossless Scaling\\LosslessScaling.exe", "C:\\Program Files\\Steam\\steamapps\\common\\Lossless Scaling\\LosslessScaling.exe" };
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (File.Exists(text))
				{
					return text;
				}
			}
			try
			{
				string path = "C:\\Program Files (x86)\\Steam\\steamapps\\libraryfolders.vdf";
				if (File.Exists(path))
				{
					string[] array3 = File.ReadAllLines(path);
					foreach (string text2 in array3)
					{
						int num = text2.IndexOf("\"path\"");
						if (num < 0)
						{
							continue;
						}
						string[] array4 = text2.Split('"');
						if (array4.Length >= 4)
						{
							string text3 = Path.Combine(array4[3].Replace("\\\\", "\\"), "steamapps\\common\\Lossless Scaling\\LosslessScaling.exe");
							if (File.Exists(text3))
							{
								return text3;
							}
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}
	}

	private static string SettingsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lossless Scaling", "Settings.xml");

	public static bool Running => Process.GetProcessesByName("LosslessScaling").Length > 0;

	public static bool IsCompetitive(string game)
	{
		string text = (game ?? "").ToLowerInvariant().Replace(".exe", "");
		string[] competitive = Competitive;
		foreach (string text2 in competitive)
		{
			if (text == text2 || text.StartsWith(text2))
			{
				return true;
			}
		}
		return false;
	}

	public static void OnGame(string game, int mult)
	{
		try
		{
			string lsExe = LsExe;
			if (lsExe == null)
			{
				LastMsg = "Lossless Scaling bulunamadı";
				return;
			}
			string text = null;
			string processName = (game.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? game.Substring(0, game.Length - 4) : game);
			Process[] processesByName = Process.GetProcessesByName(processName);
			foreach (Process process in processesByName)
			{
				try
				{
					text = process.MainModule.FileName;
				}
				catch
				{
					continue;
				}
				break;
			}
			if (text == null)
			{
				LastMsg = game + ": oyun dosyası okunamadı";
				return;
			}
			if (NeedsProfile(text, mult))
			{
				if (Running)
				{
					Process[] processesByName2 = Process.GetProcessesByName("LosslessScaling");
					foreach (Process process2 in processesByName2)
					{
						try
						{
							process2.Kill();
							process2.WaitForExit(3000);
						}
						catch
						{
						}
					}
					Thread.Sleep(500);
				}
				if (!WriteProfile(game, text, mult))
				{
					return;
				}
			}
			if (!Running)
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(lsExe);
				processStartInfo.WorkingDirectory = Path.GetDirectoryName(lsExe);
				processStartInfo.UseShellExecute = true;
				processStartInfo.WindowStyle = ProcessWindowStyle.Minimized;
				ProcessStartInfo startInfo = processStartInfo;
				Process.Start(startInfo);
			}
			LastMsg = game + " → kare oluşturma x" + mult + " (Lossless Scaling)";
		}
		catch (Exception ex)
		{
			LastMsg = "Kare oluşturma: " + ex.Message;
		}
	}

	private static XmlDocument Load()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = false;
		xmlDocument.Load(SettingsPath);
		return xmlDocument;
	}

	private static XmlElement Find(XmlDocument d, string path)
	{
		foreach (XmlNode item in d.SelectNodes("/Settings/GameProfiles/Profile"))
		{
			XmlNode xmlNode2 = item.SelectSingleNode("Path");
			if (xmlNode2 != null && string.Equals(xmlNode2.InnerText, path, StringComparison.OrdinalIgnoreCase))
			{
				return (XmlElement)item;
			}
		}
		return null;
	}

	private static bool NeedsProfile(string path, int mult)
	{
		if (!File.Exists(SettingsPath))
		{
			return true;
		}
		try
		{
			XmlElement xmlElement = Find(Load(), path);
			if (xmlElement == null)
			{
				return true;
			}
			XmlNode xmlNode = xmlElement.SelectSingleNode("LSFG3Multiplier");
			XmlNode xmlNode2 = xmlElement.SelectSingleNode("AutoScale");
			XmlNode xmlNode3 = xmlElement.SelectSingleNode("FrameGeneration");
			return xmlNode == null || xmlNode.InnerText != mult.ToString() || xmlNode2 == null || xmlNode2.InnerText != "true" || xmlNode3 == null || xmlNode3.InnerText != "LSFG3";
		}
		catch
		{
			return true;
		}
	}

	private static void Set(XmlElement prof, string name, string val)
	{
		XmlNode xmlNode = prof.SelectSingleNode(name);
		if (xmlNode == null)
		{
			xmlNode = prof.OwnerDocument.CreateElement(name);
			prof.AppendChild(xmlNode);
		}
		xmlNode.InnerText = val;
	}

	private static bool WriteProfile(string game, string path, int mult)
	{
		string settingsPath = SettingsPath;
		if (!File.Exists(settingsPath))
		{
			LastMsg = "Lossless Scaling'i bir kez açıp kapat (ayar dosyası yok)";
			return false;
		}
		string text = Path.Combine(Path.GetDirectoryName(settingsPath), "Settings.nexus-yedek.xml");
		if (!File.Exists(text))
		{
			File.Copy(settingsPath, text);
		}
		XmlDocument xmlDocument = Load();
		XmlElement xmlElement = Find(xmlDocument, path);
		if (xmlElement == null)
		{
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/Settings/GameProfiles/Profile");
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/Settings/GameProfiles");
			if (xmlNode == null || xmlNode2 == null)
			{
				LastMsg = "Lossless Scaling ayar dosyası tanınmadı";
				return false;
			}
			xmlElement = (XmlElement)xmlNode.CloneNode(deep: true);
			xmlNode2.AppendChild(xmlElement);
			Set(xmlElement, "Title", "NEXUS · " + game);
			Set(xmlElement, "Path", path);
			Set(xmlElement, "ScalingType", "Off");
		}
		Set(xmlElement, "AutoScale", "true");
		Set(xmlElement, "AutoScaleDelay", "3");
		Set(xmlElement, "FrameGeneration", "LSFG3");
		Set(xmlElement, "LSFG3Mode1", "FIXED");
		Set(xmlElement, "LSFG3Multiplier", mult.ToString());
		xmlDocument.Save(settingsPath);
		return true;
	}

	// NEXUS'un Lossless Scaling'e eklediği profilleri siler, değiştirdiği hazır profillerin beş ayarını yedekten geri yazar.
	public static List<string> RestoreAll()
	{
		List<string> done = new List<string>();
		string backup = Path.Combine(Path.GetDirectoryName(SettingsPath), "Settings.nexus-yedek.xml");
		if (!File.Exists(SettingsPath) || !File.Exists(backup))
		{
			return done;
		}
		foreach (Process process in Process.GetProcessesByName("LosslessScaling"))
		{
			try
			{
				process.Kill();
				process.WaitForExit(3000);
			}
			catch
			{
			}
			process.Dispose();
		}
		XmlDocument now = Load();
		XmlDocument old = new XmlDocument();
		old.Load(backup);
		int n = 0;
		foreach (XmlNode item in now.SelectNodes("/Settings/GameProfiles/Profile"))
		{
			string title = item.SelectSingleNode("Title")?.InnerText ?? "";
			if (title.StartsWith("NEXUS · ", StringComparison.Ordinal))
			{
				item.ParentNode.RemoveChild(item);
				n++;
				continue;
			}
			string path = item.SelectSingleNode("Path")?.InnerText ?? "";
			XmlElement was = (path.Length > 0) ? Find(old, path) : null;
			if (was == null)
			{
				continue;
			}
			foreach (string name in new string[5] { "AutoScale", "AutoScaleDelay", "FrameGeneration", "LSFG3Mode1", "LSFG3Multiplier" })
			{
				XmlNode a = item.SelectSingleNode(name);
				XmlNode b = was.SelectSingleNode(name);
				if (a != null && b != null)
				{
					a.InnerText = b.InnerText;
				}
			}
		}
		now.Save(SettingsPath);
		File.Delete(backup);
		done.Add("Lossless Scaling profilleri (" + n + " NEXUS profili silindi)");
		return done;
	}

	public static void RemoveProfile(string game)
	{
		try
		{
			if (!File.Exists(SettingsPath))
			{
				return;
			}
			Process[] processesByName = Process.GetProcessesByName("LosslessScaling");
			foreach (Process process in processesByName)
			{
				try
				{
					process.Kill();
					process.WaitForExit(3000);
				}
				catch
				{
				}
			}
			if (Running)
			{
				return;
			}
			Thread.Sleep(500);
			XmlDocument xmlDocument = Load();
			bool flag = false;
			foreach (XmlNode item in xmlDocument.SelectNodes("/Settings/GameProfiles/Profile"))
			{
				XmlNode xmlNode2 = item.SelectSingleNode("Title");
				if (xmlNode2 != null && xmlNode2.InnerText == "NEXUS · " + game)
				{
					item.ParentNode.RemoveChild(item);
					flag = true;
				}
			}
			if (flag)
			{
				xmlDocument.Save(SettingsPath);
			}
		}
		catch
		{
		}
	}
}
