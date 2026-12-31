using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

namespace Nexus;

internal static class T
{
	public class Def
	{
		public string Name;

		public string Group;

		public string Img;

		public bool Dark;

		public bool Simple;

		public Color Accent;

		public Color Tint;

		public int Kind;

		public int Art;

		public int Seed
		{
			get
			{
				int num = -2128831035;
				string name = Name;
				foreach (char c in name)
				{
					num = (num ^ c) * 16777619;
				}
				return num & 0x7FFFFFFF;
			}
		}

		public Def(string n, bool dark, Color accent, Color tint, int kind)
		{
			Name = n;
			Dark = dark;
			Accent = accent;
			Tint = tint;
			Kind = kind;
		}
	}

	public static Color Bg = Color.FromArgb(13, 15, 21);

	public static Color Side = Color.FromArgb(9, 10, 15);

	public static Color Card = Color.FromArgb(22, 25, 35);

	public static Color CardHi = Color.FromArgb(30, 34, 47);

	public static Color Line = Color.FromArgb(38, 43, 58);

	public static Color Text = Color.FromArgb(236, 239, 246);

	public static Color Sub = Color.FromArgb(146, 153, 172);

	public static Color Dim = Color.FromArgb(88, 94, 114);

	public static Color Red = Color.FromArgb(255, 0, 85);

	public static Color Cyan = Color.FromArgb(0, 212, 255);

	public static Color Green = Color.FromArgb(0, 222, 128);

	public static Color Amber = Color.FromArgb(255, 184, 0);

	public static Color Blue = Color.FromArgb(72, 152, 255);

	public static Color Purple = Color.FromArgb(168, 112, 255);

	public static Color OnAccent = Color.White;

	public static int Theme;

	public static bool IsDark = true;

