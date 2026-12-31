using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace Nexus;

// Sistem yedeği: NEXUS'un değiştirdiği her ayarın ilk hâli %ProgramData%\NEXUS\sistem_yedegi.txt içinde durur.
// "Her şeyi geri al" düğmesi ve kaldırma (NEXUS.exe --geri-al) buradan geri yükler. Üç kural:
//   1) Eski değer yalnızca bir kez, NEXUS o ayara ilk kez dokunmadan önce saklanır.
//   2) Yalnızca NEXUS'un yazdığı ayar geri alınır; kullanıcı sonradan başka bir değer seçtiyse ona dokunulmaz.
//   3) Yalnızca aşağıdaki izinli yerlere yazılır (dosya bozulsa ya da değiştirilse bile).
internal static class Vault
{
	private class Entry
	{
		public string Orig;

		// NEXUS'un en son yazdığı değer; null ise bu ayara dokunulmadı.
		public string Written;
	}

	public class Report
	{
		public readonly List<string> Done = new List<string>();

		public readonly List<string> Kept = new List<string>();

		// Kendiliğinden geri alınamayan, kullanıcının yapması gerekenler.
		public readonly List<string> Manual = new List<string>();

		public readonly List<string> Failed = new List<string>();

		public bool Restart;

		public bool Dry;

		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			Section(sb, Dry ? "GERİ ALINACAKLAR" : "GERİ ALINDI", Done);
			Section(sb, "DOKUNULMADI (NEXUS'tan sonra değiştirilmiş)", Kept);
			Section(sb, "ELLE YAPILACAK", Manual);
			Section(sb, "BAŞARISIZ", Failed);
			if (Restart)
			{
				sb.AppendLine("Bazı ayarlar bilgisayar yeniden başlayınca tamamlanır.");
			}
			return sb.ToString();
		}

