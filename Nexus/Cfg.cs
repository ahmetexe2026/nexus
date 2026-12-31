using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Nexus;

internal class Cfg
{
	public static bool GlassOn = true;

	public int Mode = 2;

	public int FanMode;

	public int CpuPct = 60;

	public int GpuPct = 60;

	public int OcCore;

	public int OcMem;

	public bool AutoGame = true;

	public bool GameOc;

	public bool BatterySilent;

	public bool Telemetry = true;

	public bool FirstRunDone;

	public bool TrayHintShown;

	public bool MaxFanInMax = true;

	public bool OcPersist;

	public bool OmenKey = true;

	public bool V2Done;

	public bool CpuBoost = true;

	public bool V3Done;

	public bool PauseLight = true;

	public bool AiOn;

	public bool BatCare;

	public bool V4Done;

	public bool MemClean = true;

	public bool CpuCap = true;

	public int CpuFixW;

	public Dictionary<string, string> Extra = new Dictionary<string, string>();

	public bool AiWatt = true;

	public bool AiDisplay = true;

	public string Lang = "tr";

	public string ThemeDark = "Siyah";

	public string ThemeLight = "Beyaz";

	public bool IsDark = true;

	public bool ThemeV2;

	public int LegacyTheme = -1;

	public int BatLimit = 100;

	public string AiLearned = "";

	public int[] CurveT = new int[5] { 45, 55, 65, 75, 85 };

	public int[] CurveP = new int[5] { 25, 35, 55, 75, 100 };

	public bool KbOn;

	public bool KbPauseGame = true;

	public int KbEffect;

	public int KbSpeed = 50;

	public int KbBright = 100;

	public string KbColors = "00E5FF,0090FF,00FF60,FF0055";

	public string Games = "";

	public static readonly string[] OldDefaultGames = new string[11]
	{
		"cs2", "valorant-win64-shipping", "r5apex", "fortniteclient-win64-shipping", "overwatch", "dota2", "eldenring", "gta5", "rdr2", "cyberpunk2077",
		"warno"
	};

	public int Theme
	{
		get
		{
			int num = T.IndexOf(IsDark ? ThemeDark : ThemeLight);
			if (num >= 0)
			{
				return num;
			}
			return 0;
		}
	}

	private static string FilePath => Path.Combine(U.AppDir, "ayarlar.ini");

	private static string PrevPath => Path.Combine(U.AppDir, "ayarlar.onceki");

	// Ayarlar hem arayüzden hem arka plan iş parçacıklarından okunup yazılıyor; tek kilit.
	private static readonly object saveLock = new object();

	public string X(string k, string def)
	{
		lock (saveLock)
		{
			if (!Extra.TryGetValue(k, out var value))
			{
				return def;
			}
			return value;
		}
	}

	public int XI(string k, int def)
	{
		if (!int.TryParse(X(k, ""), out var result))
		{
			return def;
		}
		return result;
	}

	public bool XB(string k, bool def)
	{
		string text = X(k, "");
		if (!(text == ""))
		{
			return text == "1";
		}
		return def;
	}

	public void XR(string k)
	{
		lock (saveLock)
		{
			Extra.Remove(k);
		}
	}

	public void XS(string k, string v)
	{
		lock (saveLock)
		{
			Extra[k] = (v ?? "").Replace("\r", " ").Replace("\n", " ");
		}
	}

	public void PickTheme(int idx)
	{
		if (idx >= 0 && idx < T.Themes.Length)
		{
			if (T.Themes[idx].Dark)
			{
				ThemeDark = T.Themes[idx].Name;
				IsDark = true;
			}
			else
			{
				ThemeLight = T.Themes[idx].Name;
				IsDark = false;
			}
		}
	}

	private void MapLegacy()
	{
		if (!ThemeV2 && LegacyTheme >= 0)
		{
			string[] array = new string[11]
			{
				"Siyah", "Neon Mavi", "Mor Gece", "Zümrüt", "Gün Batımı", "Sakura Gece", "Siyah Beyaz", "Siyah", "Beyaz", "Okyanus",
				"Altın"
			};
			if (LegacyTheme < array.Length)
			{
				PickTheme(T.IndexOf(array[LegacyTheme]));
			}
		}
	}