	private static readonly Def[] BaseThemes = new Def[80]
	{
		new Def("Siyah", dark: true, C(255, 0, 85), C(0, 0, 0), 1),
		new Def("Siyah Beyaz", dark: true, Color.White, C(0, 0, 0), 2),
		D("Neon Mavi", C(0, 200, 255), C(0, 110, 255)),
		Art(D("Mor Gece", C(168, 85, 255), C(110, 50, 220)), 13),
		Art(D("Zümrüt", C(0, 230, 138), C(0, 170, 100)), 9),
		D("Gün Batımı", C(255, 122, 26), C(220, 80, 30)),
		Art(D("Sakura Gece", C(255, 95, 168), C(210, 50, 130)), 3),
		Art(D("Okyanus", C(0, 200, 180), C(0, 140, 150)), 4),
		D("Altın", C(240, 182, 40), C(170, 130, 30)),
		D("Bordo", C(230, 50, 80), C(150, 20, 50)),
		Art(D("Siber", C(255, 60, 200), C(90, 40, 200)), 1),
		Art(D("Toksik", C(160, 255, 0), C(80, 160, 0)), 11),
		Art(D("Buz", C(140, 220, 255), C(70, 150, 220)), 12),
		Art(D("Gece Yarısı", C(110, 120, 255), C(50, 60, 200)), 10),
		Art(D("Galaksi", C(225, 90, 255), C(90, 40, 180)), 2),
		Art(D("Lav", C(255, 75, 20), C(200, 40, 0)), 6),
		Art(D("Orman", C(70, 205, 100), C(30, 110, 50)), 5),
		D("Grafit", C(90, 160, 255), C(110, 115, 130)),
		D("Kahve", C(215, 155, 95), C(130, 85, 45)),
		D("Gece Mavisi", C(30, 110, 255), C(20, 50, 150)),
		D("Kraliyet", C(255, 200, 60), C(90, 40, 160)),
		Art(D("Kızıl Gezegen", C(255, 90, 60), C(160, 40, 20)), 13),
		D("Turkuaz", C(0, 220, 200), C(0, 120, 120)),
		D("Gül Kurusu", C(220, 110, 150), C(120, 50, 80)),
		Art(D("Neon Şehir", C(255, 40, 180), C(80, 20, 140)), 10),
		Art(D("Kutup Gecesi", C(80, 200, 255), C(20, 80, 160)), 9),
		Art(D("Kar Gecesi", C(200, 220, 255), C(90, 110, 160)), 12),
		Art(D("Uzay", C(90, 160, 255), C(30, 60, 160)), 2),
		Art(D("Sentetik", C(0, 240, 255), C(120, 0, 200)), 1),
		D("Kehribar", C(255, 150, 20), C(140, 70, 10)),
		D("Mürdüm", C(190, 60, 200), C(100, 30, 110)),
		D("Çelik", C(150, 175, 200), C(90, 100, 115)),
		Art(D("Okyanus Gecesi", C(60, 140, 255), C(20, 60, 140)), 4),
		Art(D("Ametist", C(190, 120, 255), C(80, 40, 170)), 2),
		Art(D("Volkan", C(255, 110, 40), C(150, 30, 10)), 6),
		Art(D("Şafak", C(255, 140, 110), C(130, 50, 90)), 3),
		Art(D("Tayga", C(120, 220, 160), C(20, 90, 70)), 5),
		D("Yakut", C(235, 30, 70), C(110, 10, 35)),
		L("Beyaz", C(232, 0, 80), C(120, 130, 160)),
		new Def("Kar", dark: false, C(25, 25, 30), C(128, 128, 128), 3),
		Art(L("Pembe", C(236, 50, 145), C(255, 105, 180)), 7),
		Art(L("Lavanta", C(135, 85, 230), C(160, 120, 240)), 15),
		L("Bebek Mavisi", C(30, 135, 240), C(100, 170, 255)),
		L("Nane", C(0, 165, 125), C(60, 210, 170)),
		L("Şeftali", C(245, 105, 55), C(255, 160, 110)),
		L("Limon", C(190, 145, 0), C(250, 215, 40)),
		Art(L("Kum", C(180, 120, 55), C(215, 180, 130)), 14),
		Art(L("Gül", C(220, 45, 85), C(240, 110, 140)), 16),
		Art(L("Gökyüzü", C(0, 145, 215), C(90, 190, 240)), 8),
		L("Leylak", C(175, 70, 200), C(205, 140, 225)),
		L("Mercan", C(245, 80, 80), C(255, 140, 130)),
		L("Pamuk Şeker", C(240, 80, 170), C(130, 180, 255)),
		Art(L("Kiraz Çiçeği", C(235, 70, 120), C(250, 160, 190)), 16),
		Art(L("Bahar", C(80, 170, 60), C(150, 210, 120)), 15),
		Art(L("Bulut", C(90, 120, 200), C(170, 190, 230)), 8),
		Art(L("Çöl Güneşi", C(220, 100, 30), C(235, 190, 130)), 14),
		Art(L("Bokeh", C(120, 110, 255), C(190, 170, 255)), 7),
		Art(L("Buzul", C(50, 140, 220), C(150, 190, 230)), 12),
		L("Pastel Mor", C(150, 100, 220), C(200, 170, 240)),
		L("Pastel Yeşil", C(60, 170, 110), C(150, 220, 180)),
		L("Turuncu Sorbe", C(240, 120, 40), C(255, 190, 140)),
		L("Deniz Köpüğü", C(0, 160, 170), C(120, 220, 220)),
		L("Vanilya", C(190, 150, 60), C(240, 225, 180)),
		L("Pudra", C(200, 90, 120), C(240, 190, 200)),
		L("Krem", C(160, 110, 80), C(230, 210, 190)),
		Art(L("Pembe Bulut", C(230, 80, 150), C(250, 180, 215)), 8),
		Art(L("Lila Bahçe", C(150, 90, 210), C(210, 180, 240)), 15),
		Art(L("Altın Kum", C(200, 140, 30), C(240, 210, 150)), 14),
		S("Mor", dark: true, C(150, 90, 255)),
		S("Mavi", dark: true, C(50, 130, 255)),
		S("Kırmızı", dark: true, C(240, 50, 70)),
		S("Yeşil", dark: true, C(40, 200, 110)),
		S("Turuncu", dark: true, C(255, 130, 30)),
		S("Fuşya", dark: true, C(255, 90, 170)),
		S("Lacivert", dark: true, C(70, 100, 230)),
		S("Gri", dark: true, C(170, 175, 185)),
		S("Açık Mor", dark: false, C(130, 80, 220)),
		S("Açık Mavi", dark: false, C(40, 120, 230)),
		S("Açık Yeşil", dark: false, C(30, 150, 90)),
		S("Açık Pembe", dark: false, C(220, 60, 140))
	};

