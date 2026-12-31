using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Nexus;

// Tanıtım videosu turu (NEXUS.exe --film <plan> <kayıt klasörü> --dir <deneme klasörü>). Pencere öne gelmez, gerçek fare
// oynatılmaz: tıklama yerleri, kamera ve sahne zamanları kayıt dosyasına yazılır, imleç kurguda çizilir.
// Kullanıcının pencere başlıkları ve ağ adı ekrana çıkmaz.
internal partial class MainForm
{
	public static bool Film;

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool EnableWindow(IntPtr h, bool on);

	private StreamWriter filmLog;

	private Stopwatch filmSw;

	private string filmDir;

	protected override bool ShowWithoutActivation => Film;

	private void FLog(string ev, params object[] a)
	{
		List<string> list = new List<string>();
		foreach (object o in a)
		{
			list.Add(Convert.ToString(o, CultureInfo.InvariantCulture));
		}
		filmLog.WriteLine(filmSw.Elapsed.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture) + ";" + ev + ";" + string.Join(";", list.ToArray()));
		filmLog.Flush();
	}

	private Rectangle FRect(params Control[] cs)
	{
		Rectangle r = Rectangle.Empty;
		foreach (Control c in cs)
		{
			Rectangle q = RectangleToClient(c.RectangleToScreen(c.ClientRectangle));
			r = r.IsEmpty ? q : Rectangle.Union(r, q);
		}
		return r;
	}

	private void FCam(params Control[] cs)
	{
		Rectangle r = (cs.Length == 0) ? ClientRectangle : FRect(cs);
		FLog("cam", r.X, r.Y, r.Width, r.Height);
	}

	private void FClick(Control c, Action then)
	{
		if (c != null)
		{
			Rectangle r = FRect(c);
			FLog("click", r.X + r.Width / 2, r.Y + r.Height / 2);
		}
		then?.Invoke();
	}

	private void FPage(int k)
	{
		FClick(nav[k], () =>
		{
			FLog("cut");
			ShowPage(k);
		});
		FCam();
	}

	private static string UndoText()
	{
		return I18n.L("NEXUS'un bu bilgisayarda yaptığı bütün değişiklikler geri alınacak:") + "\n\n"
			+ I18n.L("• Güç planları, Windows güç modu ve işlemci ayarları\n• GPU hız aşırtma, NVIDIA 3D ayarları, grafik tercihleri\n• Fare, klavye, Game DVR, HAGS ve ağ ayarları\n• Fan, klavye ışığı, ekran Hz'i ve HP BIOS ayarları\n• NEXUS'un başlangıç görevi ve kapattığı başlangıç programları") + "\n\n"
			+ I18n.L("Sonradan kendin değiştirdiğin ayarlara dokunulmaz. Silinen dosyalar ve kaldırılan OMEN uygulamaları geri gelmez. Tema, dil ve oyun listen kalır. İşlem bitince NEXUS kapanır.");
	}

	// Pencere hiç gösterilmeden resme çizilir; kurguda ana pencerenin üstüne konur.
	private void FDialog(string name, Form f, double seconds, bool dispose)
	{
		f.StartPosition = FormStartPosition.Manual;
		f.Location = new Point(-9000, 0);
		f.Show();
		f.Opacity = 1.0;
		Application.DoEvents();
		using (Bitmap bitmap = new Bitmap(f.Width, f.Height))
		{
			f.DrawToBitmap(bitmap, new Rectangle(0, 0, f.Width, f.Height));
			bitmap.Save(Path.Combine(filmDir, name + ".png"), ImageFormat.Png);
			FLog("dialog", name + ".png", (ClientSize.Width - f.Width) / 2, (ClientSize.Height - f.Height) / 2, f.Width, f.Height, seconds);
		}
		if (dispose)
		{
			f.Close();
			f.Dispose();
		}
	}

	public void FilmTour(string plan, string dir)
	{
		filmDir = dir;
		filmLog = new StreamWriter(Path.Combine(dir, "kayit.txt"), append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		filmSw = Stopwatch.StartNew();
		AegisDry = true;
		StartCleanScan();
		// Çekim sırasında gerçek fare pencereye karışmasın (X'e basılınca çekim yarıda kalıyordu).
		EnableWindow(Handle, false);
		Dictionary<string, double[]> sc = new Dictionary<string, double[]>();
		foreach (string line in File.ReadAllLines(plan))
		{
			string[] p = line.Split(';');
			if (p.Length == 3)
			{
				sc[p[0]] = new double[2] { double.Parse(p[1], CultureInfo.InvariantCulture), double.Parse(p[2], CultureInfo.InvariantCulture) };
			}
		}
		List<KeyValuePair<double, Action>> list = new List<KeyValuePair<double, Action>>();
		// f: sahnenin içindeki yer (0-1)
		void A(string scene, double f, Action a)
		{
			double[] t = sc[scene];
			list.Add(new KeyValuePair<double, Action>(t[0] + t[1] * f, a));
		}
		int ov = 0;
		Panel scroll = null;

		A("panel", 0.00, () => { FLog("sahne", "panel"); FCam(); });
		A("panel", 0.09, () => FCam(tCpu, tFan));
		A("panel", 0.33, () => FCam(cards[0], cards[3]));
		A("panel", 0.42, () => FClick(cards[0], () => SetMode(0, save: false)));
		A("panel", 0.52, () => FClick(cards[2], () => SetMode(2, save: false)));
		A("panel", 0.62, () => FClick(cards[3], () => SetMode(3, save: false)));
		A("panel", 0.74, () => FClick(cards[1], () => SetMode(1, save: false)));
		A("panel", 0.82, () => FCam());

		A("ai", 0.02, () => { FLog("sahne", "ai"); FPage(12); });
		A("ai", 0.22, () => FClick(aiCore, () => { SetAi(on: true); RefreshAiPage(); }));
		A("ai", 0.34, () => FCam(aiCore));

		A("ogret", 0.00, () => { FLog("sahne", "ogret"); FPage(0); });
		A("ogret", 0.20, () => FClick(cards[2], () =>
		{
			GhostBoxForm.NextWidth = 620;
			string mode = I18n.L(PowerCtl.Modes[2].Name);
			string text = I18n.L("Planları şu an AI seçiyor; yüke, ısıya ve pile bakarak en verimli olanı kendisi ayarlıyor.") + "\n\n" + string.Format(I18n.L("\"{0}\" planını elle kullanmak için Akıllı Mod'u kapatabilirim. Kontrol Paneli'nin altındaki anahtardan yeniden açarsın."), mode) + "\n\n" + string.Format(I18n.L("Ya da AI'ye öğretebilirim: AI açık kalır, {0} öndeyken (adaptörde) hep {1} seçer."), "AfterFX", mode);
			FDialog("ogret", new GhostBoxForm("\u200b" + text, "Akıllı Mod şu an direksiyonda", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Asterisk, "Akıllı Modu kapat ve seç", "AI'ye öğret"), sc["ogret"][1] * 0.68, dispose: true);
		}));

		A("aegis", 0.00, () => { FLog("sahne", "aegis"); FPage(13); });
		A("aegis", 0.24, () => FClick(agBtn, () => AegisSet(on: true)));
		A("aegis", 0.36, () => FCam(agShield, agTiles[2], agTiles[5]));
		A("aegis", 0.95, () => AegisSet(on: false));

		A("fan", 0.00, () => { FLog("sahne", "fan"); FPage(1); });
		A("fan", 0.13, () => FCam(gCpuFan, gCpuTemp, fanBtns[0], fanBtns[4]));
		A("fan", 0.20, () => FClick(fanBtns[5], () => SetFanMode(4)));
		A("fan", 0.29, () => FClick(fanBtns[1], () => SetFanMode(1)));
		A("fan", 0.45, () => { FClick(fanBtns[2], () => SetFanMode(2)); FCam(fanBtns[0], fanBtns[4], fanManual); });
		A("fan", 0.52, () => { sCpu.Value = 60; sGpu.Value = 60; sCpu.Invalidate(); sGpu.Invalidate(); cfg.CpuPct = 60; cfg.GpuPct = 60; FanLater(); });
		A("fan", 0.62, () => { FClick(fanBtns[3], () => SetFanMode(3)); FCam(fanBtns[0], fanBtns[4], fanCurve); });
		A("fan", 0.84, () => { FClick(fanBtns[0], () => SetFanMode(0)); FCam(); });

		A("gpu", 0.00, () => { FLog("sahne", "gpu"); FPage(2); });
		A("gpu", 0.16, () => FCam(gpuPowBtns[0].Parent));
		A("gpu", 0.36, () => FCam(sCore.Parent));
		A("gpu", 0.86, () => FCam());

		A("klavye", 0.00, () => { FLog("sahne", "klavye"); FPage(3); });
		A("klavye", 0.16, () => FCam(kbPrev, kbFxBtns[25]));
		int[] fx = new int[5] { 2, 5, 14, 3, 12 };
		for (int i = 0; i < fx.Length; i++)
		{
			int k = fx[i];
			A("klavye", 0.22 + 0.15 * i, () => FClick(kbFxBtns[k], () => { cfg.KbEffect = kbFxIds[k]; KbFx.Effect = kbFxIds[k]; TakeKbControl(); UpdateKbButtons(); }));
		}

		A("oyun", 0.00, () => { FLog("sahne", "oyun"); FPage(6); });
		A("oyun", 0.10, () => { FLog("cut"); ScrollTo(gamesRows); scroll = gamesRows.Parent.Parent as Panel; });
		A("oyun", 0.14, () => FCam(gamesRows.Parent));
		A("oyun", 0.62, () =>
		{
			Control b = FindIn(gamesRows.Parent, (FlatBtn x) => x.Text == "Oyun karnesi");
			FClick(b, () => FDialog("karne", new GameHistoryForm(GameHistory.Load()), sc["oyun"][1] * 0.35, dispose: true));
		});

		A("ov", 0.00, () => { FLog("sahne", "ov"); FPage(0); OpenOverlay(); ovForm.Location = new Point(-9000, 0); });
		for (int j = 0; j < 9; j++)
		{
			A("ov", 0.10 + 0.1 * j, () =>
			{
				using Bitmap bitmap = new Bitmap(ovView.Width, ovView.Height);
				ovView.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
				string n = "ov" + ov++ + ".png";
				bitmap.Save(Path.Combine(filmDir, n), ImageFormat.Png);
				FLog("overlay", n, bitmap.Width, bitmap.Height);
			});
		}
		A("ov", 0.99, () => CloseOverlay(anim: false));

		A("falcon", 0.00, () => { FLog("sahne", "falcon"); FPage(15); });
		A("falcon", 0.30, () => { FLog("cut"); CrossPreview c = (CrossPreview)FindIn(pages[15], (CrossPreview x) => true); ScrollTo(c.Parent); FCam(c.Parent); });
		string[] bars = new string[3] { "3", "1", "4" };
		for (int m = 0; m < 3; m++)
		{
			int idx = int.Parse(bars[m]);
			A("falcon", 0.38 + 0.10 * m, () =>
			{
				CrossPreview c = (CrossPreview)FindIn(pages[15], (CrossPreview x) => true);
				ChoiceBar bar = (ChoiceBar)FindIn(c.Parent, (ChoiceBar x) => x.Items != null);
				Rectangle r = FRect(bar);
				FLog("click", r.X + (int)((idx + 0.5) * r.Width / bar.Items.Length), r.Y + r.Height / 2);
				typeof(Control).GetMethod("OnMouseClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(bar, new object[1] { new MouseEventArgs(MouseButtons.Left, 1, (int)((idx + 0.5) * bar.Width / bar.Items.Length), bar.Height / 2, 0) });
			});
		}
		A("falcon", 0.72, () =>
		{
			FLog("cut");
			Control b = FindIn(pages[15], (FlatBtn x) => x.Text == "Reaksiyon");
			ScrollTo(b.Parent);
			FCam();
		});

		A("araclar", 0.00, () => { FLog("sahne", "araclar"); FPage(9); });
		A("araclar", 0.14, () => FCam(netBtns[0].Parent, tNLink));
		A("araclar", 0.20, () => FClick(netBtns[1], () => { cfg.XS("netmode", "1"); RefreshNetPage(); }));
		A("araclar", 0.32, () => FPage(10));
		A("araclar", 0.46, () => FCam(cleanRows[0].Parent));
		A("araclar", 0.68, () => FPage(4));

		A("tema", 0.00, () => { FLog("sahne", "tema"); FPage(11); });
		string[] themes = new string[6] { "Rei Ayanami", "Frieren", "Lucy Neon", "Kızıl Ejder", "Neon Tokyo", "Sakura Yolu" };
		for (int q = 0; q < themes.Length; q++)
		{
			int ti = T.IndexOf(themes[q]);
			A("tema", 0.14 + 0.125 * q, () =>
			{
				ThemeTile tile = themeTiles.Find((ThemeTile x) => x.Idx == ti);
				if (tile != null)
				{
					ScrollTo(tile);
				}
				FClick(tile, () => { FLog("cut"); cfg.PickTheme(ti); SwitchTheme(cfg.Theme); });
			});
		}
		A("tema", 0.90, () => { FLog("cut"); cfg.PickTheme(T.IndexOf("Hale")); SwitchTheme(cfg.Theme); });

		A("dil", 0.00, () => { FLog("sahne", "dil"); FPage(6); pages[6].Controls[0].Focus(); });
		// Tur, başladığı dilde biter.
		string[] langs = (I18n.Lang == "en") ? new string[4] { "ja", "de", "fr", "en" } : new string[4] { "en", "ja", "de", "tr" };
		for (int w = 0; w < langs.Length; w++)
		{
			string code = langs[w];
			A("dil", 0.16 + 0.20 * w, () => FClick(FindIn(pages[6], (LangBtn x) => x.Code == code), () => { FLog("cut"); SetLanguage(code); }));
		}

		A("geri", 0.00, () => { FLog("sahne", "geri"); FCam(); });
		A("geri", 0.10, () =>
		{
			Control b = FindIn(pages[6], (FlatBtn x) => x.Text == "Her şeyi geri al");
			FClick(b, () =>
			{
				GhostBoxForm.NextWidth = 600;
				FDialog("geri", new GhostBoxForm("\u200b" + UndoText(), "Her şeyi geri al", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, "Geri al ve kapat", "Vazgeç"), sc["geri"][1] * 0.80, dispose: true);
			});
		});
		A("son", 0.00, () => { FLog("sahne", "son"); FPage(0); });
		A("son", 0.60, () => { FLog("bitti"); });
		A("son", 0.75, ExitNow);

		list.Sort((KeyValuePair<double, Action> x, KeyValuePair<double, Action> y) => x.Key.CompareTo(y.Key));
		double begin = sc["panel"][0];
		int at = 0;
		Panel flash = null;
		System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer
		{
			Interval = 10
		};
		double zero = -1.0;
		tm.Tick += (object s, EventArgs e) =>
		{
			double now = filmSw.Elapsed.TotalSeconds;
			// 14 sn ısınma: ölçümler gelsin, çekim başlasın. Sonra eşitleme için pencere bir an mor olur.
			if (zero < 0.0)
			{
				if (now > 14.0 && flash == null)
				{
					flash = new Panel { BackColor = Color.FromArgb(255, 0, 255), Bounds = ClientRectangle };
					Controls.Add(flash);
					flash.BringToFront();
					Refresh();
					FLog("esitleme");
				}
				if (now > 14.5)
				{
					flash.Dispose();
					Refresh();
					zero = now + 0.5;
				}
				return;
			}
			while (at < list.Count && now >= zero + list[at].Key - begin)
			{
				// Önce ilerlenir: pencere resmi alınırken bu zamanlayıcı yeniden girebiliyor.
				Action step = list[at++].Value;
				try
				{
					step();
				}
				catch (Exception ex)
				{
					FLog("hata", at, ex.GetType().Name, ex.Message.Replace("\r", " ").Replace("\n", " "), (ex.StackTrace ?? "").Split('\n')[0].Trim());
				}
			}
			if (at >= list.Count)
			{
				tm.Stop();
			}
		};
		tm.Start();
	}

	// Açılış animasyonu kare kare (saniyede 60) çizilir.
	public static void FilmSplash(string dir)
	{
		using SplashForm f = new SplashForm();
		f.Opacity = 1.0;
		f.StartPosition = FormStartPosition.Manual;
		f.Location = new Point(-9000, 0);
		SplashForm.DebugT = 0f;
		f.Show();
		using Bitmap bitmap = new Bitmap(f.Width, f.Height, PixelFormat.Format24bppRgb);
		for (int i = 0; i < 420; i++)
		{
			SplashForm.DebugT = i / 60f;
			f.FilmStep();
			f.DrawToBitmap(bitmap, new Rectangle(0, 0, f.Width, f.Height));
			bitmap.Save(Path.Combine(dir, "a" + i.ToString("000") + ".bmp"), ImageFormat.Bmp);
		}
	}
}