		private static void Section(StringBuilder sb, string title, List<string> items)
		{
			if (items.Count == 0)
			{
				return;
			}
			sb.AppendLine(title);
			foreach (string item in items)
			{
				sb.AppendLine("  - " + item);
			}
			sb.AppendLine();
		}
	}

	private const string None = "-";

	private const string MOUSE = "Control Panel\\Mouse";

	private const string KEYB = "Control Panel\\Keyboard";

	private const string STICKY = "Control Panel\\Accessibility\\StickyKeys";

	private const string FILTER = "Control Panel\\Accessibility\\Keyboard Response";

	private const string TOGGLE = "Control Panel\\Accessibility\\ToggleKeys";

	private const string GPUPREF = "Software\\Microsoft\\DirectX\\UserGpuPreferences";

	private const string IFEO = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\cs2.exe\\PerfOptions";

	private const string HAGS = "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers";

	private const string QOS = "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\QoS";

	private const string SCHEMES = "SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes";

	private const string APPROVED = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\";

	private const string CPUSET = "SYSTEM\\CurrentControlSet\\Control\\Power\\PowerSettings\\54533251-82be-4824-96c1-47b60b740d00\\";

	private const string PLAN = "6f4a1c00-0d1e-4b7a-9c3a-00000000000";

	private const string BALANCED = "381b4222-f694-41f0-9685-ff5bb260df2e";

	// NEXUS'un powercfg'de görünür yaptığı gizli işlemci ayarları (Windows'ta hepsi gizli gelir).
	private static readonly string[] HiddenCpu = new string[7]
	{
		"be337238-0d82-4146-a960-4f3749d470c7", "36687f9e-e3a5-4dbf-b1dc-15eb381c6863", "36687f9e-e3a5-4dbf-b1dc-15eb381c6864", "45bcc044-d885-43e2-8605-ee0ec6e96b59",
		"75b0ae3f-bce0-45a7-8c89-c9611c25e100", "75b0ae3f-bce0-45a7-8c89-c9611c25e101", "0cc5b647-c1df-4637-891a-dec35c318583"
	};

	// kovan, yol, ad, görünen ad, NEXUS'un yazdığı değer, Windows varsayılanı. Son ikisi yalnızca yedek sisteminden
	// önce kurulmuş NEXUS'larda ilk hâli tahmin etmek için.
	private static readonly string[,] Fixed = new string[18, 6]
	{
		{ "HKCU", MOUSE, "MouseSensitivity", "Fare hızı", "S:10", "S:10" },
		{ "HKCU", MOUSE, "MouseSpeed", "Fare ivmesi", "S:0", "S:1" },
		{ "HKCU", MOUSE, "MouseThreshold1", "Fare ivmesi eşiği 1", "S:0", "S:6" },
		{ "HKCU", MOUSE, "MouseThreshold2", "Fare ivmesi eşiği 2", "S:0", "S:10" },
		{ "HKCU", KEYB, "KeyboardDelay", "Klavye tekrar gecikmesi", "S:0", "S:1" },
		{ "HKCU", KEYB, "KeyboardSpeed", "Klavye tekrar hızı", "S:31", "S:31" },
		{ "HKCU", STICKY, "Flags", "Yapışkan tuş kısayolu", "S:506", "S:510" },
		{ "HKCU", FILTER, "Flags", "Filtre tuşu kısayolu", "S:122", "S:126" },
		{ "HKCU", TOGGLE, "Flags", "Geçiş tuşu kısayolu", "S:58", "S:62" },
		{ "HKCU", "Software\\Microsoft\\GameBar", "AutoGameModeEnabled", "Windows Oyun Modu", null, null },
		{ "HKCU", "System\\GameConfigStore", "GameDVR_Enabled", "Xbox arka plan kaydı", "D:0", "D:1" },
		{ "HKCU", "Software\\Microsoft\\Windows\\CurrentVersion\\GameDVR", "AppCaptureEnabled", "Xbox oyun kaydı", "D:0", "D:1" },
		{ "HKLM", IFEO, "CpuPriorityClass", "CS2 işlemci önceliği", "D:3", None },
		{ "HKLM", IFEO, "IoPriority", "CS2 disk önceliği", "D:3", None },
		{ "HKLM", HAGS, "HwSchMode", "Donanım hızlandırmalı GPU zamanlama", null, null },
		{ "HKLM", QOS, "Do not use NLA", "Ağ önceliği ayarı (QoS)", "S:1", None },
		{ "HKLM", SCHEMES, "ActiveOverlayAcPowerScheme", "Windows güç modu (adaptör)", null, null },
		{ "HKLM", SCHEMES, "ActiveOverlayDcPowerScheme", "Windows güç modu (pil)", null, null }
	};

	// Donanım ve komut erişimi; testte sahteleriyle değiştirilir.
	internal class Hooks
	{
		public Func<string, string, string> Run = (string exe, string args) => U.Run(exe, args);

		public Func<string, string> Ps = (string s) => U.Ps(s);

		public Func<int> GetHz = () => Sys.Refresh(out var cur, out var _) ? cur : (-1);

		public Func<int, bool> SetHz = (int hz) => Sys.ApplyHz(hz);

		public Func<string, string> GetBios = (string n) => HpBios.GetBiosSetting(n);

		public Func<string, string, int> SetBios = (string n, string v) => HpBios.SetBiosSetting(n, v);

		public Func<int> GetMux = () => HpBios.Available ? HpBios.GetGpuMode() : (-1);

		public Func<int, int> SetMux = (int m) => HpBios.SetGpuMode((byte)m);

		public Func<byte[], int> SetKbd = (byte[] table) => Kbd.RestoreRaw(table);

		public Func<string[]> ReadDrs = () => NvDrs.ReadState();

		public Func<string[], string> WriteDrs = (string[] v) => NvDrs.RestoreState(v);

		public Action ApplyInput = () => Sys.ApplyInputFromRegistry();

		public Action GpuClocks = () => Sys.GpuClockReset();

		public Action<Guid, Guid> SetOverlay = (Guid ac, Guid dc) => PowerCtl.SetOverlayRaw(ac, dc);

		public Func<int, List<string>> Games = (int unused) => FrameGen.RestoreAll();

		public Func<bool> Cs2 = () =>
		{
			string p = Sys.Cs2VideoPath();
			return p != null && Sys.Cs2RestoreBackup(p);
		};
	}

	internal static Hooks Hw = new Hooks();

	// Testte bütün kayıt defteri işlemleri HKCU\<TestRoot>\HKCU|HKLM altına yönlendirilir.
	internal static string TestRoot;

	internal static string DirOverride;

	private static readonly object lk = new object();

	private static Dictionary<string, Entry> map;

	private static bool legacy;

	public static string Dir => DirOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "NEXUS");

	private static string FilePath => Path.Combine(Dir, "sistem_yedegi.txt");

	public static bool Exists => File.Exists(FilePath);

	public static bool Legacy
	{
		get
		{
			lock (lk)
			{
				Load();
				return legacy;
			}
		}
	}

	// ---- dosya ----

	private static void Load()
	{
		if (map != null)
		{
			return;
		}
		map = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (!File.Exists(FilePath))
			{
				return;
			}
			foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
			{
				if (line.StartsWith("#eski=", StringComparison.Ordinal))
				{
					legacy = line.EndsWith("1", StringComparison.Ordinal);
					continue;
				}
				string[] p = line.Split('\t');
				if (line.StartsWith("#", StringComparison.Ordinal) || p.Length < 2)
				{
					continue;
				}
				map[Uri.UnescapeDataString(p[0])] = new Entry { Orig = Uri.UnescapeDataString(p[1]), Written = (p.Length > 2 && p[2].Length > 0) ? Uri.UnescapeDataString(p[2]) : null };
			}
		}
		catch
		{
		}
	}

	private static void Save()
	{
		try
		{
			MakeDir();
			StringBuilder sb = new StringBuilder("# NEXUS sistem yedegi. Silme: NEXUS kaldirilinca ayarlar buradan geri yuklenir.\r\n#eski=" + (legacy ? "1" : "0") + "\r\n");
			foreach (KeyValuePair<string, Entry> e in map)
			{
				sb.Append(Uri.EscapeDataString(e.Key)).Append('\t').Append(Uri.EscapeDataString(e.Value.Orig ?? None)).Append('\t').Append((e.Value.Written == null) ? "" : Uri.EscapeDataString(e.Value.Written)).Append("\r\n");
			}
			string tmp = FilePath + ".tmp";
			File.WriteAllText(tmp, sb.ToString(), Encoding.UTF8);
			if (File.Exists(FilePath))
			{
				File.Replace(tmp, FilePath, null);
			}
			else
			{
				File.Move(tmp, FilePath);
			}
		}
		catch
		{
		}
	}

	// Klasöre yalnızca yönetici yazabilir: buradaki değerler yönetici yetkisiyle kayıt defterine geri yazılıyor.
	private static void MakeDir()
	{
		if (Directory.Exists(Dir))
		{
			return;
		}
		Directory.CreateDirectory(Dir);
		if (DirOverride != null)
		{
			return;
		}
		try
		{
			DirectorySecurity s = new DirectorySecurity();
			s.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
			InheritanceFlags inh = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
			s.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, inh, PropagationFlags.None, AccessControlType.Allow));
			s.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.FullControl, inh, PropagationFlags.None, AccessControlType.Allow));
			s.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.ReadAndExecute, inh, PropagationFlags.None, AccessControlType.Allow));
			new DirectoryInfo(Dir).SetAccessControl(s);
		}
		catch
		{
		}
	}

	// ---- kayıt defteri ----

	private static RegistryKey Open(string hive, string path, bool write)
	{
		RegistryKey root = (hive == "HKLM") ? Registry.LocalMachine : Registry.CurrentUser;
		if (TestRoot != null)
		{
			root = Registry.CurrentUser;
			path = TestRoot + "\\" + hive + "\\" + path;
		}
		return write ? root.CreateSubKey(path) : root.OpenSubKey(path);
	}

	private static string Enc(object v, RegistryValueKind kind)
	{
		if (v == null)
		{
			return None;
		}
		if (v is int)
		{
			return "D:" + ((int)v).ToString(CultureInfo.InvariantCulture);
		}
		if (v is long)
		{
			return "Q:" + ((long)v).ToString(CultureInfo.InvariantCulture);
		}
		if (v is byte[])
		{
			return "X:" + Convert.ToBase64String((byte[])v);
		}
		return ((kind == RegistryValueKind.ExpandString) ? "E:" : "S:") + Convert.ToString(v, CultureInfo.InvariantCulture);
	}

	private static string RegRead(string hive, string path, string name)
	{
		try
		{
			using RegistryKey k = Open(hive, path, write: false);
			object v = k?.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
			return (v == null) ? None : Enc(v, k.GetValueKind(name));
		}
		catch
		{
			return None;
		}
	}

	private static void RegWrite(string hive, string path, string name, string enc)
	{
		if (enc == None)
		{
			using (RegistryKey probe = Open(hive, path, write: false))
			{
				if (probe == null)
				{
					return;
				}
			}
			using RegistryKey d = Open(hive, path, write: true);
			d.DeleteValue(name, throwOnMissingValue: false);
			return;
		}
		using RegistryKey k = Open(hive, path, write: true);
		string v = enc.Substring(2);
		switch (enc[0])
		{
		case 'D':
			k.SetValue(name, int.Parse(v, CultureInfo.InvariantCulture), RegistryValueKind.DWord);
			break;
		case 'Q':
			k.SetValue(name, long.Parse(v, CultureInfo.InvariantCulture), RegistryValueKind.QWord);
			break;
		case 'X':
			k.SetValue(name, Convert.FromBase64String(v), RegistryValueKind.Binary);
			break;
		case 'E':
			k.SetValue(name, v, RegistryValueKind.ExpandString);
			break;
		default:
			k.SetValue(name, v, RegistryValueKind.String);
			break;
		}
	}

	private static string RegKey(string hive, string path, string name)
	{
		return "reg|" + hive + "|" + path + "|" + name;
	}

	private static bool Allowed(string hive, string path, string name)
	{
		for (int i = 0; i < Fixed.GetLength(0); i++)
		{
			if (Fixed[i, 0] == hive && string.Equals(Fixed[i, 1], path, StringComparison.OrdinalIgnoreCase) && string.Equals(Fixed[i, 2], name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		if (hive == "HKCU" && string.Equals(path, GPUPREF, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string.Equals(path, APPROVED + "Run", StringComparison.OrdinalIgnoreCase) || string.Equals(path, APPROVED + "Run32", StringComparison.OrdinalIgnoreCase) || string.Equals(path, APPROVED + "StartupFolder", StringComparison.OrdinalIgnoreCase);
	}

	// NEXUS'un kayıt defterine yazdığı her şey buradan geçer.
	public static void RegSet(string hive, string path, string name, object value, RegistryValueKind kind)
	{
		lock (lk)
		{
			Load();
			string key = RegKey(hive, path, name);
			string now = RegRead(hive, path, name);
			string next = Enc(value, kind);
			RegWrite(hive, path, name, next);
			if (now != next || (map.TryGetValue(key, out var e) && e.Written != null))
			{
				Mark(key, now, next);
			}
		}
	}

	public static void RegDelete(string hive, string path, string name)
	{
		lock (lk)
		{
			Load();
			string now = RegRead(hive, path, name);
			if (now != None)
			{
				RegWrite(hive, path, name, None);
				Mark(RegKey(hive, path, name), now, None);
			}
		}
	}

	private static void Mark(string key, string orig, string written)
	{
		bool isNew = !map.TryGetValue(key, out var e);
		if (isNew)
		{
			e = new Entry { Orig = orig };
			map[key] = e;
		}
		else if (e.Written == null)
		{
			// Yedekten sonra, NEXUS dokunmadan önce kullanıcı değiştirmiş olabilir: geri dönülecek değer en son hâlidir.
			e.Orig = orig;
		}
		if (isNew || e.Written != written)
		{
			e.Written = written;
			Save();
		}
	}

	// Kayıt defteri dışındaki değişiklikler (Hz, BIOS ayarı, servis...): yazmadan hemen önce çağrılır.
	public static void Touch(string key, string orig, string written)
	{
		if (MainForm.DemoMode || orig == null)
		{
			return;
		}
		lock (lk)
		{
			Load();
			if (map.TryGetValue(key, out var e) && e.Written != null)
			{
				if (e.Written != written)
				{
					e.Written = written;
					Save();
				}
			}
			else if (orig != written)
			{
				Mark(key, orig, written);
			}
		}
	}

	// NEXUS kendi planını açmadan önce etkin olan plan (kullanıcı arada değiştirdiyse güncellenir).
	public static void NotePlan(Guid plan)
	{
		lock (lk)
		{
			Load();
			string s = plan.ToString();
			if (map.Count == 0 || s.StartsWith(PLAN, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (!map.TryGetValue("plan|aktif", out var e) || e.Orig != s)
			{
				map["plan|aktif"] = new Entry { Orig = s };
				Save();
			}
		}
	}

	private static string OrigOf(string key)
	{
		return map.TryGetValue(key, out var e) ? e.Orig : null;
	}

	// ---- ilk yedek ----

	// NEXUS sisteme dokunmadan önce bir kez. used: NEXUS bu bilgisayarda yedek sisteminden önce çalışmış;
	// ilk hâl bilinmediği için NEXUS'un bıraktığı izler tanınır ve karşılarına Windows varsayılanı yazılır.
	public static void Ensure(bool used, string prevPlan, IEnumerable<string> gpuExes, ICollection<string> gameNames)
	{
		lock (lk)
		{
			Load();
			if (map.Count > 0)
			{
				return;
			}
			legacy = used;
			bool aim = RegRead("HKCU", STICKY, "Flags") == "S:506" && RegRead("HKCU", FILTER, "Flags") == "S:122";
			for (int i = 0; i < Fixed.GetLength(0); i++)
			{
				string hive = Fixed[i, 0];
				string path = Fixed[i, 1];
				string name = Fixed[i, 2];
				string cur = RegRead(hive, path, name);
				Entry e = new Entry { Orig = cur };
				// Fare / klavye değerleri tek başına kullanıcının seçimi olabilir; yalnızca "Hassas fare modu" izi varsa NEXUS'undur.
				if (used && Fixed[i, 4] != null && cur == Fixed[i, 4] && Fixed[i, 5] != cur && (i > 8 || aim))
				{
					e.Orig = Fixed[i, 5];
					e.Written = cur;
				}
				map[RegKey(hive, path, name)] = e;
			}
			foreach (string g in HiddenCpu)
			{
				string cur = RegRead("HKLM", CPUSET + g, "Attributes");
				map["attr|" + g] = new Entry { Orig = used ? "D:1" : cur, Written = (used && cur == "D:0") ? "D:0" : null };
			}
			string active = RegRead("HKLM", SCHEMES, "ActivePowerScheme");
			active = (active == None) ? "" : active.Substring(2).ToLowerInvariant();
			if (active.Length == 0 || active.StartsWith(PLAN, StringComparison.Ordinal))
			{
				active = (string.IsNullOrEmpty(prevPlan) || prevPlan.StartsWith(PLAN, StringComparison.OrdinalIgnoreCase)) ? BALANCED : prevPlan.ToLowerInvariant();
			}
			map["plan|aktif"] = new Entry { Orig = active };
			if (used)
			{
				if (RegRead("HKLM", "SYSTEM\\CurrentControlSet\\Services\\HPOmenCap", "Start") == "D:4")
				{
					map["svc|HPOmenCap"] = new Entry { Orig = "D:2", Written = "D:4" };
				}
				LegacyGpu(gpuExes, gameNames);
			}
			Save();
		}
	}

	private static void LegacyGpu(IEnumerable<string> gpuExes, ICollection<string> gameNames)
	{
		HashSet<string> mine = new HashSet<string>(gpuExes ?? new string[0], StringComparer.OrdinalIgnoreCase);
		try
		{
			using RegistryKey k = Open("HKCU", GPUPREF, write: false);
			if (k == null)
			{
				return;
			}
			foreach (string exe in k.GetValueNames())
			{
				string file = "";
				try
				{
					file = Path.GetFileNameWithoutExtension(exe);
				}
				catch
				{
				}
				bool own = file.Equals("NEXUS", StringComparison.OrdinalIgnoreCase) || file.Equals("GHOST", StringComparison.OrdinalIgnoreCase);
				bool game = gameNames != null && gameNames.Contains(file) && Convert.ToString(k.GetValue(exe)).Contains("GpuPreference=2");
				if (own || game || mine.Contains(exe))
				{
					map[RegKey("HKCU", GPUPREF, exe)] = new Entry { Orig = None, Written = RegRead("HKCU", GPUPREF, exe) };
				}
			}
		}
		catch
		{
		}
	}

	// İnsan eliyle de geri yüklenebilecek tam kopya: bütün güç planları ve NEXUS'un dokunduğu kayıt defteri dalları.
	public static void FullCopy()
	{
		string dir = Path.Combine(Dir, "ilk_yedek");
		if (Directory.Exists(dir))
		{
			return;
		}
		try
		{
			MakeDir();
			Directory.CreateDirectory(dir);
			foreach (Match m in Regex.Matches(Hw.Run("powercfg.exe", "/list"), "[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}"))
			{
				if (!m.Value.StartsWith(PLAN, StringComparison.OrdinalIgnoreCase))
				{
					Hw.Run("powercfg.exe", "/export \"" + Path.Combine(dir, "plan_" + m.Value + ".pow") + "\" " + m.Value);
				}
			}
			HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "HKCU\\" + GPUPREF, "HKCU\\" + APPROVED.TrimEnd('\\'), "HKLM\\" + APPROVED.TrimEnd('\\'), "HKLM\\" + CPUSET.TrimEnd('\\') };
			for (int i = 0; i < Fixed.GetLength(0); i++)
			{
				paths.Add(Fixed[i, 0] + "\\" + Fixed[i, 1]);
			}
			int n = 0;
			foreach (string p in paths)
			{
				Hw.Run("reg.exe", "export \"" + p + "\" \"" + Path.Combine(dir, "kayit_" + (++n).ToString("00") + ".reg") + "\" /y");
			}
			File.WriteAllText(Path.Combine(dir, "OKU.txt"), "NEXUS'un " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " tarihinde aldigi sistem yedegi." + (legacy ? " NEXUS bu tarihten once de kullanilmisti." : "") + "\r\n.reg dosyalari cift tiklanarak, .pow dosyalari 'powercfg /import dosya.pow' ile geri yuklenir.\r\n", Encoding.UTF8);
		}
		catch
		{
		}
	}

	// ---- geri alma ----

	private static string Label(string hive, string path, string name)
	{
		for (int i = 0; i < Fixed.GetLength(0); i++)
		{
			if (Fixed[i, 0] == hive && string.Equals(Fixed[i, 1], path, StringComparison.OrdinalIgnoreCase) && string.Equals(Fixed[i, 2], name, StringComparison.OrdinalIgnoreCase))
			{
				return Fixed[i, 3];
			}
		}
		if (string.Equals(path, GPUPREF, StringComparison.OrdinalIgnoreCase))
		{
			return "Grafik tercihi: " + Path.GetFileName(name);
		}
		return "Başlangıç programı: " + name;
	}

	// deneme: hiçbir şey değiştirilmez, yalnızca ne yapılacağı yazılır.
	public static Report RestoreAll(bool dry)
	{
		Report r = new Report { Dry = dry };
		lock (lk)
		{
			Load();
			bool input = false;
			foreach (KeyValuePair<string, Entry> kv in new List<KeyValuePair<string, Entry>>(map))
			{
				Entry e = kv.Value;
				// NVIDIA ayarları aşağıda topluca geri alınır.
				if (e.Written == null || kv.Key == "nvdrs")
				{
					continue;
				}
				string[] p = kv.Key.Split(new char[1] { '|' }, 4);
				Step(r, kv.Key, () =>
				{
					bool ok = (p[0] == "reg" && p.Length == 4) ? RestoreReg(r, p[1], p[2], p[3], e, dry, ref input) : RestoreOther(r, p, e, dry);
					if (ok && !dry)
					{
						e.Written = null;
					}
				});
			}
			if (input && !dry)
			{
				Step(r, "fare", Hw.ApplyInput);
			}
			Step(r, "güç planları", () =>
			{
				RestorePlans(r, dry);
			});
			Step(r, "NVIDIA", () =>
			{
				RestoreDrs(r, dry);
			});
			Step(r, "ağ", () =>
			{
				string n = Hw.Ps("@(Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'GHOST_*' -or $_.Name -like 'NEXUS_*' }).Count").Trim();
				if (n.Length > 0 && n != "0")
				{
					if (!dry)
					{
						Hw.Ps("Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'GHOST_*' -or $_.Name -like 'NEXUS_*' } | Remove-NetQosPolicy -PolicyStore ActiveStore -Confirm:$false -ErrorAction SilentlyContinue");
					}
					r.Done.Add("Ağ öncelik ve hız kuralları silindi (" + n + ")");
				}
			});
			Step(r, "başlangıç görevi", () =>
			{
				string list = Hw.Run("schtasks.exe", "/query /fo csv /nh");
				foreach (string t in new string[3] { "NEXUS_Baslangic", "GHOST_Baslangic", "OmenPerformans_Baslangic" })
				{
					if (list.IndexOf("\\" + t + "\"", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (!dry)
						{
							Hw.Run("schtasks.exe", "/delete /tn \"" + t + "\" /f");
						}
						r.Done.Add("Başlangıç görevi silindi: " + t);
					}
				}
			});
			if (!dry)
			{
				Step(r, "GPU saat kilidi", Hw.GpuClocks);
				Step(r, "oyun ayarları", () =>
				{
					foreach (string s in Hw.Games(0))
					{
						r.Done.Add(s);
					}
					if (Hw.Cs2())
					{
						r.Done.Add("CS2 grafik ayarları eski hâline döndü");
					}
				});
				// Artık her şey ilk hâlinde: bundan sonraki değişikliklerin eski değeri kesin bilinir.
				if (r.Failed.Count == 0)
				{
					legacy = false;
				}
				Save();
			}
		}
		return r;
	}

	private static void Step(Report r, string name, Action a)
	{
		try
		{
			a();
		}
		catch (Exception ex)
		{
			r.Failed.Add(name + ": " + ex.Message);
		}
	}

	private static bool RestoreReg(Report r, string hive, string path, string name, Entry e, bool dry, ref bool input)
	{
		string label = Label(hive, path, name);
		if (!Allowed(hive, path, name))
		{
			r.Failed.Add(label + ": izinli listede değil");
			return false;
		}
		string cur = RegRead(hive, path, name);
		if (string.Equals(path, SCHEMES, StringComparison.OrdinalIgnoreCase))
		{
			// Güç modu, planlarla birlikte geri alınır.
			return true;
		}
		if (string.Equals(path, GPUPREF, StringComparison.OrdinalIgnoreCase))
		{
			// Windows aynı değere kendi alanlarını ekliyor: yalnızca GpuPreference alanı karşılaştırılır ve geri alınır.
			int pc = Pref(cur);
			if (cur == None || pc == Pref(e.Orig))
			{
				return true;
			}
			if (pc != Pref(e.Written))
			{
				r.Kept.Add(label);
				return true;
			}
			if (!dry)
			{
				RegWrite(hive, path, name, WithPref(cur, Pref(e.Orig)));
			}
			r.Done.Add(label);
			return true;
		}
		if (cur == e.Orig)
		{
			return true;
		}
		if (cur != e.Written)
		{
			r.Kept.Add(label);
			return true;
		}
		if (!dry)
		{
			RegWrite(hive, path, name, e.Orig);
			if (e.Orig == None && string.Equals(path, IFEO, StringComparison.OrdinalIgnoreCase))
			{
				DropEmpty(hive, IFEO);
				DropEmpty(hive, IFEO.Substring(0, IFEO.LastIndexOf('\\')));
			}
		}
		if (path == MOUSE || path == KEYB || path == STICKY || path == FILTER || path == TOGGLE)
		{
			input = true;
		}
		if (path == HAGS)
		{
			r.Restart = true;
		}
		r.Done.Add(label);
		return true;
	}

	private static void DropEmpty(string hive, string path)
	{
		using (RegistryKey k = Open(hive, path, write: false))
		{
			if (k == null || k.ValueCount > 0 || k.SubKeyCount > 0)
			{
				return;
			}
		}
		int i = path.LastIndexOf('\\');
		using RegistryKey parent = Open(hive, path.Substring(0, i), write: true);
		parent.DeleteSubKey(path.Substring(i + 1), throwOnMissingSubKey: false);
	}

	internal static int Pref(string enc)
	{
		Match m = Regex.Match(enc ?? "", "GpuPreference=(\\d)", RegexOptions.IgnoreCase);
		return m.Success ? (m.Groups[1].Value[0] - '0') : 0;
	}

	internal static string WithPref(string enc, int pref)
	{
		List<string> parts = new List<string>();
		foreach (string s in enc.Substring(2).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries))
		{
			if (!s.Trim().StartsWith("GpuPreference=", StringComparison.OrdinalIgnoreCase))
			{
				parts.Add(s.Trim());
			}
		}
		if (pref > 0)
		{
			parts.Add("GpuPreference=" + pref);
		}
		return (parts.Count == 0) ? None : ("S:" + string.Join(";", parts.ToArray()) + ";");
	}

	private static bool RestoreOther(Report r, string[] p, Entry e, bool dry)
	{
		switch (p[0])
		{
		case "attr":
			if (Array.IndexOf(HiddenCpu, p[1]) < 0 || e.Orig != "D:1" || RegRead("HKLM", CPUSET + p[1], "Attributes") == "D:1")
			{
				return true;
			}
			if (!dry)
			{
				Hw.Run("powercfg.exe", "-attributes SUB_PROCESSOR " + p[1] + " +ATTRIB_HIDE");
			}
			if (!r.Done.Contains("Gizli güç ayarları yeniden gizlendi"))
			{
				r.Done.Add("Gizli güç ayarları yeniden gizlendi");
			}
			return true;
		case "bal":
			// Dengeli planın ilk açılışta düzeltilen değerleri: "ac,dc".
			if (!dry && Guid.TryParse(p[1], out var bg))
			{
				string[] v = e.Orig.Split(',');
				Hw.Run("powercfg.exe", "/setacvalueindex " + BALANCED + " SUB_PROCESSOR " + bg + " " + uint.Parse(v[0]));
				Hw.Run("powercfg.exe", "/setdcvalueindex " + BALANCED + " SUB_PROCESSOR " + bg + " " + uint.Parse(v[1]));
			}
			if (!r.Done.Contains("Windows Dengeli planının işlemci değerleri"))
			{
				r.Done.Add("Windows Dengeli planının işlemci değerleri");
			}
			return true;
		case "hz":
		{
			int cur = Hw.GetHz();
			int orig = int.Parse(e.Orig, CultureInfo.InvariantCulture);
			if (cur == orig || cur <= 0)
			{
				return true;
			}
			if (cur.ToString(CultureInfo.InvariantCulture) != e.Written)
			{
				r.Kept.Add("Ekran yenileme hızı");
				return true;
			}
			if (!dry && !Hw.SetHz(orig))
			{
				r.Failed.Add("Ekran yenileme hızı (" + orig + " Hz)");
				return false;
			}
			r.Done.Add("Ekran yenileme hızı: " + orig + " Hz");
			return true;
		}
		case "bios":
			if (p[1] != "Adaptive Battery Extender")
			{
				return true;
			}
			if (Hw.GetBios(p[1]) != e.Written)
			{
				return true;
			}
			if (!dry && Hw.SetBios(p[1], e.Orig) != 0)
			{
				r.Failed.Add("HP " + p[1] + " (BIOS)");
				return false;
			}
			r.Done.Add("HP " + p[1] + " (BIOS): " + e.Orig);
			return true;
		case "mux":
			if (Hw.GetMux().ToString(CultureInfo.InvariantCulture) != e.Written)
			{
				return true;
			}
			if (!dry && Hw.SetMux(int.Parse(e.Orig, CultureInfo.InvariantCulture)) != 0)
			{
				r.Failed.Add("GPU modu (MUX)");
				return false;
			}
			r.Done.Add("GPU modu (MUX)");
			r.Restart = true;
			return true;
		case "kbd":
			if (!dry && Hw.SetKbd(Convert.FromBase64String(e.Orig)) != 0)
			{
				r.Failed.Add("Klavye rengi");
				return false;
			}
			r.Done.Add("Klavye rengi");
			return true;
		case "task":
			if (p[1] != "MSIAfterburner" && p[1] != "LightStudioHelper")
			{
				return true;
			}
			if (Hw.Run("schtasks.exe", "/query /tn " + p[1] + " /fo csv /nh").IndexOf(p[1], StringComparison.OrdinalIgnoreCase) < 0)
			{
				return true;
			}
			if (!dry)
			{
				Hw.Run("schtasks.exe", "/change /tn " + p[1] + " /enable");
			}
			r.Done.Add("Başlangıç görevi yeniden açıldı: " + p[1]);
			return true;
		case "svc":
			if (p[1] != "HPOmenCap")
			{
				return true;
			}
			r.Manual.Add("OMEN Gaming Hub kaldırılmıştı. İstersen Microsoft Store'dan yeniden kur (NEXUS mağaza uygulamasını kendisi kuramaz).");
			if (RegRead("HKLM", "SYSTEM\\CurrentControlSet\\Services\\HPOmenCap", "Start") != e.Written)
			{
				return true;
			}
			if (!dry)
			{
				Hw.Run("sc.exe", "config HPOmenCap start= " + ((e.Orig == "D:3") ? "demand" : ((e.Orig == "D:1") ? "system" : "auto")));
			}
			r.Done.Add("HP Omen servisi yeniden etkin");
			return true;
		}
		return true;
	}

	private static void RestorePlans(Report r, bool dry)
	{
		string list = Hw.Run("powercfg.exe", "/list").ToLowerInvariant();
		string cur = Hw.Run("powercfg.exe", "/getactivescheme").ToLowerInvariant();
		string back = OrigOf("plan|aktif") ?? BALANCED;
		if (!Guid.TryParse(back, out var _) || !list.Contains(back))
		{
			back = BALANCED;
		}
		if (cur.Contains(PLAN))
		{
			if (!dry)
			{
				Hw.Run("powercfg.exe", "/setactive " + back);
			}
			r.Done.Add("Güç planı: " + ((back == BALANCED) ? "Windows Dengeli" : "önceki planın"));
		}
		int n = 0;
		foreach (int i in new int[5] { 1, 2, 3, 4, 9 })
		{
			if (list.Contains(PLAN + i))
			{
				if (!dry)
				{
					Hw.Run("powercfg.exe", "/delete " + PLAN + i);
				}
				n++;
			}
		}
		if (n > 0)
		{
			r.Done.Add(n + " NEXUS güç planı silindi");
			if (!dry)
			{
				Guid Saved(string name)
				{
					string ov = OrigOf(RegKey("HKLM", SCHEMES, name));
					return (!legacy && ov != null && ov != None && Guid.TryParse(ov.Substring(2), out var g)) ? g : Guid.Empty;
				}
				Hw.SetOverlay(Saved("ActiveOverlayAcPowerScheme"), Saved("ActiveOverlayDcPowerScheme"));
			}
			r.Done.Add("Windows güç modu");
		}
	}

	private static void RestoreDrs(Report r, bool dry)
	{
		string[] now = Hw.ReadDrs();
		if (now == null)
		{
			return;
		}
		string saved = OrigOf("nvdrs");
		bool touched = map.TryGetValue("nvdrs", out var e) && e.Written != null;
		// Yedekten önce uygulanmışsa: altı değerin hepsi NEXUS'un ayarıyla birebir aynıysa onundur.
		int same = 0;
		for (int i = 0; i < now.Length; i++)
		{
			if (now[i] == NvDrs.Vals[i].ToString(CultureInfo.InvariantCulture))
			{
				same++;
			}
		}
		if (!touched && !(legacy && same == now.Length))
		{
			return;
		}
		string[] orig = (touched && saved != null) ? saved.Split(',') : new string[now.Length];
		string[] want = new string[now.Length];
		int n = 0;
		for (int j = 0; j < now.Length; j++)
		{
			string o = (j < orig.Length && !string.IsNullOrEmpty(orig[j])) ? orig[j] : None;
			// Kullanıcının sonradan NVIDIA panelinden değiştirdiği değere dokunulmaz (null: atla).
			if (now[j] == NvDrs.Vals[j].ToString(CultureInfo.InvariantCulture) && o != now[j])
			{
				want[j] = o;
				n++;
			}
		}
		if (n > 0)
		{
			string err = dry ? null : Hw.WriteDrs(want);
			if (err != null)
			{
				r.Failed.Add("NVIDIA 3D ayarları: " + err);
				return;
			}
			r.Done.Add("NVIDIA genel 3D ayarları (" + n + ")");
		}
		if (touched && !dry)
		{
			e.Written = null;
		}
	}
}