	private static readonly string[] ExtraSpec = new string[120]
	{
		"Büyük Dalga|L|1C468C|E1D4B4|17|anime", "Mürekkep Dalga|D|6EAAE6|14325A|17|anime", "Hokusai Sabahı|L|286EA0|EAE0C8|17|anime", "Mürekkep|L|28283A|D2CDC3|17|anime", "Fuji Şafağı|L|DC5A5A|FAC8AA|18|anime", "Fuji Gecesi|D|FF7896|3C1E5A|18|anime", "Torii Kızılı|D|E63228|5A1414|18|anime", "Samuray|D|DC2832|1E1414|18|anime", "Anime Gökyüzü|L|3C8CE6|AAD2FA|19|anime", "Yaz Bulutları|L|FF8C3C|BEDCFF|19|anime",
		"Gün Sonu Bulut|D|FF966E|50326E|19|anime", "Ronin Ayı|D|C8D2FF|1E2850|18|anime", "Bambu Ormanı|D|78D278|144628|20|anime", "Bambu Sisi|L|3C8C50|BEE1BE|20|anime", "Neon Tokyo|D|FF3CAA|3C146E|21|anime", "Akihabara|D|00DCFF|1E1E64|21|anime", "Shibuya Yağmuru|D|78A0FF|142850|21|anime", "Koi Gölü|D|FF783C|0A3C46|22|anime", "Altın Koi|D|FFC83C|14323C|22|anime", "Hanami Gecesi|D|FF96BE|461E46|3|anime",
		"Gece Ejderhası|D|788CFF|0F142D|23|dragon", "Kızıl Ejder|D|FF5028|500F0A|26|dragon", "Buz Ejderi|D|96DCFF|285078|23|dragon", "Altın Ejder|D|FFC83C|5A3C0A|24|dragon", "Zümrüt Ejder|D|28DC82|0A4628|24|dragon", "Fırtına Ejderi|D|B4C8FF|283250|23|dragon", "Ejder Gözü|D|78FF78|0F2814|25|dragon", "Alev Gözü|D|FFAA28|461E05|25|dragon", "Mor Ejder|D|BE6EFF|321450|24|dragon", "Ejder Nefesi|D|FF8C28|3C140A|26|dragon",
		"Viking Fiyordu|D|78BEE6|143246|27|dragon", "Kuzey Adası|L|286EA0|BED7E6|27|dragon", "Ejderha Yuvası|D|FF643C|280F0F|26|dragon", "Gümüş Pul|D|C8D2E6|323746|24|dragon", "Okyanus Ejderi|D|00C8C8|0A323C|23|dragon", "Gün Batımı Uçuşu|D|FF965A|5A283C|26|dragon", "Kar Ejderi|L|4678BE|D2E1F0|23|dragon", "Ejder Binicisi|D|FFB450|1E283C|27|dragon", "Gölge Ejder|D|C83CFF|140A23|25|dragon", "Lav Ejderi|D|FF5A1E|461405|24|dragon",
		"Kozmos|D|h265||2|", "Nebula|D|h300||2|", "Yıldız Tozu|D|h215||2|", "Kara Delik|D|h250||13|", "Süpernova|D|h20||13|", "Derin Deniz|D|h200||4|", "Mercan Resifi|D|h175||4|", "Gelgit|D|h190||4|", "Kuzey Rüzgârı|D|h160||9|", "Kutup Işığı|D|h140||9|",
		"Aurora Mor|D|h280||9|", "Gece Şehri|D|h230||10|", "Metropol|D|h330||10|", "Siber Sokak|D|h185||10|", "Matris|D|h120||11|", "Kod Yağmuru|D|h95||11|", "Buzul Gecesi|D|h205||12|", "Dağ Zirvesi|D|h220||12|", "Halka Gezegen|D|h35||13|", "Satürn|D|h45||13|",
		"Retro Dalga|D|h310||1|", "Gece Sürüşü|D|h195||1|", "Arcade|D|h55||1|", "Magma|D|h10||6|", "Kor|D|h25||6|", "Çam Ormanı|D|h135||5|", "Sisli Orman|D|h155||5|", "Ay Bahçesi|D|h320||3|", "Gece Çiçeği|D|h340||3|", "Obsidyen|D|h260||0|",
		"Antrasit|D|h210||0|", "Gece Yeşili|D|h150||0|", "Lacivert Kadife|D|h235||0|", "Şarap|D|h345||0|", "Bakır|D|h22||0|", "Zeytin|D|h70||0|", "Kömür|D|h30||0|", "Kraliyet Moru|D|h275||0|", "Okyanus Derinliği|D|h195||0|", "Gece Pembesi|D|h325||0|",
		"Bahar Göğü|L|h205||8|", "Pamuk Bulut|L|h320||8|", "Uçurtma|L|h25||8|", "Şeker Pembe|L|h330||7|", "Lavanta Işığı|L|h270||7|", "Gökkuşağı Bokeh|L|h190||7|", "Çöl Şafağı|L|h30||14|", "Kumul|L|h40||14|", "Safari|L|h50||14|", "Lavanta Tarlası|L|h275||15|",
		"Çayır|L|h110||15|", "Çay Bahçesi|L|h140||15|", "Kiraz Yağmuru|L|h345||16|", "Bahar Çiçeği|L|h315||16|", "Kar Tanesi|L|h210||12|", "Kayak Merkezi|L|h195||12|", "İnci|L|h220||0|", "Fildişi|L|h45||0|", "Kağıt|L|h35||0|", "Pastel Turkuaz|L|h175||0|",
		"Pastel Turuncu|L|h28||0|", "Açık Gül|L|h350||0|", "Nane Şekeri|L|h155||0|", "Limonata|L|h55||0|", "Mavi Gök|L|h200||0|", "Açık Leylak|L|h285||0|", "Somon|L|h12||0|", "Kayısı|L|h32||0|", "Bal|L|h42||0|", "Pudra Mavisi|L|h215||0|",
		"Turkuaz Düz|S|h175||0|", "Altın Düz|S|h45||0|", "Bordo Düz|S|h345||0|", "Nane Düz|S|h150||0|", "Kahve Düz|S|h25||0|", "Açık Turkuaz|s|h175||0|", "Açık Turuncu|s|h28||0|", "Açık Sarı|s|h50||0|", "Açık Gri|s|h220||0|", "Açık Kırmızı|s|h0||0|"
	};