	public static Cfg Load()
	{
		Cfg cfg = new Cfg();
		try
		{
			string text = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GHOST"), "ayarlar.ini");
			if (!File.Exists(text))
			{
				text = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OmenPerformans"), "ayarlar.ini");
			}
			if (!File.Exists(FilePath) && File.Exists(text))
			{
				Directory.CreateDirectory(U.AppDir);
				File.Copy(text, FilePath);
			}
			string[] array = ReadValid(FilePath);
			if (array == null)
			{
				// Dosya hiç yoksa yeni kurulumdur ("ayarlarımı koru" kapalı): eski ayarlar geri gelmesin.
				// Yalnızca yer değiştirme yarıda kaldıysa (.tmp duruyorsa) o kullanılır.
				array = File.Exists(FilePath) ? ReadValid(PrevPath) : ReadValid(FilePath + ".tmp");
				if (array == null)
				{
					return cfg;
				}
				Program.LogError("Ayar dosyası okunamadı ya da bozuktu, bir önceki yedeği yüklendi", FilePath);
			}
			foreach (string text2 in array)
			{
				int num = text2.IndexOf('=');
				if (num <= 0)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim();
				string text4 = text2.Substring(num + 1).Trim();
				bool flag = int.TryParse(text4, out var result);
				if (text3 == "mode" && flag && result >= 0 && result <= 3)
				{
					cfg.Mode = result;
					continue;
				}
				if (text3 == "fanmode" && flag && result >= 0 && result <= 4)
				{
					cfg.FanMode = result;
					continue;
				}
				if (text3 == "cpupct" && flag)
				{
					cfg.CpuPct = Math.Max(0, Math.Min(100, result));
					continue;
				}
				if (text3 == "gpupct" && flag)
				{
					cfg.GpuPct = Math.Max(0, Math.Min(100, result));
					continue;
				}
				if (text3 == "occore" && flag)
				{
					cfg.OcCore = Math.Max(-200, Math.Min(250, result));
					continue;
				}
				if (text3 == "ocmem" && flag)
				{
					cfg.OcMem = Math.Max(-500, Math.Min(1500, result));
					continue;
				}
				switch (text3)
				{
				case "autogame":
					cfg.AutoGame = text4 == "1";
					continue;
				case "gameoc":
					cfg.GameOc = text4 == "1";
					continue;
				case "batterysilent":
					cfg.BatterySilent = text4 == "1";
					continue;
				case "telemetry":
					cfg.Telemetry = text4 == "1";
					continue;
				case "firstrun":
					cfg.FirstRunDone = text4 == "1";
					continue;
				case "trayhint":
					cfg.TrayHintShown = text4 == "1";
					continue;
				case "maxfaninmax":
					cfg.MaxFanInMax = text4 == "1";
					continue;
				case "ocpersist":
					cfg.OcPersist = text4 == "1";
					continue;
				case "omenkey":
					cfg.OmenKey = text4 == "1";
					continue;
				case "v2":
					cfg.V2Done = text4 == "1";
					continue;
				case "cpuboost":
					cfg.CpuBoost = text4 == "1";
					continue;
				case "v3":
					cfg.V3Done = text4 == "1";
					continue;
				case "pauselight":
					cfg.PauseLight = text4 == "1";
					continue;
				case "kbon":
					cfg.KbOn = text4 == "1";
					continue;
				case "ai":
					cfg.AiOn = text4 == "1";
					continue;
				case "theme":
					if (flag)
					{
						cfg.LegacyTheme = result;
						continue;
					}
					break;
				}
				if (text3 == "themedark" && T.IndexOf(text4) >= 0 && T.Themes[T.IndexOf(text4)].Dark)
				{
					cfg.ThemeDark = text4;
					continue;
				}
				if (text3 == "themelight" && T.IndexOf(text4) >= 0 && !T.Themes[T.IndexOf(text4)].Dark)
				{
					cfg.ThemeLight = text4;
					continue;
				}
				switch (text3)
				{
				case "darkui":
					cfg.IsDark = text4 == "1";
					cfg.ThemeV2 = true;
					continue;
				case "v4":
					cfg.V4Done = text4 == "1";
					continue;
				case "lang":
					cfg.Lang = (Diller.Valid(text4) ? text4 : "tr");
					continue;
				case "memclean":
					cfg.MemClean = text4 == "1";
					continue;
				case "cpucap":
					cfg.CpuCap = text4 == "1";
					continue;
				case "cpufixw":
					if (flag)
					{
						cfg.CpuFixW = ((result > 0) ? Math.Max(8, Math.Min(65, result)) : 0);
						continue;
					}
					break;
				}
				switch (text3)
				{
				case "aiwatt":
					cfg.AiWatt = text4 == "1";
					continue;
				case "aidisplay":
					cfg.AiDisplay = text4 == "1";
					continue;
				case "batcare":
					cfg.BatCare = text4 == "1";
					if (cfg.BatCare && cfg.BatLimit == 100)
					{
						cfg.BatLimit = 80;
					}
					continue;
				case "batlimit":
					if (flag)
					{
						cfg.BatLimit = Math.Max(50, Math.Min(100, result / 5 * 5));
						continue;
					}
					break;
				}
				switch (text3)
				{
				case "ailearned":
					cfg.AiLearned = text4;
					continue;
				case "kbpause":
					cfg.KbPauseGame = text4 == "1";
					continue;
				case "kbfx":
					if (flag && result >= 0 && result <= 25)
					{
						cfg.KbEffect = result;
						continue;
					}
					break;
				}
				if (text3 == "kbspeed" && flag)
				{
					cfg.KbSpeed = Math.Max(0, Math.Min(100, result));
				}
				else if (text3 == "kbbright" && flag)
				{
					cfg.KbBright = Math.Max(5, Math.Min(100, result));
				}
				else if (text3 == "kbcolors" && Regex.IsMatch(text4, "^[0-9A-Fa-f]{6}(,[0-9A-Fa-f]{6}){3}$"))
				{
					cfg.KbColors = text4;
				}
				else if (text3 == "curve")
				{
					string[] array2 = text4.Split(',');
					if (array2.Length == 10)
					{
						int[] array3 = new int[5];
						int[] array4 = new int[5];
						bool flag2 = true;
						for (int j = 0; j < 5; j++)
						{
							flag2 &= int.TryParse(array2[j], out array3[j]) & int.TryParse(array2[5 + j], out array4[j]);
						}
						if (flag2)
						{
							cfg.CurveT = array3;
							cfg.CurveP = array4;
						}
					}
				}
				else if (text3 == "games")
				{
					cfg.Games = text4;
				}
				else
				{
					cfg.Extra[text3] = text4;
				}
			}
			cfg.MapLegacy();
		}
		catch
		{
		}
		return cfg;
	}

