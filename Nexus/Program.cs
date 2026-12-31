using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Nexus;

internal static class Program
{
	private static int errCount;

	internal static void LogError(string what, object ex)
	{
		if (Interlocked.Increment(ref errCount) > 50)
		{
			return;
		}
		try
		{
			U.Log("hata.txt", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "  " + what + "\r\n" + ex + "\r\n\r\n");
		}
		catch
		{
		}
	}

	public static EventWaitHandle ShowEvt;

	// Kurulum / kaldırma "düzgün kapan" demek için bu olayı tetikler (installer\code.iss, CloseApp).
	public static EventWaitHandle ExitEvt;

	public static string ShotDir;

	public static bool FsTest;

	public static string PerfFile;

	private static void EnsureVault(Cfg cfg)
	{
		if (Vault.Exists)
		{
			return;
		}
		List<string> exes = new List<string>(cfg.X("gpuapps", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
		string wp = GpuPref.WallpaperEngine();
		if (wp != null)
		{
			exes.Add(wp);
		}
		HashSet<string> games = new HashSet<string>(cfg.GameSet(), StringComparer.OrdinalIgnoreCase);
		games.UnionWith(cfg.X("gameskip", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
		Vault.Ensure(cfg.FirstRunDone, cfg.X("prevplan", ""), exes, games);
	}

	// Kaldırma çağırır: NEXUS'un bütün değişiklikleri geri alınır. --deneme: hiçbir şey değiştirmeden rapor yazar.
	private static void UndoAll(bool dry)
	{
		// BIOS ya da WMI yanıt vermezse kaldırma sonsuza kadar beklemesin.
		Thread guard = new Thread(() =>
		{
			Thread.Sleep(120000);
			Environment.Exit(2);
		});
		guard.IsBackground = true;
		guard.Start();
		EnsureVault(Cfg.Load());
		HwInfo.Detect();
		HpBios.Init();
		Vault.Report report = Vault.RestoreAll(dry);
		WriteUndoReport(report, dry);
		Environment.ExitCode = (report.Failed.Count == 0) ? 0 : 1;
	}

	public static string UndoReportPath => Path.Combine(Path.GetTempPath(), "NEXUS_geri_alma.txt");

	public static void WriteUndoReport(Vault.Report report, bool dry)
	{
		try
		{
			File.WriteAllText(UndoReportPath, "NEXUS geri alma raporu · " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + (dry ? " · DENEME (hiçbir şey değiştirilmedi)" : "") + "\r\n\r\n" + report, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			// Kaldırma programı yalnızca kullanıcının elle yapacaklarını gösterir.
			string manual = Path.Combine(Path.GetTempPath(), "NEXUS_elle.txt");
			if (report.Manual.Count > 0)
			{
				File.WriteAllLines(manual, report.Manual.ToArray(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			}
			else
			{
				File.Delete(manual);
			}
		}
		catch
		{
		}
	}

	[STAThread]
	private static void Main(string[] args)
	{
		int dirAt = Array.IndexOf(args, "--dir");
		if (dirAt >= 0 && dirAt + 1 < args.Length)
		{
			U.TestDir = args[dirAt + 1];
		}
		else
		{
			U.MigrateAppDir();
		}
		int num = Array.IndexOf(args, "--sim");
		if (num >= 0 && num + 1 < args.Length)
		{
			string[] array = args[num + 1].Split(',');
			foreach (string text in array)
			{
				HwInfo.Sim.Add(text.Trim());
			}
		}
		if (args.Length > 0 && args[0] == "--yedek-al")
		{
			// Kurulum çağırır: NEXUS sisteme dokunmadan önceki hâl saklanır.
			EnsureVault(Cfg.Load());
			Vault.FullCopy();
			return;
		}
		if (args.Length > 0 && args[0] == "--geri-al")
		{
			UndoAll(Array.IndexOf(args, "--deneme") > 0);
			return;
		}
		if (args.Length > 0 && args[0] == "--probe")
		{
			Probe.Run(Path.Combine(U.AppDir, "probe.txt"));
			return;
		}
		if (args.Length > 2 && args[0] == "--closeshot")
		{
			using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
			{
				U.K = graphics.DpiX / 96f;
			}
			AshFx.Shots(args[1], args[2]);
			return;
		}
		if (args.Length > 1 && args[0] == "--fstest")
		{
			FsTest = true;
			ShowEvt = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
			Application.EnableVisualStyles();
			using (Graphics graphics2 = Graphics.FromHwnd(IntPtr.Zero))
			{
				U.K = graphics2.DpiX / 96f;
			}
			Cfg cfg = Cfg.Load();
			T.Apply(cfg.Theme);
			I18n.Lang = cfg.Lang;
			T.Init();
			MainForm mainForm = new MainForm(trayStart: false);
			mainForm.FsTestRun(args[1]);
			Application.Run(mainForm);
			return;
		}
		if (args.Length > 1 && args[0] == "--perfwalk")
		{
			FsTest = true;
			ShowEvt = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
			Application.EnableVisualStyles();
			using (Graphics graphics3 = Graphics.FromHwnd(IntPtr.Zero))
			{
				U.K = graphics3.DpiX / 96f;
			}
			Cfg cfg2 = Cfg.Load();
			T.Apply(cfg2.Theme);
			I18n.Lang = cfg2.Lang;
			T.Init();
			PerfFile = args[1];
			MainForm f = new MainForm(trayStart: false);
			f.Shown += (object param0, EventArgs param1) =>
			{
				if (Array.IndexOf(args, "--ai") > 0)
				{
					f.PerfAi(args[1]);
				}
				else if (Array.IndexOf(args, "--ov") > 0)
				{
					f.PerfOverlay(args[1]);
				}
				else if (Array.IndexOf(args, "--fs") > 0)
				{
					f.PerfFs(args[1]);
				}
				else if (Array.IndexOf(args, "--aegis") > 0)
				{
					f.PerfAegis(args[1]);
				}
				else
				{
					f.PerfWalk(args[1]);
				}
			};
			Application.Run(f);
			return;
		}
		if (args.Length > 3 && args[0] == "--trfile")
		{
			string text2 = args[1];
			List<string> list = new List<string>(I18n.AllKeys());
			string[] array2 = File.ReadAllLines(args[2], Encoding.UTF8);
			foreach (string text3 in array2)
			{
				if (text3.Length > 0)
				{
					list.Add(text3.Replace("\\n", "\n"));
				}
			}
			AutoTr.Prefetch(text2, list);
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (AutoTr.Pending > 0 && stopwatch.Elapsed.TotalSeconds < 900.0)
			{
				Thread.Sleep(500);
			}
			File.WriteAllText(args[3], text2 + " " + AutoTr.Count(text2) + " / " + list.Count + " · " + stopwatch.Elapsed.TotalSeconds.ToString("0") + " sn · " + AutoTr.Status, Encoding.UTF8);
			return;
		}
		if (args.Length > 2 && args[0] == "--trtest")
		{
			string text4 = args[1];
			AutoTr.Prefetch(text4, I18n.AllKeys());
			Stopwatch stopwatch2 = Stopwatch.StartNew();
			while (AutoTr.Pending > 0 && stopwatch2.Elapsed.TotalSeconds < 180.0)
			{
				Thread.Sleep(500);
			}
			I18n.Lang = text4;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("dil=" + text4 + " cevrilen=" + AutoTr.Count(text4) + " sozluk=" + I18n.AllKeys().Count + " sure=" + stopwatch2.Elapsed.TotalSeconds.ToString("0") + " sn durum=" + AutoTr.Status);
			string[] array3 = new string[7] { "Kontrol Paneli", "Fan & Soğutma", "Seçilenleri temizle", "Oyunda efekti durdur", "Pil sağlığı ölçülüyor…", "Akıllı Mod (AI)", "CPU sıcaklık (°C)" };
			foreach (string text5 in array3)
			{
				stringBuilder.AppendLine(text5 + "  =>  " + I18n.L(text5));
			}
			File.WriteAllText(args[2], stringBuilder.ToString(), Encoding.UTF8);
			return;
		}
		if (args.Length > 1 && args[0] == "--splashwav")
		{
			SplashSound.Save(args[1]);
			return;
		}
		if (args.Length > 1 && args[0] == "--filmsplash")
		{
			Application.EnableVisualStyles();
			U.K = 1.92f;
			Cfg filmCfg = Cfg.Load();
			I18n.Lang = filmCfg.Lang;
			T.Apply(filmCfg.Theme);
			T.Init();
			MainForm.FilmSplash(args[1]);
			return;
		}
		if (args.Length > 1 && args[0] == "--splashshot")
		{
			Application.EnableVisualStyles();
			using (Graphics graphics4 = Graphics.FromHwnd(IntPtr.Zero))
			{
				U.K = graphics4.DpiX / 96f;
			}
			T.Apply((args.Length > 2) ? int.Parse(args[2]) : Cfg.Load().Theme);
			T.Init();
			SplashForm.Shots(args[1]);
			return;
		}
		if (args.Length > 1 && args[0] == "--shot")
		{
			ShotDir = args[1];
			ShowEvt = new EventWaitHandle(initialState: false, EventResetMode.AutoReset);
			Application.EnableVisualStyles();
			using (Graphics graphics5 = Graphics.FromHwnd(IntPtr.Zero))
			{
				U.K = graphics5.DpiX / 96f;
			}
			int num4 = Array.IndexOf(args, "--theme");
			T.Apply((num4 > 0 && num4 + 1 < args.Length) ? int.Parse(args[num4 + 1]) : Cfg.Load().Theme);
			I18n.En = Array.IndexOf(args, "--en") > 0;
			int num5 = Array.IndexOf(args, "--scale");
			if (num5 > 0 && num5 + 1 < args.Length)
			{
				float num6 = float.Parse(args[num5 + 1], CultureInfo.InvariantCulture);
				U.K *= num6;
				T.FontScale = num6;
			}
			int num7 = Array.IndexOf(args, "--lang");
			if (num7 > 0 && num7 + 1 < args.Length && Diller.Valid(args[num7 + 1]))
			{
				I18n.Lang = args[num7 + 1];
			}
			T.Init();
			MainForm mainForm2 = new MainForm(trayStart: false);
			mainForm2.StartPosition = FormStartPosition.Manual;
			mainForm2.Location = new Point(-4000, 100);
			mainForm2.ShowInTaskbar = false;
			mainForm2.Show();
			mainForm2.TakeShots(ShotDir);
			try
			{
				File.WriteAllText(Path.Combine(ShotDir, "uyum.txt"), MainForm.CompatText(mainForm2), Encoding.UTF8);
			}
			catch (Exception ex)
			{
				File.WriteAllText(Path.Combine(ShotDir, "uyum.txt"), ex.ToString());
			}
			if (I18n.Missing.Count > 0)
			{
				File.WriteAllLines(Path.Combine(ShotDir, "eksik_ceviri.txt"), new List<string>(I18n.Missing).ConvertAll((string x) => x.Replace("\n", "\\n")).ToArray(), Encoding.UTF8);
			}
			Environment.Exit(0);
		}
		bool flag = Array.IndexOf(args, "--wait-restart") >= 0;
		// Eski adlı sürüm (GHOST.exe) hâlâ çalışıyorsa iki program aynı anda fanı/gücü yönetmesin: eskisini kapat.
		try
		{
			if (EventWaitHandle.TryOpenExisting("GHOST_Show_v1", out var oldEvt))
			{
				oldEvt.Dispose();
				foreach (Process old in Process.GetProcessesByName("GHOST"))
				{
					try
					{
						old.Kill();
						old.WaitForExit(3000);
					}
					catch
					{
					}
					old.Dispose();
				}
			}
		}
		catch
		{
		}
		int num8 = 0;
		bool createdNew;
		while (true)
		{
			ShowEvt = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, "NEXUS_Show_v1", out createdNew);
			if (createdNew || !flag || num8 > 40)
			{
				break;
			}
			ShowEvt.Dispose();
			Thread.Sleep(250);
			num8++;
		}
		if (!createdNew)
		{
			ShowEvt.Set();
			return;
		}
		ExitEvt = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, "NEXUS_Exit_v1");
		// Ayarlar arka planda yazılır: süreç biterken yazılmamış bir şey kalmasın.
		AppDomain.CurrentDomain.ProcessExit += (object s, EventArgs e) =>
		{
			Cfg.Flush();
		};
		AppDomain.CurrentDomain.UnhandledException += (object s, UnhandledExceptionEventArgs e) =>
		{
			LogError("NEXUS çöktü", e.ExceptionObject);
			// Fanlar düşük bir elle hızda kalmasın; BIOS cevap vermezse 4 sn'den fazla beklenmez.
			Thread t = new Thread(() =>
			{
				try
				{
					FanCtl.HandBack();
				}
				catch
				{
				}
			});
			t.IsBackground = true;
			t.Start();
			t.Join(4000);
		};
		Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
		Application.AddMessageFilter(new ClickWatch());
		Application.ThreadException += (object s, ThreadExceptionEventArgs e) =>
		{
			LogError("Arayüz hatası (NEXUS çalışmaya devam etti)", e.Exception);
		};
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		using (Graphics graphics6 = Graphics.FromHwnd(IntPtr.Zero))
		{
			U.K = graphics6.DpiX / 96f;
		}
		Cfg cfg3 = Cfg.Load();
		T.Apply(cfg3.Theme);
		I18n.Lang = cfg3.Lang;
		T.Init();
		bool flag2 = args.Length > 0 && args[0] == "--tray";
		int filmAt = Array.IndexOf(args, "--film");
		if (filmAt >= 0 && filmAt + 2 < args.Length)
		{
			float scale = 1.75f / U.K;
			U.K *= scale;
			T.FontScale = scale;
			T.Init();
			MainForm.Film = true;
			MainForm.DemoMode = true;
			cfg3.AiOn = false;
			MainForm film = new MainForm(trayStart: false);
			film.StartPosition = FormStartPosition.Manual;
			film.Location = new System.Drawing.Point(20, 20);
			film.ShowInTaskbar = false;
			film.Shown += (object param0, EventArgs param1) =>
			{
				film.SendToBack();
				film.FilmTour(args[filmAt + 1], args[filmAt + 2]);
			};
			Application.Run(film);
			return;
		}
		bool demo2 = Array.IndexOf(args, "--demo2") >= 0;
		bool demo3 = Array.IndexOf(args, "--demo3") >= 0;
		MainForm.DemoMode = Array.IndexOf(args, "--demo") >= 0 || demo2 || demo3;
		if (!MainForm.DemoMode)
		{
			EnsureVault(cfg3);
			// Planların ve kayıt defteri dallarının tam kopyası birkaç saniye sürer: açılışı bekletmesin.
			Thread copy = new Thread(() =>
			{
				Thread.Sleep(15000);
				Vault.FullCopy();
			});
			copy.IsBackground = true;
			copy.Priority = ThreadPriority.Lowest;
			copy.Start();
		}
		MainForm mainForm3 = new MainForm(flag2);
		if (MainForm.DemoMode)
		{
			mainForm3.Shown += (object param0, EventArgs param1) =>
			{
				if (demo3)
				{
					mainForm3.DemoTour3();
				}
				else if (demo2)
				{
					mainForm3.DemoTour2();
				}
				else
				{
					mainForm3.DemoTour();
				}
			};
		}
		if (!flag2 && !flag && cfg3.XB("splash", def: true))
		{
			bool flag3 = cfg3.XB("splashsnd", def: true);
			if (flag3)
			{
				SplashSound.Prepare();
			}
			using SplashForm splashForm = new SplashForm();
			splashForm.Sound = flag3;
			Application.Run(splashForm);
		}
		Application.Run(mainForm3);
	}
}