	private static readonly string[] CharSpec = new string[93]
	{
		"Rei Ayanami|D|FF3B4A|3A0A12|01.jpg", "Asuka Langley|D|FF5A3C|3C140A|02.jpg", "Zero Two|D|FF5FA2|1E2850|03.jpg", "Mikasa Ackerman|D|E0303C|1E2228|04.jpg", "Rem|D|7FB2FF|1E2846|05.jpg", "Makima|D|FF4646|501414|06.jpg", "Nezuko|D|FF6EC7|2A1440|07.jpg", "Hinata Hyuga|L|7A5CC8|DCD4F0|08.jpg", "Mai Sakurajima|D|4C7DFF|14285A|09.jpg", "Marin Kitagawa|L|E6408A|FAD2E6|10.jpg",
		"Power|D|FF4A3A|3C1410|11.jpg", "Yor Forger|D|E0283C|1E0F14|12.jpg", "Frieren|L|3C8CD2|C8E6FA|13.jpg", "Violet Evergarden|L|8A5CD6|E2D4F6|14.jpg", "Megumin|D|FF7A28|2A140A|15.jpg", "Hatsune Miku|D|39C5BB|0F2832|16.jpg", "Kurumi Tokisaki|D|E8324A|3C0F14|17.jpg", "Shinobu Kocho|D|B48CFF|14203C|18.jpg", "Erza Scarlet|D|FF6A8A|2A1E46|19.jpg", "Nami|L|F07820|FAE6D2|20.jpg",
		"Asuna Yuuki|D|h21||21.jpg|karakter", "Mitsuri Kanroji|D|h17||22.jpg|karakter", "Kaguya Shinomiya|D|h356||23.jpg|karakter", "Emilia|D|h22||24.jpg|karakter", "Raphtalia|D|h18||25.jpg|karakter", "Holo|L|h17||26.jpg|karakter", "Saber|D|h330||27.jpg|karakter", "Rin Tohsaka|L|h211||28.jpg|karakter", "Kurisu Makise|D|h15||29.jpg|karakter", "Tohru|D|h37||30.jpg|karakter",
		"Miku Nakano|L|h222||31.jpg|karakter", "Komi Shouko|L|h17||32.jpg|karakter", "Nobara Kugisaki|D|h346||33.jpg|karakter", "Maki Zenin|D|h4||34.jpg|karakter", "Nico Robin|D|h182||35.jpg|karakter", "Yamato|D|h336||36.jpg|karakter", "Sakura Haruno|L|h330||37.jpg|karakter", "Ochaco Uraraka|D|h356||38.jpg|karakter", "Kanao Tsuyuri|D|h316||39.jpg|karakter", "Akame|D|h219||40.jpg|karakter",
		"Kaori Miyazono|D|h18||41.jpg|karakter", "Mitsuha Miyamizu|D|h222||42.jpg|karakter", "Chisato Nishikigi|D|h20||43.jpg|karakter", "Takina Inoue|L|h199||44.jpg|karakter", "Hitori Gotoh|D|h36||45.jpg|karakter", "Ai Hoshino|D|h257||46.jpg|karakter", "Motoko Kusanagi|D|h156||47.jpg|karakter", "Faye Valentine|L|h38||48.jpg|karakter", "Esdeath|L|h222||49.jpg|karakter", "Aqua|D|h214||50.jpg|karakter",
		"Neon Bakış|D|h299||cp02.jpg|cyber", "Lucy Neon|D|h240||cp03.jpg|cyber", "Night City Gece|D|h221||cp04.jpg|cyber", "Edgerunners Yeşil|D|h135||cp13.jpg|cyber", "Ayda Dans|D|h200||cp14.jpg|cyber", "Lucy Profil|D|h85||cp17.jpg|cyber", "Mor Siber|D|h296||cp19.jpg|cyber", "Ay Işığı|D|h193||cp20.jpg|cyber", "Lucy Ay|D|h225||cp23.jpg|cyber", "Mor Oda|D|h222||cp24.jpg|cyber",
		"Lucy Mor|D|h278||cp27.jpg|cyber", "Lucy Mavi|D|h187||cp28.jpg|cyber", "Arasaka Işığı|D|h202||cp32.jpg|cyber", "Siber Kapüşon|D|h338||cp33.jpg|cyber", "Rebecca Gölge|D|h184||cp35.jpg|cyber", "Cyberpsycho|D|h280||cp43.jpg|cyber", "Netrunner|D|h198||cp46.jpg|cyber", "Lucy Gülüş|D|h218||cp47.jpg|cyber", "Lucy Gözyaşı|D|h204||cp49.jpg|cyber", "Rebecca|D|h180||cp58.jpg|cyber",
		"Cyberpsychosis|L|h58||cp10.jpg|cyber", "Ay Rüyası|L|h202||cp15.jpg|cyber", "Edgerunners Poster|L|h221||cp21.jpg|cyber", "Rebecca Gündüz|L|h59||cp45.jpg|cyber", "Lucy Gündüz|L|h214||cp53.jpg|cyber", "Edgerunners Afiş|L|h63||cp54.jpg|cyber", "Edgerunners Turkuaz|L|h160||cp57.jpg|cyber", "Ekip|L|h182||cp62.jpg|cyber", "Lucy & David|L|h297||cp67.jpg|cyber", "Night City Gündüz|L|h43||cp69.jpg|cyber",
		"Mor Sakura Caddesi|D|h285||mor02.jpg|mor", "Pembe Bakış|D|h315||mor03.jpg|mor", "Mor Yansıma|D|h280||mor04.jpg|mor", "Uzay Penceresi|D|h265||mor05.jpg|mor", "Hale|D|h270||mor06.jpg|mor", "Mor Gün Batımı|D|h295||mor07.jpg|mor", "Neon Şemsiye|D|h300||mor08.jpg|mor", "Siber Oda|D|h290||mor09.jpg|mor", "Mor Siluet|D|h275||mor10.jpg|mor", "Sakura Yolu|L|h320||mor11.jpg|mor",
		"Yıldızlı Çayır|D|h260||mor12.jpg|mor", "Karlı Sakura|L|h305||mor13.jpg|mor", "Mor Büyü|D|h285||mor14.jpg|mor"
	};