	private static string pendingText;

	private static string writtenText;

	private static bool writerOn;

	private static readonly object fileLock = new object();

	// Diske yazma arka planda yapılır: disk meşgulken (render, kurulum) her ayar tıklaması arayüzü bekletiyordu.
	// Peş peşe gelen kayıtlar birleşir, değişmeyen içerik yazılmaz.
	public void Save()
	{
		if (MainForm.DemoMode)
		{
			return;
		}
		try
		{
			lock (saveLock)
			{
				pendingText = Build();
				if (writerOn || pendingText == writtenText)
				{
					return;
				}
				writerOn = true;
			}
			U.Bg((object param0) =>
			{
				while (WriteOnce())
				{
				}
			});
		}
		catch (Exception ex)
		{
			Program.LogError("Ayarlar kaydedilemedi", ex);
		}
	}

	// Program kapanırken çağrılır; yazılmayı bekleyen son hâli hemen yazar.
	public static void Flush()
	{
		while (WriteOnce())
		{
		}
	}

	private static bool WriteOnce()
	{
		lock (fileLock)
		{
			string text;
			lock (saveLock)
			{
				text = pendingText;
				if (text == null || text == writtenText)
				{
					writerOn = false;
					return false;
				}
			}
			WriteFile(text);
			lock (saveLock)
			{
				writtenText = text;
			}
			return true;
		}
	}

