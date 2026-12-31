using System;
using System.Collections.Generic;

namespace Nexus;

// HP Victus / OMEN "çeviri tablosu": NEXUS'un genel isteğini (performans modu, fan hızı, watt) o modelin
// anladığı BIOS değerine çevirir. Model farkları iki açık kaynaktan derlendi: Linux hp-wmi sürücüsünün anakart
// listesi ve OmenCore (MIT, theantipopau/omencore) kullanıcı doğrulamaları. Yalnızca 8BD4 bu bilgisayarda denendi;
// diğerlerinde emin olunmayan komut gönderilmez ve çalışmayan komut çalışma anında fark edilip bırakılır.
internal static class HpModel
{
	private enum Kind
	{
		// 0x1A ile 0x00 / 0x01, 0x29 ile CPU gücü (Linux: victus_s)
		S,
		// 0x1A ile 0x30 / 0x31, 0x29 var (Linux: omen_v1)
		V1,
		// Eski modeller: performans değeri BIOS'un bildirdiği sürüme göre, 0x29 bilinmiyor
		Old
	}

	private static readonly Dictionary<string, Kind> known = Build();

	// BIOS ne bildirirse bildirsin 0x00 / 0x01 kullanan OMEN'ler.
	private static readonly HashSet<string> forceV0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"8607", "8746", "8747", "8748", "8749", "874A"
	};

	// Performans modunu 120 sn sonra kendiliğinden bırakan OMEN'ler: düzenli yenilenir.
	private static readonly HashSet<string> timed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"8A15", "8A17", "8A42", "8BAD"
	};

	private static Dictionary<string, Kind> Build()
	{
		Dictionary<string, Kind> d = new Dictionary<string, Kind>(StringComparer.OrdinalIgnoreCase);
		Add(d, Kind.S, "8BD4 8BD5 8BBE 8B2F 8C30 8C99 8C9A 8C9C 8DE1");
		Add(d, Kind.V1, "8BC2 8DD0 8902 8A44 8A4D 8BAA 8BA9 8BAB 8BB3 8BCA 8BCD 8C76 8C77 8C78 8CC0 8D24 8D26 8D3F 8D40 8D41 8D42 8D87 8D88 8DD6 8E35 8E41 8F06 8F1C 8F21");
		// 2021-2022 Victus
		Add(d, Kind.Old, "88D9 88DA 88DB 88EB 88EC 88ED 88EE 88F8 8A25 8A26 8A3C 8A3D 8A3E 8BC8 8C2D 8C3F");
		// 88D2: 0x29'a yazılan 0, varsayılana dönmek yerine 0 W demek; bu yüzden V1 değil.
		Add(d, Kind.Old, "84DA 84DB 84DC 8572 8573 8574 8575 8600 8601 8602 8603 8604 8605 8606 8607 860A 8746 8747 8748 8749 874A 8786 8787 8788 878A 878B 878C 87B5 "
			+ "886B 886C 88C8 88CB 88D1 88D2 88F4 88F5 88F6 88F7 88FD 88FE 88FF 8900 8901 8912 8917 8918 8949 894A 89EB 8A13 8A14 8A15 8A17 8A18 8A42 8A43 8BAD 8C58");
		return d;
	}

	private static void Add(Dictionary<string, Kind> d, Kind k, string boards)
	{
		foreach (string b in boards.Split(' '))
		{
			d[b] = k;
		}
	}

	public static string Board = "";

	public static bool IsVictus;

	public static bool IsOmen;

	// Bütün ayarları gerçek cihazda ölçülen tek model.
	public static bool Tested;

	public static bool Known;

	// BIOS'a gönderilen performans modu değerleri.
	public static byte ThermalDefault;

	public static byte ThermalPerf = 1;

	// 0x29 (CPU PL1/PL2): bazı modellerde "0" varsayılana dönmek yerine 0 W demek; emin olunmayan modele gönderilmez.
	public static bool CpuPower;

	// 0x10 sorgusu bu anakartta fanları elle denetime alabiliyor; yerine fan tablosu okunur.
	public static bool TriggerByTable;

	// Fan devri önce gerçek devir sayacından (0x11) okunur; 0x2D bu modellerde yalnızca istenen hızı geri verebilir.
	public static bool Tacho;

	// Fan kademesi devir (x100 rpm) değil yüzde: 2025 sonrası bazı OMEN'ler.
	public static bool Percent;

	public static bool Timed;

	// OMEN masaüstü: fanlar bu arayüzle yönetilmiyor.
	public static bool NoFan;

	// Fan tablosu gerçek tavanı göstermeyen modeller için en yüksek kademe (0: tabloyu kullan).
	public static int MaxLevel;

	// FanLevel(0, 0) "otomatik" değil "dur" demek. Yalnızca serinken ve davranışı ölçülen modelde kullanılır.
	public static bool ZeroOk => Tested;

	public static void Detect(string board, string model, byte[] sys)
	{
		Board = (board ?? "").Trim().ToUpperInvariant();
		string m = (model ?? "").ToUpperInvariant();
		int policy = (sys != null && sys.Length > 3) ? sys[3] : (-1);
		// Ek yetenek biti: 0x29'un biçimi bu modellerde farklı.
		bool wide29 = sys != null && sys.Length > 4 && (sys[4] & 0x10) != 0;
		Kind kind;
		Known = known.TryGetValue(Board, out kind);
		IsVictus = m.Contains("VICTUS");
		IsOmen = !IsVictus && m.Contains("OMEN");
		Tested = Board == "8BD4";
		bool gaming = IsVictus || IsOmen || Known;
		if (!Known)
		{
			kind = (gaming && policy >= 1) ? Kind.V1 : Kind.Old;
		}
		bool v1 = kind == Kind.V1 || (kind == Kind.Old && IsOmen && policy >= 1 && !forceV0.Contains(Board));
		ThermalDefault = (byte)(v1 ? 0x30 : 0);
		ThermalPerf = (byte)(v1 ? 0x31 : 1);
		CpuPower = Known && kind != Kind.Old && !wide29;
		TriggerByTable = Board == "8C2F";
		Tacho = kind == Kind.Old || Board == "8C2F";
		Percent = policy >= 2 || Board == "8D41" || Board == "8D42";
		Timed = timed.Contains(Board);
		NoFan = IsOmen && (m.Contains("DESKTOP") || m.Contains("OBELISK") || m.Contains("25L") || m.Contains("30L") || m.Contains("35L") || m.Contains("40L") || m.Contains("45L"));
		MaxLevel = (Percent ? 100 : ((Board == "8E5F") ? 55 : 0));
	}

	public static string Summary()
	{
		string text = (IsVictus ? "Victus " : (IsOmen ? "OMEN " : "HP ")) + Board;
		return text + (Tested ? " · tam test edildi" : (Known ? " · bilinen model" : " · listede yok, BIOS'a gore secildi"))
			+ " · termal 0x" + ThermalDefault.ToString("X2") + "/0x" + ThermalPerf.ToString("X2") + (Timed ? " (yenilenir)" : "")
			+ " · 0x29=" + (CpuPower ? "acik" : "kapali") + " · devir=" + (Percent ? "0x38" : (Tacho ? "0x11" : "0x2D"))
			+ " · kademe=" + (Percent ? "yuzde" : "x100 rpm") + (NoFan ? " · fan yonetilmiyor" : "");
	}
}