	private static readonly string[,] Merged = new string[28, 2]
	{
		{ "Kumul", "Altın Kum" },
		{ "Çöl Şafağı", "Altın Kum" },
		{ "Kar Tanesi", "Buzul" },
		{ "Kahve Düz", "Turuncu" },
		{ "Kutup Işığı", "Kuzey Rüzgârı" },
		{ "Sisli Orman", "Çam Ormanı" },
		{ "Gece Çiçeği", "Ay Bahçesi" },
		{ "Yıldız Tozu", "Uzay" },
		{ "Bordo Düz", "Fuşya" },
		{ "Kömür", "Kehribar" },
		{ "Çay Bahçesi", "Çayır" },
		{ "Gelgit", "Derin Deniz" },
		{ "Satürn", "Halka Gezegen" },
		{ "Magma", "Volkan" },
		{ "Ametist", "Galaksi" },
		{ "Nane Düz", "Turkuaz Düz" },
		{ "Ejderha Yuvası", "Kızıl Ejder" },
		{ "Safari", "Altın Kum" },
		{ "Kağıt", "Turuncu Sorbe" },
		{ "Lacivert", "Mavi" },
		{ "Kiraz Yağmuru", "Kiraz Çiçeği" },
		{ "Kayısı", "Vanilya" },
		{ "Çöl Güneşi", "Kum" },
		{ "Kayak Merkezi", "Buzul" },
		{ "Samuray", "Torii Kızılı" },
		{ "Bahar Göğü", "Bulut" },
		{ "Hokusai Sabahı", "Büyük Dalga" },
		{ "Nane Şekeri", "Pastel Yeşil" }
	};