	// Önce geçici dosyaya, diske indiği kesinleşerek yazılır; sonra tek adımda yer değiştirir ve bir önceki hâl
	// ayarlar.onceki olarak kalır. Bilgisayar yazma sırasında kapanırsa ayarlar kaybolmaz.
	private static void WriteFile(string text)
	{
		Exception last = null;
		for (int i = 0; i < 4; i++)
		{
			try
			{
				Directory.CreateDirectory(U.AppDir);
				string tmp = FilePath + ".tmp";
				using (FileStream fileStream = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					byte[] bom = Encoding.UTF8.GetPreamble();
					byte[] bytes = Encoding.UTF8.GetBytes(text);
					fileStream.Write(bom, 0, bom.Length);
					fileStream.Write(bytes, 0, bytes.Length);
					fileStream.Flush(flushToDisk: true);
				}
				if (File.Exists(FilePath))
				{
					File.Replace(tmp, FilePath, PrevPath, ignoreMetadataErrors: true);
				}
				else
				{
					File.Move(tmp, FilePath);
				}
				return;
			}
			catch (Exception ex)
			{
				// Virüs tarayıcısı dosyayı kısa süre tutabiliyor.
				last = ex;
				System.Threading.Thread.Sleep(150);
			}
		}
		Program.LogError("Ayarlar kaydedilemedi", last);
	}

	// Ani kapanmada dosya boş ya da sıfırlarla dolu kalabilir: öyleyse null.
	// Kurulumun yazdığı ilk dosyada "mode=" yoktur, yalnızca dil ve seçenekler vardır; o da geçerlidir.
	private static string[] ReadValid(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			string text = File.ReadAllText(path, Encoding.UTF8);
			return (text.IndexOf('\0') >= 0 || (text.IndexOf("mode=", StringComparison.Ordinal) < 0 && text.IndexOf("v4=", StringComparison.Ordinal) < 0)) ? null : text.Replace("\r", "").Split('\n');
		}
		catch
		{
			return null;
		}
	}

	private string Build()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("mode=" + Mode + "\r\nfanmode=" + FanMode + "\r\ncpupct=" + CpuPct + "\r\ngpupct=" + GpuPct);
		stringBuilder.Append("\r\noccore=" + OcCore + "\r\nocmem=" + OcMem + "\r\nautogame=" + B(AutoGame) + "\r\ngameoc=" + B(GameOc));
		stringBuilder.Append("\r\nbatterysilent=" + B(BatterySilent) + "\r\ntelemetry=" + B(Telemetry) + "\r\nfirstrun=" + B(FirstRunDone));
		stringBuilder.Append("\r\ntrayhint=" + B(TrayHintShown) + "\r\nmaxfaninmax=" + B(MaxFanInMax) + "\r\nocpersist=" + B(OcPersist));
		stringBuilder.Append("\r\nomenkey=" + B(OmenKey) + "\r\nv2=" + B(V2Done) + "\r\ncpuboost=" + B(CpuBoost) + "\r\nv3=" + B(V3Done) + "\r\npauselight=" + B(PauseLight));
		stringBuilder.Append("\r\nthemedark=" + ThemeDark + "\r\nthemelight=" + ThemeLight + "\r\ndarkui=" + B(IsDark));
		foreach (KeyValuePair<string, string> item in Extra)
		{
			stringBuilder.Append("\r\n" + item.Key + "=" + item.Value);
		}
		stringBuilder.Append("\r\nv4=" + B(V4Done) + "\r\nlang=" + Lang + "\r\nmemclean=" + B(MemClean) + "\r\ncpucap=" + B(CpuCap) + "\r\ncpufixw=" + CpuFixW + "\r\naiwatt=" + B(AiWatt) + "\r\naidisplay=" + B(AiDisplay));
		stringBuilder.Append("\r\nai=" + B(AiOn) + "\r\nbatlimit=" + BatLimit + "\r\nailearned=" + AiLearned);
		stringBuilder.Append("\r\nkbon=" + B(KbOn) + "\r\nkbpause=" + B(KbPauseGame) + "\r\nkbfx=" + KbEffect + "\r\nkbspeed=" + KbSpeed + "\r\nkbbright=" + KbBright + "\r\nkbcolors=" + KbColors);
		stringBuilder.Append("\r\ncurve=" + string.Join(",", Array.ConvertAll(CurveT, (int x) => x.ToString())) + "," + string.Join(",", Array.ConvertAll(CurveP, (int x) => x.ToString())));
		stringBuilder.Append("\r\ngames=" + Games + "\r\n");
		return stringBuilder.ToString();
	}

	private static string B(bool b)
	{
		if (!b)
		{
			return "0";
		}
		return "1";
	}

	public HashSet<string> GameSet()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = Games.Split(new char[3] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			string text2 = text.Trim();
			if (text2.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(0, text2.Length - 4);
			}
			if (text2.Length > 0 && !OyunTara.NotGame(text2))
			{
				hashSet.Add(text2);
			}
		}
		return hashSet;
	}
}
