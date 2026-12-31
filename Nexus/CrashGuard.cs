using System;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Nexus;

// Bilgisayar düzgün kapanmadan yeniden açıldıysa (Kernel-Power 41) bunu bir kez bildirir ve
// kapanmadan önceki son durumu kapanma.txt'ye yazar.
internal static class CrashGuard
{
	[DllImport("kernel32.dll")]
	private static extern ulong GetTickCount64();

	private static string StatePath => Path.Combine(U.AppDir, "son_durum.txt");

	private static string LogPath => Path.Combine(U.AppDir, "kapanma.txt");

	public class Info
	{
		public string Id;

		public DateTime At;

		// Windows'un kapanmadan önce kaydettiği son güç düğmesi basışı.
		public DateTime? Button;

		public long Bugcheck;

		// "dugme", "mavi" ya da "guc"
		public string Kind;

		public bool New;
	}

	// Bu açılıştan önceki kapanma düzgün müydü? Düzgünse null. Yeni olay bir kez kapanma.txt'ye yazılır.
	public static Info Check(Cfg cfg)
	{
		try
		{
			string ms = (GetTickCount64() + 120000uL).ToString(CultureInfo.InvariantCulture);
			string q = "*[System[Provider[@Name='Microsoft-Windows-Kernel-Power'] and (EventID=41) and TimeCreated[timediff(@SystemTime) <= " + ms + "]]]";
			using EventLogReader r = new EventLogReader(new EventLogQuery("System", PathType.LogName, q) { ReverseDirection = true });
			using EventRecord ev = r.ReadEvent(TimeSpan.FromSeconds(5.0));
			if (ev == null)
			{
				return null;
			}
			Info info = Parse(ev.ToXml(), ev.TimeCreated ?? DateTime.Now);
			string last = "";
			try
			{
				last = File.ReadAllText(StatePath, Encoding.UTF8).Trim('\0', ' ', '\r', '\n');
			}
			catch
			{
			}
			info.New = cfg.X("lastcrash", "") != info.Id;
			string saved = cfg.X("crashkind", "");
			info.Kind = (!info.New && saved.Length > 0) ? saved : Classify(info, info.New ? last : "");
			if (info.New)
			{
				cfg.XS("lastcrash", info.Id);
				cfg.XS("crashkind", info.Kind);
				Append("Beklenmedik kapanma · yeniden açılış " + info.At.ToString("dd.MM.yyyy HH:mm:ss") + " · " + KindText(info) + " · son durum: " + ((last.Length > 0) ? last : "kayıt yok"));
			}
			return info;
		}
		catch
		{
			return null;
		}
	}

	internal static Info Parse(string xml, DateTime at)
	{
		Info info = new Info { At = at, Id = at.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) };
		XmlDocument doc = new XmlDocument();
		doc.LoadXml(xml);
		foreach (XmlNode node in doc.GetElementsByTagName("Data"))
		{
			string name = node.Attributes?["Name"]?.Value;
			long.TryParse(node.InnerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v);
			if (name == "PowerButtonTimestamp" && v > 0)
			{
				info.Button = DateTime.FromFileTime(v);
			}
			else if (name == "BugcheckCode")
			{
				info.Bugcheck = v;
			}
		}
		return info;
	}

	// Düğme basışı oturumun sonuna denk geliyorsa (son canlı kayıttan sonra ya da açılıştan hemen önce) kapatan odur;
	// saatler önceki bir basış (ekranı uyandırma gibi) sayılmaz.
	internal static string Classify(Info info, string last)
	{
		if (info.Bugcheck != 0)
		{
			return "mavi";
		}
		if (info.Button == null)
		{
			return "guc";
		}
		if ((info.At - info.Button.Value).TotalSeconds <= 90.0)
		{
			return "dugme";
		}
		if (last.Length >= 19 && DateTime.TryParseExact(last.Substring(0, 19), "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var beat) && info.Button.Value >= beat.AddSeconds(-20.0))
		{
			return "dugme";
		}
		return "guc";
	}

	internal static string KindText(Info info)
	{
		if (info.Kind == "mavi")
		{
			return "mavi ekran (0x" + info.Bugcheck.ToString("X") + ")";
		}
		if (info.Kind == "dugme")
		{
			return "güç düğmesine basılarak kapatılmış" + ((info.Button != null) ? (" (" + info.Button.Value.ToString("HH:mm:ss") + ")") : "");
		}
		return "güç bir anda kesilmiş (kapanma anında düğme kaydı yok)";
	}

	public static void Append(string line)
	{
		try
		{
			File.AppendAllText(LogPath, line + "\r\n", Encoding.UTF8);
		}
		catch
		{
		}
	}

	// Tek sektörlük sabit boy: elektrik kesilse bile yarım dosya kalmaz.
	public static void Beat(string state)
	{
		try
		{
			byte[] buf = new byte[512];
			for (int i = 0; i < buf.Length; i++)
			{
				buf[i] = 32;
			}
			byte[] text = Encoding.UTF8.GetBytes(DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " · " + state);
			Array.Copy(text, buf, Math.Min(text.Length, 480));
			using FileStream fs = new FileStream(StatePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read, 512, FileOptions.WriteThrough);
			fs.Write(buf, 0, buf.Length);
		}
		catch
		{
		}
	}
}