	private static readonly Dictionary<string, string> AutoMerged = new Dictionary<string, string>();

	public static readonly Def[] Themes = Combine();

	public static Font H1;

	public static Font H2;

	public static Font Body;

	public static Font Small;

	public static Font Tiny;

	public static Font Big;

	public static Font Huge;

	public static Font CardTitle;

	public static Font Bold;

	public static Font Logo;

	public static float FontScale = 1f;

	public static string[] ThemeNames => Array.ConvertAll(Themes, (Def d) => d.Name);

	public static Color[] ThemeAccents => Array.ConvertAll(Themes, (Def d) => d.Accent);

	private static Color C(int r, int g, int b)
	{
		return Color.FromArgb(r, g, b);
	}

	private static Def D(string n, Color a, Color t)
	{
		return new Def(n, dark: true, a, t, 0);
	}

	private static Def L(string n, Color a, Color t)
	{
		return new Def(n, dark: false, a, t, 0);
	}

	private static Def Art(Def d, int art)
	{
		d.Art = art;
		return d;
	}

	private static Def S(string n, bool dark, Color a)
	{
		Def def = new Def(n, dark, a, a, 5);
		def.Simple = true;
		return def;
	}

	private static Color Hsv(double h, double sat, double v)
	{
		h = (h % 360.0 + 360.0) % 360.0;
		double num = v * sat;
		double num2 = num * (1.0 - Math.Abs(h / 60.0 % 2.0 - 1.0));
		double num3 = v - num;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		if (h < 60.0)
		{
			num4 = num;
			num5 = num2;
		}
		else if (h < 120.0)
		{
			num4 = num2;
			num5 = num;
		}
		else if (h < 180.0)
		{
			num5 = num;
			num6 = num2;
		}
		else if (h < 240.0)
		{
			num5 = num2;
			num6 = num;
		}
		else if (h < 300.0)
		{
			num4 = num2;
			num6 = num;
		}
		else
		{
			num4 = num;
			num6 = num2;
		}
		return C((int)((num4 + num3) * 255.0), (int)((num5 + num3) * 255.0), (int)((num6 + num3) * 255.0));
	}

	private static Color Spec(string v, bool dark, bool tint, Color fallbackHue)
	{
		if (v.Length == 6)
		{
			return C(Convert.ToInt32(v.Substring(0, 2), 16), Convert.ToInt32(v.Substring(2, 2), 16), Convert.ToInt32(v.Substring(4, 2), 16));
		}
		if (v.StartsWith("h"))
		{
			double h = double.Parse(v.Substring(1), CultureInfo.InvariantCulture);
			if (!tint)
			{
				if (!dark)
				{
					return Hsv(h, 0.8, 0.78);
				}
				return Hsv(h, 0.72, 1.0);
			}
			if (!dark)
			{
				return Hsv(h, 0.35, 0.95);
			}
			return Hsv(h, 0.7, 0.5);
		}
		return fallbackHue;
	}

	private static string MergedTo(string n)
	{
		for (int i = 0; i < Merged.GetLength(0); i++)
		{
			if (Merged[i, 0] == n)
			{
				return Merged[i, 1];
			}
		}
		if (!AutoMerged.TryGetValue(n, out var value))
		{
			return null;
		}
		return value;
	}

	private static Def[] Combine()
	{
		List<Def> list = new List<Def>(BaseThemes);
		list.RemoveAll((Def x) => MergedTo(x.Name) != null);
		int num = list.FindIndex((Def x) => x.Simple);
		List<Def> list2 = new List<Def>();
		List<Def> list3 = new List<Def>();
		string[] extraSpec = ExtraSpec;
		foreach (string text in extraSpec)
		{
			string[] array = text.Split('|');
			bool flag = array[1] == "S" || array[1] == "s";
			bool dark = array[1] == "D" || array[1] == "S";
			Color color = Spec(array[2], dark, tint: false, C(255, 0, 85));
			Color tint = ((array[3].Length > 0) ? Spec(array[3], dark, tint: true, color) : Spec(array[2], dark, tint: true, color));
			if (MergedTo(array[0]) == null)
			{
				Def def = (flag ? S(array[0], dark, color) : new Def(array[0], dark, color, tint, 0));
				def.Art = int.Parse(array[4]);
				def.Group = ((array[5].Length > 0) ? array[5] : null);
				if (flag)
				{
					list3.Add(def);
				}
				else
				{
					list2.Add(def);
				}
			}
		}
		foreach (Def item in list)
		{
			if (!item.Simple && item.Art == 0 && item.Kind == 0 && item.Name != "Beyaz")
			{
				item.Art = 28 + item.Seed % 5;
			}
		}
		foreach (Def item2 in list2)
		{
			if (!item2.Simple && item2.Art == 0)
			{
				item2.Art = 28 + item2.Seed % 5;
			}
		}
		int num3 = 0;
		string[] charSpec = CharSpec;
		foreach (string text2 in charSpec)
		{
			string[] array2 = text2.Split('|');
			bool dark2 = array2[1] == "D";
			Color color2 = Spec(array2[2], dark2, tint: false, C(255, 0, 85));
			Def def2 = new Def(array2[0], dark2, color2, (array2[3].Length > 0) ? Spec(array2[3], dark2, tint: true, color2) : Spec(array2[2], dark2, tint: true, color2), 0);
			def2.Art = 200 + num3++;
			def2.Group = ((array2.Length > 5 && array2[5].Length > 0) ? array2[5] : "karakter");
			def2.Img = array2[4];
			list2.Add(def2);
		}
		if (num < 0)
		{
			num = list.Count;
		}
		list.InsertRange(num, list2);
		list.AddRange(list3);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<Def> list4 = new List<Def>();
		foreach (Def item3 in list)
		{
			if (item3.Art <= 0 || item3.Simple)
			{
				list4.Add(item3);
				continue;
			}
			string key = item3.Art + "|" + item3.Dark;
			if (dictionary.TryGetValue(key, out var value))
			{
				AutoMerged[item3.Name] = value;
				continue;
			}
			dictionary[key] = item3.Name;
			list4.Add(item3);
		}
		return list4.ToArray();
	}

	public static int IndexOf(string name)
	{
		for (int i = 0; i < Themes.Length; i++)
		{
			if (Themes[i].Name == name)
			{
				return i;
			}
		}
		string text = MergedTo(name);
		if (text != null)
		{
			for (int j = 0; j < Themes.Length; j++)
			{
				if (Themes[j].Name == text)
				{
					return j;
				}
			}
		}
		return -1;
	}

	private static Color Mix(Color a, Color b, double f)
	{
		return C((int)((double)(int)a.R + (double)(b.R - a.R) * f), (int)((double)(int)a.G + (double)(b.G - a.G) * f), (int)((double)(int)a.B + (double)(b.B - a.B) * f));
	}

	public static void Apply(int i)
	{
		if (i < 0 || i >= Themes.Length)
		{
			i = 0;
		}
		Theme = i;
		Def def = Themes[i];
		IsDark = def.Dark;
		Red = def.Accent;
		double num = (0.299 * (double)(int)def.Accent.R + 0.587 * (double)(int)def.Accent.G + 0.114 * (double)(int)def.Accent.B) / 255.0;
		OnAccent = ((num > 0.62) ? Color.Black : Color.White);
		Color tint = def.Tint;
		if (def.Dark)
		{
			Bg = Mix(C(11, 12, 16), tint, 0.07);
			Side = Mix(C(7, 8, 11), tint, 0.05);
			Card = Mix(C(21, 23, 31), tint, 0.1);
			CardHi = Mix(C(29, 32, 43), tint, 0.13);
			Line = Mix(C(39, 43, 57), tint, 0.18);
			if (def.Simple)
			{
				Bg = Mix(C(11, 12, 16), tint, 0.17);
				Side = Mix(C(7, 8, 11), tint, 0.14);
				Card = Mix(C(20, 21, 27), tint, 0.22);
				CardHi = Mix(C(28, 30, 38), tint, 0.28);
				Line = Mix(C(38, 40, 50), tint, 0.32);
			}
			Text = C(236, 239, 246);
			Sub = C(146, 153, 172);
			Dim = C(88, 94, 114);
			Cyan = C(0, 212, 255);
			Green = C(0, 222, 128);
			Amber = C(255, 184, 0);
			Blue = C(72, 152, 255);
			Purple = C(168, 112, 255);
			if (def.Kind == 1)
			{
				Bg = C(0, 0, 0);
				Side = C(0, 0, 0);
				Card = C(12, 12, 14);
				CardHi = C(24, 24, 28);
				Line = C(40, 40, 46);
				Text = C(245, 245, 248);
				Sub = C(150, 150, 158);
				Dim = C(95, 95, 104);
			}
			else if (def.Kind == 2)
			{
				Bg = C(0, 0, 0);
				Side = C(0, 0, 0);
				Card = C(16, 16, 16);
				CardHi = C(30, 30, 30);
				Line = C(58, 58, 58);
				Text = C(255, 255, 255);
				Sub = C(175, 175, 175);
				Dim = C(110, 110, 110);
				Cyan = C(235, 235, 235);
				Green = C(215, 215, 215);
				Amber = C(195, 195, 195);
				Blue = C(175, 175, 175);
				Purple = C(200, 200, 200);
			}
		}
		else
		{
			Bg = Mix(C(243, 244, 248), tint, 0.08);
			Side = Mix(C(232, 234, 240), tint, 0.14);
			Card = Mix(C(255, 255, 255), tint, 0.03);
			CardHi = Mix(C(237, 239, 245), tint, 0.12);
			Line = Mix(C(213, 217, 227), tint, 0.22);
			if (def.Simple)
			{
				Bg = Mix(C(245, 245, 248), tint, 0.15);
				Side = Mix(C(235, 235, 240), tint, 0.24);
				Card = Mix(C(255, 255, 255), tint, 0.06);
				CardHi = Mix(C(240, 240, 245), tint, 0.2);
				Line = Mix(C(215, 215, 225), tint, 0.33);
			}
			Text = C(22, 25, 35);
			Sub = C(84, 92, 112);
			Dim = C(136, 142, 158);
			Cyan = C(0, 140, 195);
			Green = C(0, 155, 88);
			Amber = C(200, 122, 0);
			Blue = C(40, 105, 230);
			Purple = C(125, 65, 225);
			if (def.Kind == 3)
			{
				Bg = C(246, 246, 246);
				Side = C(234, 234, 234);
				Card = C(255, 255, 255);
				CardHi = C(238, 238, 238);
				Line = C(214, 214, 214);
				Cyan = C(60, 60, 60);
				Green = C(70, 70, 70);
				Amber = C(90, 90, 90);
				Blue = C(50, 50, 50);
				Purple = C(80, 80, 80);
			}
		}
		Bg = Safe(Bg);
		Side = Safe(Side);
		Card = Safe(Card);
		CardHi = Safe(CardHi);
		Line = Safe(Line);
	}

	private static Color Safe(Color c)
	{
		if (c.R != 13 || c.G != 11 || c.B != 12)
		{
			return c;
		}
		return C(14, 11, 12);
	}

	public static void Init()
	{
		string text = Diller.Family(I18n.Lang);
		string familyName = text ?? "Segoe UI Semibold";
		string familyName2 = text ?? "Segoe UI";
		FontStyle style = ((text != null) ? FontStyle.Bold : FontStyle.Regular);
		float fontScale = FontScale;
		H1 = new Font(familyName, 17f * fontScale, style);
		H2 = new Font(familyName, 11f * fontScale, style);
		Body = new Font(familyName2, 9f * fontScale);
		Small = new Font(familyName2, 8.25f * fontScale);
		Tiny = new Font(familyName2, 7.25f * fontScale, FontStyle.Bold);
		Big = new Font("Segoe UI Semibold", 19f * fontScale);
		Huge = new Font("Segoe UI Semibold", 24f * fontScale);
		CardTitle = new Font(familyName, 12.5f * fontScale, style);
		Bold = new Font(familyName, 9.25f * fontScale, style);
		Logo = new Font("Segoe UI", 13f * fontScale, FontStyle.Bold);
	}
}
