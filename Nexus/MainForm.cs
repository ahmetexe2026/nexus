using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Nexus;

internal partial class MainForm : Form
{
	private struct IOC
	{
		public ulong ReadOps;

		public ulong WriteOps;

		public ulong OtherOps;

		public ulong ReadBytes;

		public ulong WriteBytes;

		public ulong OtherBytes;
	}

	private struct LASTINPUT
	{
		public uint cbSize;

		public uint dwTime;
	}

	private class HwRow
	{
		public string Name;

		public string Detail;

		public int State;
	}

	private const int GovStep = 90;

	private const int GovFloor = 900;

	private const int GovRelease = 2700;

	private const int HK_OVERLAY = 18248;

	private const double OvA = 0.88;

	private const int W = 1100;

	private const int H = 720;

	private const int SIDE = 220;

	public static bool AegisDry;

	public volatile BatStat AgBat = new BatStat();

	public volatile List<AgHog> AgHogs = new List<AgHog>();

	public readonly List<string> AgLog = new List<string>();

	private System.Threading.Timer agTimer;

	private int agBusyI;

	private int agPrevMode = -1;

	private readonly List<string> agRelaunch = new List<string>();

	private readonly Dictionary<int, double> agCpuPrev = new Dictionary<int, double>();

	private readonly Dictionary<int, ulong> agIoPrev = new Dictionary<int, ulong>();

	private DateTime agPrevT = DateTime.MinValue;

	private int agTicks;

	private static readonly string[] AgWall = new string[2] { "wallpaper32", "wallpaper64" };

	private volatile string agWpExe;

	private static readonly string[] AgLaunch = new string[12]
	{
		"EpicGamesLauncher", "EpicWebHelper", "EADesktop", "EABackgroundService", "upc", "UplayWebCore", "GalaxyClient", "GalaxyClientService", "Battle.net", "RiotClientServices",
		"RiotClientUx", "RiotClientUxRender"
	};

	private Panel aegisPage;

	private AegisShield agShield;

	private FlatBtn agBtn;

	private StatTile[] agTiles;

	private StatTable agHogTable;

	private StatTable agLogTable;

	private AegisLock aiLock;

	private readonly List<Control> lockHidden = new List<Control>();

	private static readonly AiFeat[] AiFeats = new AiFeat[11]
	{
		new AiFeat("aiplan", "Akıllı plan", "Yüke, oyuna, pile ve ısıya göre Dengeli / Performans arasında geçer (Maksimum elle ya da oyunda otomatik).", "\ue945"),
		new AiFeat("aiwatt", "CPU güç yönetimi", "Performans modunda prizde 45 W'ta kalır, ısınınca kısar; pilde gücü yüke göre ayarlar.", "\ue9d9"),
		new AiFeat("aigpu", "GPU güç yönetimi", "Oyunda darboğaza göre 80 / 95 / 120 W, ısınınca bir kademe düşer.", "\ue964"),
		new AiFeat("aifan", "Isı koruması", "Sıcaklık hızla artarsa fanları erken açar, 92°C üstünde gücü kısar.", "\ue9ca"),
		new AiFeat("ailearn", "Uygulama öğrenme", "Her uygulamanın yükünü öğrenir; açıldığı an doğru gücü hazırlar.", "\ue8f1"),
		new AiFeat("aiidle", "Derin boşta", "2 dakika dokunulmazsa en düşük güce iner, dokununca geri döner.", "\ue708"),
		new AiFeat("aieco", "Arka plan verimi", "Ön planda olmayan uygulamalar Windows verimlilik modunda çalışır; indirmelere dokunmaz.", "\uec0a"),
		new AiFeat("aimem", "Bellek temizliği", "Bellek %88'i geçince bekleme belleğini boşaltır.", "\ue950"),
		new AiFeat("aioc", "Dinamik GPU OC","Oyunda (adaptörde) GPU sayfasında seçtiğin hız aşırtmayı anlık ayarlar: yük yüksekse tam, 78°C üstü ya da Dengeli modda yarım; 83°C, düşük yük ya da Sessiz modda kapalı. Fabrika (0 / 0) seçiliyse hiç uygulamaz.","\ue7fc"),
		new AiFeat("ainet", "Oyunda ağ önceliği", "Oyun açılınca İnternet Boost'u otomatik açar, oyuna öncelik verir.", "\ue701"),
		new AiFeat("aifans", "Fan yönetimi", "Fanları sıcaklık ve yüke göre yönetir: serinken sessiz, ısınınca akıllı eğri, çok sıcakta MAX.", "\ue9ca")
	};

	private static readonly string[] PresetNames = new string[4] { "Verimli", "Dengeli", "Oyuncu", "Tam Otomatik" };

	private static readonly string[][] PresetOff = new string[4][]
	{
		new string[2] { "aioc", "ainet" },
		new string[1] { "aioc" },
		new string[1] { "aihz" },
		new string[0]
	};

	private Panel aiPage;

	private AiCore aiCore;

	private SegBtn[] aiPresetBtns;

	private double aiEma = -1.0;

	private float aiTPrev = -1f;

	private string aiPrevFg;

	private Dictionary<string, double> aiAppLoad;

	private DateTime aiLastPurge = DateTime.MinValue;

	private DateTime aiStart = DateTime.Now;

	private bool aiDeepIdle;

	private bool aiLowBatNoted;

	private int aiKbSaved = -1;

	private int aiTicks;

	private double aiWSum;

	private int aiWN;

	private readonly Dictionary<string, int> aiTierTime = new Dictionary<string, int>();

	private readonly List<string> aiLog = new List<string>();

	private bool aiPreFan;

	private int aiFastTicks;

	private static volatile bool benchStop;

	private static long[] benchIter;

	private static volatile bool diagStop;

	private static bool diagFull;

	private static volatile bool coStop;

	private static readonly byte[] coData = MakeCoData();

	public static bool DemoMode;

	private int curPage;

	private bool xInit;

	private System.Windows.Forms.Timer xTimer;

	private int xTick;

	private volatile bool pingBusy;

	private volatile bool wifiBusy;

	private volatile bool boostBusy;

	private NetMeter netMeter;

	private ThemeToggle themeBtn;

	public static StringBuilder BuildLog;

	private List<SettingRow> aiRows = new List<SettingRow>();

	private System.Windows.Forms.Timer trTimer;

	private bool trPending;

	private System.Windows.Forms.Timer fadeTm;

	private FadeCover pageCover;

	private volatile bool netBusy;

	private bool forceWas;

	private volatile int aiGpuW;

	private static int gpuClockState = int.MinValue;

	private static int gpuMaxClock;

	private volatile bool maxGpuHot;

	private volatile int govCap;

	private int govKey = -1;

	private int govUp;

	private volatile string govWhy;

	private volatile bool govBusy;

	private volatile bool govStop;

	private int themeVer;

	private int[] pageVer = new int[0];

	private readonly Dictionary<int, Color[]> palHist = new Dictionary<int, Color[]>();

	private static readonly Dictionary<Type, FieldInfo[]> colorFields = new Dictionary<Type, FieldInfo[]>();

	private Panel themePage;

	private List<ThemeTile> themeTiles = new List<ThemeTile>();

	private SegBtn btnDark;

	private SegBtn btnLight;

	private Panel themeScroll;

	private System.Windows.Forms.Timer themeBuildTimer;

	private int themePass;

	private int themeNext;

	private int themeY;

	private int themeK;

	private static readonly string[] themeSec = new string[8] { "KOYU TEMALAR", "AÇIK TEMALAR", "ANİME KARAKTERLERİ", "MOR ANİME", "CYBERPUNK · EDGERUNNERS", "ANİME · JAPON", "EJDERHA", "SADE TEMALAR  ·  tek renk, düz" };

	private static readonly GameProfile[] Profiles = new GameProfile[6]
	{
		new GameProfile
		{
			Name = "eSpor",
			Tag = "MAKS FPS · DÜŞÜK GECİKME",
			Glyph = "\ue945",
			Acc = 0,
			Desc = "Maksimum mod, CPU 54 W, GPU OC +150/+800, fanlar MAX, oyun yüksek öncelik, 0.5 ms zamanlayıcı, ağ önceliği.",
			Mode = 3,
			Watt = 54,
			Fan = 1,
			OcCore = 150,
			OcMem = 800,
			Hz = -1,
			Prio = ProcessPriorityClass.High,
			Timer = true,
			Net = true
		},
		new GameProfile
		{
			Name = "AAA / Sinematik",
			Tag = "GÖRSEL KALİTE · DENGELİ ISI",
			Glyph = "\ue7f4",
			Acc = 1,
			Desc = "Performans mod, CPU 45 W, GPU OC +100/+500, akıllı fan eğrisi, oyun önceliği yüksek, ağ önceliği.",
			Mode = 2,
			Watt = 45,
			Fan = 3,
			OcCore = 100,
			OcMem = 500,
			Hz = -1,
			Prio = ProcessPriorityClass.AboveNormal,
			Net = true
		},
		new GameProfile
		{
			Name = "Serin & Sessiz",
			Tag = "DÜŞÜK FAN · DÜŞÜK ISI",
			Glyph = "\ue9ca",
			Acc = 2,
			Desc = "Dengeli mod, CPU 25 W, GPU Dynamic Boost, OC yok, fanlar otomatik. Hafif oyunlar ve gece.",
			Mode = 1,
			Watt = 25,
			Fan = 0,
			Hz = 0
		},
		new GameProfile
		{
			Name = "Pil Oyunu",
			Tag = "PİLDE UZUN OYUN",
			Glyph = "\uebaa",
			Acc = 3,
			Desc = "Dengeli mod, CPU 20 W, ekran 60 Hz, OC yok. Pilde oyun algılanınca otomatik seçilir.",
			Mode = 1,
			Watt = 20,
			Fan = 0,
			Hz = 60
		},
		new GameProfile
		{
			Name = "Yayıncı",
			Tag = "OYUN + YAYIN / DISCORD",
			Glyph = "\ue714",
			Acc = 4,
			Desc = "Performans mod, CPU 45 W (kodlama için pay), GPU OC +100/+500, fan eğrisi, OBS ve Discord'a ağ önceliği.",
			Mode = 2,
			Watt = 45,
			Fan = 3,
			OcCore = 100,
			OcMem = 500,
			Hz = -1,
			Prio = ProcessPriorityClass.AboveNormal,
			Net = true
		},
		new GameProfile
		{
			Name = "AI Otomatik",
			Tag = "AKILLI MOD KARAR VERİR",
			Glyph = "\ue99a",
			Acc = 5,
			Desc = "Akıllı Mod oyunu, darboğazı ve ısıyı izleyip watt, mod, OC ve fanları kendisi ayarlar.",
			Ai = true
		}
	};

	private ProfileCard[] profCards;

	private SettingRow gameAutoRow;

	private Toggle tgGameAuto;

	private Panel gameList;

	private Label gameLast;

	private volatile int profWatt;

	private int profFan = -1;

	private int profPrevMode = -1;

	private int profPrevHz = -1;

	private int profIdx = -1;

	private volatile string profActive;

	private bool profOc;

	private bool timerResOn;

	private FlatBtn gameScanBtn;

	private ScanSpinner scanView;

	private volatile bool scanning;

	private SegBtn[] netBtns;

	private StatTile tNDown;

	private StatTile tNUp;

	private StatTile tNPing;

	private StatTile tNSig;

	private StatTile tNLink;

	private Chip chipNet;

	private Panel appList;

	private Label netStatus;

	private List<CleanCat> cleanCats;

	private List<ListRow> cleanRows = new List<ListRow>();

	private List<Toggle> cleanTgs = new List<Toggle>();

	private Panel drivePanel;

	private Label cleanTotal;

	private FlatBtn cleanBtn;

	private FlatBtn scanBtn;

	private bool cleanScanned;

	private volatile bool cleanBusy;

	private OvForm ovForm;

	private OvView ovView;

	private SegBtn[] ovFanBtns;

	private volatile bool ovGpuBusy;

	private volatile GpuSample ovGpu;

	private System.Windows.Forms.Timer ovTimer;

	private RunStat stCpuT = new RunStat();

	private RunStat stGpuT = new RunStat();

	private RunStat stCpuW = new RunStat();

	private RunStat stGpuW = new RunStat();

	private long ovIdle;

	private long ovKer;

	private long ovUsr;

	private int ovTicks;

	private bool ovGame;

	private int ovGen;

	public volatile bool OvOpenFlag;

	private Panel gpuPrefList;

	private bool fxRunning;

	private SegBtn[] fgMultBtns;

	private Panel fgList;

	private Label fgStatus;

	private static readonly int[] FgMults = new int[4] { 2, 3, 4, 6 };

	private Cfg cfg;

	private bool startTray;

	private bool exiting;

	private bool initialApplied;

	private int curMode = -1;

	private int prevModeGame = -1;

	private int prevModeBattery = -1;

	private volatile int curModeV = -1;

	private volatile int fanModeV;

	private volatile bool winLive;

	private volatile bool winFocused;

	private volatile bool gameRunning;

	private volatile bool fanPageVisible;

	private volatile HashSet<string> gameSet;

	private string gameName;

	private bool ocByGame;

	private bool lastAc = true;

	private volatile bool lsPaused;

	private readonly object applyLock = new object();

	private double baseMhz = 3800.0;

	private ManagementEventWatcher keyWatcher;

	private NotifyIcon tray;

	private ContextMenuStrip trayMenu;

	private ToolStripMenuItem[] trayModes;

	private NavItem[] nav;

	private Panel[] pages;

	private ModeCard[] cards;

	private StatTile tCpu;

	private StatTile tClk;

	private StatTile tRam;

	private StatTile tFan;

	private StatTile tGpu;

	private StatTile tGTemp;

	private StatTile tGPow;

	private StatTile tGClk;

	private StatTile tCTemp;

	private StatTile tCPow;

	private Chip chipPower;

	private Chip chipGame;

	private Chip chipBios;

	private Chip chipOc;

	private InfoBar info;

	private SideStatus sideStatus;

	private List<TweakRow> tweakRows = new List<TweakRow>();

	private Toggle tgStartup;

	private Toggle tgAuto;

	private Toggle tgOc;

	private Toggle tgBatt;

	private Toggle tgTele;

	private Toggle tgMaxFan;

	private Toggle tgKey;

	private Toggle tgOcPersist;

	private ListBox lbGames;

	private Gauge gCpuFan;

	private Gauge gGpuFan;

	private Gauge gTemp;

	private Gauge gCpuTemp;

	private SegBtn[] fanBtns;

	private Control fanManual;

	private Control fanCurve;

	private Control fanInfoPanel;

	private Label fanInfoLabel;

	private Label fanStatus;

	private FlatBtn fanTestBtn;

	private Slider sCpu;

	private Slider sGpu;

	private CurveEditor curve;

	private SegBtn[] gpuPowBtns;

	private Label gpuPowState;

	private Slider sCore;

	private Slider sMem;

	private Label ocState;

	private Label abWarn;

	private FlatBtn abBtn;

	private Panel startupList;

	private KbPreview kbPrev;

	private SegBtn[] kbFxBtns;

	private SegBtn[] kbSlotBtns;

	private int[] kbFxIds;

	private int kbSlot;

	private Slider sKbBright;

	private Slider sKbSpeed;

	private Toggle tgKbPause;

	private Card kbWarn;

	private Label kbWarnLabel;

	private FlatBtn kbWarnBtn;

	private System.Windows.Forms.Timer kbTimer;

	private Control sidePanel;

	private int aiFanMode = -1;

	private int aiCoolTicks;

	private DateTime aiFanChangedAt = DateTime.MinValue;

	private DateTime aiFanGameAt = DateTime.MinValue;

	private DateTime aiBoostAt = DateTime.MinValue;

	private double aiFanT = -1.0;

	private Panel cpuPage;

	private SegBtn[] cpuWayBtns;

	private WattBar wattBar;

	private FlatBtn[] wattBtns;

	private Label cpuSel;

	private Label cpuPlanLbl;

	private Chip chipCpu;

	private static readonly int[] wattPresets = new int[9] { 10, 15, 20, 25, 30, 35, 45, 54, 65 };

	private static readonly int[] gpuPresets = new int[6] { 0, 50, 60, 80, 95, 120 };

	private FlatBtn[] gpuWBtns;

	private FlatBtn gpuAiBtn;

	private WattBar gpuBar;

	private Label gpuSel;

	private Toggle tgForce;

	private Slider sBat;

	private Label batHealth;

	private Label batStatus;

	private Label abeLbl;

	private Toggle abeTg;

	private volatile bool batCardBusy;

	private bool? batCareState;

	private readonly object batLock = new object();

	private bool batWarned;

	private Toggle tgAi;

	private SettingRow aiLinkRow;

	private AiBar aiBar;

	private volatile bool aiFanBoost;

	private volatile bool aiFirst;

	private volatile bool aiKick;

	private DateTime aiLastSwitch = DateTime.MinValue;

	private int aiGameTicks;

	private int aiHeavyTicks;

	private int aiIdleTicks;

	private int aiHotTicks;

	private long aiPIdle;

	private long aiPKer;

	private long aiPUsr;

	private volatile string lastFgExe;

	private double aiCpuT = -1.0;

	private Dictionary<string, int> learned;

	private static readonly string selfName = Process.GetCurrentProcess().ProcessName;

	private static readonly HashSet<string> aiIgnore = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "explorer", "ShellExperienceHost", "StartMenuExperienceHost", "SearchHost", "LockApp", "Taskmgr", "SystemSettings", "ApplicationFrameHost", "ShellHost", "csrss", "dwm", "LogonUI", "WerFault", "consent", "CredentialUIBroker", "PickerHost", "WidgetBoard", "cmd", "conhost", "setup" };

	private int aiThermalCut;

	private int aiDownTicks;

	private int aiGovTick;

	private bool? aiLowHz;

	private DateTime aiDownSince = DateTime.MinValue;

	private string aiCardLast;

	private int aiGpuShown = -1;

	private bool aiOcOn;

	private string aiOcText = "";

	private ToolTip tips;

	private int applyGen;

	private volatile bool smuCapped;

	private volatile int capFails;

	private int capSkip;

	private volatile int aiWatt;

	private PerformanceCounter pfLimit;

	private PerformanceCounter pfFlags;

	private DateTime fdLast = DateTime.MinValue;

	private volatile int freqBoostW;

	private long fgIdle;

	private long fgKer;

	private long fgUsr;

	private int fgOkTicks;

	private static int MaxStapm = 80;

	private static int MaxFast = 100;

	private static int MaxSlow = 80;

	// 80/100/80 W yalnızca 8BD4'te denendi; başka bilgisayarda Maksimum HP'nin performans aralığında kalır.
	private static void MaxDefaults()
	{
		bool tested = HpModel.Tested;
		MaxStapm = (tested ? 80 : (HwInfo.LowPower ? 28 : 54));
		MaxFast = (tested ? 100 : (HwInfo.LowPower ? 35 : 65));
		MaxSlow = (tested ? 80 : (HwInfo.LowPower ? 28 : 54));
		if (!tested)
		{
			MaxTctl = Math.Min(MaxTctl, 95);
		}
	}

	private static int MaxTctl = ((PowerCtl.Modes[3].CpuTctl > 0) ? PowerCtl.Modes[3].CpuTctl : 100);

	private static volatile bool coOn;

	public static volatile bool CoTestRunning;

	private int coTick;

	private int lastFanC = -1;

	private int lastFanG = -1;

	private DateTime lastPm = DateTime.MinValue;

	private volatile float cpuW = -1f;

	private volatile float cpuT = -1f;

	private volatile float cpuLimS = -1f;

	private volatile float cpuLimF = -1f;

	private volatile float cpuLimT = -1f;

	private double coreFast = -1.0;

	private double gpuMaxW = -1.0;

	private volatile string weGamePaused;

	private Label gamesLbl;

	private Panel gamesRows;

	private System.Windows.Forms.Timer warmTm;

	private Queue<Control> warmQ;

	private bool isFs;

	private bool fsBusy;

	private float fsBaseK = -1f;

	private Point fsSavedLoc;

	private Rectangle fsScreen;

	private FsToggle fsBtn;

	public static string FsTestLog;

	public string FsPhase;

	public bool AegisOn => cfg.XB("aegis", def: false);

	private int NetMode => cfg.XI("netmode", 1);

	private bool OverlayOpen
	{
		get
		{
			if (ovForm != null && !ovForm.IsDisposed)
			{
				return ovForm.Visible;
			}
			return false;
		}
	}

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.Style |= 131072;
			createParams.ClassStyle |= 131072;
			return createParams;
		}
	}

	private int CW => 820;

	private bool FanAiActive
	{
		get
		{
			if (cfg.AiOn && AiF("aifans"))
			{
				return HpBios.Available;
			}
			return false;
		}
	}

	private bool FanLocked
	{
		get
		{
			if (AegisOn)
			{
				return !U.OnAc();
			}
			return false;
		}
	}

	private bool CpuAiLocked
	{
		get
		{
			if (cfg.AiOn)
			{
				return cfg.AiWatt;
			}
			return false;
		}
	}

	private bool GpuAiLocked
	{
		get
		{
			if (cfg.AiOn)
			{
				return AiF("aigpu");
			}
			return false;
		}
	}

	private bool AiWattActive
	{
		get
		{
			if (cfg.AiOn && cfg.AiWatt)
			{
				return aiWatt > 0;
			}
			return false;
		}
	}

	private string CpuCapBlock
	{
		get
		{
			if (RyzenSmu.Ready || !RyzenSmu.Tried || (Program.ShotDir != null && !HwInfo.SimHas("intel")))
			{
				return null;
			}
			return CpuCapReason();
		}
	}

	private string GpuCapBlock
	{
		get
		{
			HwInfo.Detect();
			if (Nvml.Init() || (Program.ShotDir != null && HwInfo.HasNvidia && !HwInfo.SimHas("nonv")))
			{
				return null;
			}
			return "GPU watt ayarı yalnız NVIDIA ekran kartlarında · bu kartta sürücü kendi yönetir";
		}
	}

	[DllImport("kernel32.dll")]
	private static extern bool GetProcessIoCounters(IntPtr h, out IOC c);

	private void AgLogAdd(string s)
	{
		lock (AgLog)
		{
			AgLog.Insert(0, DateTime.Now.ToString("HH:mm") + "  " + s);
			if (AgLog.Count > 40)
			{
				AgLog.RemoveAt(AgLog.Count - 1);
			}
		}
	}

	public void AegisStop()
	{
		try
		{
			if (agTimer != null)
			{
				agTimer.Dispose();
				agTimer = null;
			}
		}
		catch
		{
		}
		string text = agWpExe;
		agWpExe = null;
		if (text != null)
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(text, "-control play");
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				Process.Start(processStartInfo);
			}
			catch
			{
			}
		}
	}

	public void AegisStartLoop()
	{
		if (agTimer == null)
		{
			agTimer = new System.Threading.Timer((object param0) =>
			{
				AegisTick();
			}, null, 2000, 10000);
		}
	}

	public void AegisSet(bool on)
	{
		if (on)
		{
			LeavePassive();
		}
		if (on == AegisOn)
		{
			UpdateAiLock();
			return;
		}
		if (on)
		{
			if (cfg.AiOn)
			{
				SetAi(on: false);
			}
			agPrevMode = ((prevModeGame >= 0) ? prevModeGame : curMode);
			prevModeGame = -1;
			cfg.XS("aegis", "1");
			if (!AegisDry)
			{
				cfg.Save();
			}
			AgLogAdd("Kalkan kaldırıldı · pil koruması başladı");
			if (!AegisDry)
			{
				SetMode(0, save: false);
			}
			U.Bg((object param0) =>
			{
				AegisTick();
			});
			info.Set("NEXUS × AEGIS açık · pil koruması başladı (NEXUS × AI kapatıldı)", T.Amber);
		}
		else
		{
			cfg.XS("aegis", "0");
			if (!AegisDry)
			{
				cfg.Save();
			}
			AgLogAdd("Kalkan indirildi");
			if (!AegisDry)
			{
				int backHz = cfg.XI("aghz", -1);
				cfg.XR("aghz");
				cfg.Save();
				U.Bg((object param0) =>
				{
					// Ekran yenileme hızını değiştirmek 2 sn sürebiliyor; arayüzü dondurmasın.
					if (Sys.Refresh(out var cur, out var max) && cur < max)
					{
						// Kalkandan önce ekran zaten 60 Hz ise öyle kalır; -1: eski sürümden kalan, bilinmeyen değer.
						if (backHz < 0 || backHz > cur)
						{
							Sys.SetRefresh((backHz < 0) ? max : Math.Min(backHz, max));
						}
					}
					try
					{
						BgGovernor.RestoreAll();
					}
					catch
					{
					}
				});
				string text = agWpExe;
				agWpExe = null;
				if (text != null && gameRunning)
				{
					weGamePaused = text;
					text = null;
				}
				if (text != null)
				{
					try
					{
						ProcessStartInfo processStartInfo = new ProcessStartInfo(text, "-control play");
						processStartInfo.UseShellExecute = false;
						processStartInfo.CreateNoWindow = true;
						processStartInfo.WorkingDirectory = Path.GetDirectoryName(text);
						Process.Start(processStartInfo);
						AgLogAdd("Wallpaper Engine devam ediyor");
					}
					catch
					{
					}
				}
				lock (agRelaunch)
				{
					foreach (string item in agRelaunch)
					{
						try
						{
							ProcessStartInfo processStartInfo2 = new ProcessStartInfo(item);
							processStartInfo2.UseShellExecute = true;
							processStartInfo2.WorkingDirectory = Path.GetDirectoryName(item);
							Process.Start(processStartInfo2);
						}
						catch
						{
						}
					}
					agRelaunch.Clear();
				}
				int id = ((agPrevMode >= 0 && agPrevMode < PowerCtl.Modes.Length) ? agPrevMode : Math.Max(0, Math.Min(3, cfg.Mode)));
				SetMode(id, save: false);
			}
			info.Set("NEXUS × AEGIS kapalı · NEXUS × AI kullanılabilir", T.Green);
		}
		UpdateAiLock();
		RefreshAegisPage();
		if (fanBtns != null)
		{
			UpdateFanUi();
			ApplyFanAsync();
		}
	}

	private void AegisTick()
	{
		if (Interlocked.CompareExchange(ref agBusyI, 1, 0) != 0)
		{
			return;
		}
		try
		{
			agTicks++;
			bool aegisOn = AegisOn;
			if (!aegisOn && (aegisPage == null || !aegisPage.Visible) && !OvOpenFlag && agTicks % 6 != 0)
			{
				return;
			}
			AgBat = ReadBat();
			ScanHogs(aegisOn);
			if (aegisOn && !AegisDry)
			{
				bool hzOk = Sys.Refresh(out var cur, out var _);
				// Dosyada durur: NEXUS kalkan açıkken yeniden başlasa da ekran eski hızına dönebilsin.
				if (AegisOn && hzOk && cfg.X("aghz", "") == "")
				{
					cfg.XS("aghz", cur.ToString());
					cfg.Save();
				}
				if (AegisOn && !gameRunning && hzOk && cur > 60)
				{
					Sys.SetRefresh(60);
					AgLogAdd("Ekran " + cur + " Hz → 60 Hz");
				}
				try
				{
					BgGovernor.Fg();
					BgGovernor.Tick(GameKeep(), battery: true);
				}
				catch
				{
				}
				if (curModeV != 0 && AegisOn)
				{
					UI(() =>
					{
						if (AegisOn)
						{
							SetMode(0, save: false);
						}
					});
				}
			}
			UI(() =>
			{
				RefreshAegisPage();
			});
		}
		catch
		{
		}
		finally
		{
			Interlocked.Exchange(ref agBusyI, 0);
		}
	}

	private static ulong IoOf(Process p)
	{
		try
		{
			IOC c;
			return GetProcessIoCounters(p.Handle, out c) ? (c.ReadBytes + c.WriteBytes + c.OtherBytes) : 0;
		}
		catch
		{
			return 0uL;
		}
	}

	private void ScanHogs(bool act)
	{
		DateTime now = DateTime.Now;
		double num = ((agPrevT == DateTime.MinValue) ? 0.0 : (now - agPrevT).TotalMilliseconds);
		agPrevT = now;
		int pid = 0;
		try
		{
			pid = 0;
			GetWindowThreadProcessId(XNative.GetForegroundWindow(), out pid);
		}
		catch
		{
		}
		int id = Process.GetCurrentProcess().Id;
		int sessionId = Process.GetCurrentProcess().SessionId;
		bool flag = false;
		Process[] processes;
		try
		{
			processes = Process.GetProcesses();
		}
		catch
		{
			return;
		}
		Process[] array = processes;
		foreach (Process process in array)
		{
			try
			{
				string processName = process.ProcessName;
				if (processName.StartsWith("VALORANT", StringComparison.OrdinalIgnoreCase) || processName.StartsWith("League of Legends", StringComparison.OrdinalIgnoreCase) || processName.StartsWith("TFT", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			catch
			{
			}
		}
		Dictionary<string, AgHog> dictionary = new Dictionary<string, AgHog>(StringComparer.OrdinalIgnoreCase);
		HashSet<int> hashSet = new HashSet<int>();
		int processorCount = Environment.ProcessorCount;
		Process[] array2 = processes;
		foreach (Process process2 in array2)
		{
			try
			{
				int id2 = process2.Id;
				hashSet.Add(id2);
				if (id2 == id || id2 <= 8 || process2.SessionId != sessionId)
				{
					continue;
				}
				string n = process2.ProcessName;
				double totalMilliseconds = process2.TotalProcessorTime.TotalMilliseconds;
				double num2 = 0.0;
				if (num > 0.0 && agCpuPrev.TryGetValue(id2, out var value) && totalMilliseconds >= value)
				{
					num2 = (totalMilliseconds - value) / num / (double)processorCount * 100.0;
				}
				agCpuPrev[id2] = totalMilliseconds;
				ulong num3 = IoOf(process2);
				bool flag2 = false;
				bool flag3 = num > 0.0 && agIoPrev.ContainsKey(id2);
				if (num > 0.0 && agIoPrev.TryGetValue(id2, out var value2) && num3 >= value2)
				{
					flag2 = (double)(num3 - value2) / (num / 1000.0) > 262144.0;
				}
				agIoPrev[id2] = num3;
				if (id2 == pid)
				{
					continue;
				}
				bool flag4 = Array.Exists(AgWall, (string x) => x.Equals(n, StringComparison.OrdinalIgnoreCase));
				bool flag5 = Array.Exists(AgLaunch, (string x) => x.Equals(n, StringComparison.OrdinalIgnoreCase));
				string text = (flag2 ? "indiriyor · dokunulmadı" : "");
				if (act && AegisOn && !AegisDry && flag4)
				{
					if (agWpExe == null)
					{
						string text2 = null;
						try
						{
							text2 = process2.MainModule.FileName;
						}
						catch
						{
						}
						if (text2 != null)
						{
							try
							{
								ProcessStartInfo processStartInfo = new ProcessStartInfo(text2, "-control pause");
								processStartInfo.UseShellExecute = false;
								processStartInfo.CreateNoWindow = true;
								processStartInfo.WorkingDirectory = Path.GetDirectoryName(text2);
								Process.Start(processStartInfo);
								agWpExe = text2;
								AgLogAdd("Wallpaper Engine duraklatıldı");
							}
							catch
							{
							}
						}
					}
					text = ((agWpExe != null) ? "duraklatıldı" : text);
				}
				else if (act && AegisOn && !AegisDry && flag3 && !flag2 && flag5 && !gameRunning && !flag)
				{
					try
					{
						_ = process2.MainModule.FileName;
					}
					catch
					{
					}
					try
					{
						process2.Kill();
						text = "kapatıldı";
						AgLogAdd(n + " kapatıldı (boşta bekleyen başlatıcı)");
					}
					catch
					{
					}
				}
				if (!(num2 < 0.3) || text.Length != 0)
				{
					if (text.Length == 0 && act)
					{
						text = "verimli mod";
					}
					if (!dictionary.TryGetValue(n, out var value3))
					{
						value3 = (dictionary[n] = new AgHog
						{
							Name = n,
							State = text
						});
					}
					value3.Cpu += num2;
					if (text.Length > 0)
					{
						value3.State = text;
					}
				}
			}
			catch
			{
			}
			finally
			{
				process2.Dispose();
			}
		}
		foreach (int item in new List<int>(agCpuPrev.Keys))
		{
			if (!hashSet.Contains(item))
			{
				agCpuPrev.Remove(item);
				agIoPrev.Remove(item);
			}
		}
		List<AgHog> list = new List<AgHog>(dictionary.Values);
		list.Sort((AgHog a, AgHog b) => b.Cpu.CompareTo(a.Cpu));
		if (list.Count > 8)
		{
			list.RemoveRange(8, list.Count - 8);
		}
		AgHogs = list;
	}

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out int pid);

	private static double Wmi(string cls, string prop)
	{
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\wmi", "SELECT " + prop + " FROM " + cls);
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					object obj = item[prop];
					if (obj != null)
					{
						return Convert.ToDouble(obj);
					}
				}
			}
		}
		catch
		{
		}
		return -1.0;
	}

	private BatStat ReadBat()
	{
		BatStat batStat = new BatStat();
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\wmi", "SELECT * FROM BatteryStatus");
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				using (managementObject)
				{
					batStat.Online = Convert.ToBoolean(managementObject["PowerOnline"]);
					batStat.Charging = Convert.ToBoolean(managementObject["Charging"]);
					double num = Convert.ToDouble(managementObject["DischargeRate"]);
					double num2 = Convert.ToDouble(managementObject["ChargeRate"]);
					batStat.RateW = (batStat.Charging ? num2 : num) / 1000.0;
					batStat.RemainWh = Convert.ToDouble(managementObject["RemainingCapacity"]) / 1000.0;
					batStat.VoltV = Convert.ToDouble(managementObject["Voltage"]) / 1000.0;
				}
			}
		}
		catch
		{
		}
		double num3 = Wmi("BatteryFullChargedCapacity", "FullChargedCapacity");
		double num4 = Wmi("BatteryStaticData", "DesignedCapacity");
		double num5 = Wmi("BatteryCycleCount", "CycleCount");
		if (num3 > 0.0)
		{
			batStat.FullWh = num3 / 1000.0;
		}
		if (num4 > 0.0)
		{
			batStat.DesignWh = num4 / 1000.0;
		}
		if (num5 >= 0.0)
		{
			batStat.Cycles = (int)num5;
		}
		try
		{
			float batteryLifePercent = SystemInformation.PowerStatus.BatteryLifePercent;
			if (batteryLifePercent >= 0f && batteryLifePercent <= 1f)
			{
				batStat.Pct = (int)Math.Round(batteryLifePercent * 100f);
			}
		}
		catch
		{
		}
		if (batStat.FullWh > 0.0 && batStat.DesignWh > 0.0)
		{
			batStat.Health = (int)Math.Round(batStat.FullWh / batStat.DesignWh * 100.0);
		}
		else
		{
			int num6 = HpBios.BatteryHealth();
			if (num6 > 0)
			{
				batStat.Health = num6;
			}
		}
		if (!batStat.Charging && !batStat.Online && batStat.RateW > 0.5 && batStat.RemainWh > 0.0)
		{
			batStat.MinutesLeft = (int)(batStat.RemainWh / batStat.RateW * 60.0);
		}
		else if (batStat.Charging && batStat.RateW > 0.5 && batStat.FullWh > 0.0 && batStat.RemainWh > 0.0)
		{
			batStat.MinutesLeft = (int)((batStat.FullWh - batStat.RemainWh) / batStat.RateW * 60.0);
		}
		return batStat;
	}

	private Panel BuildAegis()
	{
		Panel panel = (aegisPage = NewPage());
		Header(panel, "Pil · NEXUS × AEGIS", "Pil koruma yapay zekâsı: tek görevi pili en uzun süre dayandırmak. Frekans 2,4 GHz altına inmez, kasma olmaz.");
		agShield = Place(panel, new AegisShield(), 30, 62, 300, 300);
		agShield.Click += (object param0, EventArgs param1) =>
		{
			AegisSet(!AegisOn);
		};
		agBtn = Place(panel, new FlatBtn(""), 60, 368, 240, 38);
		agBtn.Primary = true;
		agBtn.Accent = Color.FromArgb(230, 170, 40);
		agBtn.Click += (object param0, EventArgs param1) =>
		{
			AegisSet(!AegisOn);
		};
		string[] array = new string[6] { "ŞARJ", "KALAN SÜRE", "TÜKETİM", "PİL SAĞLIĞI", "KAPASİTE", "DÖNGÜ" };
		Color[] array2 = new Color[6]
		{
			T.Green,
			T.Cyan,
			T.Amber,
			T.Green,
			T.Purple,
			T.Blue
		};
		float[] array3 = new float[6] { 100f, 600f, 60f, 100f, 100f, 1000f };
		agTiles = new StatTile[6];
		int num = 346;
		int num2 = (CW + 30 - num - 24) / 3;
		for (int num3 = 0; num3 < 6; num3++)
		{
			agTiles[num3] = Place(panel, new StatTile(array[num3], array2[num3], array3[num3]), num + num3 % 3 * (num2 + 12), 62 + num3 / 3 * 172, num2, 160);
		}
		int num4 = (CW - 12) / 2;
		Card card = Place(panel, new Card(), 30, 420, num4, 248);
		card.Title = "PİLİ TÜKETEN ARKA PLAN UYGULAMALARI";
		agHogTable = Place(card, new StatTable(), 16, 30, num4 - 32, 210);
		agHogTable.Head = new string[3] { "UYGULAMA", "CPU", "AEGIS" };
		agHogTable.Cols = new float[3] { 0f, 0.38f, 0.52f };
		Card card2 = Place(panel, new Card(), 30 + num4 + 12, 420, num4, 248);
		card2.Title = "AEGIS NELER YAPTI";
		agLogTable = Place(card2, new StatTable(), 16, 30, num4 - 32, 210);
		StatTable statTable = agLogTable;
		float[] cols = new float[1];
		statTable.Cols = cols;
		RefreshAegisPage();
		return panel;
	}

	private void RefreshAegisPage()
	{
		if (aegisPage == null || aegisPage.IsDisposed)
		{
			return;
		}
		bool aegisOn = AegisOn;
		BatStat agBat = AgBat;
		agShield.On = aegisOn;
		agShield.Pct = agBat.Pct;
		agShield.Charging = agBat.Charging || agBat.Online;
		agShield.Invalidate();
		agBtn.Text = (aegisOn ? "Kalkanı indir (AEGIS kapat)" : "Kalkanı kaldır (AEGIS aç)");
		agBtn.Primary = !aegisOn;
		agBtn.Invalidate();
		if (agBat.Pct >= 0)
		{
			StatTile obj = agTiles[0];
			double v = agBat.Pct;
			string value = agBat.Pct.ToString();
			string foot;
			if (agBat.Charging)
			{
				foot = "şarj oluyor";
			}
			else
			{
				foot = (agBat.Online ? "adaptörde" : "pilde");
			}
			obj.Push(v, value, "%", foot);
		}
		else
		{
			agTiles[0].Idle("--", "okunamadı");
		}
		if (agBat.MinutesLeft > 0)
		{
			agTiles[1].Push(agBat.MinutesLeft, agBat.MinutesLeft / 60 + ":" + (agBat.MinutesLeft % 60).ToString("00"), "sa", agBat.Charging ? "dolmasına" : "bu tüketimle");
		}
		else
		{
			agTiles[1].Idle(agBat.Online ? "Adaptör" : "--", agBat.Online ? "pil kullanılmıyor" : "hesaplanıyor");
		}
		if (agBat.RateW >= 0.0)
		{
			agTiles[2].Push(agBat.RateW, agBat.RateW.ToString("0.0"), "W", agBat.Charging ? "şarj gücü" : "pilden çekilen");
		}
		else
		{
			agTiles[2].Idle("--", "");
		}
		if (agBat.Health > 0)
		{
			ref Color accent = ref agTiles[3].Accent;
			Color color;
			if (agBat.Health >= 80)
			{
				color = T.Green;
			}
			else
			{
				color = ((agBat.Health >= 60) ? T.Amber : T.Red);
			}
			accent = color;
			agTiles[3].Push(agBat.Health, agBat.Health.ToString(), "%", "fabrika kapasitesine göre");
		}
		else
		{
			agTiles[3].Idle("--", "okunamadı");
		}
		if (agBat.FullWh > 0.0)
		{
			agTiles[4].Push(agBat.FullWh / Math.Max(1.0, agBat.DesignWh) * 100.0, agBat.FullWh.ToString("0.0"), "Wh", (agBat.DesignWh > 0.0) ? ("fabrika " + agBat.DesignWh.ToString("0.0") + " Wh") : "");
		}
		else
		{
			agTiles[4].Idle("--", "");
		}
		// 0: BIOS sayacı bildirmiyor (yıpranmış pilde de 0 geliyor).
		if (agBat.Cycles > 0)
		{
			agTiles[5].Push(agBat.Cycles, agBat.Cycles.ToString(), "döngü", (agBat.VoltV > 0.0) ? (agBat.VoltV.ToString("0.00") + " V") : "");
		}
		else
		{
			agTiles[5].Idle("--", (agBat.VoltV > 0.0) ? (agBat.VoltV.ToString("0.00") + " V") : "");
		}
		agHogTable.Rows.Clear();
		foreach (AgHog agHog in AgHogs)
		{
			agHogTable.Rows.Add(new string[3]
			{
				agHog.Name,
				"%" + agHog.Cpu.ToString("0.0"),
				(agHog.State.Length > 0) ? agHog.State : (aegisOn ? "izleniyor" : "-")
			});
		}
		if (agHogTable.Rows.Count == 0)
		{
			agHogTable.Rows.Add(new string[3] { "Ölçülüyor…", "", "" });
		}
		agHogTable.Invalidate();
		agLogTable.Rows.Clear();
		lock (AgLog)
		{
			foreach (string item in AgLog)
			{
				agLogTable.Rows.Add(new string[1] { item });
				if (agLogTable.Rows.Count >= 9)
				{
					break;
				}
			}
		}
		if (agLogTable.Rows.Count == 0)
		{
			agLogTable.Rows.Add(new string[1] { aegisOn ? "Kalkan aktif · izleniyor" : "Kalkan kapalı" });
		}
		agLogTable.Invalidate();
	}

	public void UpdateAiLock()
	{
		UpdateAiLock(resnap: false);
	}

	private void LockHideAll(Panel ap)
	{
		foreach (Control control in ap.Controls)
		{
			if (control != aiLock && !lockHidden.Contains(control))
			{
				lockHidden.Add(control);
				control.Visible = false;
			}
		}
	}

	private void LockShowAll()
	{
		foreach (Control item in lockHidden)
		{
			item.Visible = true;
		}
		lockHidden.Clear();
	}

	public void UpdateAiLock(bool resnap)
	{
		if (pages == null || pages.Length <= 12 || pages[12] == null || pages[12].IsDisposed)
		{
			return;
		}
		Panel panel = pages[12];
		if (AegisOn)
		{
			Form form = panel.FindForm();
			if (!panel.Visible || form == null || !form.Visible || form.WindowState == FormWindowState.Minimized)
			{
				LockHideAll(panel);
			}
			else
			{
				if (aiLock != null && !aiLock.IsDisposed && aiLock.Visible && !aiLock.Leaving && !resnap)
				{
					return;
				}
				Bitmap bitmap = new Bitmap(Math.Max(1, panel.Width), Math.Max(1, panel.Height));
				try
				{
					if (aiLock != null && !aiLock.IsDisposed)
					{
						aiLock.Visible = false;
					}
					LockShowAll();
					panel.DrawToBitmap(bitmap, new Rectangle(0, 0, panel.Width, panel.Height));
				}
				catch
				{
				}
				if (aiLock == null || aiLock.IsDisposed)
				{
					aiLock = new AegisLock();
					aiLock.GoBattery += (object param0, EventArgs param1) =>
					{
						ShowPage(13);
					};
					aiLock.Continue += (object param0, EventArgs param1) =>
					{
						AegisSet(on: false);
					};
					panel.Controls.Add(aiLock);
				}
				aiLock.Bounds = new Rectangle(0, 0, panel.Width, panel.Height);
				aiLock.SetSnap(bitmap);
				LockHideAll(panel);
				aiLock.Visible = true;
				aiLock.BringToFront();
				aiLock.AnimIn();
			}
		}
		else if (aiLock != null && !aiLock.IsDisposed && aiLock.Visible && panel.Visible)
		{
			aiLock.AnimOut(() =>
			{
				aiLock.Visible = false;
				LockShowAll();
				if (aiCore != null)
				{
					aiCore.Invalidate();
				}
			});
		}
		else
		{
			if (aiLock != null && !aiLock.IsDisposed)
			{
				aiLock.Visible = false;
			}
			LockShowAll();
		}
	}

	public bool AiF(string k)
	{
		if (k == "aiwatt")
		{
			return cfg.AiWatt;
		}
		if (k == "aihz")
		{
			return cfg.AiDisplay;
		}
		return cfg.XB(k, def: true);
	}

	private void SetAiF(string k, bool v)
	{
		if (k == "aiwatt")
		{
			cfg.AiWatt = v;
		}
		else if (k == "aihz")
		{
			cfg.AiDisplay = v;
			aiLowHz = null;
		}
		else
		{
			cfg.XS(k, v ? "1" : "0");
		}
		if (k == "aieco" && !v)
		{
			U.Bg((object param0) =>
			{
				BgGovernor.RestoreAll();
			});
		}
		if (k == "aikb" && !v && aiKbSaved > 0)
		{
			KbFx.Bright = aiKbSaved;
			aiKbSaved = -1;
			KbFx.Kick();
		}
		if (k == "aioc" && !v && aiOcOn)
		{
			AiOc(on: false);
		}
		if (k == "aifans")
		{
			aiFanMode = -1;
			ApplyFanAsync();
		}
		cfg.Save();
		if (k == "aiwatt" || k == "aigpu")
		{
			if (!v)
			{
				if (k == "aiwatt")
				{
					aiWatt = 0;
				}
				else
				{
					aiGpuW = 0;
				}
			}
			ApplyCpuNow();
		}
		UpdateAiLocks();
		AiLog(I18n.L(AiTitle(k)) + (v ? " açıldı" : " kapatıldı"));
	}

	private static string AiTitle(string k)
	{
		AiFeat[] aiFeats = AiFeats;
		foreach (AiFeat aiFeat in aiFeats)
		{
			if (aiFeat.Key == k)
			{
				return aiFeat.Title;
			}
		}
		return k;
	}

	private int AiRecommendedPreset()
	{
		if (!gameRunning)
		{
			if (U.OnAc())
			{
				return 3;
			}
			return 1;
		}
		return 2;
	}

	private void ApplyAiPreset(int p)
	{
		AiFeat[] aiFeats = AiFeats;
		foreach (AiFeat aiFeat in aiFeats)
		{
			bool flag = Array.IndexOf(PresetOff[p], aiFeat.Key) < 0;
			if (aiFeat.Key == "aiwatt")
			{
				cfg.AiWatt = flag;
			}
			else if (aiFeat.Key == "aihz")
			{
				cfg.AiDisplay = flag;
			}
			else
			{
				cfg.XS(aiFeat.Key, flag ? "1" : "0");
			}
		}
		cfg.XS("aipreset", p.ToString());
		cfg.Save();
		if (!cfg.AiOn)
		{
			SetAi(on: true);
		}
		else
		{
			ApplyCpuNow();
			UpdateAiLocks();
		}
		AiLog("Hazır ayar: " + PresetNames[p]);
		RefreshAiPage();
	}

	private Panel BuildAi()
	{
		Panel result = (aiPage = NewPage());
		aiCore = Place(result, new AiCore(), 20, 6, CW + 20, 584);
		aiCore.Feats = AiFeats;
		aiCore.IsOn = AiF;
		aiCore.Master = () => cfg.AiOn;
		aiCore.Toggle = (string k) =>
		{
			SetAiF(k, !AiF(k));
			RefreshAiPage();
		};
		aiCore.ToggleMaster = () =>
		{
			SetAi(!cfg.AiOn);
			RefreshAiPage();
		};
		int num = 594;
		_ = (CW - 30 - 130) / 4;
		aiPresetBtns = new SegBtn[1] { Place(result, new SegBtn(PresetNames[3], "Her şey AI'de", T.Purple), 30, num, 300, 52) };
		aiPresetBtns[0].Click += (object param0, EventArgs param1) =>
		{
			ApplyAiPreset(3);
		};
		FlatBtn flatBtn = Place(result, new FlatBtn("AI Raporu"), 30 + CW - 120, num + 9, 120, 34);
		flatBtn.Primary = true;
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			ShowAiReport();
		};
		RefreshAiPage();
		return result;
	}

	private void RefreshAiPage()
	{
		if (aiCore != null && !aiCore.IsDisposed)
		{
			for (int i = 0; i < aiPresetBtns.Length; i++)
			{
				aiPresetBtns[i].Selected = cfg.AiOn;
				aiPresetBtns[i].Badge = null;
				aiPresetBtns[i].Invalidate();
			}
			aiCore.Invalidate();
		}
	}

	private void AiCoreStatus(string why, string stats)
	{
		if (aiCore == null || aiCore.IsDisposed)
		{
			return;
		}
		string text = (cfg.AiOn ? why : I18n.L("AI kapalı — sistem seçtiğin planla çalışıyor."));
		if (!(text == aiCore.Status) || !(stats == aiCore.Stats))
		{
			aiCore.Status = text;
			aiCore.Stats = stats;
			if (aiCore.Visible)
			{
				aiCore.Invalidate(new Rectangle(0, aiCore.Height - U.S(50f), aiCore.Width, U.S(50f)));
			}
		}
	}

	private void AiPageVisible(bool v)
	{
		if (aiCore != null && !aiCore.IsDisposed)
		{
			aiCore.Run(v && Visible);
		}
		if (v)
		{
			RefreshAiPage();
		}
	}

	[DllImport("user32.dll")]
	private static extern bool GetLastInputInfo(ref LASTINPUT li);

	private static int IdleSeconds()
	{
		LASTINPUT li = new LASTINPUT
		{
			cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUT))
		};
		if (!GetLastInputInfo(ref li))
		{
			return 0;
		}
		return (int)((uint)(Environment.TickCount - (int)li.dwTime) / 1000u);
	}

	private void AiLog(string s)
	{
		lock (aiLog)
		{
			if (aiLog.Count <= 0 || !aiLog[aiLog.Count - 1].EndsWith(s))
			{
				aiLog.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + s);
				if (aiLog.Count > 14)
				{
					aiLog.RemoveAt(0);
				}
			}
		}
	}

	private void AiLoadApps()
	{
		aiAppLoad = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		string[] array = cfg.X("aiapps", "").Split(';');
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0 && !aiIgnore.Contains(text.Substring(0, num)) && double.TryParse(text.Substring(num + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				aiAppLoad[text.Substring(0, num)] = result;
			}
		}
	}

	private void AiSaveApps()
	{
		List<string> list = new List<string>();
		List<KeyValuePair<string, double>> list2;
		try
		{
			list2 = new List<KeyValuePair<string, double>>(aiAppLoad);
		}
		catch
		{
			return;
		}
		list2.Sort((KeyValuePair<string, double> a, KeyValuePair<string, double> b) => b.Value.CompareTo(a.Value));
		for (int num = 0; num < list2.Count && num < 40; num++)
		{
			list.Add(list2[num].Key + "=" + list2[num].Value.ToString("0.0", CultureInfo.InvariantCulture));
		}
		cfg.XS("aiapps", string.Join(";", list.ToArray()));
		cfg.Save();
	}

	private int AiV3(int ww, bool ac, int bat, string fg, bool selfFg, bool game, double load, ref string bn)
	{
		if (aiAppLoad == null)
		{
			AiLoadApps();
		}
		aiTicks++;
		int val;
		if (ac)
		{
			val = (game ? 65 : 54);
		}
		else
		{
			val = 30;
		}
		double num = ((aiEma < 0.0) ? load : aiEma);
		aiEma = num * 0.6 + load * 0.4;
		if (load - num >= 22.0 && !game)
		{
			ww = Math.Min(val, ww + 10);
			bn = "yük sıçraması";
		}
		if (AiF("ailearn") && fg != null && !selfFg && !aiIgnore.Contains(fg))
		{
			aiAppLoad[fg] = (aiAppLoad.TryGetValue(fg, out var value) ? (value * 0.92 + load * 0.08) : load);
			if (fg != aiPrevFg && value >= 20.0 && !game)
			{
				int num2 = AiWattDecide(ac, game: false, (value >= 55.0) ? 2 : 0, value, 0.0, out var _);
				if (num2 > ww)
				{
					ww = num2;
					bn = "öğrenilmiş: " + fg;
					AiLog(fg + " açıldı → öğrenilmiş yük %" + value.ToString("0") + ", hemen " + num2 + " W");
				}
			}
			aiPrevFg = fg;
		}
		if (aiTicks % 40 == 0)
		{
			AiSaveApps();
		}
		float num3 = cpuW;
		if (aiWatt > 0 && num3 >= (float)aiWatt - 1.5f && load >= 45.0 && aiCpuT > 0.0 && aiCpuT < 85.0 && ww <= aiWatt)
		{
			ww = Math.Min(val, aiWatt + 5);
			bn = "güç sınırına takıldı";
			AiLog("CPU " + aiWatt + " W sınırına dayandı (%" + load.ToString("0") + ", " + aiCpuT.ToString("0") + "°C) → " + ww + " W");
		}
		double num4 = CoreFreq.Max();
		aiFastTicks = ((!game && load >= 6.0 && load < 25.0 && num4 >= 4400.0) ? (aiFastTicks + 1) : 0);
		if (aiFastTicks >= 2)
		{
			int num5 = (ac ? 20 : 15);
			if (ww < num5)
			{
				ww = num5;
				bn = "tek çekirdek tepkisi";
			}
		}
		int num6 = IdleSeconds();
		if (AiF("aiidle") && num6 >= 120 && load < 8.0 && !game && aiBusiest < 60.0)
		{
			ww = Math.Min(ww, ac ? 10 : 8);
			bn = "derin boşta";
			if (!aiDeepIdle)
			{
				aiDeepIdle = true;
				AiLog("2 dk dokunulmadı → derin boşta (CPU " + ww + " W)");
			}
		}
		else if (aiDeepIdle)
		{
			aiDeepIdle = false;
			if (aiKbSaved > 0)
			{
				KbFx.Bright = aiKbSaved;
				aiKbSaved = -1;
				KbFx.Kick();
			}
			AiLog("Geri döndün → normal güç");
		}
		if (ac || bat > 35)
		{
			aiLowBatNoted = false;
		}
		if (AiF("aimem") && !game && (DateTime.Now - aiLastPurge).TotalMinutes >= 5.0)
		{
			Native.MEMSTAT m = new Native.MEMSTAT
			{
				dwLength = (uint)Marshal.SizeOf(typeof(Native.MEMSTAT))
			};
			if (Native.GlobalMemoryStatusEx(ref m) && m.dwMemoryLoad >= 88)
			{
				aiLastPurge = DateTime.Now;
				U.Bg((object param0) =>
				{
					MemClean.Purge();
				});
				AiLog("Bellek %" + m.dwMemoryLoad + " doldu → bekleme belleği boşaltıldı");
			}
		}
		float num7 = ((aiCpuT > 0.0) ? ((float)aiCpuT) : (-1f));
		aiPreFan = false;
		if (num7 > 0f && aiTPrev > 0f)
		{
			float num8 = (num7 - aiTPrev) / 3f;
			if (num7 >= 85f && num8 >= 1.5f)
			{
				aiPreFan = true;
				AiLog("Sıcaklık hızla artıyor (" + num7.ToString("0") + "°C, +" + num8.ToString("0.0") + "°C/sn) → fanlar erken");
			}
		}
		aiTPrev = num7;
		if (num3 > 0f)
		{
			aiWSum += num3;
			aiWN++;
		}
		string key;
		if (ww <= 12)
		{
			key = "çok düşük (≤12 W)";
		}
		else if (ww <= 20)
		{
			key = "düşük (13-20 W)";
		}
		else
		{
			key = ((ww <= 35) ? "orta (21-35 W)" : "yüksek (>35 W)");
		}
		aiTierTime.TryGetValue(key, out var value2);
		aiTierTime[key] = value2 + 1;
		return Math.Max(ac ? 8 : 6, Math.Min(val, ww));
	}

	private void ShowAiReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!cfg.AiOn)
		{
			stringBuilder.AppendLine("Akıllı Mod kapalı. Açınca bu rapor dolmaya başlar.\n");
		}
		TimeSpan timeSpan = DateTime.Now - aiStart;
		stringBuilder.AppendLine("Şu an: CPU " + ((aiWatt > 0) ? (aiWatt + " W") : "plan") + " · GPU " + ((aiGpuW > 0) ? (aiGpuW + " W") : "plan") + (aiDeepIdle ? " · derin boşta" : "") + ((BgGovernor.Count > 0) ? (" · " + BgGovernor.Count + " uygulama verimli modda") : ""));
		if (aiWN > 0)
		{
			stringBuilder.AppendLine("Ortalama CPU gücü: " + (aiWSum / (double)aiWN).ToString("0.0") + " W (" + (int)timeSpan.TotalMinutes + " dk boyunca)");
		}
		int num = 0;
		foreach (int value in aiTierTime.Values)
		{
			num += value;
		}
		if (num > 0)
		{
			stringBuilder.Append("Zamanın dağılımı: ");
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, int> item in aiTierTime)
			{
				list.Add(item.Key + " %" + (100.0 * (double)item.Value / (double)num).ToString("0"));
			}
			stringBuilder.AppendLine(string.Join(", ", list.ToArray()));
		}
		if (aiAppLoad != null && aiAppLoad.Count > 0)
		{
			List<KeyValuePair<string, double>> list2;
			try
			{
				list2 = new List<KeyValuePair<string, double>>(aiAppLoad);
			}
			catch
			{
				list2 = new List<KeyValuePair<string, double>>();
			}
			list2.Sort((KeyValuePair<string, double> a, KeyValuePair<string, double> b) => b.Value.CompareTo(a.Value));
			List<string> list3 = new List<string>();
			for (int num2 = 0; num2 < list2.Count && num2 < 5; num2++)
			{
				list3.Add(list2[num2].Key + " %" + list2[num2].Value.ToString("0"));
			}
			stringBuilder.AppendLine("Öğrenilen uygulamalar (tipik yük): " + string.Join(", ", list3.ToArray()));
		}
		stringBuilder.AppendLine();
		lock (aiLog)
		{
			if (aiLog.Count == 0)
			{
				stringBuilder.AppendLine("Henüz kayda değer bir karar yok.");
			}
			else
			{
				stringBuilder.AppendLine("Son kararlar:");
				int num3 = aiLog.Count - 1;
				while (num3 >= 0 && num3 >= aiLog.Count - 8)
				{
					stringBuilder.AppendLine("• " + aiLog[num3]);
					num3--;
				}
			}
		}
		Dictionary<string, int> taught = learned;
		if (taught == null || taught.Count == 0)
		{
			GhostBox.Show(this, stringBuilder.ToString().TrimEnd(new char[0]), "AI Raporu", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		stringBuilder.AppendLine().AppendLine("Senin öğrettiklerin:");
		foreach (KeyValuePair<string, int> item2 in taught)
		{
			stringBuilder.AppendLine("• " + item2.Key + " → " + PowerCtl.Modes[Math.Min(2, item2.Value)].Name);
		}
		if (!GhostBox.Ask(this, "AI Raporu", stringBuilder.ToString().TrimEnd(new char[0]), "Tamam", "Öğrettiklerimi unut", MessageBoxIcon.Asterisk) && GhostBox.Ask(this, "AI Raporu", "Uygulamalara öğrettiğin modların hepsi silinsin mi?", "Sil", "Vazgeç", MessageBoxIcon.Question))
		{
			learned = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			SaveLearned();
			info.Set("AI, öğrettiğin modları unuttu", T.Purple);
		}
	}

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentThread();

	[DllImport("kernel32.dll")]
	private static extern UIntPtr SetThreadAffinityMask(IntPtr h, UIntPtr mask);

	public void BenchSelfTest()
	{
		string path = Path.Combine(U.AppDir, "bench.flag");
		if (File.Exists(path))
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			int prev = curMode;
			bool ai = cfg.AiOn;
			if (ai)
			{
				cfg.AiOn = false;
			}
			SetMode(3, save: false);
			Thread thread = new Thread(() =>
			{
				RunBench(prev, ai);
			});
			thread.IsBackground = true;
			thread.Name = "Bench";
			Thread thread2 = thread;
			thread2.Start();
		}
	}

	public static string WinCap()
	{
		try
		{
			using PerformanceCounter performanceCounter = new PerformanceCounter("Processor Information", "Processor Frequency", "_Total");
			using PerformanceCounter performanceCounter2 = new PerformanceCounter("Processor Information", "Performance Limit Flags", "_Total");
			performanceCounter.NextValue();
			performanceCounter2.NextValue();
			Thread.Sleep(500);
			float num = performanceCounter.NextValue();
			float num2 = performanceCounter2.NextValue();
			return "Windows tavan frekansı " + num.ToString("0") + " MHz · sınır bayrağı " + num2.ToString("0") + ((num2 != 0f && (double)num < CoreFreq.BaseMhz - 100.0) ? " → PLATFORM (BIOS/EC) TAVANI AKTİF" : "");
		}
		catch (Exception ex)
		{
			return "tavan okunamadı (" + ex.Message + ")";
		}
	}

	public static bool PlatformCapped()
	{
		try
		{
			using PerformanceCounter performanceCounter = new PerformanceCounter("Processor Information", "Processor Frequency", "_Total");
			using PerformanceCounter performanceCounter2 = new PerformanceCounter("Processor Information", "Performance Limit Flags", "_Total");
			performanceCounter.NextValue();
			performanceCounter2.NextValue();
			Thread.Sleep(500);
			return performanceCounter2.NextValue() != 0f && (double)performanceCounter.NextValue() < CoreFreq.BaseMhz - 100.0;
		}
		catch
		{
			return false;
		}
	}

	private static void BenchWorker(int cpu, int slot)
	{
		if (cpu >= 0)
		{
			SetThreadAffinityMask(GetCurrentThread(), (UIntPtr)(ulong)(1L << cpu));
		}
		ulong num = 88172645463325252uL;
		double num2 = 1.0001;
		long num3 = 0L;
		while (!benchStop)
		{
			for (int i = 0; i < 20000; i++)
			{
				num ^= num << 13;
				num ^= num >> 7;
				num ^= num << 17;
				num2 = num2 * 1.0000001 + (double)(num & 0xFF) * 1E-09;
			}
			num3++;
			if ((num3 & 0x3F) == 0)
			{
				Interlocked.Exchange(ref benchIter[slot], num3);
			}
		}
		Interlocked.Exchange(ref benchIter[slot], num3);
		if (num2 == 0.0)
		{
			Console.Write("");
		}
	}

	private void RunBench(int prev, bool ai)
	{
		StringBuilder sb = new StringBuilder();
		Func<string, PerformanceCounter> func = (string inst) =>
		{
			PerformanceCounter performanceCounter2 = new PerformanceCounter("Processor Information", "% Processor Performance", inst);
			performanceCounter2.NextValue();
			return performanceCounter2;
		};
		int lp = Environment.ProcessorCount;
		PerformanceCounter[] pc = new PerformanceCounter[lp];
		for (int num = 0; num < lp; num++)
		{
			pc[num] = func("0," + num);
		}
		double bm = CoreFreq.BaseMhz;
		Action<string> L = (string s2) =>
		{
			lock (sb)
			{
				sb.AppendLine(s2);
			}
		};
		Action save = () =>
		{
			try
			{
				File.WriteAllText(Path.Combine(U.AppDir, "bench.txt"), sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		};
		Thread.Sleep(6000);
		L("İŞLEMCİ TESTİ · " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " · Maksimum modu · SMU " + MaxStapm + "/" + MaxFast + "/" + MaxSlow + " W · " + MaxTctl + "°C · CO " + (coOn ? cfg.XI("maxco", 0).ToString() : "yok"));
		L("Başlangıç: " + WinCap());
		Func<string, int, int> func2 = (string tag, int secs) =>
		{
			L("");
			L("TEK ÇEKİRDEK (" + tag + ") · her fiziksel çekirdek " + secs + " sn");
			double num3 = 0.0;
			int num4 = 0;
			double num5 = 0.0;
			for (int i = 0; i < lp; i += 2)
			{
				benchStop = false;
				benchIter = new long[1];
				int cc = i;
				Thread thread = new Thread(() =>
				{
					BenchWorker(cc, 0);
				})
				{
					IsBackground = true,
					Priority = ThreadPriority.AboveNormal
				};
				thread.Start();
				Thread.Sleep(800);
				pc[i].NextValue();
				long num6 = Interlocked.Read(ref benchIter[0]);
				Stopwatch stopwatch = Stopwatch.StartNew();
				double num7 = 0.0;
				double num8 = 0.0;
				int num9 = 0;
				while (stopwatch.ElapsedMilliseconds < secs * 1000)
				{
					Thread.Sleep(500);
					double num10 = bm * (double)pc[i].NextValue() / 100.0;
					num7 = Math.Max(num7, num10);
					num8 += num10;
					num9++;
				}
				benchStop = true;
				thread.Join();
				double num11 = (double)(benchIter[0] - num6) / stopwatch.Elapsed.TotalSeconds;
				L($"  çekirdek {i / 2}: en yüksek {num7:0} MHz · ortalama {num8 / (double)Math.Max(1, num9):0} MHz · puan {num11:0}");
				if (num7 > num3)
				{
					num3 = num7;
					num4 = i;
				}
				num5 = Math.Max(num5, num11);
				Thread.Sleep(700);
			}
			L($"  → en hızlı çekirdek {num4 / 2}: {num3:0} MHz · en iyi tek çekirdek puanı {num5:0} · {cpuT:0}°C");
			save();
			return num4;
		};
		Action<string, int> action = (string tag, int secs) =>
		{
			L("");
			L("ÇOK ÇEKİRDEK (" + tag + ") · " + lp + " iş parçacığı · " + secs + " sn");
			benchStop = false;
			benchIter = new long[lp];
			List<Thread> list = new List<Thread>();
			for (int i = 0; i < lp; i++)
			{
				int c = i;
				Thread thread = new Thread(() =>
				{
					BenchWorker(c, c);
				})
				{
					IsBackground = true
				};
				list.Add(thread);
				thread.Start();
			}
			Thread.Sleep(1000);
			long num3 = 0L;
			long[] array2 = benchIter;
			foreach (long num5 in array2)
			{
				num3 += num5;
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 1000000000.0;
			int num10 = 0;
			while (stopwatch.ElapsedMilliseconds < secs * 1000)
			{
				Thread.Sleep(1000);
				double num11 = 0.0;
				for (int num12 = 0; num12 < lp; num12++)
				{
					num11 += bm * (double)pc[num12].NextValue() / 100.0;
				}
				num11 /= (double)lp;
				num6 += num11;
				num9 = Math.Min(num9, num11);
				num10++;
				num7 = Math.Max(num7, cpuT);
				num8 = Math.Max(num8, cpuW);
				if (num10 % 5 == 0)
				{
					L($"  {num10,2} sn: {num11:0} MHz · {cpuT:0}°C · {cpuW:0.0} W · SMU {cpuLimS:0}/{cpuLimF:0} W");
				}
			}
			long num13 = 0L;
			long[] array3 = benchIter;
			foreach (long num15 in array3)
			{
				num13 += num15;
			}
			double num16 = (double)(num13 - num3) / stopwatch.Elapsed.TotalSeconds;
			benchStop = true;
			foreach (Thread item in list)
			{
				item.Join();
			}
			L($"  → ortalama {num6 / (double)Math.Max(1, num10):0} MHz (en düşük {num9:0}) · en sıcak {num7:0}°C · en yüksek {num8:0.0} W · çok çekirdek puanı {num16:0}");
			save();
		};
		try
		{
			func2("Maksimum · 100°C", 4);
			Thread.Sleep(3000);
			action("Maksimum · 100°C", 30);
		}
		catch (Exception ex)
		{
			L("HATA: " + ex.Message);
		}
		finally
		{
			benchStop = true;
			MaxDefaults();
			L("");
			L("Bitiş: " + WinCap());
			save();
			try
			{
				Invoke((Action)(() =>
				{
					cfg.AiOn = ai;
					SetMode(prev, save: false);
				}));
			}
			catch
			{
			}
			L("Bitti · önceki moda dönüldü.");
			save();
			PerformanceCounter[] array = pc;
			foreach (PerformanceCounter performanceCounter in array)
			{
				try
				{
					performanceCounter.Dispose();
				}
				catch
				{
				}
			}
		}
	}

	public void CapDiagSelfTest()
	{
		string path = Path.Combine(U.AppDir, "capdiag.flag");
		if (File.Exists(path))
		{
			try
			{
				diagFull = File.ReadAllText(path).Trim() == "tam";
			}
			catch
			{
			}
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			int prev = curMode;
			bool ai = cfg.AiOn;
			if (ai)
			{
				cfg.AiOn = false;
			}
			CoTestRunning = true;
			SetMode(3, save: false);
			Thread thread = new Thread(() =>
			{
				RunCapDiag(prev, ai);
			});
			thread.IsBackground = true;
			thread.Name = "CapDiag";
			thread.Start();
		}
	}

	private void RunCapDiag(int prev, bool ai)
	{
		string outF = Path.Combine(U.AppDir, "capdiag.txt");
		StringBuilder sb = new StringBuilder();
		Action<string> L = (string s2) =>
		{
			sb.AppendLine(s2);
			try
			{
				File.WriteAllText(outF, sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		};
		PerformanceCounter fq = null;
		PerformanceCounter fl = null;
		PerformanceCounter pp = null;
		try
		{
			fq = new PerformanceCounter("Processor Information", "Processor Frequency", "_Total");
			fl = new PerformanceCounter("Processor Information", "Performance Limit Flags", "_Total");
			pp = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
			fq.NextValue();
			fl.NextValue();
			pp.NextValue();
		}
		catch (Exception ex)
		{
			L("sayac hatasi: " + ex.Message);
		}
		Func<string> Cap = () =>
		{
			try
			{
				return $"Windows frekans {fq.NextValue():0} MHz · bayrak {fl.NextValue():0} · perf %{pp.NextValue():0}";
			}
			catch
			{
				return "sayac yok";
			}
		};
		Func<string> Pm = () =>
		{
			float[] array7 = RyzenSmu.PmTable(out var _);
			return (array7 == null) ? "PM tablosu okunamadi" : $"STAPM {array7[0]:0.0}/{array7[1]:0.0} · fast {array7[2]:0.0}/{array7[3]:0.0} · slow {array7[4]:0.0}/{array7[5]:0.0} · apu-slow {array7[6]:0.0}/{array7[7]:0.0} · TDC {array7[8]:0.0}/{array7[9]:0.0} · TDC-SoC {array7[10]:0.0}/{array7[11]:0.0} · EDC {array7[12]:0.0}/{array7[13]:0.0} · EDC-SoC {array7[14]:0.0}/{array7[15]:0.0} · THM {array7[16]:0.0}/{array7[17]:0.0} · STT-apu {array7[18]:0.0}/{array7[19]:0.0} · STT-dgpu {array7[20]:0.0}/{array7[21]:0.0}";
		};
		Func<string> func = () =>
		{
			if (!HpBios.Available)
			{
				return "HP BIOS yok";
			}
			bool gpuPower = HpBios.GetGpuPower(out var ctgp, out var ppab, out var dstate, out var slow);
			HpBios.Call(131080u, 40u, null, 128, out var outData);
			return "HP 0x21 GPU: " + (gpuPower ? ("ctgp=" + ctgp + " ppab=" + ppab + " dstate=" + dstate + " slow=" + slow) : "okunamadi") + " · 0x28: " + ((outData != null) ? BitConverter.ToString(outData, 0, Math.Min(16, outData.Length)) : "-");
		};
		Action<string, int> action = (string label, int waitMs) =>
		{
			Thread.Sleep(waitMs);
			string text2 = Cap();
			Thread.Sleep(1000);
			string text3 = Cap();
			L($"{DateTime.Now:HH:mm:ss}  [{label}]  {text2}  |  {text3}");
			L("          " + Pm() + $" · CPU {cpuT:0}°C {cpuW:0.0} W");
		};
		try
		{
			RyzenSmu.PmTable(out var version);
			L("FREKANS TAVANI TESHISI · " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " · SMU surum " + RyzenSmu.SmuVersion().ToString("X") + " · PM tablo 0x" + version.ToString("X") + " · adaptor " + U.OnAc());
			L(func());
			float[] array = RyzenSmu.PmTable(out version);
			if (array != null)
			{
				StringBuilder stringBuilder = new StringBuilder("PM[0..79]: ");
				for (int num = 0; num < 80; num++)
				{
					stringBuilder.Append(num + "=" + array[num].ToString("0.##") + " ");
				}
				L(stringBuilder.ToString());
			}
			action("Maksimum, baslangic", 6000);
			string text = U.Smi();
			if (text != null && diagFull)
			{
				lock (applyLock)
				{
					U.Run(text, "-rgc");
					gpuClockState = 0;
				}
				action("GPU kilidi kaldirildi (-rgc)", 6000);
				lock (applyLock)
				{
					SetGpuClock(-1);
				}
				action("GPU kilidi geri", 5000);
			}
			if (HpBios.Available && diagFull)
			{
				lock (applyLock)
				{
					HpBios.SetGpuPower(ctgp: false, ppab: false);
				}
				action("HP GPU gucu temel (ctgp 0, ppab 0)", 6000);
				L("          " + func());
				lock (applyLock)
				{
					HpBios.SetGpuPower(ctgp: true, ppab: true);
				}
				action("HP GPU gucu geri (ctgp 1, ppab 1)", 5000);
				lock (applyLock)
				{
					HpBios.SetThermal(0);
				}
				action("HP termal mod 0x00 (varsayilan)", 7000);
				lock (applyLock)
				{
					HpBios.SetThermal(1);
					Thread.Sleep(300);
					RyzenSmu.SetLimits(MaxStapm, MaxFast, MaxSlow, MaxTctl);
				}
				action("HP termal mod 0x01 geri", 5000);
				lock (applyLock)
				{
					HpBios.SetCpuPower(0, 0, HpBios.ProfileConcurrent());
				}
				action("HP CPU gucu BIOS varsayilani (0x29 0/0)", 6000);
				lock (applyLock)
				{
					HpBios.SetCpuPower(54, 65, 45);
				}
				action("HP CPU gucu geri (54/65/45)", 5000);
			}
			diagStop = false;
			Thread[] array2 = new Thread[Environment.ProcessorCount];
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				array2[num2] = new Thread(() =>
				{
					ulong num9 = 7uL;
					while (!diagStop)
					{
						for (int i = 0; i < 1000; i++)
						{
							num9 ^= num9 << 13;
							num9 ^= num9 >> 7;
							num9 ^= num9 << 17;
						}
					}
					if (num9 == 0)
					{
						Console.Write("");
					}
				})
				{
					IsBackground = true
				};
				array2[num2].Start();
			}
			try
			{
				action("tum cekirdek yuk 8 sn", 7000);
			}
			finally
			{
				diagStop = true;
				Thread[] array3 = array2;
				foreach (Thread thread in array3)
				{
					thread.Join(3000);
				}
			}
			action("yuk bitti", 4000);
			int[][] array4 = new int[3][]
			{
				new int[3] { 80, 100, 80 },
				new int[3] { 90, 110, 90 },
				new int[3] { 100, 120, 100 }
			};
			foreach (int[] array5 in (HpModel.Tested ? array4 : new int[0][]))
			{
				int num5;
				lock (applyLock)
				{
					MaxStapm = array5[0];
					MaxFast = array5[1];
					MaxSlow = array5[2];
					num5 = RyzenSmu.SetLimits(array5[0], array5[1], array5[2], MaxTctl);
				}
				Thread.Sleep(1500);
				L($"SMU istek {array5[0]}/{array5[1]}/{array5[2]} W · {MaxTctl}°C → yanit {num5}");
				action("SMU " + array5[0] + "/" + array5[1] + "/" + array5[2], 3000);
			}
			lock (applyLock)
			{
				MaxDefaults();
				RyzenSmu.SetLimits(MaxStapm, MaxFast, MaxSlow, MaxTctl);
			}
			if (HwInfo.SmuVerified)
			{
				int num6 = RyzenSmu.SetCoAll(-5);
				int num7 = RyzenSmu.SetCoAll(0);
				L("CO MP1 0x4C: -5 → yanit " + num6 + " (0x" + num6.ToString("X") + "), 0 → yanit " + num7 + "  (1 = kabul, 0xFF = basarisiz, 0xFE = bilinmeyen komut, 0xFD = on kosul)");
			}
			action("son", 2000);
		}
		catch (Exception ex2)
		{
			L("HATA: " + ex2);
		}
		finally
		{
			CoTestRunning = false;
			try
			{
				Invoke((Action)(() =>
				{
					cfg.AiOn = ai;
					SetMode(prev, save: false);
				}));
			}
			catch
			{
			}
			L("Bitti · onceki moda donuldu");
			PerformanceCounter[] array6 = new PerformanceCounter[3] { fq, fl, pp };
			foreach (PerformanceCounter performanceCounter in array6)
			{
				try
				{
					performanceCounter?.Dispose();
				}
				catch
				{
				}
			}
		}
	}

	public void CoSelfTest()
	{
		string path = Path.Combine(U.AppDir, "cotest.flag");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
		if (!RyzenSmu.Ready)
		{
			File.WriteAllText(Path.Combine(U.AppDir, "cotest.txt"), "SMU hazır değil: " + RyzenSmu.Err);
			return;
		}
		int prev = curMode;
		bool ai = cfg.AiOn;
		if (ai)
		{
			cfg.AiOn = false;
		}
		CoTestRunning = true;
		SetMode(3, save: false);
		Thread thread = new Thread(() =>
		{
			RunCoTest(prev, ai);
		});
		thread.IsBackground = true;
		thread.Name = "CoTest";
		thread.Start();
	}

	private static ulong CoWork()
	{
		ulong num = 1469598103934665603uL;
		double num2 = 1.0;
		for (int i = 0; i < 300000; i++)
		{
			num = (num ^ (ulong)i) * 1099511628211L;
			num2 = Math.Sqrt(num2 * 1.0000001 + (double)i) * 0.5 + 1.0;
		}
		return num ^ (ulong)BitConverter.DoubleToInt64Bits(num2);
	}

	private static byte[] MakeCoData()
	{
		byte[] array = new byte[1048576];
		ulong num = 88172645463325252uL;
		for (int i = 0; i < array.Length; i++)
		{
			num ^= num << 13;
			num ^= num >> 7;
			num ^= num << 17;
			array[i] = (byte)num;
		}
		return array;
	}

	private static string CoHash(SHA256 s)
	{
		return Convert.ToBase64String(s.ComputeHash(coData));
	}

	private static void CoWorker(int cpu, ulong refv, string refh, int[] err, long[] iters, int slot)
	{
		if (cpu >= 0)
		{
			SetThreadAffinityMask(GetCurrentThread(), (UIntPtr)(ulong)(1L << cpu));
		}
		using SHA256 s = SHA256.Create();
		while (!coStop)
		{
			if (CoWork() != refv)
			{
				Interlocked.Increment(ref err[0]);
			}
			if (CoHash(s) != refh)
			{
				Interlocked.Increment(ref err[0]);
			}
			Interlocked.Increment(ref iters[slot]);
		}
	}

	private static int WheaSince(DateTime t, out string what)
	{
		what = "";
		int num = 0;
		try
		{
			using EventLog eventLog = new EventLog("System");
			EventLogEntryCollection entries = eventLog.Entries;
			int num2 = entries.Count - 1;
			while (num2 >= 0)
			{
				EventLogEntry eventLogEntry = entries[num2];
				if (!(eventLogEntry.TimeGenerated < t))
				{
					long num3 = eventLogEntry.InstanceId & 0xFFFF;
					if (eventLogEntry.Source.IndexOf("WHEA", StringComparison.OrdinalIgnoreCase) >= 0 && (num3 == 18 || num3 == 19 || num3 == 47))
					{
						num++;
						object obj = what;
						what = string.Concat(obj, " ", num3, "@", eventLogEntry.TimeGenerated.ToString("HH:mm:ss"));
					}
					num2--;
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			what = " (günlük okunamadı: " + ex.Message + ")";
		}
		return num;
	}

	private void RunCoTest(int prev, bool ai)
	{
		string outF = Path.Combine(U.AppDir, "cotest.txt");
		string path = Path.Combine(U.AppDir, "cotest_son.txt");
		StringBuilder sb = new StringBuilder();
		Action<string> action = (string value) =>
		{
			sb.AppendLine(value);
			try
			{
				File.WriteAllText(outF, sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		};
		int processorCount = Environment.ProcessorCount;
		PerformanceCounter[] array = new PerformanceCounter[processorCount];
		for (int num = 0; num < processorCount; num++)
		{
			array[num] = new PerformanceCounter("Processor Information", "% Processor Performance", "0," + num);
			array[num].NextValue();
		}
		double num2 = CoreFreq.BaseMhz;
		ulong refv = CoWork();
		string refh;
		using (SHA256 s = SHA256.Create())
		{
			refh = CoHash(s);
		}
		int num3 = 0;
		bool flag = false;
		Thread.Sleep(5000);
		action("UNDERVOLT (Curve Optimizer) AYARI · " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " · Maksimum · SMU " + MaxStapm + "/" + MaxFast + "/" + MaxSlow + " W · " + MaxTctl + "°C");
		action(WinCap());
		try
		{
			int num4 = RyzenSmu.SetCoAll(0);
			action("SMU CO komutu (MP1 0x4C, 0) yanıtı: " + num4 + num4 switch
			{
				254 => (object)" (0xFE: bilinmeyen komut)", 
				255 => " (0xFF: firmware reddetti — bu BIOS Curve Optimizer'a izin vermiyor)", 
				1 => " (kabul)", 
				_ => "", 
			});
			if (num4 != 1)
			{
				action("Test yapılmadı: CO uygulanamıyor. maxco değişmedi.");
				return;
			}
			if (PlatformCapped())
			{
				action("Test yapılmadı: platform frekans tavanı aktif. Düşük frekansta geçen undervolt yüksek frekansta kararlı olmayabilir. maxco değişmedi.");
				return;
			}
			int bestCpu = 0;
			double num5 = 0.0;
			for (int num6 = 0; num6 < processorCount; num6 += 2)
			{
				coStop = false;
				int[] e0 = new int[1];
				long[] it0 = new long[1];
				int cc = num6;
				Thread thread = new Thread(() =>
				{
					CoWorker(cc, refv, refh, e0, it0, 0);
				});
				thread.IsBackground = true;
				thread.Priority = ThreadPriority.AboveNormal;
				Thread thread2 = thread;
				thread2.Start();
				Thread.Sleep(800);
				array[num6].NextValue();
				double num7 = 0.0;
				for (int num8 = 0; num8 < 6; num8++)
				{
					Thread.Sleep(500);
					num7 = Math.Max(num7, num2 * (double)array[num6].NextValue() / 100.0);
				}
				coStop = true;
				thread2.Join();
				if (num7 > num5)
				{
					num5 = num7;
					bestCpu = num6;
				}
			}
			action($"En hızlı çekirdek: {bestCpu / 2} (mantıksal {bestCpu}) · {num5:0} MHz");
			flag = true;
			int[] array2 = new int[6] { -5, -10, -15, -20, -25, -30 };
			foreach (int num10 in array2)
			{
				if (num10 < -30)
				{
					break;
				}
				action("");
				action(DateTime.Now.ToString("HH:mm:ss") + " ADIM CO " + num10 + " başlıyor (60 sn tüm çekirdek + 30 sn tek çekirdek)");
				try
				{
					File.WriteAllText(path, "denenen CO " + num10 + " · " + DateTime.Now.ToString("dd.MM HH:mm:ss") + " · son sağlam " + num3);
				}
				catch
				{
				}
				DateTime now = DateTime.Now;
				int num11 = RyzenSmu.SetCoAll(num10);
				if (num11 != 1)
				{
					action("  SMU CO " + num10 + " kabul etmedi (" + num11 + "), durdu.");
					break;
				}
				Thread.Sleep(1500);
				int[] err = new int[1];
				coStop = false;
				long[] iters = new long[processorCount];
				List<Thread> list = new List<Thread>();
				for (int num12 = 0; num12 < processorCount; num12++)
				{
					int c = num12;
					Thread thread3 = new Thread(() =>
					{
						CoWorker(-1, refv, refh, err, iters, c);
					});
					thread3.IsBackground = true;
					Thread thread4 = thread3;
					list.Add(thread4);
					thread4.Start();
				}
				double num13 = 0.0;
				int num14 = 0;
				float num15 = 0f;
				float num16 = 0f;
				try
				{
					for (int num17 = 0; num17 < 60; num17++)
					{
						Thread.Sleep(1000);
						if (num17 >= 5)
						{
							double num18 = 0.0;
							for (int num19 = 0; num19 < processorCount; num19++)
							{
								num18 += num2 * (double)array[num19].NextValue() / 100.0;
							}
							num13 += num18 / (double)processorCount;
							num14++;
							num15 = Math.Max(num15, cpuT);
							num16 = Math.Max(num16, cpuW);
						}
					}
				}
				finally
				{
					coStop = true;
					foreach (Thread item in list)
					{
						item.Join();
					}
				}
				long num20 = 0L;
				long[] array3 = iters;
				foreach (long num22 in array3)
				{
					num20 += num22;
				}
				action($"  tüm çekirdek: ortalama {num13 / (double)Math.Max(1, num14):0} MHz · en sıcak {num15:0}°C · en yüksek {num16:0.0} W · {num20} doğrulama · HATA {err[0]}");
				if (err[0] == 0)
				{
					coStop = false;
					long[] it1 = new long[1];
					Thread thread5 = new Thread(() =>
					{
						CoWorker(bestCpu, refv, refh, err, it1, 0);
					});
					thread5.IsBackground = true;
					thread5.Priority = ThreadPriority.AboveNormal;
					Thread thread6 = thread5;
					thread6.Start();
					Thread.Sleep(800);
					array[bestCpu].NextValue();
					double num23 = 0.0;
					try
					{
						for (int num24 = 0; num24 < 29; num24++)
						{
							Thread.Sleep(1000);
							num23 = Math.Max(num23, num2 * (double)array[bestCpu].NextValue() / 100.0);
						}
					}
					finally
					{
						coStop = true;
						thread6.Join();
					}
					action($"  tek çekirdek {bestCpu / 2}: en yüksek {num23:0} MHz · {it1[0]} doğrulama · HATA {err[0]}");
				}
				int num25 = WheaSince(now, out var what);
				action("  WHEA (18/19/47): " + num25 + what);
				if (err[0] > 0 || num25 > 0)
				{
					action("  KARARSIZ: CO " + num10 + " hata verdi, daha derine inilmiyor.");
					break;
				}
				num3 = num10;
				Thread.Sleep(8000);
			}
		}
		catch (Exception ex)
		{
			action("HATA: " + ex.Message);
		}
		finally
		{
			coStop = true;
			int num26 = cfg.XI("maxco", 0);
			if (flag)
			{
				num26 = ((num3 != 0) ? Math.Min(0, num3 + 5) : 0);
				cfg.AiOn = ai;
				cfg.XS("maxco", num26.ToString());
				try
				{
					cfg.Save();
				}
				catch
				{
				}
				action("");
				action("Son sağlam adım: CO " + num3 + " → Maksimum için kaydedilen (güvenlik payıyla): CO " + num26);
			}
			try
			{
				RyzenSmu.SetCoAll(0);
			}
			catch
			{
			}
			coOn = false;
			CoTestRunning = false;
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			try
			{
				Invoke((Action)(() =>
				{
					cfg.AiOn = ai;
					SetMode(prev, save: false);
				}));
			}
			catch
			{
			}
			action("Bitti · önceki moda dönüldü. Undervolt yalnızca Maksimum'da uygulanır, çıkınca 0.");
			PerformanceCounter[] array4 = array;
			foreach (PerformanceCounter performanceCounter in array4)
			{
				try
				{
					performanceCounter.Dispose();
				}
				catch
				{
				}
			}
		}
	}

	public void DemoTour()
	{
		AegisDry = true;
		TopMost = true;
		int theme0 = T.Theme;
		List<KeyValuePair<int, Action>> s = new List<KeyValuePair<int, Action>>();
		Action<int, Action> action = (int ms, Action a) =>
		{
			s.Add(new KeyValuePair<int, Action>(ms, a));
		};
		int num = 2500;
		action(num, () =>
		{
			ShowPageSmooth(12);
		});
		num += 5500;
		action(num, () =>
		{
			ShowPageSmooth(13);
		});
		num += 2500;
		action(num, () =>
		{
			AegisSet(on: true);
		});
		num += 3000;
		action(num, () =>
		{
			ShowPageSmooth(12);
		});
		num += 3500;
		action(num, () =>
		{
			AegisSet(on: false);
		});
		num += 3000;
		action(num, () =>
		{
			ShowPageSmooth(1);
		});
		num += 2500;
		action(num, () =>
		{
			ShowPageSmooth(3);
		});
		num += 2500;
		action(num, () =>
		{
			ShowPageSmooth(11);
		});
		num += 2000;
		action(num, () =>
		{
			SwitchTheme(Math.Max(0, T.IndexOf("Neon Mavi")));
		});
		num += 2500;
		action(num, () =>
		{
			SwitchTheme(Math.Max(0, T.IndexOf("Lav")));
		});
		num += 2500;
		action(num, () =>
		{
			SwitchTheme(Math.Max(0, T.IndexOf("Pembe")));
		});
		num += 2500;
		action(num, () =>
		{
			SwitchTheme(theme0);
		});
		num += 2000;
		action(num, () =>
		{
			ShowPageSmooth(0);
		});
		num += 1500;
		action(num, () =>
		{
			ToggleFullscreen();
		});
		num += 4000;
		action(num, () =>
		{
			ToggleFullscreen();
		});
		num += 2000;
		action(num, () =>
		{
			OpenOverlay();
		});
		num += 4500;
		action(num, () =>
		{
			CloseOverlay(anim: true);
		});
		num += 1200;
		action(num, () =>
		{
			ShowPageSmooth(6);
		});
		num += 1200;
		action(num, () =>
		{
			if (scanView != null)
			{
				scanView.Line = "C:\\Games";
				scanView.Found = 10;
				scanView.Visible = true;
				scanView.BringToFront();
				scanView.Start();
			}
		});
		num += 3500;
		action(num, () =>
		{
			if (scanView != null)
			{
				scanView.Stop();
				scanView.Visible = false;
			}
		});
		num += 600;
		action(num, () =>
		{
			ShowPageSmooth(0);
		});
		num += 2500;
		action(num, () =>
		{
			TopMost = false;
			ExitApp();
		});
		int idx = 0;
		Stopwatch sw = Stopwatch.StartNew();
		System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer
		{
			Interval = 50
		};
		tm.Tick += (object param0, EventArgs param1) =>
		{
			for (; idx < s.Count && sw.ElapsedMilliseconds >= s[idx].Key; idx++)
			{
				try
				{
					s[idx].Value();
				}
				catch
				{
				}
			}
			if (idx >= s.Count)
			{
				tm.Stop();
				tm.Dispose();
			}
		};
		tm.Start();
	}

	public void DemoTour2()
	{
		AegisDry = true;
		TopMost = true;
		string lang0 = I18n.Lang;
		List<KeyValuePair<int, Action>> s = new List<KeyValuePair<int, Action>>();
		Action<int, Action> action = (int ms, Action a) =>
		{
			s.Add(new KeyValuePair<int, Action>(ms, a));
		};
		int num = 1500;
		string[] array = new string[5] { "en", "de", "ja", "ar", "es" };
		foreach (string text in array)
		{
			string c = text;
			action(num, () =>
			{
				SetLanguage(c);
			});
			num += 2400;
		}
		action(num, () =>
		{
			SetLanguage((lang0 == "tr") ? "tr" : lang0);
		});
		num += 2400;
		action(num, () =>
		{
			ShowPageSmooth(6);
		});
		num += 1200;
		action(num, () =>
		{
			if (scanView != null)
			{
				Control control = scanView.Parent;
				((control != null) ? (control.Parent as ScrollableControl) : null)?.ScrollControlIntoView(control);
			}
		});
		num += 900;
		action(num, () =>
		{
			if (scanView != null)
			{
				scanView.Line = "C:\\Games\\RimWorld";
				scanView.Found = 10;
				scanView.Visible = true;
				scanView.BringToFront();
				scanView.Start();
			}
		});
		num += 4500;
		action(num, () =>
		{
			if (scanView != null)
			{
				scanView.Stop();
				scanView.Visible = false;
			}
		});
		num += 1500;
		action(num, () =>
		{
			exiting = true;
			Application.Exit();
		});
		int idx = 0;
		Stopwatch sw = Stopwatch.StartNew();
		System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer
		{
			Interval = 50
		};
		tm.Tick += (object param0, EventArgs param1) =>
		{
			for (; idx < s.Count && sw.ElapsedMilliseconds >= s[idx].Key; idx++)
			{
				try
				{
					s[idx].Value();
				}
				catch
				{
				}
			}
			if (idx >= s.Count)
			{
				tm.Stop();
				tm.Dispose();
			}
		};
		tm.Start();
	}

	private static Control FindIn<TC>(Control root, Func<TC, bool> ok) where TC : Control
	{
		if (root == null)
		{
			return null;
		}
		foreach (Control control3 in root.Controls)
		{
			if (control3 is TC val && ok(val))
			{
				return val;
			}
			Control control2 = FindIn(control3, ok);
			if (control2 != null)
			{
				return control2;
			}
		}
		return null;
	}

	private void ScrollTo(Control c)
	{
		if (c != null)
		{
			Control control = c.Parent;
			while (control != null && (!(control is ScrollableControl) || !((ScrollableControl)control).AutoScroll))
			{
				control = control.Parent;
			}
			if (control != null)
			{
				((ScrollableControl)control).ScrollControlIntoView(c);
			}
		}
	}

	private void Glide(Control c, Action then)
	{
		if (c == null || !c.IsHandleCreated || !c.Visible)
		{
			if (then != null)
			{
				then();
			}
			return;
		}
		Point a = Cursor.Position;
		Point b = c.PointToScreen(new Point(c.Width / 2, c.Height / 2));
		Stopwatch sw = Stopwatch.StartNew();
		System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer
		{
			Interval = 12
		};
		tm.Tick += (object param0, EventArgs param1) =>
		{
			double num = Math.Min(1.0, (double)sw.ElapsedMilliseconds / 420.0);
			double num2 = 1.0 - Math.Pow(1.0 - num, 3.0);
			Cursor.Position = new Point((int)((double)a.X + (double)(b.X - a.X) * num2), (int)((double)a.Y + (double)(b.Y - a.Y) * num2));
			if (num >= 1.0)
			{
				tm.Stop();
				tm.Dispose();
				try
				{
					if (then != null)
					{
						then();
					}
				}
				catch
				{
				}
			}
		};
		tm.Start();
	}

	private void Nav(int k)
	{
		Glide(nav[k], () =>
		{
			ShowPageSmooth(k);
		});
	}

	private void DragOv(int x, int y, int ms)
	{
		if (ovForm == null)
		{
			return;
		}
		Point f0 = ovForm.Location;
		Point c0 = Cursor.Position;
		Stopwatch sw = Stopwatch.StartNew();
		System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer
		{
			Interval = 10
		};
		tm.Tick += (object param0, EventArgs param1) =>
		{
			double num = Math.Min(1.0, (double)sw.ElapsedMilliseconds / (double)ms);
			double num2 = ((num < 0.5) ? (4.0 * num * num * num) : (1.0 - Math.Pow(-2.0 * num + 2.0, 3.0) / 2.0));
			int num3 = (int)((double)(x - f0.X) * num2);
			int num4 = (int)((double)(y - f0.Y) * num2);
			try
			{
				ovForm.Location = new Point(f0.X + num3, f0.Y + num4);
			}
			catch
			{
			}
			Cursor.Position = new Point(c0.X + num3, c0.Y + num4);
			if (num >= 1.0)
			{
				tm.Stop();
				tm.Dispose();
			}
		};
		tm.Start();
	}

	public void DemoTour3()
	{
		AegisDry = true;
		TopMost = true;
		int mode0 = curMode;
		int theme0 = T.Theme;
		int fan0 = cfg.FanMode;
		int kb0 = cfg.KbEffect;
		string lang = I18n.Lang;
		if (AegisOn)
		{
			AegisSet(on: false);
		}
		List<KeyValuePair<int, Action>> s = new List<KeyValuePair<int, Action>>();
		Action<int, Action> action = (int ms, Action a) =>
		{
			s.Add(new KeyValuePair<int, Action>(ms, a));
		};
		int num = 1500;
		int[] array = new int[4] { 0, 2, 3, 1 };
		foreach (int num3 in array)
		{
			int mm = num3;
			action(num, () =>
			{
				Glide(cards[mm], () =>
				{
					SetMode(mm, save: false);
				});
			});
			num += 2600;
		}
		action(num, () =>
		{
			Nav(12);
		});
		num += 1800;
		action(num, () =>
		{
			if (aiCore != null)
			{
				Glide(aiCore, () =>
				{
					SetAi(on: true);
					RefreshAiPage();
				});
			}
		});
		num += 4200;
		action(num, () =>
		{
			SetAi(on: false);
			RefreshAiPage();
		});
		num += 1500;
		action(num, () =>
		{
			Nav(13);
		});
		num += 1800;
		action(num, () =>
		{
			Glide(agBtn, () =>
			{
				AegisSet(on: true);
			});
		});
		num += 3000;
		action(num, () =>
		{
			Nav(12);
		});
		num += 3200;
		action(num, () =>
		{
			Control c2 = ((aiLock != null) ? FindIn(aiLock, (FlatBtn x) => x.Primary) : null);
			Glide(c2, () =>
			{
				AegisSet(on: false);
			});
		});
		num += 3000;
		action(num, () =>
		{
			Nav(1);
		});
		num += 1500;
		action(num, () =>
		{
			Glide(fanBtns[5], () =>
			{
				SetFanMode(4);
			});
		});
		num += 1900;
		int[] array2 = new int[2] { 1, 0 };
		foreach (int num5 in array2)
		{
			int ff = num5;
			action(num, () =>
			{
				Glide(fanBtns[ff], () =>
				{
					SetFanMode(ff);
				});
			});
			num += 1900;
		}
		action(num, () =>
		{
			Nav(3);
		});
		num += 1500;
		int[] array3 = new int[4] { 2, 4, 13, 7 };
		foreach (int num7 in array3)
		{
			int i2 = num7;
			action(num, () =>
			{
				Glide(kbFxBtns[i2], () =>
				{
					cfg.KbEffect = kbFxIds[i2];
					KbFx.Effect = kbFxIds[i2];
					TakeKbControl();
					UpdateKbButtons();
				});
			});
			num += 1500;
		}
		action(num, () =>
		{
			Nav(11);
		});
		num += 1800;
		string[] array4 = new string[11]
		{
			"Rei Ayanami", "Zero Two", "Makima", "Frieren", "Lucy Neon", "Rebecca", "Mikasa Ackerman", "Nezuko", "Mor Sakura Caddesi", "Ejderha Yuvası",
			"Pembe Bakış"
		};
		foreach (string text in array4)
		{
			string n = text;
			action(num, () =>
			{
				int ti = T.IndexOf(n);
				if (ti >= 0)
				{
					Control control = null;
					foreach (ThemeTile themeTile in themeTiles)
					{
						if (themeTile.Idx == ti)
						{
							control = themeTile;
						}
					}
					if (control != null)
					{
						ScrollTo(control);
					}
					Glide(control, () =>
					{
						SwitchTheme(ti);
					});
				}
			});
			num += 2100;
		}
		action(num, () =>
		{
			Nav(0);
		});
		num += 2600;
		action(num, () =>
		{
			SwitchTheme(theme0);
		});
		num += 1500;
		action(num, () =>
		{
			Nav(6);
		});
		num += 1500;
		string[] array5 = new string[6] { "en", "de", "ja", "ar", "es", lang };
		foreach (string text2 in array5)
		{
			string c = text2;
			action(num, () =>
			{
				Control c2 = FindIn(pages[6], (LangBtn x) => x.Code == c);
				ScrollTo(c2);
				Glide(c2, () =>
				{
					SetLanguage(c);
				});
			});
			num += 2500;
		}
		action(num, () =>
		{
			ScrollTo(scanView);
			Control c2 = gameScanBtn;
			Glide(c2, () =>
			{
				if (scanView != null)
				{
					scanView.Line = "C:\\Games\\RimWorld";
					scanView.Found = 10;
					scanView.Visible = true;
					scanView.BringToFront();
					scanView.Start();
				}
			});
		});
		num += 4000;
		action(num, () =>
		{
			if (scanView != null)
			{
				scanView.Stop();
				scanView.Visible = false;
			}
		});
		num += 600;
		action(num, () =>
		{
			Nav(2);
		});
		num += 2000;
		action(num, () =>
		{
			Nav(9);
		});
		num += 2000;
		action(num, () =>
		{
			Nav(10);
		});
		num += 2200;
		action(num, () =>
		{
			Nav(0);
		});
		num += 1600;
		action(num, () =>
		{
			Glide(fsBtn, () =>
			{
				ToggleFullscreen();
			});
		});
		num += 4200;
		action(num, () =>
		{
			ToggleFullscreen();
		});
		num += 2200;
		action(num, () =>
		{
			OpenOverlay();
			try
			{
				ovForm.Location = new Point(Right - ovForm.Width - 30, Top + 90);
			}
			catch
			{
			}
		});
		num += 2200;
		action(num, () =>
		{
			try
			{
				Cursor.Position = new Point(ovForm.Left + ovForm.Width / 2, ovForm.Top + 12);
				DragOv(Left + 40, Top + 120, 1400);
			}
			catch
			{
			}
		});
		num += 2200;
		action(num, () =>
		{
			try
			{
				DragOv(Left + Width / 2 - ovForm.Width / 2, Top + Height - ovForm.Height - 40, 1400);
			}
			catch
			{
			}
		});
		num += 2600;
		action(num, () =>
		{
			CloseOverlay(anim: true);
		});
		num += 1500;
		action(num, () =>
		{
			SetMode((mode0 < 0) ? 1 : mode0, save: false);
			SetFanMode(fan0);
			cfg.KbEffect = kb0;
			KbFx.Effect = kb0;
			TakeKbControl();
		});
		num += 1500;
		action(num, () =>
		{
			TopMost = false;
			ExitApp();
		});
		int idx = 0;
		Stopwatch sw2 = Stopwatch.StartNew();
		System.Windows.Forms.Timer tm2 = new System.Windows.Forms.Timer
		{
			Interval = 50
		};
		tm2.Tick += (object param0, EventArgs param1) =>
		{
			for (; idx < s.Count && sw2.ElapsedMilliseconds >= s[idx].Key; idx++)
			{
				try
				{
					s[idx].Value();
				}
				catch
				{
				}
			}
			if (idx >= s.Count)
			{
				tm2.Stop();
				tm2.Dispose();
			}
		};
		tm2.Start();
	}

	private void BuildUi()
	{
		Stopwatch stopwatch = ((BuildLog != null) ? Stopwatch.StartNew() : null);
		BuildSide();
		if (stopwatch != null)
		{
			BuildLog.Append(" yan=" + stopwatch.ElapsedMilliseconds);
		}
		BuildTitleBar();
		if (stopwatch != null)
		{
			BuildLog.Append(" baslik=" + stopwatch.ElapsedMilliseconds);
		}
		Func<Panel>[] array = new Func<Panel>[16]
		{
			// NewPage olan üç sayfanın (CPU Güç, Oyun & Performans, Kare Oluşturma) menüde yeri yok: içleri boşuna kurulmaz.
			BuildDashboard, BuildFans, BuildGpu, BuildKeyboard, BuildOptimize, BuildStartup, BuildSettings, NewPage, NewPage, BuildNet,
			BuildClean, BuildThemes, BuildAi, BuildAegis, NewPage, BuildFalcon
		};
		pages = new Panel[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Stopwatch stopwatch2 = ((BuildLog != null) ? Stopwatch.StartNew() : null);
			pages[i] = array[i]();
			if (stopwatch2 != null)
			{
				BuildLog.Append(" s" + i + "=" + stopwatch2.ElapsedMilliseconds);
			}
		}
		pageVer = new int[pages.Length];
		for (int j = 0; j < pageVer.Length; j++)
		{
			pageVer[j] = themeVer;
		}
		StartPrewarm();
		ThemeScrollbars(this);
		AddTips();
		if (themeBtn != null)
		{
			Tip(themeBtn, "Koyu / açık mod (her mod kendi seçtiğin temayı kullanır)", "Dark / light mode (each remembers its own theme)");
		}
		if (netMeter != null)
		{
			Tip(netMeter, "İndirme / yükleme hızı ve gecikme. Tıkla: İnternet Boost", "Download / upload speed and latency. Click: Internet Boost");
		}
		XInitOnce();
	}

	private void XInitOnce()
	{
		if (xInit)
		{
			return;
		}
		xInit = true;
		FsInit();
		trTimer = new System.Windows.Forms.Timer();
		trTimer.Interval = 2500;
		trTimer.Tick += (object param0, EventArgs param1) =>
		{
			trTimer.Stop();
			if (Visible && !fsBusy && !OverlayOpen)
			{
				RebuildWithFade();
			}
			else
			{
				trPending = true;
			}
		};
		AutoTr.Updated += () =>
		{
			UI(() =>
			{
				trTimer.Stop();
				trTimer.Start();
			});
		};
		VisibleChanged += (object param0, EventArgs param1) =>
		{
			if (Visible && trPending)
			{
				trPending = false;
				trTimer.Start();
			}
		};
		if (I18n.Lang != "tr" && I18n.Lang != "en" && Program.ShotDir == null)
		{
			AutoTr.Prefetch(I18n.Lang, I18n.AllKeys());
		}
		ArtPanel.Ready += () =>
		{
			if (!IsDisposed)
			{
				if (isFs)
				{
					BackgroundImage = null;
				}
				Invalidate(invalidateChildren: false);
				if (pages != null && curPage >= 0 && curPage < pages.Length)
				{
					pages[curPage].Invalidate(invalidateChildren: true);
				}
			}
		};
		if (Program.ShotDir == null && Program.PerfFile == null)
		{
			UiWatch.Start(this, stacks: false);
		}
		if (Program.ShotDir == null && Program.PerfFile == null)
		{
			Prof.Register("arayuz");
			Prof.MaybeStart();
		}
		System.Windows.Forms.Timer ovPre = new System.Windows.Forms.Timer
		{
			Interval = 6000
		};
		ovPre.Tick += (object param0, EventArgs param1) =>
		{
			ovPre.Stop();
			ovPre.Dispose();
			try
			{
				if (Program.ShotDir == null && !fsBusy && (ovForm == null || ovForm.IsDisposed))
				{
					EnsureOverlay();
				}
			}
			catch
			{
			}
			System.Windows.Forms.Timer tt = new System.Windows.Forms.Timer
			{
				Interval = 6000
			};
			tt.Tick += (object obj10, EventArgs e) =>
			{
				tt.Stop();
				tt.Dispose();
				try
				{
					OvSelfTest();
				}
				catch
				{
				}
				try
				{
					FanSelfTest();
				}
				catch
				{
				}
				try
				{
					AegisSelfTest();
				}
				catch
				{
				}
				try
				{
					MaxSelfTest();
				}
				catch
				{
				}
				try
				{
					BenchSelfTest();
				}
				catch
				{
				}
				try
				{
					CoSelfTest();
				}
				catch
				{
				}
				try
				{
					PmDumpSelfTest();
				}
				catch
				{
				}
				try
				{
					CapDiagSelfTest();
				}
				catch
				{
				}
			};
			tt.Start();
		};
		SelfQos.NoThrottle();
		AegisStartLoop();
		if (cfg.X("v5game", "") != "1")
		{
			cfg.AutoGame = true;
			cfg.XS("v5game", "1");
			cfg.Save();
		}
		if (cfg.X("v5watt", "") != "1")
		{
			cfg.CpuFixW = 0;
			cfg.XS("forcemax", "0");
			cfg.XS("gpufixw", "0");
			cfg.XS("v5watt", "1");
			cfg.Save();
		}
		PruneOldGamesOnce();
		if (cfg.X("v6ai", "") != "1")
		{
			int num = cfg.XI("aipreset", -1);
			if (num >= 0 && num < 3)
			{
				cfg.AiWatt = true;
				cfg.AiDisplay = true;
				cfg.XS("aioc", "1");
				cfg.XS("ainet", "1");
				cfg.XS("aipreset", "3");
			}
			cfg.XS("v6ai", "1");
			cfg.Save();
		}
		if (cfg.X("v7hz", "") != "1")
		{
			bool aiDisplay = cfg.AiDisplay;
			cfg.AiDisplay = false;
			cfg.XS("v7hz", "1");
			cfg.Save();
			if (aiDisplay && !AegisOn)
			{
				U.Bg((object param0) =>
				{
					try
					{
						if (Sys.Refresh(out var cur, out var max) && max > cur)
						{
							Sys.SetRefresh(max);
						}
					}
					catch
					{
					}
				});
			}
		}
		if (AegisOn)
		{
			if (cfg.AiOn)
			{
				SetAi(on: false);
			}
			Shown += (object param0, EventArgs param1) =>
			{
				UpdateAiLock();
				RefreshBatCard();
			};
		}
		ovPre.Start();
		xTimer = new System.Windows.Forms.Timer();
		xTimer.Interval = 1000;
		xTimer.Tick += (object param0, EventArgs param1) =>
		{
			try
			{
				XTick();
			}
			catch
			{
			}
		};
		xTimer.Start();
		HandleCreated += (object param0, EventArgs param1) =>
		{
			RegisterOverlayKey();
		};
		if (IsHandleCreated)
		{
			RegisterOverlayKey();
		}
		FormClosed += (object param0, FormClosedEventArgs param1) =>
		{
			try
			{
				XNative.UnregisterHotKey(Handle, 18248);
			}
			catch
			{
			}
			try
			{
				NetBoost.Clear();
			}
			catch
			{
			}
			try
			{
				AegisStop();
			}
			catch
			{
			}
			try
			{
				string text = weGamePaused;
				weGamePaused = null;
				if (text != null)
				{
					Process.Start(new ProcessStartInfo(text, "-control play")
					{
						UseShellExecute = false,
						CreateNoWindow = true
					});
				}
			}
			catch
			{
			}
			try
			{
				FpsEtw.Stop();
			}
			catch
			{
			}
			try
			{
				BgGovernor.RestoreAll();
			}
			catch
			{
			}
			ReleaseGpuClocks();
			try
			{
				if (coOn)
				{
					RyzenSmu.ApplyCo(0);
					coOn = false;
				}
			}
			catch
			{
			}
			ReleaseTimerRes();
		};
	}

	[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
	private static extern int SetWindowTheme(IntPtr h, string app, string id);

	[DllImport("uxtheme.dll", EntryPoint = "#135")]
	private static extern int SetPreferredAppMode(int mode);

	[DllImport("uxtheme.dll", EntryPoint = "#104")]
	private static extern void RefreshImmersiveColorPolicyState();

	[DllImport("uxtheme.dll", EntryPoint = "#133")]
	private static extern bool AllowDarkModeForWindow(IntPtr h, bool allow);

	public static void DarkScroll(Control root)
	{
		foreach (Control control in root.Controls)
		{
			if (control is ScrollableControl { AutoScroll: not false })
			{
				try
				{
					AllowDarkModeForWindow(control.Handle, T.IsDark);
					SetWindowTheme(control.Handle, T.IsDark ? "DarkMode_Explorer" : "Explorer", null);
				}
				catch
				{
				}
			}
		}
	}

	private static void ThemeScroll(object sender, EventArgs e)
	{
		try
		{
			IntPtr h = ((Control)sender).Handle;
			AllowDarkModeForWindow(h, T.IsDark);
			SetWindowTheme(h, T.IsDark ? "DarkMode_Explorer" : "Explorer", null);
		}
		catch
		{
		}
	}

	private void ThemeScrollbars(Control root)
	{
		if (root == this)
		{
			try
			{
				SetPreferredAppMode(T.IsDark ? 2 : 3);
				RefreshImmersiveColorPolicyState();
			}
			catch
			{
			}
		}
		foreach (Control control in root.Controls)
		{
			if (control is ScrollableControl { AutoScroll: not false } || control is ListBox)
			{
				// Pencere yeniden oluşturulunca Windows temayı unutur, kaydırma çubuğunun zemini beyaz kalırdı.
				control.HandleCreated -= ThemeScroll;
				control.HandleCreated += ThemeScroll;
				ThemeScroll(control, null);
			}
			ThemeScrollbars(control);
		}
	}

	private void UpdateAiLocks()
	{
		foreach (SettingRow aiRow in aiRows)
		{
			if (!aiRow.IsDisposed)
			{
				aiRow.Locked = !cfg.AiOn;
			}
		}
		if (cpuWayBtns != null)
		{
			RefreshCpuPage();
		}
		RefreshAiPage();
		if (profCards != null)
		{
			RefreshGamePage();
		}
	}

	private void FadeIn(int ms)
	{
		if (Program.ShotDir != null)
		{
			Opacity = 1.0;
			return;
		}
		if (fadeTm != null)
		{
			fadeTm.Stop();
			fadeTm.Dispose();
		}
		Stopwatch sw = Stopwatch.StartNew();
		try
		{
			Opacity = 0.01;
		}
		catch
		{
		}
		fadeTm = new System.Windows.Forms.Timer();
		fadeTm.Interval = 10;
		System.Windows.Forms.Timer me = fadeTm;
		me.Tick += (object param0, EventArgs param1) =>
		{
			double num = Math.Min(1.0, (double)sw.ElapsedMilliseconds / (double)ms);
			double val = 1.0 - Math.Pow(1.0 - num, 3.0);
			try
			{
				Opacity = ((num >= 1.0) ? 1.0 : Math.Max(0.01, val));
			}
			catch
			{
			}
			if (num >= 1.0)
			{
				me.Stop();
				me.Dispose();
				if (fadeTm == me)
				{
					fadeTm = null;
				}
			}
		};
		me.Start();
	}

	private void ShowPageSmooth(int k)
	{
		if (k == curPage || !Visible || WindowState == FormWindowState.Minimized || Program.ShotDir != null || pages == null)
		{
			ShowPage(k);
			return;
		}
		if (pageCover != null && !pageCover.IsDisposed)
		{
			try
			{
				pageCover.Close();
				pageCover.Dispose();
			}
			catch
			{
			}
			pageCover = null;
		}
		Panel panel = pages[curPage];
		Rectangle r = panel.RectangleToScreen(panel.ClientRectangle);
		Bitmap bitmap = null;
		try
		{
			bitmap = new Bitmap(r.Width, r.Height);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.CopyFromScreen(r.Location, Point.Empty, r.Size);
		}
		catch
		{
			bitmap?.Dispose();
			ShowPage(k);
			return;
		}
		pageCover = new FadeCover(bitmap, r);
		pageCover.Show(this);
		pageCover.Refresh();
		ShowPage(k);
		pages[k].Refresh();
		pageCover.FadeOut(170);
	}

	private void ExtraShowPage(int i)
	{
		EnsurePageTheme(i);
		if (i == 8)
		{
			RefreshGamePage();
		}
		if (i == 9)
		{
			RefreshNetPage();
			ScanApps();
		}
		if (i == 10 && !cleanScanned)
		{
			StartCleanScan();
		}
		if (i == 11)
		{
			RefreshThemePage();
		}
		if (i == 14)
		{
			RefreshFrameGen();
		}
		if (i == 6)
		{
			RefreshBatCard();
		}
		AiPageVisible(i == 12);
	}

	private void NetSampleAsync()
	{
		if (netBusy)
		{
			return;
		}
		netBusy = true;
		U.Bg((object param0) =>
		{
			try
			{
				NetUtil.Sample();
			}
			catch
			{
			}
			finally
			{
				netBusy = false;
			}
		});
	}

	private void XTick()
	{
		xTick++;
		if (Program.ShotDir != null || Program.FsTest)
		{
			return;
		}
		if (!Visible || WindowState == FormWindowState.Minimized)
		{
			if (OverlayOpen)
			{
				// Oyun içi panel açıkken pencere gizlidir: ping burada ölçülmezse panelde eski değer kalıyordu.
				NetSampleAsync();
				PingAsync();
			}
			if (xTick % 5 == 0)
			{
				BoostTick();
			}
			return;
		}
		NetSampleAsync();
		if (netMeter != null && Visible)
		{
			netMeter.Invalidate();
		}
		bool flag = (Visible && curPage == 9) || OverlayOpen;
		if (flag || (Visible && xTick % 3 == 0))
		{
			PingAsync();
		}
		if (!wifiBusy && (xTick % 20 == 1 || (flag && xTick % 5 == 1)))
		{
			wifiBusy = true;
			U.Bg((object param0) =>
			{
				try
				{
					NetUtil.WifiInfo();
				}
				finally
				{
					wifiBusy = false;
				}
			});
		}
		if (Visible && curPage == 9)
		{
			RefreshNetPage();
		}
		if (xTick % 5 == 0)
		{
			BoostTick();
		}
	}

	private void PingAsync()
	{
		if (pingBusy)
		{
			return;
		}
		pingBusy = true;
		U.Bg((object param0) =>
		{
			try
			{
				NetUtil.PingOnce();
			}
			finally
			{
				pingBusy = false;
			}
		});
	}

	private bool FullSpeed(int id)
	{
		if (id != 3)
		{
			if (id == 2 && cfg.CpuFixW > 0)
			{
				return cfg.XB("forcemax", def: false);
			}
			return false;
		}
		return true;
	}

	private string ApplyCpuCap(Mode m)
	{
		string text = ApplyCpuCapCore(m);
		bool flag = FullSpeed(m.Id);
		if (flag)
		{
			PowerCtl.Force(m, on: true);
		}
		else if (forceWas)
		{
			PowerCtl.Force((AegisOn && m.Id == 0) ? PowerCtl.Aegis : m, on: false);
		}
		if (flag)
		{
			text += ", tam hız kilidi";
		}
		if (!flag)
		{
			maxGpuHot = false;
		}
		forceWas = flag;
		return text + ApplyGpuCap(m, flag);
	}

	private int EffGpuW()
	{
		if (profActive == null && cfg.AiOn && aiGpuW > 0)
		{
			return aiGpuW;
		}
		int num = cfg.XI("gpufixw", 0);
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	private string ApplyGpuCap(Mode m, bool force)
	{
		int num = ((m.Id != 0 && m.Id != 3) ? EffGpuW() : 0);
		if (num > 0 && HpBios.Available)
		{
			HpBios.SetGpuPower(num >= 120, num >= 95);
		}
		Mode mode = GovPlan(m);
		int id = mode.Id;
		if (id != govKey || force)
		{
			govKey = id;
			govCap = 0;
			govUp = 0;
			govWhy = null;
		}
		SetGpuClock(GpuClockWant(m, force));
		string text = "";
		if (num > 0)
		{
			string text2 = ((cfg.XI("gpufixw", 0) > 0) ? "sabit" : "AI");
			text = ", GPU " + ((num < 80) ? "~" : "") + num + " W (" + text2 + ")";
		}
		string text3 = (force ? "" : GpuLimitText(mode, GovWattCap(mode, m.Id)));
		if (text3.Length > 0)
		{
			text = text + ", " + text3;
		}
		return text;
	}

	private int GpuClockWant(Mode m, bool force)
	{
		int num = ((m.Id != 0 && m.Id != 3) ? EffGpuW() : 0) switch
		{
			60 => 1500, 
			50 => 1200, 
			_ => 0, 
		};
		if (num == 0 && force)
		{
			if (!maxGpuHot)
			{
				return -1;
			}
			return 0;
		}
		if (force)
		{
			return num;
		}
		int num2 = govCap;
		if (num > 0 && num2 > 0)
		{
			return Math.Min(num, num2);
		}
		if (num <= 0)
		{
			return num2;
		}
		return num;
	}

	private void SetGpuClock(int want)
	{
		if (want == gpuClockState)
		{
			return;
		}
		string text = U.Smi();
		if (text == null)
		{
			return;
		}
		if (want == 0)
		{
			U.Run(text, "-rgc");
		}
		else if (want > 0)
		{
			U.Run(text, "-lgc 0," + want);
		}
		else
		{
			if (gpuMaxClock <= 0 && int.TryParse(U.Run(text, "--query-gpu=clocks.max.graphics --format=csv,noheader,nounits").Trim(), out var result))
			{
				gpuMaxClock = result;
			}
			if (gpuMaxClock > 0)
			{
				U.Run(text, "-lgc " + gpuMaxClock + "," + gpuMaxClock);
			}
		}
		gpuClockState = want;
	}

	private void ReleaseGpuClocks()
	{
		govStop = true;
		bool flag = false;
		try
		{
			flag = Monitor.TryEnter(applyLock, 2000);
			govCap = 0;
			if (gpuClockState != 0)
			{
				string text = U.Smi();
				if (text != null)
				{
					U.Run(text, "-rgc");
				}
				gpuClockState = 0;
			}
		}
		catch
		{
		}
		finally
		{
			if (flag)
			{
				Monitor.Exit(applyLock);
			}
		}
	}

	private Mode GovPlan(Mode m)
	{
		if (!AegisOn || m.Id != 0)
		{
			return m;
		}
		return PowerCtl.Aegis;
	}

	private int GovWattCap(Mode pm, int id)
	{
		if (id == 0 || EffGpuW() <= 0)
		{
			return pm.GpuW;
		}
		return 0;
	}

	private static string GpuLimitText(Mode pm, int wcap)
	{
		if (pm.GpuTctl <= 0 && wcap <= 0)
		{
			return "";
		}
		return "GPU maks " + ((pm.GpuTctl > 0) ? (pm.GpuTctl + "°C") : "") + ((pm.GpuTctl > 0 && wcap > 0) ? " · " : "") + ((wcap > 0) ? (wcap + " W") : "");
	}

	private void GpuGovTick()
	{
		if (govBusy || govStop || Program.ShotDir != null || Program.FsTest)
		{
			return;
		}
		int id = curModeV;
		if (id < 0 || id >= PowerCtl.Modes.Length || (!U.OnAc() && id == 0))
		{
			return;
		}
		govBusy = true;
		U.Bg((object param0) =>
		{
			try
			{
				if (!Monitor.TryEnter(applyLock))
				{
					return;
				}
				try
				{
					GpuGovStep(id);
				}
				finally
				{
					Monitor.Exit(applyLock);
				}
			}
			catch
			{
			}
			finally
			{
				govBusy = false;
			}
		});
	}

	private void GpuGovStep(int id)
	{
		if (govStop || id != curModeV)
		{
			return;
		}
		Mode m = PowerCtl.Modes[id];
		Mode mode = GovPlan(m);
		bool flag = FullSpeed(id);
		if (mode.Id != govKey)
		{
			govKey = mode.Id;
			govCap = 0;
			govUp = 0;
			govWhy = null;
		}
		int gpuTctl = mode.GpuTctl;
		int num = GovWattCap(mode, id);
		int num2 = govCap;
		if (flag || (gpuTctl <= 0 && num <= 0))
		{
			if (num2 != 0)
			{
				govCap = 0;
				govUp = 0;
				govWhy = null;
			}
			if (flag && Nvml.Quick(out var temp, out var _, out var _, out var _) && temp > 0.0)
			{
				if (!maxGpuHot && temp >= 95.0)
				{
					maxGpuHot = true;
					govWhy = "95°C";
				}
				else if (maxGpuHot && temp < 88.0)
				{
					maxGpuHot = false;
					govWhy = null;
				}
			}
			SetGpuClock(GpuClockWant(m, flag));
		}
		else
		{
			if (!Nvml.Quick(out var temp2, out var power2, out var clock2, out var load2))
			{
				return;
			}
			bool flag2 = gpuTctl > 0 && temp2 > (double)gpuTctl;
			bool flag3 = num > 0 && power2 > (double)(num + 3);
			bool flag4 = (gpuTctl <= 0 || temp2 < (double)(gpuTctl - 4)) && (num <= 0 || power2 < (double)(num - 6));
			bool flag5 = clock2 >= 1000.0 || load2 >= 40.0;
			int num3 = num2;
			if ((flag2 || flag3) && flag5 && clock2 > 0.0)
			{
				govUp = 0;
				int val = ((num2 > 0) ? Math.Min(num2, (int)clock2) : ((int)clock2));
				int num4 = (((flag2 && temp2 >= (double)(gpuTctl + 3)) || (flag3 && power2 > (double)(num + 12))) ? 180 : 90);
				num3 = Math.Max(900, Math.Min(2700, val) - num4);
				govWhy = (flag2 ? (gpuTctl + "°C") : (num + " W"));
			}
			else if (num2 > 0 && flag4)
			{
				if (++govUp >= 2)
				{
					govUp = 0;
					num3 = num2 + ((clock2 > 0.0 && clock2 < (double)(num2 - 200)) ? 180 : 90);
					if (num3 >= 2700)
					{
						num3 = 0;
					}
				}
			}
			else
			{
				govUp = 0;
			}
			if (num3 != num2)
			{
				govCap = num3;
				if (num3 == 0)
				{
					govWhy = null;
				}
				SetGpuClock(GpuClockWant(m, flag));
			}
		}
	}

	private void SetGpuAi()
	{
		if (GpuCapBlock != null)
		{
			info.Set(GpuCapBlock, T.Amber);
			return;
		}
		cfg.XS("gpufixw", "0");
		if (!AiF("aigpu"))
		{
			cfg.XS("aigpu", "1");
		}
		cfg.Save();
		if (!cfg.AiOn)
		{
			SetAi(on: true);
		}
		else
		{
			ApplyCpuNow();
			UpdateAiLocks();
		}
		info.Set("GPU gücünü artık NEXUS × AI yönetiyor", T.Green);
		RefreshCpuPage();
		RefreshAiPage();
	}

	private void SetGpuFixed(int w)
	{
		if (cfg.AiOn && AiF("aigpu"))
		{
			cfg.XS("aigpu", "0");
			aiGpuW = 0;
			RefreshAiPage();
		}
		if (w > 0 && GpuCapBlock != null)
		{
			info.Set(GpuCapBlock, T.Amber);
			return;
		}
		cfg.XS("gpufixw", w.ToString());
		cfg.Save();
		RefreshCpuPage();
		ApplyCpuNow();
		if (w != 0 || curMode < 0)
		{
			return;
		}
		Mode m = PowerCtl.Modes[curMode];
		U.Bg((object param0) =>
		{
			lock (applyLock)
			{
				if (HpBios.Available)
				{
					HpBios.SetGpuPower(m.Ctgp, m.Ppab);
				}
			}
		});
	}

	private void SetLanguage(string code)
	{
		if (!(cfg.Lang == code) && Diller.Valid(code))
		{
			cfg.Lang = code;
			cfg.Save();
			I18n.Lang = code;
			T.Init();
			Font = T.Body;
			RebuildWithFade();
			info.Set(Diller.Names[Array.IndexOf(Diller.Codes, code)], T.Red);
			if (code != "tr" && code != "en")
			{
				AutoTr.Prefetch(code, I18n.AllKeys());
			}
		}
	}

	private void ToggleDarkMode()
	{
		cfg.IsDark = !cfg.IsDark;
		cfg.Save();
		SwitchTheme(cfg.Theme);
	}

	private void SwitchTheme(int idx)
	{
		CloseOverlay(anim: false);
		Bitmap bitmap = null;
		try
		{
			if (Visible && WindowState == FormWindowState.Normal)
			{
				bitmap = new Bitmap(Width, Height);
				using Graphics graphics = Graphics.FromImage(bitmap);
				graphics.CopyFromScreen(Location, Point.Empty, Size);
			}
		}
		catch
		{
			bitmap?.Dispose();
			bitmap = null;
		}
		FadeCover fadeCover = null;
		if (bitmap != null)
		{
			fadeCover = new FadeCover(bitmap, Bounds);
			fadeCover.Show(this);
			fadeCover.Refresh();
		}
		Color[] oldP = ThemePal();
		T.Apply(idx);
		Recolor(oldP, ThemePal());
		fadeCover?.FadeOut(520);
		info.Set(I18n.L(T.Themes[idx].Name) + " teması · " + (T.IsDark ? "koyu mod" : "açık mod"), T.Red);
	}

	private void RebuildWithFade()
	{
		CloseOverlay(anim: false);
		Bitmap bitmap = null;
		try
		{
			if (Visible && WindowState == FormWindowState.Normal)
			{
				bitmap = new Bitmap(Width, Height);
				using Graphics graphics = Graphics.FromImage(bitmap);
				graphics.CopyFromScreen(Location, Point.Empty, Size);
			}
		}
		catch
		{
			bitmap?.Dispose();
			bitmap = null;
		}
		FadeCover fadeCover = null;
		if (bitmap != null)
		{
			fadeCover = new FadeCover(bitmap, Bounds);
			fadeCover.Show(this);
			fadeCover.Refresh();
		}
		RebuildUi();
		fadeCover?.FadeOut(600);
	}

	private static Color[] ThemePal()
	{
		return new Color[15]
		{
			T.Bg,
			T.Side,
			T.Card,
			T.CardHi,
			T.Line,
			T.Text,
			T.Sub,
			T.Dim,
			T.Red,
			T.Cyan,
			T.Green,
			T.Amber,
			T.Blue,
			T.Purple,
			T.OnAccent
		};
	}

	private void Recolor(Color[] oldP, Color[] newP)
	{
		if (!OverlayOpen)
		{
			DropOverlay();
		}
		Dictionary<int, Color> dictionary = new Dictionary<int, Color>();
		for (int i = 0; i < oldP.Length; i++)
		{
			if (!dictionary.ContainsKey(oldP[i].ToArgb()))
			{
				dictionary[oldP[i].ToArgb()] = newP[i];
			}
		}
		SuspendLayout();
		BackColor = Map(dictionary, BackColor);
		ForeColor = Map(dictionary, ForeColor);
		if (isFs)
		{
			BackgroundImage = null;
		}
		Invalidate(invalidateChildren: false);
		themeVer++;
		palHist[themeVer] = newP;
		if (!palHist.ContainsKey(themeVer - 1))
		{
			palHist[themeVer - 1] = oldP;
		}
		int num = 0;
		while (pages != null && num < pages.Length)
		{
			if (pageVer.Length == pages.Length && pages[num].Visible)
			{
				pageVer[num] = themeVer;
			}
			num++;
		}
		foreach (Control control in Controls)
		{
			int num2 = ((pages == null) ? (-1) : Array.IndexOf(pages, control as Panel));
			if (num2 < 0 || pages[num2].Visible)
			{
				RecolorTree(control, dictionary);
			}
		}
		Mode[] modes = PowerCtl.Modes;
		foreach (Mode mode in modes)
		{
			mode.Accent = Map(dictionary, mode.Accent);
		}
		ResumeLayout(performLayout: false);
		try
		{
			Icon icon = (Icon = MakeIcon());
			tray.Icon = icon;
		}
		catch
		{
		}
		if (oldP[0].GetBrightness() < 0.5f != T.IsDark)
		{
			ThemeScrollbars(this);
		}
		if (isFs)
		{
			FsLayout();
		}
		RefreshThemePage();
		UpdateModeUi();
		Invalidate(invalidateChildren: true);
	}

	private void EnsurePageTheme(int i)
	{
		if (pages == null)
		{
			return;
		}
		if (pageVer.Length != pages.Length)
		{
			pageVer = new int[pages.Length];
			for (int j = 0; j < pageVer.Length; j++)
			{
				pageVer[j] = themeVer;
			}
		}
		else
		{
			if (pageVer[i] == themeVer)
			{
				return;
			}
			if (!palHist.TryGetValue(pageVer[i], out var value) || !palHist.TryGetValue(themeVer, out var value2))
			{
				pageVer[i] = themeVer;
				return;
			}
			Dictionary<int, Color> dictionary = new Dictionary<int, Color>();
			for (int k = 0; k < value.Length; k++)
			{
				if (!dictionary.ContainsKey(value[k].ToArgb()))
				{
					dictionary[value[k].ToArgb()] = value2[k];
				}
			}
			pages[i].SuspendLayout();
			RecolorTree(pages[i], dictionary);
			pages[i].ResumeLayout(performLayout: false);
			pageVer[i] = themeVer;
		}
	}

	private static Color Map(Dictionary<int, Color> map, Color c)
	{
		if (c.IsEmpty || c.A == 0)
		{
			return c;
		}
		if (!map.TryGetValue(c.ToArgb(), out var value))
		{
			return c;
		}
		return value;
	}

	private static void RecolorTree(Control c, Dictionary<int, Color> map)
	{
		if (c is ThemeTile || c is Swatch || c is KbPreview || c is LangBtn)
		{
			return;
		}
		try
		{
			ArtPanel artPanel = c.Parent as ArtPanel;
			if (c is Label && artPanel != null)
			{
				Color backColor;
				if (artPanel.HasArt)
				{
					backColor = Color.Transparent;
				}
				else
				{
					backColor = ((artPanel.BackColor == Color.Empty) ? T.Bg : Map(map, artPanel.BackColor));
				}
				c.BackColor = backColor;
			}
			else if (c.BackColor.A > 0)
			{
				c.BackColor = Map(map, c.BackColor);
			}
			c.ForeColor = Map(map, c.ForeColor);
		}
		catch
		{
		}
		Type type = c.GetType();
		if (!colorFields.TryGetValue(type, out var value))
		{
			List<FieldInfo> list = new List<FieldInfo>();
			Type type2 = type;
			while (type2 != null && type2.Namespace == "Nexus")
			{
				FieldInfo[] fields = type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (fieldInfo.FieldType == typeof(Color))
					{
						list.Add(fieldInfo);
					}
				}
				type2 = type2.BaseType;
			}
			value = list.ToArray();
			colorFields[type] = value;
		}
		FieldInfo[] array = value;
		foreach (FieldInfo fieldInfo2 in array)
		{
			try
			{
				fieldInfo2.SetValue(c, Map(map, (Color)fieldInfo2.GetValue(c)));
			}
			catch
			{
			}
		}
		foreach (Control control in c.Controls)
		{
			RecolorTree(control, map);
		}
	}

	private void RebuildUi()
	{
		if (falconTm != null)
		{
			falconTm.Stop();
			falconTm.Dispose();
			falconTm = null;
		}
		falconPanel = null;
		DropOverlay();
		lockHidden.Clear();
		aiLock = null;
		int i = curPage;
		SuspendLayout();
		if (kbTimer != null)
		{
			kbTimer.Stop();
			kbTimer.Dispose();
			kbTimer = null;
		}
		List<Control> list = new List<Control>();
		foreach (Control control in Controls)
		{
			list.Add(control);
		}
		Controls.Clear();
		foreach (Control item in list)
		{
			try
			{
				item.Dispose();
			}
			catch
			{
			}
		}
		tweakRows.Clear();
		aiRows.Clear();
		if (tips != null)
		{
			tips.Dispose();
			tips = null;
		}
		cpuPage = null;
		cpuWayBtns = null;
		netMeter = null;
		themeBtn = null;
		BackColor = T.Bg;
		ForeColor = T.Text;
		BuildUi();
		ShowPage(i);
		if (AegisOn)
		{
			UpdateAiLock();
		}
		UpdateModeUi();
		UpdatePowerChip();
		try
		{
			UpdateBiosUi();
		}
		catch
		{
		}
		try
		{
			RefreshGpuPage();
		}
		catch
		{
		}
		if (gameName != null)
		{
			chipGame.Set("Oyunda: " + gameName, T.Red);
		}
		ResumeLayout(performLayout: true);
		try
		{
			Icon icon = (Icon = MakeIcon());
			tray.Icon = icon;
		}
		catch
		{
		}
		FsLayout();
	}

	private void BuildTitleExtras(Panel bar, int rightEdge)
	{
		fsBtn = new FsToggle(isFs);
		fsBtn.Location = new Point(rightEdge - fsBtn.Width - U.S(4f), U.S(7f));
		fsBtn.Click += (object param0, EventArgs param1) =>
		{
			ToggleFullscreen();
		};
		bar.Controls.Add(fsBtn);
		themeBtn = new ThemeToggle();
		themeBtn.Location = new Point(fsBtn.Left - themeBtn.Width - U.S(4f), U.S(7f));
		themeBtn.Click += (object param0, EventArgs param1) =>
		{
			ThemeToggle themeToggle = themeBtn;
			themeToggle.Play(() =>
			{
				ToggleDarkMode();
			});
		};
		bar.Controls.Add(themeBtn);
		netMeter = Place(bar, new NetMeter(), 212, 7, 330, 30);
		netMeter.Click += (object param0, EventArgs param1) =>
		{
			ShowPage(9);
		};
	}

	private static Color[] Pal(int i)
	{
		int theme = T.Theme;
		T.Apply(i);
		Color[] result = new Color[8]
		{
			T.Bg,
			T.Side,
			T.Card,
			T.Line,
			T.Text,
			T.Sub,
			T.Red,
			T.OnAccent
		};
		T.Apply(theme);
		return result;
	}

	private Panel BuildThemes()
	{
		Panel panel = (themePage = NewPage());
		themeTiles.Clear();
		Header(panel, "Temalar", T.Themes.Length + " tema · koyu ve açık mod için ayrı seç. Başlıktaki ay / güneş düğmesi ikisi arasında geçiş yapar.");
		Card card = Place(panel, new Card(), 30, 66, CW, 92);
		card.Title = "GÖRÜNÜM MODU";
		int num = (CW - 32 - 12) / 2;
		btnDark = Place(card, new SegBtn("Koyu mod", cfg.ThemeDark, T.Red), 16, 32, num, 50);
		btnLight = Place(card, new SegBtn("Açık mod", cfg.ThemeLight, T.Red), 16 + num + 12, 32, num, 50);
		btnDark.Click += (object param0, EventArgs param1) =>
		{
			if (!cfg.IsDark)
			{
				ToggleDarkMode();
			}
		};
		btnLight.Click += (object param0, EventArgs param1) =>
		{
			if (cfg.IsDark)
			{
				ToggleDarkMode();
			}
		};
		Panel panel2 = new Panel();
		panel2.BackColor = T.Bg;
		panel2.AutoScroll = true;
		Place(panel, panel2, 30, 168, CW + 18, 500);
		themeScroll = panel2;
		themeNext = 0;
		themeY = 0;
		themePass = -1;
		themeK = 0;
		if (themeBuildTimer != null)
		{
			themeBuildTimer.Stop();
			themeBuildTimer.Dispose();
		}
		themeBuildTimer = new System.Windows.Forms.Timer
		{
			Interval = 25
		};
		themeBuildTimer.Tick += (object param0, EventArgs param1) =>
		{
			if (!ThemeGridStep(15))
			{
				themeBuildTimer.Stop();
				themeBuildTimer.Dispose();
				themeBuildTimer = null;
			}
		};
		themeBuildTimer.Start();
		RefreshThemePage();
		return panel;
	}

	private bool ThemeGridStep(int n)
	{
		Panel panel = themeScroll;
		if (panel == null || panel.IsDisposed || themePass >= themeSec.Length)
		{
			return false;
		}
		int num = 7;
		int num2 = 8;
		int num3 = (CW - (num - 1) * num2) / num;
		int num4 = 58;
		panel.SuspendLayout();
		try
		{
			Point autoScrollPosition = panel.AutoScrollPosition;
			while (n > 0)
			{
				if (themePass < 0 || themeNext >= T.Themes.Length)
				{
					if (themePass >= 0)
					{
						themeY += (themeK + num - 1) / num * (num4 + num2) + 12;
					}
					themePass++;
					themeNext = 0;
					themeK = 0;
					if (themePass >= themeSec.Length)
					{
						MkLabel(panel, "İpucu: koyu bir tema seçince koyu modun teması o olur, açık tema seçince açık modunki. Ay / güneş düğmesi ikisini hatırlar.", T.Small, T.Dim, 0, themeY, CW, 20).Top += autoScrollPosition.Y;
						RefreshThemePage();
						return false;
					}
					int num5 = 0;
					T.Def[] themes = T.Themes;
					foreach (T.Def d in themes)
					{
						if (InSection(d, themePass))
						{
							num5++;
						}
					}
					MkLabel(panel, themeSec[themePass] + "  ·  " + num5, T.Tiny, T.Sub, 0, themeY, 400, 18).Top += autoScrollPosition.Y;
					themeY += 20;
					continue;
				}
				int num6 = themeNext++;
				if (InSection(T.Themes[num6], themePass))
				{
					int idx = num6;
					ThemeTile themeTile = Place(panel, new ThemeTile(num6, Pal(num6)), themeK % num * (num3 + num2), themeY + themeK / num * (num4 + num2), num3, num4);
					themeTile.Top += autoScrollPosition.Y;
					themeTile.Click += (object param0, EventArgs param1) =>
					{
						PickThemeTile(idx);
					};
					themeTile.Selected = T.Themes[num6].Name == (T.Themes[num6].Dark ? cfg.ThemeDark : cfg.ThemeLight);
					themeTiles.Add(themeTile);
					themeK++;
					n--;
				}
			}
			return true;
		}
		finally
		{
			panel.ResumeLayout(performLayout: false);
		}
	}

	private void EnsureThemeGrid()
	{
		if (themeBuildTimer != null)
		{
			themeBuildTimer.Stop();
			themeBuildTimer.Dispose();
			themeBuildTimer = null;
			while (ThemeGridStep(1000))
			{
			}
		}
	}

	private static bool InSection(T.Def d, int pass)
	{
		if (pass == 7)
		{
			return d.Simple;
		}
		if (d.Simple)
		{
			return false;
		}
		switch (pass)
		{
		case 2:
			return d.Group == "karakter";
		case 3:
			return d.Group == "mor";
		case 4:
			return d.Group == "cyber";
		case 5:
			return d.Group == "anime";
		case 6:
			return d.Group == "dragon";
		default:
			if (d.Group == null)
			{
				return d.Dark == (pass == 0);
			}
			return false;
		}
	}

	private void PickThemeTile(int idx)
	{
		bool flag = idx == T.Theme;
		cfg.PickTheme(idx);
		cfg.Save();
		if (!flag)
		{
			SwitchTheme(cfg.Theme);
		}
		else
		{
			RefreshThemePage();
		}
	}

	private void RefreshThemePage()
	{
		if (btnDark == null)
		{
			return;
		}
		btnDark.Sub = cfg.ThemeDark;
		btnLight.Sub = cfg.ThemeLight;
		btnDark.Selected = cfg.IsDark;
		btnLight.Selected = !cfg.IsDark;
		btnDark.Invalidate();
		btnLight.Invalidate();
		foreach (ThemeTile themeTile in themeTiles)
		{
			themeTile.Selected = T.Themes[themeTile.Idx].Name == (T.Themes[themeTile.Idx].Dark ? cfg.ThemeDark : cfg.ThemeLight);
			themeTile.Invalidate();
		}
	}

	private Panel BuildGame()
	{
		Panel panel = NewPage();
		Header(panel, "Oyun & Performans", "Oyun açılınca mod, watt, OC, fan, öncelik ve ağ birlikte ayarlanır.  Oyun içi panel: Shift+F2");
		int num = (CW - 24) / 3;
		profCards = new ProfileCard[Profiles.Length];
		for (int i = 0; i < Profiles.Length; i++)
		{
			int k = i;
			profCards[i] = Place(panel, new ProfileCard(Profiles[i]), 30 + i % 3 * (num + 12), 66 + i / 3 * 120, num, 110);
			profCards[i].Click += (object param0, EventArgs param1) =>
			{
				SetDefaultProfile(k);
			};
		}
		SettingRow settingRow = Place(panel, new SettingRow("Oyun açılınca profili otomatik uygula", "Oyun algılanınca profil uygulanır, kapanınca her şey eski haline döner. Pilde \"Pil Oyunu\" kullanılır."), 30, 312, CW, 56);
		tgGameAuto = settingRow.Tg;
		gameAutoRow = settingRow;
		settingRow.LockText = "AI açık: oyunları NEXUS × AI yönetiyor (plan, watt, GPU, OC, ağ). Profil için AI'yi kapatın.";
		settingRow.LockPill = "AI YÖNETİYOR";
		tgGameAuto.On = cfg.AutoGame;
		tgGameAuto.Changed += (object param0, EventArgs param1) =>
		{
			cfg.AutoGame = tgGameAuto.On;
			cfg.Save();
			UpdateModeUi();
		};
		Card card = Place(panel, new Card(), 30, 380, CW, 178);
		card.Title = "OYUNLAR · OYUNA ÖZEL PROFİL";
		FlatBtn flatBtn = Place(card, new FlatBtn("Oyun ekle…"), CW - 16 - 120, 8, 120, 28);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			AddGameExe();
		};
		FlatBtn flatBtn2 = Place(card, new FlatBtn("Oyun tara"), CW - 16 - 120 - 8 - 120, 8, 120, 28);
		if (gameScanBtn == null || gameScanBtn.IsDisposed)
		{
			gameScanBtn = flatBtn2;
		}
		gameScanBtn.Primary = true;
		if (scanning)
		{
			gameScanBtn.Enabled = false;
			gameScanBtn.Text = I18n.L("Taranıyor…");
		}
		gameScanBtn.Click += (object param0, EventArgs param1) =>
		{
			ScanGames();
		};
		Tip(gameScanBtn, "Tüm diskleri ve Steam / Epic / GOG / Ubisoft / EA kütüphanelerini tarar, bulunan oyunları listeye ekler.", "Scans all drives and Steam / Epic / GOG / Ubisoft / EA libraries and adds the games it finds.");
		gameList = new Panel();
		gameList.BackColor = T.Card;
		gameList.AutoScroll = true;
		Place(card, gameList, 16, 40, CW - 26, 130);
		ScanSpinner scanSpinner = Place(card, new ScanSpinner(), 16, 40, CW - 32, 130);
		scanSpinner.Visible = false;
		if (scanView == null || scanView.IsDisposed)
		{
			scanView = scanSpinner;
		}
		Card card2 = Place(panel, new Card(), 30, 570, CW, 96);
		card2.Title = "SON OYUN OTURUMU";
		gameLast = MkLabel(card2, "", T.Small, T.Sub, 16, 30, CW - 32 - 140, 60);
		FlatBtn histBtn = Place(card2, new FlatBtn("Oyun karnesi"), CW - 16 - 120, 34, 120, 32);
		histBtn.Click += (object param0, EventArgs param1) =>
		{
			using GameHistoryForm f = new GameHistoryForm(GameHistory.Load());
			f.ShowDialog(this);
		};
		Tip(histBtn, "Oynadığın oyunların FPS, sıcaklık ve sınır bilgisi; önceki oturumla karşılaştırmalı.", "FPS, temperature and limits of your sessions, compared with the previous one.");
		RefreshGamePage();
		return panel;
	}

	private void SetDefaultProfile(int k)
	{
		if (Profiles[k].Ai && !cfg.AiOn)
		{
			info.Set("AI kapalı · NEXUS × AI menüsünden AI'yi açın.", T.Amber);
			ShowPage(12);
			return;
		}
		if (!Profiles[k].Ai && cfg.AiOn)
		{
			info.Set("AI açık: oyunları NEXUS × AI yönetiyor · profil seçmek için NEXUS × AI menüsünden AI'yi kapatın.", T.Amber);
			return;
		}
		cfg.XS("gprof", k.ToString());
		cfg.Save();
		if (gameRunning && gameName != null)
		{
			if (profActive != null)
			{
				EndProfile(restoreMode: false);
			}
			if (Profiles[k].Ai)
			{
				if (!cfg.AiOn)
				{
					SetAi(on: true);
				}
			}
			else
			{
				ApplyProfile(k, gameName);
			}
		}
		RefreshGamePage();
		info.Set("Varsayılan oyun modu: " + Profiles[k].Name, Profiles[k].Accent);
	}

	private void RefreshGamePage()
	{
		RefreshGamesCard();
		if (profCards == null)
		{
			return;
		}
		int num = cfg.XI("gprof", 0);
		if (gameAutoRow != null)
		{
			gameAutoRow.Locked = cfg.AiOn;
		}
		for (int i = 0; i < profCards.Length; i++)
		{
			profCards[i].Locked = (cfg.AiOn ? (!Profiles[i].Ai) : Profiles[i].Ai);
			profCards[i].AiOff = !cfg.AiOn;
			profCards[i].Cursor = (profCards[i].Locked ? Cursors.No : Cursors.Hand);
			profCards[i].Selected = (cfg.AiOn ? Profiles[i].Ai : (i == num));
			profCards[i].Active = profActive != null && profIdx == i;
			profCards[i].Invalidate();
		}
		while (gameList.Controls.Count > 0)
		{
			gameList.Controls[0].Dispose();
		}
		List<string> list = new List<string>(gameSet);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		int num2 = 0;
		foreach (string item in list)
		{
			string g = item;
			int num3 = cfg.XI("gp_" + g.ToLowerInvariant(), -1);
			ListRow listRow = new ListRow(g, null);
			listRow.Location = new Point(0, num2);
			listRow.Size = new Size(gameList.Width - U.S(20f), U.S(32f));
			string text;
			if (cfg.AiOn)
			{
				text = "AI yönetiyor";
			}
			else
			{
				text = ((num3 < 0) ? ("Varsayılan (" + Profiles[num].Name + ")") : Profiles[num3].Name);
			}
			FlatBtn flatBtn = new FlatBtn(text);
			flatBtn.Size = new Size(U.S(200f), U.S(26f));
			flatBtn.Location = new Point(listRow.Width - U.S(200f) - U.S(40f), U.S(3f));
			if (num3 >= 0)
			{
				flatBtn.Primary = true;
				flatBtn.Accent = Profiles[num3].Accent;
			}
			flatBtn.Enabled = !cfg.AiOn;
			flatBtn.Click += (object param0, EventArgs param1) =>
			{
				int num4 = cfg.XI("gp_" + g.ToLowerInvariant(), -1);
				int num5 = ((num4 + 1 >= Profiles.Length) ? (-1) : (num4 + 1));
				if (num5 < 0)
				{
					cfg.XR("gp_" + g.ToLowerInvariant());
				}
				else
				{
					cfg.XS("gp_" + g.ToLowerInvariant(), num5.ToString());
				}
				cfg.Save();
				RefreshGamePage();
			};
			FlatBtn flatBtn2 = new FlatBtn("×");
			flatBtn2.Size = new Size(U.S(30f), U.S(26f));
			flatBtn2.Location = new Point(listRow.Width - U.S(34f), U.S(3f));
			flatBtn2.Click += (object param0, EventArgs param1) =>
			{
				RemoveGame(g);
			};
			listRow.Controls.Add(flatBtn);
			listRow.Controls.Add(flatBtn2);
			Tip(flatBtn, "Tıkla: bu oyunun profilini değiştir (Varsayılan → eSpor → AAA → … )", "Click: change this game's profile");
			gameList.Controls.Add(listRow);
			num2 += U.S(36f);
		}
		string text2 = "";
		try
		{
			string path = Path.Combine(U.AppDir, "son_analiz.txt");
			if (File.Exists(path))
			{
				text2 = File.ReadAllText(path, Encoding.UTF8).Trim();
			}
		}
		catch
		{
		}
		gameLast.Text = ((profActive != null) ? ("Şu an: " + gameName + " → " + profActive + "\n") : "") + ((text2.Length > 0) ? text2 : "Henüz kayıtlı oyun oturumu yok. Bir oyun oynayınca sıcaklık / watt / frekans özeti burada görünür.");
	}

	private List<string> MergeScan(List<OyunTara.Bulunan> l, out int silinen)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (OyunTara.Bulunan item in l)
		{
			hashSet.Add(item.Exe);
		}
		List<string> list = new List<string>();
		HashSet<string> hashSet2 = new HashSet<string>(gameSet, StringComparer.OrdinalIgnoreCase);
		silinen = 0;
		string[] oldDefaultGames = Cfg.OldDefaultGames;
		foreach (string text in oldDefaultGames)
		{
			if (hashSet2.Contains(text) && !hashSet.Contains(text) && !IsRunningGame(text))
			{
				hashSet2.Remove(text);
				silinen++;
			}
		}
		HashSet<string> hashSet3 = GameSkipSet();
		foreach (string item2 in hashSet)
		{
			if (!hashSet2.Contains(item2) && !hashSet3.Contains(item2))
			{
				hashSet2.Add(item2);
				list.Add(item2);
			}
		}
		gameSet = hashSet2;
		List<string> list2 = new List<string>(hashSet2);
		list2.Sort(StringComparer.OrdinalIgnoreCase);
		cfg.Games = string.Join(", ", list2.ToArray());
		cfg.Save();
		RefreshGamePage();
		RefreshGamesCard();
		RefreshFrameGen();
		return list;
	}

	// Taramada bulunan ama kullanıcının daha önce listeden kaldırdığı oyunlar.
	private static List<string> SkippedFound(List<OyunTara.Bulunan> l, HashSet<string> listed, HashSet<string> skip)
	{
		List<string> list = new List<string>();
		foreach (OyunTara.Bulunan item in l)
		{
			if (skip.Contains(item.Exe) && !listed.Contains(item.Exe) && !list.Contains(item.Exe))
			{
				list.Add(item.Exe);
			}
		}
		return list;
	}

	private static bool IsRunningGame(string exe)
	{
		try
		{
			return Process.GetProcessesByName(exe).Length > 0;
		}
		catch
		{
			return false;
		}
	}

	private void PruneOldGamesOnce()
	{
		if (cfg.X("v6games", "") == "1" || Program.ShotDir != null || DemoMode)
		{
			return;
		}
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 30000
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			t.Stop();
			t.Dispose();
			if (!scanning)
			{
				U.Bg((object obj2) =>
				{
					List<OyunTara.Bulunan> l = null;
					try
					{
						Thread.CurrentThread.Priority = ThreadPriority.Lowest;
						l = OyunTara.Tara(90);
					}
					catch
					{
					}
					if (l != null)
					{
						UI(() =>
						{
							MergeScan(l, out var _);
							cfg.XS("v6games", "1");
							cfg.Save();
						});
					}
				});
			}
		};
		t.Start();
	}

	private void ScanGames()
	{
		if (scanning)
		{
			return;
		}
		scanning = true;
		gameScanBtn.Enabled = false;
		gameScanBtn.Text = I18n.L("Taranıyor…");
		scanView.Start();
		scanView.Visible = true;
		scanView.BringToFront();
		System.Windows.Forms.Timer prog = new System.Windows.Forms.Timer
		{
			Interval = 120
		};
		prog.Tick += (object param0, EventArgs param1) =>
		{
			scanView.Line = OyunTara.Simdi;
			scanView.Found = OyunTara.Sayi;
		};
		prog.Start();
		U.Bg((object param0) =>
		{
			List<OyunTara.Bulunan> l = null;
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
				l = OyunTara.Tara(90);
			}
			catch
			{
			}
			UI(() =>
			{
				prog.Stop();
				prog.Dispose();
				scanning = false;
				scanView.Stop();
				scanView.Visible = false;
				gameScanBtn.Enabled = true;
				gameScanBtn.Text = I18n.L("Oyun tara");
				if (l == null)
				{
					info.Set("Oyun taraması başarısız oldu", T.Red);
				}
				else
				{
					// Kaldırılmış oyunlar eskiden sessizce atlanıp "zaten listede" deniyordu. Liste boşsa kullanıcı onları
					// geri istiyordur; değilse sorulur. Açılıştaki otomatik tarama kaldırılanlara dokunmaz.
					List<string> skipped = SkippedFound(l, gameSet, GameSkipSet());
					if (skipped.Count > 0 && (gameSet.Count == 0 || GhostBox.Ask(this, "Oyun tara", "\u200b" + I18n.L("Daha önce listeden kaldırdığın oyunlar da bulundu:") + "\n\n" + string.Join(", ", skipped.ToArray()) + "\n\n" + I18n.L("Listeye geri eklensin mi?"), "Geri ekle", "Eklenmesin", MessageBoxIcon.Question)))
					{
						HashSet<string> skipSet = GameSkipSet();
						skipSet.ExceptWith(skipped);
						SaveGameSkip(skipSet);
						skipped.Clear();
					}
					List<string> list = MergeScan(l, out var silinen);
					string result;
					if (list.Count > 0)
					{
						result = list.Count + " oyun eklendi: " + string.Join(", ", list.ToArray());
					}
					else if (l.Count == 0)
					{
						result = "Oyun bulunamadı · \"Oyun ekle…\" ile elle ekleyebilirsin";
					}
					else
					{
						result = l.Count + " oyun bulundu · yeni oyun yok";
					}
					if (skipped.Count > 0)
					{
						result += " · kaldırdığın " + skipped.Count + " oyun eklenmedi";
					}
					// Durum satırı yalnızca Kontrol Paneli'nde görünür: sonuç düğmenin üstünde de kısa süre yazar.
					ScanButtonNote((list.Count > 0) ? (list.Count + " " + I18n.L("oyun eklendi")) : I18n.L("Yeni oyun yok"));
					info.Set(result + ((silinen > 0) ? (" · bilgisayarda olmayan " + silinen + " oyun çıkarıldı") : ""), T.Green);
				}
			});
		});
	}

	private void ScanButtonNote(string text)
	{
		gameScanBtn.Text = text;
		gameScanBtn.Invalidate();
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 4000
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			t.Stop();
			t.Dispose();
			if (!scanning && !gameScanBtn.IsDisposed)
			{
				gameScanBtn.Text = I18n.L("Oyun tara");
				gameScanBtn.Invalidate();
			}
		};
		t.Start();
	}

	private void AddGameExe()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Oyun (*.exe)|*.exe";
		openFileDialog.Title = "Oyunun .exe dosyasını seç";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
			HashSet<string> hashSet = GameSkipSet();
			if (hashSet.Remove(fileNameWithoutExtension))
			{
				SaveGameSkip(hashSet);
				cfg.Save();
			}
			if (!gameSet.Contains(fileNameWithoutExtension))
			{
				HashSet<string> hashSet2 = new HashSet<string>(gameSet, StringComparer.OrdinalIgnoreCase);
				hashSet2.Add(fileNameWithoutExtension);
				gameSet = hashSet2;
				cfg.Games = string.Join(", ", new List<string>(gameSet).ToArray());
				cfg.Save();
			}
			RefreshGamePage();
			RefreshFrameGen();
		}
	}

	private HashSet<string> GameSkipSet()
	{
		return new HashSet<string>(cfg.X("gameskip", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);
	}

	private void SaveGameSkip(HashSet<string> s)
	{
		List<string> list = new List<string>(s);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		if (list.Count == 0)
		{
			cfg.XR("gameskip");
		}
		else
		{
			cfg.XS("gameskip", string.Join("|", list.ToArray()));
		}
	}

	private void RemoveGame(string g)
	{
		HashSet<string> hashSet = new HashSet<string>(gameSet, StringComparer.OrdinalIgnoreCase);
		hashSet.Remove(g);
		gameSet = hashSet;
		List<string> list = new List<string>(gameSet);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		cfg.Games = string.Join(", ", list.ToArray());
		cfg.XR("gp_" + g.ToLowerInvariant());
		HashSet<string> hashSet2 = GameSkipSet();
		hashSet2.Add(g);
		SaveGameSkip(hashSet2);
		cfg.Save();
		info.Set(g + " oyun listesinden kaldırıldı · \"Oyun ekle…\" ile geri eklenebilir", T.Green);
		RefreshGamePage();
		RefreshFrameGen();
	}

	private bool ExtraGameStart(string name, bool ac)
	{
		if (AegisOn)
		{
			return true;
		}
		return false;
	}

	private void ExtraGameEnd()
	{
		if (profActive != null)
		{
			EndProfile(restoreMode: true);
		}
		RefreshGamePage();
		if (OverlayOpen)
		{
			stCpuT.Reset();
			stGpuT.Reset();
			stCpuW.Reset();
			stGpuW.Reset();
		}
	}

	private void ApplyProfile(int pi, string game)
	{
		GameProfile gameProfile = Profiles[pi];
		bool flag = U.OnAc();
		profIdx = pi;
		profActive = gameProfile.Name;
		if (profPrevMode < 0)
		{
			profPrevMode = curMode;
		}
		profWatt = gameProfile.Watt;
		profFan = gameProfile.Fan;
		SetMode(gameProfile.Mode, save: false);
		if (flag && (gameProfile.OcCore != 0 || gameProfile.OcMem != 0))
		{
			profOc = true;
			int c = gameProfile.OcCore;
			int m = gameProfile.OcMem;
			U.Bg((object param0) =>
			{
				NvOc.Set(c, m);
			});
		}
		if (gameProfile.Hz != 0 && Sys.Refresh(out var cur, out var max))
		{
			int num = ((gameProfile.Hz < 0) ? max : gameProfile.Hz);
			if (cur != num)
			{
				if (profPrevHz < 0)
				{
					profPrevHz = cur;
				}
				Sys.SetRefreshAsync(num);
			}
		}
		if (gameProfile.Timer && !timerResOn)
		{
			timerResOn = true;
			TimerResSync();
		}
		if (gameProfile.Prio != ProcessPriorityClass.Normal)
		{
			ProcessPriorityClass pc = gameProfile.Prio;
			string gname = game;
			U.Bg((object param0) =>
			{
				Thread.Sleep(4000);
				try
				{
					Process[] processesByName = Process.GetProcessesByName(gname);
					foreach (Process process in processesByName)
					{
						try
						{
							process.PriorityClass = pc;
						}
						catch
						{
						}
						process.Dispose();
					}
				}
				catch
				{
				}
			});
		}
		info.Set("Oyun modu: " + gameProfile.Name + " → " + game, gameProfile.Accent);
		try
		{
			Balloon(1500, "NEXUS", game + " → " + gameProfile.Name, ToolTipIcon.Info);
		}
		catch
		{
		}
		RefreshGamePage();
	}

	private void EndProfile(bool restoreMode)
	{
		profActive = null;
		profIdx = -1;
		profWatt = 0;
		profFan = -1;
		if (profOc && !cfg.OcPersist)
		{
			int c = 0;
			int m = 0;
			U.Bg((object param0) =>
			{
				NvOc.Set(c, m);
			});
		}
		profOc = false;
		// Profil OC'yi sıfırladı; AI bir sonraki turda kendi seviyesini yeniden uygulasın.
		aiOcLvl = -1;
		aiOcOn = false;
		aiOcChanged = DateTime.MinValue;
		if (profPrevHz > 0)
		{
			Sys.SetRefreshAsync(profPrevHz);
			profPrevHz = -1;
		}
		ReleaseTimerRes();
		int num = profPrevMode;
		profPrevMode = -1;
		if (restoreMode && num >= 0 && !cfg.AiOn)
		{
			SetMode(num, save: false);
			return;
		}
		ApplyCpuNow();
		ApplyFanAsync();
	}

	private void ReleaseTimerRes()
	{
		timerResOn = false;
		TimerResSync();
	}

	// 0,5 ms zamanlayıcı isteği süreç başına tektir; oyun profili ve akıcılık modu ayrı ayrı ister,
	// gerçek istek ikisinden biri istediği sürece açık kalır.
	private bool timerResApplied;

	private void TimerResSync()
	{
		bool want = timerResOn || smoothTimerRes;
		if (want == timerResApplied)
		{
			return;
		}
		try
		{
			XNative.NtSetTimerResolution(5000u, want, out var _);
			timerResApplied = want;
		}
		catch
		{
		}
	}

	private static List<string> SplitList(string s)
	{
		List<string> list = new List<string>();
		string[] array = (s ?? "").Split(';');
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				list.Add(text.Trim());
			}
		}
		return list;
	}

	private Panel BuildNet()
	{
		Panel panel = NewPage();
		Header(panel, "İnternet Boost", "Oyuna ve seçtiğin uygulamalara ağ önceliği verir, arka planda internet yiyen uygulamaları sınırlar.");
		chipNet = Place(panel, new Chip(), 550, 8, 300, 30);
		chipNet.Set("Ölçülüyor…", T.Dim);
		Card card = Place(panel, new Card(), 30, 66, CW, 96);
		card.Title = "BOOST MODU";
		string[,] array = new string[3, 2]
		{
			{ "Kapalı", "Ağ trafiğine dokunulmaz" },
			{ "Otomatik", "Oyunda oyuna öncelik verir" },
			{ "Özelleştir", "Seçtiğin uygulamalar, her zaman" }
		};
		Color[] array2 = new Color[3]
		{
			T.Dim,
			T.Green,
			T.Purple
		};
		netBtns = new SegBtn[3];
		int num = (CW - 32 - 24) / 3;
		for (int i = 0; i < 3; i++)
		{
			int k = i;
			netBtns[i] = Place(card, new SegBtn(array[i, 0], array[i, 1], array2[i]), 16 + i * (num + 12), 32, num, 54);
			netBtns[i].Click += (object param0, EventArgs param1) =>
			{
				cfg.XS("netmode", k.ToString());
				cfg.Save();
				RefreshNetPage();
				BoostTick();
			};
		}
		tNDown = new StatTile("İNDİRME", T.Green, 100f);
		tNUp = new StatTile("YÜKLEME", T.Cyan, 20f);
		tNPing = new StatTile("GECİKME", T.Amber, 150f);
		tNSig = new StatTile("SİNYAL", T.Blue, 100f);
		tNLink = new StatTile("BAĞLANTI", T.Purple, 2500f);
		StatTile[] array3 = new StatTile[5] { tNDown, tNUp, tNPing, tNSig, tNLink };
		int num2 = (CW - 48) / 5;
		for (int num3 = 0; num3 < array3.Length; num3++)
		{
			Place(panel, array3[num3], 30 + num3 * (num2 + 12), 174, num2, 100);
		}
		Card card2 = Place(panel, new Card(), 30, 286, CW, 318);
		card2.Title = "ÇALIŞAN UYGULAMALAR · ÖNCELİK / SINIR";
		FlatBtn flatBtn = Place(card2, new FlatBtn("Yenile"), CW - 16 - 100, 8, 100, 28);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			ScanApps();
		};
		appList = new Panel();
		appList.BackColor = T.Card;
		appList.AutoScroll = true;
		Place(card2, appList, 16, 40, CW - 26, 270);
		netStatus = MkLabel(panel, "", T.Small, T.Dim, 30, 612, CW, 40);
		RefreshNetPage();
		return panel;
	}

	private void ScanApps()
	{
		if (appList == null)
		{
			return;
		}
		if (Film)
		{
			FillApps(new Dictionary<string, string> { { "chrome", "Google Chrome" }, { "Discord", "Discord" }, { "steam", "Steam" }, { "Spotify", "Spotify" }, { "EpicGamesLauncher", "arka planda" }, { "OneDrive", "arka planda" } });
			return;
		}
		U.Bg((object param0) =>
		{
			Dictionary<string, string> apps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
			{
				"explorer", "ApplicationFrameHost", "TextInputHost", "SystemSettings", "ShellExperienceHost", "SearchHost", "StartMenuExperienceHost", "LockApp", selfName, "dwm",
				"csrss"
			};
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item2 in SplitList(cfg.X("netprio", "")))
			{
				hashSet2.Add(item2);
			}
			foreach (string item3 in SplitList(cfg.X("netlimit", "")))
			{
				hashSet2.Add(item3);
			}
			string[] autoLimit = NetBoost.AutoLimit;
			foreach (string item in autoLimit)
			{
				hashSet2.Add(item);
			}
			try
			{
				Process[] processes = Process.GetProcesses();
				foreach (Process process in processes)
				{
					try
					{
						string processName = process.ProcessName;
						if (!hashSet.Contains(processName) && !apps.ContainsKey(processName))
						{
							if (process.MainWindowHandle != IntPtr.Zero && process.MainWindowTitle.Length > 0)
							{
								// Pencere başlığı kişisel olabilir (belge, sohbet adı): çeviriye ve çeviri servisine girmez.
								apps[processName] = "\u200b" + process.MainWindowTitle;
							}
							else if (hashSet2.Contains(processName))
							{
								apps[processName] = "arka planda";
							}
						}
					}
					catch
					{
					}
					process.Dispose();
				}
			}
			catch
			{
			}
			foreach (string item4 in SplitList(cfg.X("netprio", "")))
			{
				if (!apps.ContainsKey(item4))
				{
					apps[item4] = "çalışmıyor";
				}
			}
			foreach (string item5 in SplitList(cfg.X("netlimit", "")))
			{
				if (!apps.ContainsKey(item5))
				{
					apps[item5] = "çalışmıyor";
				}
			}
			UI(() =>
			{
				FillApps(apps);
			});
		});
	}

	// Dispose öğeyi listeden çıkarır: liste üzerinde dönerken silmek her ikinci satırı bellekte bırakıyordu.
	private static void ClearDispose(Control parent)
	{
		Control[] array = new Control[parent.Controls.Count];
		parent.Controls.CopyTo(array, 0);
		parent.Controls.Clear();
		foreach (Control control in array)
		{
			control.Dispose();
		}
	}

	private void FillApps(Dictionary<string, string> apps)
	{
		if (appList == null || appList.IsDisposed)
		{
			return;
		}
		appList.SuspendLayout();
		ClearDispose(appList);
		List<string> prio = SplitList(cfg.X("netprio", ""));
		List<string> lim = SplitList(cfg.X("netlimit", ""));
		List<string> list = new List<string>(apps.Keys);
		list.Sort((string a, string b) =>
		{
			int num4 = ((!prio.Contains(a)) ? (lim.Contains(a) ? 1 : 2) : 0);
			int num5 = ((!prio.Contains(b)) ? (lim.Contains(b) ? 1 : 2) : 0);
			return (num4 == num5) ? string.Compare(a, b, StringComparison.OrdinalIgnoreCase) : num4.CompareTo(num5);
		});
		int num = 0;
		foreach (string item in list)
		{
			string n = item;
			ListRow listRow = new ListRow(n, apps[n]);
			listRow.Location = new Point(0, num);
			listRow.Size = new Size(appList.Width - U.S(20f), U.S(40f));
			string[] array = new string[3] { "Normal", "Öncelik", "Sınırla" };
			int num2 = (prio.Contains(n) ? 1 : (lim.Contains(n) ? 2 : 0));
			Color[] array2 = new Color[3]
			{
				T.Sub,
				T.Green,
				T.Amber
			};
			for (int num3 = 0; num3 < 3; num3++)
			{
				int k = num3;
				FlatBtn flatBtn = new FlatBtn(array[num3]);
				flatBtn.Size = new Size(U.S(86f), U.S(28f));
				flatBtn.Location = new Point(listRow.Width - (3 - num3) * U.S(92f), U.S(6f));
				if (num3 == num2 && num3 > 0)
				{
					flatBtn.Primary = true;
					flatBtn.Accent = array2[num3];
				}
				flatBtn.Click += (object param0, EventArgs param1) =>
				{
					SetAppNet(n, k);
				};
				listRow.Controls.Add(flatBtn);
			}
			appList.Controls.Add(listRow);
			num += U.S(44f);
		}
		appList.ResumeLayout();
	}

	private void SetAppNet(string n, int state)
	{
		List<string> list = SplitList(cfg.X("netprio", ""));
		List<string> list2 = SplitList(cfg.X("netlimit", ""));
		list.RemoveAll((string x) => x.Equals(n, StringComparison.OrdinalIgnoreCase));
		list2.RemoveAll((string x) => x.Equals(n, StringComparison.OrdinalIgnoreCase));
		switch (state)
		{
		case 1:
			list.Add(n);
			break;
		case 2:
			list2.Add(n);
			break;
		}
		cfg.XS("netprio", string.Join(";", list.ToArray()));
		cfg.XS("netlimit", string.Join(";", list2.ToArray()));
		if (state > 0 && NetMode == 0)
		{
			cfg.XS("netmode", "2");
		}
		cfg.Save();
		ScanApps();
		RefreshNetPage();
		BoostTick();
	}

	private void BoostTick()
	{
		if (boostBusy || Program.ShotDir != null)
		{
			return;
		}
		int num = NetMode;
		if (num == 0 && cfg.AiOn && AiF("ainet"))
		{
			num = 1;
		}
		List<string> prio = new List<string>();
		List<string> lim = new List<string>();
		bool flag = gameRunning && gameName != null;
		string gp = McJava.ProcOf(gameName);
		switch (num)
		{
		case 1:
			if (!flag)
			{
				break;
			}
			prio.Add(gp);
			prio.Add("Discord");
			lim.AddRange(NetBoost.AutoLimit);
			foreach (string item in SplitList(cfg.X("netprio", "")))
			{
				if (!prio.Contains(item))
				{
					prio.Add(item);
				}
			}
			foreach (string item2 in SplitList(cfg.X("netlimit", "")))
			{
				if (!lim.Contains(item2))
				{
					lim.Add(item2);
				}
			}
			break;
		case 2:
			prio = SplitList(cfg.X("netprio", ""));
			lim = SplitList(cfg.X("netlimit", ""));
			if (flag && !prio.Contains(gp))
			{
				prio.Add(gp);
			}
			break;
		}
		if (flag && profActive != null && profIdx >= 0 && Profiles[profIdx].Net && !prio.Contains(gameName))
		{
			prio.Add(gameName);
			if (profIdx == 4)
			{
				prio.Add("obs64");
				prio.Add("Discord");
			}
		}
		lim.RemoveAll((string x) => prio.Contains(x));
		boostBusy = true;
		U.Bg((object param0) =>
		{
			try
			{
				if (prio.Count + lim.Count == 0)
				{
					NetBoost.Clear();
				}
				else
				{
					NetBoost.Apply(prio, lim);
				}
			}
			catch
			{
			}
			finally
			{
				boostBusy = false;
			}
		});
	}

	private void RefreshNetPage()
	{
		if (netBtns != null)
		{
			int netMode = NetMode;
			for (int i = 0; i < 3; i++)
			{
				netBtns[i].Selected = i == netMode;
				netBtns[i].Invalidate();
			}
			if (Film)
			{
				NetUtil.Ssid = I18n.L("Ev ağı");
				NetUtil.Adapter = "Ağ bağdaştırıcısı";
			}
			bool flag = NetUtil.Kind == "Bağlantı yok";
			tNDown.Push(NetUtil.Down / 1000000.0, flag ? "--" : (NetUtil.Down / 1000000.0).ToString((NetUtil.Down < 10000000.0) ? "0.0" : "0"), "Mbps", "toplam " + NetUtil.Bytes(NetUtil.TotalDown));
			tNUp.Push(NetUtil.Up / 1000000.0, flag ? "--" : (NetUtil.Up / 1000000.0).ToString((NetUtil.Up < 10000000.0) ? "0.0" : "0"), "Mbps", "toplam " + NetUtil.Bytes(NetUtil.TotalUp));
			ref Color accent = ref tNPing.Accent;
			Color color;
			if (NetUtil.PingMs < 0.0)
			{
				color = T.Dim;
			}
			else if (NetUtil.PingMs > 80.0)
			{
				color = T.Red;
			}
			else
			{
				color = ((NetUtil.PingMs > 40.0) ? T.Amber : T.Green);
			}
			accent = color;
			tNPing.Push(NetUtil.PingMs, (NetUtil.PingMs < 0.0) ? "--" : NetUtil.PingMs.ToString("0"), "ms", "jitter " + ((NetUtil.Jitter < 0.0) ? "--" : NetUtil.Jitter.ToString("0")) + " · kayıp %" + NetUtil.LossPct.ToString("0"));
			if (NetUtil.Kind == "Wi-Fi" && NetUtil.Signal >= 0)
			{
				tNSig.Push(NetUtil.Signal, NetUtil.Signal.ToString(), "%", NetUtil.Ssid);
			}
			else
			{
				tNSig.Idle((NetUtil.Kind == "Ethernet") ? "Kablo" : "--", NetUtil.Kind);
			}
			double num = ((NetUtil.RxRate > 0.0 && NetUtil.Kind == "Wi-Fi") ? NetUtil.RxRate : ((double)NetUtil.LinkMbps));
			tNLink.Push(num, (num > 0.0) ? num.ToString("0") : "--", "Mbps", (NetUtil.Kind == "Wi-Fi") ? (NetUtil.Radio + ((NetUtil.Channel.Length > 0) ? (" · kanal " + NetUtil.Channel) : "")) : NetUtil.Adapter);
			chipNet.Set(flag ? "Bağlantı yok" : (NetUtil.Kind + ((NetUtil.Ssid.Length > 0 && NetUtil.Kind == "Wi-Fi") ? (" · " + NetUtil.Ssid) : "") + ((NetUtil.PingAvg > 0.0) ? (" · ort. " + NetUtil.PingAvg.ToString("0") + " ms") : "")), flag ? T.Red : T.Green);
			netStatus.Text = "Durum: " + ((netMode == 0) ? "Kapalı" : NetBoost.Status) + ((netMode == 1 && !gameRunning) ? " · oyun bekleniyor" : "") + "\nNot: Windows yalnızca yükleme (upload) hızını sınırlayabilir (2 Mbps). Öncelik DSCP 46 ile işaretlenir; modem destekliyorsa ping'e etkisi olur. Ayarlar yeniden başlatınca kendiliğinden silinir.";
		}
	}

	private Panel BuildClean()
	{
		Panel panel = NewPage();
		Header(panel, "Alan Boşaltma", "Gereksiz dosyaları bul ve sil. Belgelerine, fotoğraflarına ve oyunlarına dokunmaz.");
		drivePanel = new Panel();
		drivePanel.BackColor = T.Bg;
		Place(panel, drivePanel, 30, 66, CW, 70);
		FillDrives();
		if (cleanCats == null)
		{
			cleanCats = Cleaner.Cats();
			Cleaner.LoadKept(cfg.X("cleankeep", ""));
		}
		cleanRows.Clear();
		cleanTgs.Clear();
		Card card = Place(panel, new Card(), 30, 146, CW, 44 + cleanCats.Count * 44);
		card.Title = "TEMİZLENEBİLECEKLER";
		for (int i = 0; i < cleanCats.Count; i++)
		{
			CleanCat c = cleanCats[i];
			ListRow listRow = Place(card, new ListRow(c.Name, c.Desc), 16, 34 + i * 44, CW - 32, 40);
			listRow.TextLeft = 64;
			Toggle tg = new Toggle();
			tg.Location = new Point(U.S(10f), U.S(8f));
			tg.On = c.On;
			tg.Changed += (object param0, EventArgs param1) =>
			{
				c.On = tg.On;
				UpdateCleanTotal();
			};
			listRow.Controls.Add(tg);
			FlatBtn det = Place(listRow, new FlatBtn("Ayrıntı"), CW - 32 - 92, 6, 82, 28);
			int idx = i;
			det.Click += (object param0, EventArgs param1) =>
			{
				ShowCleanDetail(idx);
			};
			cleanRows.Add(listRow);
			cleanTgs.Add(tg);
			UpdateCleanRow(i);
		}
		int num = 190 + cleanCats.Count * 44 + 12;
		cleanTotal = MkLabel(panel, "", T.Bold, T.Text, 30, num + 8, CW - 540 - 10, 22);
		FlatBtn flatBtn = Place(panel, new FlatBtn("Windows Disk Temizleme"), CW + 30 - 200 - 130 - 210, num, 200, 36);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			try
			{
				Process.Start("cleanmgr.exe", "/d C:");
			}
			catch
			{
			}
		};
		scanBtn = Place(panel, new FlatBtn("Yeniden tara"), CW + 30 - 200 - 130, num, 120, 36);
		scanBtn.Click += (object param0, EventArgs param1) =>
		{
			StartCleanScan();
		};
		cleanBtn = Place(panel, new FlatBtn("Seçilenleri temizle"), CW + 30 - 200, num, 200, 36);
		cleanBtn.Primary = true;
		cleanBtn.Click += (object param0, EventArgs param1) =>
		{
			DoClean();
		};
		UpdateCleanTotal();
		return panel;
	}

	private void FillDrives()
	{
		if (drivePanel == null)
		{
			return;
		}
		ClearDispose(drivePanel);
		List<DriveInfo> list = new List<DriveInfo>();
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			foreach (DriveInfo driveInfo in drives)
			{
				if (driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady)
				{
					list.Add(driveInfo);
				}
			}
		}
		catch
		{
		}
		int num = Math.Max(1, Math.Min(3, list.Count));
		int num2 = (CW - (num - 1) * 12) / num;
		for (int j = 0; j < list.Count && j < 3; j++)
		{
			DriveBar driveBar = Place(drivePanel, new DriveBar(), j * (num2 + 12), 0, num2, 70);
			string text = "";
			try
			{
				text = list[j].VolumeLabel;
			}
			catch
			{
			}
			driveBar.Name = list[j].Name.TrimEnd('\\') + ((text.Length > 0) ? ("  " + text) : "");
			try
			{
				driveBar.Total = list[j].TotalSize;
				driveBar.Free = list[j].AvailableFreeSpace;
			}
			catch
			{
			}
		}
	}

	private void UpdateCleanRow(int i)
	{
		if (i < cleanRows.Count)
		{
			CleanCat cleanCat = cleanCats[i];
			ListRow listRow = cleanRows[i];
			ref string right = ref listRow.Right;
			string text;
			if (cleanCat.Size >= 0)
			{
				text = Cleaner.Size(cleanCat.Size);
			}
			else
			{
				text = (cleanBusy ? "taranıyor…" : "--");
			}
			right = text;
			ref Color rightColor = ref listRow.RightColor;
			Color color;
			if (cleanCat.Size > 1073741824)
			{
				color = T.Red;
			}
			else
			{
				color = ((cleanCat.Size > 104857600) ? T.Amber : T.Text);
			}
			rightColor = color;
			listRow.Sub = ((cleanCat.Note.Length > 0) ? cleanCat.Note : (cleanCat.Desc + ((cleanCat.Files > 0) ? (" · " + cleanCat.Files + " dosya") : "")));
			listRow.Invalidate();
		}
	}

	private void UpdateCleanTotal()
	{
		if (cleanTotal == null)
		{
			return;
		}
		long num = 0L;
		foreach (CleanCat cleanCat in cleanCats)
		{
			if (cleanCat.On && cleanCat.Size > 0)
			{
				num += cleanCat.Size;
			}
		}
		cleanTotal.Text = "Seçili: " + Cleaner.Size(num) + " boşaltılabilir";
	}

	private void ShowCleanDetail(int i)
	{
		if (cleanBusy)
		{
			info.Set("Tarama sürüyor · bitince Ayrıntı'yı yeniden aç", T.Amber);
			return;
		}
		CleanCat c = cleanCats[i];
		if (c.Kind == 1)
		{
			try
			{
				Process.Start("explorer.exe", "shell:RecycleBinFolder");
			}
			catch
			{
			}
			return;
		}
		if (c.Size < 0)
		{
			StartCleanScan();
			return;
		}
		using CleanDetailForm f = new CleanDetailForm(c);
		f.ShowDialog(this);
		if (f.KeepChanged)
		{
			cfg.XS("cleankeep", Cleaner.SaveKept());
			cfg.Save();
			Cleaner.Recount(c);
			UpdateCleanRow(i);
			UpdateCleanTotal();
		}
	}

	private void StartCleanScan()
	{
		if (cleanBusy || cleanCats == null)
		{
			return;
		}
		cleanBusy = true;
		cleanScanned = true;
		foreach (CleanCat cleanCat in cleanCats)
		{
			cleanCat.Size = -1L;
		}
		for (int i = 0; i < cleanRows.Count; i++)
		{
			UpdateCleanRow(i);
		}
		if (scanBtn != null)
		{
			scanBtn.Enabled = false;
		}
		if (cleanBtn != null)
		{
			cleanBtn.Enabled = false;
		}
		U.Bg((object param0) =>
		{
			for (int j = 0; j < cleanCats.Count; j++)
			{
				try
				{
					Cleaner.Scan(cleanCats[j]);
				}
				catch
				{
					cleanCats[j].Size = 0L;
				}
				int k = j;
				UI(() =>
				{
					UpdateCleanRow(k);
					UpdateCleanTotal();
				});
			}
			cleanBusy = false;
			UI(() =>
			{
				if (scanBtn != null)
				{
					scanBtn.Enabled = true;
				}
				if (cleanBtn != null)
				{
					cleanBtn.Enabled = true;
				}
				UpdateCleanTotal();
			});
		});
	}

	private void DoClean()
	{
		if (cleanBusy)
		{
			return;
		}
		List<CleanCat> sel = cleanCats.FindAll((CleanCat c) => c.On && c.Size != 0);
		string what = "";
		foreach (CleanCat s in sel)
		{
			what += "\n•  " + I18n.L(s.Name) + ((s.Size > 0) ? (": " + Cleaner.Size(s.Size)) : "");
		}
		if (sel.Count == 0 || GhostBox.Show(this, "\u200b" + I18n.L("Şunlar kalıcı olarak silinecek (geri alınamaz). Neyin nerede olduğunu Ayrıntı düğmesinden görebilirsin.") + "\n" + what, "NEXUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		cleanBusy = true;
		scanBtn.Enabled = false;
		cleanBtn.Enabled = false;
		cleanTotal.Text = "Temizleniyor…";
		U.Bg((object param0) =>
		{
			long num = 0L;
			foreach (CleanCat item in sel)
			{
				try
				{
					num += Cleaner.Clean(item);
				}
				catch
				{
				}
			}
			foreach (CleanCat item2 in sel)
			{
				try
				{
					Cleaner.Scan(item2);
				}
				catch
				{
				}
			}
			cleanBusy = false;
			long f = num;
			UI(() =>
			{
				for (int i = 0; i < cleanRows.Count; i++)
				{
					UpdateCleanRow(i);
				}
				FillDrives();
				scanBtn.Enabled = true;
				cleanBtn.Enabled = true;
				cleanTotal.Text = Cleaner.Size(f) + " boşaltıldı";
				info.Set("Alan boşaltma: " + Cleaner.Size(f) + " boşaltıldı", T.Green);
			});
		});
	}

	private void RegisterOverlayKey()
	{
		try
		{
			XNative.RegisterHotKey(Handle, 18248, 16388u, 113u);
		}
		catch
		{
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && m.WParam.ToInt32() == 18248)
		{
			try
			{
				ToggleOverlay();
				return;
			}
			catch
			{
				return;
			}
		}
		// WM_ENDSESSION, wParam 0: kapanma iptal edildi, program çalışmaya devam ediyor.
		if (m.Msg == 22 && m.WParam == IntPtr.Zero)
		{
			FanCtl.TakeBack();
		}
		if (m.Msg == 163)
		{
			try
			{
				ToggleFullscreen();
				return;
			}
			catch
			{
				return;
			}
		}
		base.WndProc(ref m);
	}

	private void ToggleOverlay()
	{
		if (OverlayOpen)
		{
			CloseOverlay(anim: true);
		}
		else
		{
			OpenOverlay();
		}
	}

	private void EnsureOverlay()
	{
		if (ovForm != null && !ovForm.IsDisposed)
		{
			return;
		}
		ovForm = new OvForm();
		ovForm.Size = new Size(U.S(420f), U.S(306f));
		ovForm.KeyDown += (object s, KeyEventArgs e) =>
		{
			if (e.KeyCode == Keys.Escape)
			{
				CloseOverlay(anim: true);
			}
		};
		BuildOverlay(ovForm);
		Queue<Control> queue = new Queue<Control>();
		queue.Enqueue(ovForm);
		while (queue.Count > 0)
		{
			Control control = queue.Dequeue();
			try
			{
				_ = control.Handle;
			}
			catch
			{
			}
			foreach (Control control2 in control.Controls)
			{
				queue.Enqueue(control2);
			}
		}
	}

	private void DropOverlay()
	{
		try
		{
			if (ovTimer != null)
			{
				ovTimer.Stop();
				ovTimer.Dispose();
				ovTimer = null;
			}
			OvOpenFlag = false;
			if (ovForm != null && !ovForm.IsDisposed)
			{
				ovForm.Close();
				ovForm.Dispose();
			}
		}
		catch
		{
		}
		ovForm = null;
		ovView = null;
		ovFanBtns = null;
	}

	private Point OvPlace(Screen scr)
	{
		Rectangle rectangle = scr.WorkingArea;
		int num = ovForm.Width;
		int num2 = ovForm.Height;
		int num3 = cfg.XI("ovx", int.MinValue);
		int num4 = cfg.XI("ovy", int.MinValue);
		if (num3 == int.MinValue || num4 == int.MinValue)
		{
			num3 = rectangle.Right - num - U.S(24f);
			num4 = rectangle.Top + U.S(24f);
		}
		else
		{
			Rectangle workingArea = Screen.FromPoint(new Point(num3 + num / 2, num4 + num2 / 2)).WorkingArea;
			if (workingArea.IntersectsWith(new Rectangle(num3, num4, num, num2)))
			{
				rectangle = workingArea;
			}
		}
		num3 = Math.Max(rectangle.Left, Math.Min(rectangle.Right - num, num3));
		num4 = Math.Max(rectangle.Top, Math.Min(rectangle.Bottom - num2, num4));
		return new Point(num3, num4);
	}

	private void OvSavePos()
	{
		try
		{
			if (ovForm != null && !ovForm.IsDisposed)
			{
				cfg.XS("ovx", ovForm.Left.ToString());
				cfg.XS("ovy", ovForm.Top.ToString());
				cfg.Save();
			}
		}
		catch
		{
		}
	}

	private void OpenOverlay()
	{
		if (Program.ShotDir != null)
		{
			return;
		}
		Screen scr;
		try
		{
			scr = Screen.FromHandle(XNative.GetForegroundWindow());
		}
		catch
		{
			scr = Screen.PrimaryScreen;
		}
		Fps.Foreground();
		string text = Native.Foreground(out var fullscreen);
		ovGame = fullscreen && text != null && !text.Equals(Process.GetCurrentProcess().ProcessName, StringComparison.OrdinalIgnoreCase) && text != "explorer";
		EnsureOverlay();
		ovForm.NoAct = ovGame;
		Fps.EnsureRtss();
		int gen = ++ovGen;
		Point final = OvPlace(scr);
		ovForm.Opacity = 0.0;
		ovForm.Location = new Point(final.X, final.Y + U.S(12f));
		stCpuT.Reset();
		stGpuT.Reset();
		stCpuW.Reset();
		stGpuW.Reset();
		OvOpenFlag = true;
		ovForm.Show();
		OvTick();
		if (ovGame)
		{
			ovForm.KeepTop();
		}
		else
		{
			Focus2.Force(ovForm.Handle);
			ovForm.Activate();
		}
		Stopwatch sw = Stopwatch.StartNew();
		System.Windows.Forms.Timer an = new System.Windows.Forms.Timer();
		an.Interval = 15;
		an.Tick += (object param0, EventArgs param1) =>
		{
			double num = Math.Min(1.0, (double)sw.ElapsedMilliseconds / 160.0);
			double num2 = 1.0 - Math.Pow(1.0 - num, 3.0);
			try
			{
				if (gen != ovGen)
				{
					an.Stop();
					an.Dispose();
					return;
				}
				if (ovForm != null && !ovForm.IsDisposed)
				{
					ovForm.Opacity = 0.88 * num2;
					ovForm.Top = final.Y + (int)((double)U.S(12f) * (1.0 - num2));
				}
			}
			catch
			{
			}
			if (num >= 1.0)
			{
				an.Stop();
				an.Dispose();
			}
		};
		an.Start();
		if (ovTimer != null)
		{
			ovTimer.Stop();
			ovTimer.Dispose();
		}
		ovTimer = new System.Windows.Forms.Timer();
		ovTimer.Interval = 1000;
		ovTimer.Tick += (object param0, EventArgs param1) =>
		{
			try
			{
				OvTick();
			}
			catch
			{
			}
		};
		ovTimer.Start();
	}

	private void CloseOverlay(bool anim)
	{
		if (ovForm == null || ovForm.IsDisposed || !ovForm.Visible)
		{
			return;
		}
		if (ovTimer != null)
		{
			ovTimer.Stop();
			ovTimer.Dispose();
			ovTimer = null;
		}
		OvOpenFlag = false;
		OvForm f = ovForm;
		int gen = ++ovGen;
		if (ovGame)
		{
			ovGame = false;
			U.Bg((object param0) =>
			{
				Fps.Osd(null);
			});
		}
		if (!anim)
		{
			try
			{
				f.Hide();
				return;
			}
			catch
			{
				return;
			}
		}
		Stopwatch sw = Stopwatch.StartNew();
		double f2 = 0.88;
		try
		{
			f2 = f.Opacity;
		}
		catch
		{
		}
		System.Windows.Forms.Timer an = new System.Windows.Forms.Timer();
		an.Interval = 15;
		an.Tick += (object param0, EventArgs param1) =>
		{
			double num = Math.Min(1.0, (double)sw.ElapsedMilliseconds / 120.0);
			if (gen != ovGen)
			{
				an.Stop();
				an.Dispose();
			}
			else
			{
				try
				{
					f.Opacity = f2 * (1.0 - num);
				}
				catch
				{
				}
				if (num >= 1.0)
				{
					an.Stop();
					an.Dispose();
					try
					{
						f.Hide();
					}
					catch
					{
					}
				}
			}
		};
		an.Start();
	}

	private void BuildOverlay(OvForm f)
	{
		OvView ovView = new OvView();
		ovView.Dock = DockStyle.Fill;
		f.Controls.Add(ovView);
		this.ovView = ovView;
		ovView.MouseDown += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				try
				{
					Native.DragWindow(f);
				}
				catch
				{
				}
				OvSavePos();
			}
		};
		string[] array = new string[4] { "Otomatik", "Sessiz", "Maksimum", "AI" };
		Color[] array2 = new Color[4]
		{
			T.Blue,
			T.Blue,
			T.Blue,
			T.Red
		};
		ovFanBtns = new SegBtn[4];
		int num = 91;
		for (int num2 = 0; num2 < 4; num2++)
		{
			int k = num2;
			ovFanBtns[num2] = Place(ovView, new SegBtn(array[num2], null, array2[num2]), 16 + num2 * (num + 8), 260, num, 34);
			ovFanBtns[num2].Click += (object param0, EventArgs param1) =>
			{
				if (k == 0)
				{
					SetFanMode(0);
				}
				else if (k == 1)
				{
					SetFanMode(4);
				}
				else if (k == 2)
				{
					SetFanMode(1);
				}
				else
				{
					if (AegisOn)
					{
						info.Set("NEXUS × AEGIS açık: AI kilitli", T.Amber);
						return;
					}
					SetFanAi();
				}
				OvTick();
			};
		}
	}

	private void OvTick()
	{
		if (!OverlayOpen || this.ovView == null)
		{
			return;
		}
		ovTicks++;
		double num = -1.0;
		if (Native.GetSystemTimes(out var idle, out var kernel, out var user))
		{
			long num2 = idle - ovIdle;
			long num3 = kernel - ovKer + (user - ovUsr);
			if (ovKer != 0 && num3 > 0)
			{
				num = Math.Max(0.0, Math.Min(100.0, 100.0 * (double)(num3 - num2) / (double)num3));
			}
			ovIdle = idle;
			ovKer = kernel;
			ovUsr = user;
		}
		if (RyzenSmu.Ready && ovTicks % 2 == 0)
		{
			U.Bg((object param0) =>
			{
				try
				{
					float[] array = RyzenSmu.PmTable(out var _);
					if (array != null)
					{
						cpuW = array[3];
						cpuT = array[17];
						cpuLimS = array[0];
						cpuLimF = array[2];
					}
				}
				catch
				{
				}
			});
		}
		if (HpBios.Available && ovTicks % 3 == 1)
		{
			U.Bg((object param0) =>
			{
				try
				{
					if (HpBios.GetFanRpm(out var cpu, out var gpu))
					{
						lastFanC = cpu;
						lastFanG = gpu;
					}
				}
				catch
				{
				}
			});
		}
		bool flag = !U.OnAc() && curModeV == 0;
		if (!flag && !ovGpuBusy)
		{
			ovGpuBusy = true;
			U.Bg((object param0) =>
			{
				try
				{
					ovGpu = GpuTel.Read();
				}
				catch
				{
				}
				finally
				{
					ovGpuBusy = false;
				}
			});
		}
		GpuSample gpuSample = (flag ? null : ovGpu);
		float num4 = cpuT;
		float num5 = cpuW;
		stCpuT.Add(num4);
		stCpuW.Add(num5);
		if (gpuSample != null)
		{
			stGpuT.Add(gpuSample.Temp);
			stGpuW.Add(gpuSample.Power);
		}
		double num6 = coreFast;
		int num7 = Fps.Foreground();
		OvView ovView = this.ovView;
		if (num7 >= 0)
		{
			ovView.FpsText = num7.ToString();
			ref Color fpsColor = ref ovView.FpsColor;
			Color color;
			if (num7 >= 60)
			{
				color = T.Green;
			}
			else
			{
				color = ((num7 >= 30) ? T.Amber : T.Red);
			}
			fpsColor = color;
			ovView.Head = Fps.LastName;
			ovView.FpsSub = I18n.L((Fps.LastSrc.Length > 0) ? Fps.LastSrc : "Windows ölçümü");
		}
		else
		{
			ovView.FpsText = "--";
			ovView.FpsColor = T.Dim;
			ovView.Head = I18n.L("Oyun algılanmadı");
			ovView.FpsSub = I18n.L("Oyun açılınca FPS burada görünür");
		}
		Color color2;
		if (num4 >= 90f)
		{
			color2 = T.Red;
		}
		else if (num4 >= 80f)
		{
			color2 = T.Amber;
		}
		else
		{
			color2 = ((num4 > 0f) ? T.Green : T.Dim);
		}
		string text = "--";
		string text2 = "--";
		string text3 = "--";
		string text4 = "--";
		Color color3 = T.Dim;
		if (gpuSample != null)
		{
			if (gpuSample.Temp >= 0.0)
			{
				text = gpuSample.Temp.ToString("0") + " °C";
				if (gpuSample.Temp >= 85.0)
				{
					color3 = T.Red;
				}
				else
				{
					color3 = ((gpuSample.Temp >= 75.0) ? T.Amber : T.Green);
				}
			}
			if (gpuSample.Load >= 0.0)
			{
				text2 = "%" + gpuSample.Load.ToString("0");
			}
			if (gpuSample.Power >= 0.0)
			{
				text3 = gpuSample.Power.ToString("0") + " W";
			}
			if (gpuSample.Clock >= 0.0)
			{
				text4 = gpuSample.Clock.ToString("0") + " MHz";
			}
		}
		else if (flag)
		{
			text = I18n.L("uykuda");
		}
		if (Film)
		{
			// Çekimde açık oyun yok: 30.12.2026 Defilade oturumunun ortalaması yazılır.
			ovView.FpsText = "64";
			ovView.FpsColor = T.Green;
			ovView.Head = "Defilade";
			ovView.FpsSub = I18n.L("Windows ölçümü");
		}
		double pingMs = NetUtil.PingMs;
		Color color4;
		if (pingMs < 0.0)
		{
			color4 = T.Dim;
		}
		else if (pingMs > 80.0)
		{
			color4 = T.Red;
		}
		else
		{
			color4 = ((pingMs > 40.0) ? T.Amber : T.Green);
		}
		ovView.K = new string[14]
		{
			"CPU sıcaklık", "CPU güç", "CPU yük", "CPU en hızlı çekirdek", "Fan CPU", "İndirme", "Ping", "GPU sıcaklık", "GPU güç", "GPU yük",
			"GPU saat", "Fan GPU", "Yükleme", "Saat"
		};
		ovView.V = new string[14]
		{
			(num4 > 0f) ? (num4.ToString("0") + " °C") : "--",
			(num5 > 0f) ? (num5.ToString("0") + " W") : "--",
			(num < 0.0) ? "--" : ("%" + num.ToString("0")),
			(num6 > 0.0) ? ((num6 / 1000.0).ToString("0.00") + " GHz") : "--",
			(lastFanC >= 0) ? (lastFanC + " rpm") : "--",
			NetUtil.Rate(NetUtil.Down),
			(pingMs < 0.0) ? "--" : (pingMs.ToString("0") + " ms"),
			text,
			text3,
			text2,
			text4,
			(lastFanG >= 0) ? (lastFanG + " rpm") : "--",
			NetUtil.Rate(NetUtil.Up),
			DateTime.Now.ToString("HH:mm")
		};
		ovView.C = new Color[14]
		{
			color2,
			T.Text,
			T.Text,
			T.Text,
			T.Text,
			T.Green,
			color4,
			color3,
			T.Text,
			T.Text,
			T.Text,
			T.Text,
			T.Cyan,
			T.Text
		};
		ovView.Invalidate();
		if (ovGame)
		{
			ovForm.KeepTop();
			string osd = "NEXUS  |  FPS " + ovView.FpsText + "\nCPU " + ovView.V[0].Replace(" °C", "C") + "  " + ovView.V[1] + "  " + ovView.V[2] + "  " + ovView.V[3] + "\nGPU " + text.Replace(" °C", "C") + "  " + text3 + "  " + text2 + "\nFan " + ovView.V[4] + " / " + ovView.V[11] + "  |  Ping " + ovView.V[6] + "\nShift+F2: kapat";
			U.Bg((object param0) =>
			{
				if (OvOpenFlag)
				{
					Fps.Osd(osd);
				}
			});
		}
		bool fanAiActive = FanAiActive;
		int fanMode = cfg.FanMode;
		bool aegisOn = AegisOn;
		for (int num8 = 0; num8 < ovFanBtns.Length; num8++)
		{
			bool flag2 = ((num8 == 3) ? fanAiActive : (!fanAiActive && num8 switch
			{
				1 => fanMode == 4, 
				0 => fanMode == 0, 
				_ => fanMode == 1, 
			}));
			if (ovFanBtns[num8].Selected != flag2)
			{
				ovFanBtns[num8].Selected = flag2;
				ovFanBtns[num8].Invalidate();
			}
		}
		string text5 = (aegisOn ? "AI · kilitli" : "AI");
		if (ovFanBtns[3].Title != text5)
		{
			ovFanBtns[3].Title = text5;
			ovFanBtns[3].Enabled = !aegisOn;
			ovFanBtns[3].Invalidate();
		}
	}

	private int BuildGpuPrefCard(Panel scroll, int y)
	{
		Card card = Place(scroll, new Card(), 0, y, CW, 250);
		card.Title = "GRAFİK İŞLEMCİ TERCİHİ";
		card.TitleColor = T.Purple;
		MkLabel(card, "Program başına hangi grafik işlemcinin kullanılacağı (Windows ayarı). Değişiklik program yeniden açılınca geçerli olur. Wallpaper Engine'i NVIDIA karta almak dahili grafiği boşaltır, işlemciye daha çok güç kalır.", T.Small, T.Sub, 16, 28, CW - 32 - 150, 36);
		FlatBtn flatBtn = Place(card, new FlatBtn("Program ekle…"), CW - 16 - 140, 26, 140, 30);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			OpenFileDialog d = new OpenFileDialog();
			try
			{
				d.Filter = I18n.L("Program (*.exe)") + "|*.exe";
				d.Title = I18n.L("Grafik işlemci seçilecek programı seç");
				if (d.ShowDialog(this) == DialogResult.OK)
				{
					List<string> list = new List<string>(cfg.X("gpuapps", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
					if (!list.Exists((string x) => x.Equals(d.FileName, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(d.FileName);
					}
					cfg.XS("gpuapps", string.Join("|", list.ToArray()));
					List<string> list2 = new List<string>(cfg.X("gpuhide", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
					list2.RemoveAll((string x) => x.Equals(d.FileName, StringComparison.OrdinalIgnoreCase));
					cfg.XS("gpuhide", string.Join("|", list2.ToArray()));
					cfg.Save();
					RefreshGpuPrefList();
				}
			}
			finally
			{
				if (d != null)
				{
					((IDisposable)d).Dispose();
				}
			}
		};
		gpuPrefList = new Panel();
		gpuPrefList.BackColor = T.Card;
		gpuPrefList.AutoScroll = true;
		Place(card, gpuPrefList, 16, 70, CW - 26, 170);
		RefreshGpuPrefList();
		return 262;
	}

	private void RefreshGpuPrefList()
	{
		if (gpuPrefList == null || gpuPrefList.IsDisposed)
		{
			return;
		}
		while (gpuPrefList.Controls.Count > 0)
		{
			gpuPrefList.Controls[0].Dispose();
		}
		List<string> hide = new List<string>(cfg.X("gpuhide", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
		List<string[]> list = new List<string[]>();
		list.Add(new string[3]
		{
			"NEXUS Performans Merkezi",
			Application.ExecutablePath,
			"1"
		});
		string text = GpuPref.WallpaperEngine();
		if (text != null)
		{
			list.Add(new string[3] { "Wallpaper Engine", text, "1" });
		}
		list.RemoveAll((string[] array4) => hide.Exists((string h) => h.Equals(array4[1], StringComparison.OrdinalIgnoreCase)));
		string[] array = cfg.X("gpuapps", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string p in array)
		{
			if (!list.Exists((string[] array4) => array4[1].Equals(p, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(new string[3]
				{
					Path.GetFileNameWithoutExtension(p),
					p,
					"0"
				});
			}
		}
		string text2 = (HwInfo.HasNvidia ? Regex.Replace(HwInfo.ShortGpu(), "\\s*\\b(Laptop|Notebook|Mobile)\\b.*$", "", RegexOptions.IgnoreCase).Trim() : "");
		string[] opt = new string[3]
		{
			"Otomatik",
			HwInfo.HasAmdGpu ? "Dahili (AMD)" : (HwInfo.HasIntelGpu ? "Dahili (Intel)" : "Dahili"),
			(!HwInfo.HasNvidia) ? "Harici GPU" : ((text2.Length > 0) ? text2 : "NVIDIA")
		};
		Color[] array2 = new Color[3]
		{
			T.Sub,
			T.Green,
			T.Purple
		};
		int val = U.S(110f);
		string[] array3 = opt;
		foreach (string s in array3)
		{
			val = Math.Max(val, TextRenderer.MeasureText(I18n.L(s), T.Bold).Width + U.S(34f));
		}
		val = Math.Min(val, U.S(170f));
		int num3 = U.S(8f);
		int num4 = U.S(34f);
		int num5 = U.S(CW - 26 - 20);
		int num6 = num5 - num4 - num3;
		int num7 = 0;
		foreach (string[] item in list)
		{
			string[] a = item;
			int num8 = GpuPref.Get(a[1]);
			int num9 = num6 - 3 * val - 2 * num3;
			Label label = new Label();
			label.Text = a[0];
			label.Font = T.Bold;
			label.ForeColor = T.Text;
			label.BackColor = T.Card;
			label.AutoEllipsis = true;
			label.UseMnemonic = false;
			Label label2 = label;
			label2.Location = new Point(0, U.S(num7 + 8));
			label2.Size = new Size(Math.Max(U.S(40f), num9 - U.S(10f)), U.S(20f));
			gpuPrefList.Controls.Add(label2);
			Tip(label2, a[1], a[1]);
			for (int num10 = 0; num10 < 3; num10++)
			{
				int k = num10;
				SegBtn segBtn = new SegBtn(opt[num10], null, array2[num10]);
				segBtn.Selected = num8 == num10;
				segBtn.Size = new Size(val, U.S(34f));
				segBtn.Location = new Point(num9 + num10 * (val + num3), U.S(num7 + 2));
				segBtn.Click += (object param0, EventArgs param1) =>
				{
					bool flag = GpuPref.Set(a[1], k);
					info.Set(flag ? (a[0] + ": " + opt[k] + " · program yeniden açılınca geçerli") : "Grafik tercihi kaydedilemedi", flag ? T.Green : T.Red);
					RefreshGpuPrefList();
				};
				gpuPrefList.Controls.Add(segBtn);
			}
			FlatBtn flatBtn = new FlatBtn("×");
			flatBtn.Size = new Size(num4, U.S(34f));
			flatBtn.Location = new Point(num5 - num4, U.S(num7 + 2));
			flatBtn.Click += (object param0, EventArgs param1) =>
			{
				RemoveGpuPrefApp(a[0], a[1], a[2] == "1");
			};
			Tip(flatBtn, "Listeden kaldır (Windows grafik tercihi Otomatik'e döner)", "Remove from list (Windows graphics preference returns to Automatic)");
			gpuPrefList.Controls.Add(flatBtn);
			num7 += 40;
		}
		if (list.Count == 0)
		{
			MkLabel(gpuPrefList, "Liste boş · \"Program ekle…\" ile bir program seç", T.Body, T.Sub, 0, 8, CW - 60, 24);
		}
	}

	private void RemoveGpuPrefApp(string name, string exe, bool builtin)
	{
		bool flag = GpuPref.Set(exe, 0);
		List<string> list = new List<string>(cfg.X("gpuapps", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
		list.RemoveAll((string x) => x.Equals(exe, StringComparison.OrdinalIgnoreCase));
		cfg.XS("gpuapps", string.Join("|", list.ToArray()));
		if (builtin)
		{
			List<string> list2 = new List<string>(cfg.X("gpuhide", "").Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries));
			if (!list2.Exists((string x) => x.Equals(exe, StringComparison.OrdinalIgnoreCase)))
			{
				list2.Add(exe);
			}
			cfg.XS("gpuhide", string.Join("|", list2.ToArray()));
		}
		cfg.Save();
		info.Set(flag ? (name + " listeden kaldırıldı · grafik tercihi Otomatik") : "Grafik tercihi silinemedi", flag ? T.Green : T.Red);
		RefreshGpuPrefList();
	}

	private void CloseWithFx(Action after)
	{
		if (fxRunning)
		{
			return;
		}
		if (!cfg.XB("closefx", def: true) || !Visible || WindowState != FormWindowState.Normal || Program.ShotDir != null)
		{
			Hide();
			if (after != null)
			{
				after();
			}
			return;
		}
		Bitmap bitmap = null;
		try
		{
			bitmap = new Bitmap(Width, Height);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.CopyFromScreen(Location, Point.Empty, Size);
		}
		catch
		{
			bitmap?.Dispose();
			Hide();
			if (after != null)
			{
				after();
			}
			return;
		}
		fxRunning = true;
		CloseOverlay(anim: false);
		if (cfg.XB("splashsnd", def: true))
		{
			CloseSound.Play();
		}
		AshFx ashFx = new AshFx(bitmap, Bounds, T.Red, () =>
		{
			fxRunning = false;
			if (after != null)
			{
				after();
			}
		});
		bitmap.Dispose();
		ashFx.Show();
		Hide();
	}

	private HashSet<string> FgGames()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = cfg.X("fg_games", "").Split('|');
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				hashSet.Add(text.Trim());
			}
		}
		return hashSet;
	}

	private Panel BuildFrameGen()
	{
		Panel panel = NewPage();
		Header(panel, "Kare Oluşturma", "Seçtiğin oyunlarda ek kare üretimi · Lossless Scaling (LSFG 3) · her ekran kartında");
		MkLabel(panel, "ÇARPAN", T.Tiny, T.Sub, 30, 66, 200, 18);
		string[] array = new string[4] { "2x", "3x", "4x", "6x" };
		string[] array2 = new string[4] { "En düşük gecikme", "Dengeli", "Yüksek FPS", "En yüksek FPS" };
		fgMultBtns = new SegBtn[4];
		int num = (CW - 30) / 4;
		for (int i = 0; i < 4; i++)
		{
			int k = i;
			fgMultBtns[i] = Place(panel, new SegBtn(array[i], array2[i], (i == 3) ? T.Red : T.Purple), 30 + i * (num + 10), 86, num, 52);
			fgMultBtns[i].Click += (object param0, EventArgs param1) =>
			{
				cfg.XS("fg_mult", FgMults[k].ToString());
				cfg.Save();
				RefreshFrameGen();
			};
		}
		SettingRow auto = Place(panel, new SettingRow("Seçili oyun açılınca otomatik başlat", "Oyun algılanınca Lossless Scaling açılır, oyun profili hazırlanır ve kare üretimi kendiliğinden başlar"), 30, 150, CW, 56);
		auto.Tg.On = cfg.XB("fg_auto", def: true);
		auto.Tg.Changed += (object param0, EventArgs param1) =>
		{
			cfg.XS("fg_auto", auto.Tg.On ? "1" : "0");
			cfg.Save();
		};
		MkLabel(panel, "OYUNLAR", T.Tiny, T.Sub, 30, 218, 200, 18);
		FlatBtn flatBtn = Place(panel, new FlatBtn("Lossless Scaling'i aç"), 30 + CW - 180, 212, 180, 28);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			string lsExe = FrameGen.LsExe;
			if (lsExe != null)
			{
				try
				{
					Process.Start(new ProcessStartInfo(lsExe)
					{
						UseShellExecute = true,
						WorkingDirectory = Path.GetDirectoryName(lsExe)
					});
				}
				catch
				{
				}
			}
		};
		fgList = new Panel();
		fgList.BackColor = T.Bg;
		fgList.AutoScroll = true;
		fgList.Location = new Point(U.S(30f), U.S(246f));
		fgList.Size = new Size(U.S(CW), U.S(390f));
		panel.Controls.Add(fgList);
		fgStatus = MkLabel(panel, "", T.Small, T.Dim, 30, 644, CW, 20);
		RefreshFrameGen();
		return panel;
	}

	private void RefreshFrameGen()
	{
		if (fgMultBtns == null || fgList == null || fgList.IsDisposed)
		{
			return;
		}
		int num = cfg.XI("fg_mult", 2);
		for (int i = 0; i < 4; i++)
		{
			fgMultBtns[i].Selected = FgMults[i] == num;
			fgMultBtns[i].Invalidate();
		}
		HashSet<string> hashSet = FgGames();
		List<string> list = new List<string>(gameSet);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		fgList.SuspendLayout();
		for (int num2 = fgList.Controls.Count - 1; num2 >= 0; num2--)
		{
			fgList.Controls[num2].Dispose();
		}
		int num3 = 0;
		if (list.Count == 0)
		{
			MkLabel(fgList, "Oyun listesi boş · Ayarlar > Oyunlar > \"Oyun tara\" ile oyunlarını bul", T.Body, T.Sub, 0, 6, CW - 20, 24);
		}
		foreach (string item in list)
		{
			string gg = item;
			bool flag = FrameGen.IsCompetitive(item);
			SettingRow r = Place(fgList, new SettingRow(item, flag ? "Rekabetçi oyun: kare üretimi giriş gecikmesini artırır, önerilmez" : ("Açılınca kare üretimi x" + num)), 0, num3, CW - 20, 50);
			r.Tg.On = hashSet.Contains(item);
			r.Tg.Changed += (object param0, EventArgs param1) =>
			{
				HashSet<string> hashSet2 = FgGames();
				if (r.Tg.On)
				{
					hashSet2.Add(gg);
				}
				else
				{
					hashSet2.Remove(gg);
					U.Bg((object obj) =>
					{
						FrameGen.RemoveProfile(gg);
					});
				}
				cfg.XS("fg_games", string.Join("|", new List<string>(hashSet2).ToArray()));
				cfg.Save();
			};
			num3 += 56;
		}
		fgList.ResumeLayout();
		string lsExe = FrameGen.LsExe;
		Label label = fgStatus;
		string text;
		if (lsExe == null)
		{
			text = I18n.L("Lossless Scaling bulunamadı · Steam'den kurulu olmalı");
		}
		else
		{
			text = ((FrameGen.LastMsg.Length > 0) ? FrameGen.LastMsg : (I18n.L("Lossless Scaling hazır") + (FrameGen.Running ? I18n.L(" · çalışıyor") : "")));
		}
		label.Text = text;
	}

	private void FrameGenOnGame(string name)
	{
		if (!cfg.XB("fg_auto", def: true) || !FgGames().Contains(name))
		{
			return;
		}
		int mult = cfg.XI("fg_mult", 2);
		U.Bg((object param0) =>
		{
			Thread.Sleep(4000);
			FrameGen.OnGame(name, mult);
			UI(() =>
			{
				RefreshFrameGen();
				try
				{
					info.Set(FrameGen.LastMsg, T.Purple);
				}
				catch
				{
				}
			});
		});
	}

	public MainForm(bool trayStart)
	{
		startTray = trayStart;
		cfg = Cfg.Load();
		passive = cfg.XB("pasif", def: false);
		PowerCtl.Adapt();
		if (!cfg.V3Done)
		{
			cfg.AutoGame = true;
			cfg.V3Done = true;
			cfg.Save();
		}
		gameSet = cfg.GameSet();
		LoadLearned();
		lastAc = U.OnAc();
		fanModeV = cfg.FanMode;
		Text = "NEXUS Performans Merkezi";
		FormBorderStyle = FormBorderStyle.None;
		StartPosition = FormStartPosition.CenterScreen;
		AutoScaleMode = AutoScaleMode.None;
		BackColor = T.Bg;
		ForeColor = T.Text;
		Font = T.Body;
		ClientSize = new Size(U.S(1100f), U.S(720f));
		DoubleBuffered = true;
		Icon = MakeIcon();
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
			if (registryKey != null)
			{
				baseMhz = Convert.ToDouble(registryKey.GetValue("~MHz", 3800));
			}
		}
		catch
		{
		}
		BuildUi();
		BuildTray();
		ShowPage(0);
		UpdateModeUi();
		UpdatePowerChip();
		VisibleChanged += (object param0, EventArgs param1) =>
		{
			UpdateLive();
		};
		Resize += (object param0, EventArgs param1) =>
		{
			UpdateLive();
			FalconWake();
		};
		Activated += (object param0, EventArgs param1) =>
		{
			winFocused = true;
			UpdateLive();
			FalconWake();
		};
		Deactivate += (object param0, EventArgs param1) =>
		{
			winFocused = false;
		};
		System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
		timer.Interval = 400;
		timer.Tick += (object param0, EventArgs param1) =>
		{
			if (Program.ShowEvt.WaitOne(0) && !Film)
			{
				ShowApp();
			}
			if (Program.ExitEvt != null && Program.ExitEvt.WaitOne(0))
			{
				ExitNow();
			}
		};
		timer.Start();
		SystemEvents.PowerModeChanged += OnPowerModeChanged;
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		MethodInvoker[] wait;
		lock (uiWait)
		{
			wait = uiWait.ToArray();
			uiWait.Clear();
		}
		foreach (MethodInvoker m in wait)
		{
			BeginInvoke(m);
		}
		try
		{
			int val = 2;
			Native.DwmSetWindowAttribute(Handle, 33, ref val, 4);
		}
		catch
		{
		}
		try
		{
			int val2 = 1;
			Native.DwmSetWindowAttribute(Handle, 20, ref val2, 4);
		}
		catch
		{
		}
		if (initialApplied)
		{
			return;
		}
		initialApplied = true;
		bool shot = Program.ShotDir != null || Program.FsTest;
		bool first = !cfg.FirstRunDone;
		bool v2 = !cfg.V2Done;
		int mode = cfg.Mode;
		U.Bg((object param0) =>
		{
			HwInfo.Detect();
			bool flag = HpBios.Init();
			MaxDefaults();
			NvOc.Init();
			GameLog.Prepare();
			if (!shot || HwInfo.Sim.Count > 0)
			{
				RyzenSmu.Init();
			}
			CoreFreq.BaseMhz = baseMhz;
			CoreFreq.Prepare();
			if (!shot)
			{
				CloseSound.Prepare();
			}
			if (flag && !shot)
			{
				BatTick(force: true);
			}
			if (flag && !shot && Kbd.Init())
			{
				ApplyKbCfg();
				KbFx.Start();
			}
			if (!shot)
			{
				if (first)
				{
					lock (applyLock)
					{
						Sys.CleanupOld();
						Sys.GpuClockReset();
					}
					cfg.FirstRunDone = true;
				}
				if (v2)
				{
					Sys.SetStartup(on: true);
					cfg.V2Done = true;
				}
				if (!cfg.V4Done)
				{
					U.Run("schtasks.exe", "/delete /tn \"OmenPerformans_Baslangic\" /f");
					Sys.SetStartup(on: true);
					cfg.V4Done = true;
				}
				Sys.MigrateTask();
				bool flag2 = false;
				try
				{
					flag2 = CompatAdapt();
				}
				catch
				{
				}
				if (flag2)
				{
					UI(() =>
					{
						try
						{
							ShowCompat(firstTime: true);
						}
						catch
						{
						}
					});
				}
				cfg.Save();
				WriteDiag();
				bool ocWanted = cfg.OcCore != 0 || cfg.OcMem != 0;
				CrashGuard.Info crash = CrashGuard.Check(cfg);
				if (crash != null && crash.New)
				{
					if (ocWanted)
					{
						cfg.XS("ochold", "1");
						string note = (crash.Kind == "dugme") ? "Bilgisayar güç düğmesiyle kapatılmış. Donma olmuş olabilir diye GPU hız aşırtma bekletiliyor; NEXUS penceresini açınca soracağım." : "Bilgisayar düzgün kapanmadan yeniden açılmış. Güvenlik için GPU hız aşırtma uygulanmadı. Geri açmak için GPU sayfasında Uygula'ya bas.";
						UI(() =>
						{
							Balloon(8000, "NEXUS", note, ToolTipIcon.Warning);
						});
					}
					cfg.Save();
				}
				NvOc.Hold = cfg.XB("ochold", def: false);
				if (crash != null && crash.Kind == "dugme" && NvOc.Hold && ocWanted && cfg.X("crashans", "") != crash.Id)
				{
					crashAsk = crash;
					UI(AskCrash);
				}
				if (cfg.OcPersist && !passive && (cfg.OcCore != 0 || cfg.OcMem != 0))
				{
					NvOc.Set(cfg.OcCore, cfg.OcMem);
				}
			}
			UI(() =>
			{
				UpdateBiosUi();
				RefreshGpuPage();
				if (!shot)
				{
					if (passive)
					{
						UpdateModeUi();
						info.Set("NEXUS beklemede: sen bir mod seçene kadar hiçbir ayara dokunmaz", T.Cyan);
					}
					else
					{
						SetMode(mode, save: false);
					}
					StartKeyWatcher();
				}
			});
			Thread thread = new Thread(MonitorLoop);
			thread.IsBackground = true;
			thread.Priority = ThreadPriority.BelowNormal;
			thread.Start();
		});
	}

	protected override void SetVisibleCore(bool value)
	{
		if (startTray && !IsHandleCreated)
		{
			CreateHandle();
			value = false;
		}
		base.SetVisibleCore(value);
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing && !exiting)
		{
			e.Cancel = true;
			CloseWithFx(() =>
			{
				if (!cfg.TrayHintShown)
				{
					cfg.TrayHintShown = true;
					cfg.Save();
					try
					{
						Balloon(2500, "NEXUS", "Uygulama tepside çalışmaya devam ediyor. OMEN tuşu ile tekrar açabilirsin.", ToolTipIcon.Info);
					}
					catch
					{
					}
				}
			});
			return;
		}
		SystemEvents.PowerModeChanged -= OnPowerModeChanged;
		if (e.CloseReason != CloseReason.WindowsShutDown)
		{
			try
			{
				RestoreOnExit();
			}
			catch
			{
			}
		}
		try
		{
			// Stop() kapanışta 2-3 sn bekletiyordu; abonelik süreç bitince zaten düşer.
			if (keyWatcher != null)
			{
				GC.SuppressFinalize(keyWatcher);
			}
		}
		catch
		{
		}
		try
		{
			FanCtl.HandBack();
		}
		catch
		{
		}
		try
		{
			ReleaseGpuClocks();
		}
		catch
		{
		}
		try
		{
			Fps.Osd(null);
		}
		catch
		{
		}
		if (lsPaused)
		{
			lsPaused = false;
			try
			{
				Sys.ResumeLightStudio();
			}
			catch
			{
			}
		}
		tray.Visible = false;
		Cfg.Flush();
		base.OnFormClosing(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		using Pen pen = new Pen(T.Line);
		e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
	}

	private void UpdateLive()
	{
		winLive = Visible && WindowState != FormWindowState.Minimized;
	}

	// Pencere oluşmadan gelen arka plan cevapları burada bekler; eskiden atılıyordu ve örneğin
	// "Windows açılışında başlat" anahtarı görev kurulu olduğu hâlde kapalı görünüyordu.
	private readonly List<MethodInvoker> uiWait = new List<MethodInvoker>();

	private void UI(MethodInvoker m)
	{
		try
		{
			lock (uiWait)
			{
				if (!IsHandleCreated)
				{
					if (!IsDisposed && !Disposing)
					{
						uiWait.Add(m);
					}
					return;
				}
			}
			if (!IsDisposed)
			{
				BeginInvoke(m);
			}
		}
		catch
		{
		}
	}

	private void ShowApp()
	{
		startTray = false;
		bool flag = !Visible || WindowState == FormWindowState.Minimized;
		if (flag)
		{
			try
			{
				Opacity = 0.01;
			}
			catch
			{
			}
		}
		Show();
		if (WindowState == FormWindowState.Minimized)
		{
			WindowState = FormWindowState.Normal;
		}
		Activate();
		BringToFront();
		Focus2.Bring(Handle);
		if (flag)
		{
			FadeIn(170);
			if (crashAsk != null)
			{
				UI(AskCrash);
			}
			return;
		}
		try
		{
			Opacity = 1.0;
		}
		catch
		{
		}
	}

	private CrashGuard.Info crashAsk;

	private bool crashAsking;

	// Güç düğmesiyle kapatmanın iki anlamı var: ekran donmuştur ya da kullanıcı bilerek kapatmıştır. Bunu yalnız o bilir.
	private void AskCrash()
	{
		CrashGuard.Info crash = crashAsk;
		if (crash == null || crashAsking || gameRunning || !Visible || WindowState == FormWindowState.Minimized)
		{
			return;
		}
		crashAsking = true;
		try
		{
			string text = I18n.L("Bilgisayar güç düğmesine basılarak kapatılmış:") + " " + (crash.Button ?? crash.At).ToString("dd.MM HH:mm") + "\n\n" + I18n.L("O sırada ekran donmuş ya da kararmış mıydı? Donduysa GPU hız aşırtma kapalı kalır, değilse geri açılır.");
			DialogResult dialogResult;
			using (GhostBoxForm ghostBoxForm = new GhostBoxForm("\u200b" + text, "Beklenmedik kapanma", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, "Evet, donmuştu", "Hayır, ben kapattım"))
			{
				dialogResult = ghostBoxForm.ShowDialog(this);
			}
			if (dialogResult != DialogResult.Yes && dialogResult != DialogResult.No)
			{
				// Vazgeç: pencere bir sonraki açılışta yeniden sorar.
				return;
			}
			crashAsk = null;
			cfg.XS("crashans", crash.Id);
			CrashGuard.Append("   kullanıcı: " + ((dialogResult == DialogResult.Yes) ? "ekran donmuştu" : "kendisi kapattı"));
			if (dialogResult == DialogResult.No)
			{
				cfg.XS("ochold", "0");
				NvOc.Hold = false;
				if (cfg.OcPersist)
				{
					int core = cfg.OcCore;
					int mem = cfg.OcMem;
					U.Bg((object param0) =>
					{
						NvOc.Set(core, mem);
					});
				}
				info.Set("Not edildi: GPU hız aşırtma ayarın geri açıldı", T.Green);
			}
			else
			{
				info.Set("Not edildi: GPU hız aşırtma kapalı kalıyor · tekrar açmak için GPU sayfasında Uygula'ya bas", T.Amber);
			}
			cfg.Save();
			RefreshGpuPage();
		}
		finally
		{
			crashAsking = false;
		}
	}

	private void ToggleApp()
	{
		if (Visible && WindowState != FormWindowState.Minimized && winFocused)
		{
			Hide();
		}
		else
		{
			ShowApp();
		}
	}

	private void ExitApp()
	{
		CloseWithFx(() =>
		{
			ExitNow();
		});
	}

	// Pencere hiç açılmadıysa (tepside başlangıç) Application.Exit OnFormClosing'i çağırmaz ve temizlik atlanır;
	// bu yüzden önce form açıkça kapatılır.
	private void ExitNow()
	{
		if (exiting)
		{
			return;
		}
		exiting = true;
		tray.Visible = false;
		Close();
		Application.Exit();
	}

	// Çıkışta CPU sınırı, GPU gücü, OC ve güç planı NEXUS'suz hâline döner. Windows kapanırken yapılmaz:
	// donanım sınırları yeniden başlatmada zaten sıfırlanır, kapanma iptal edilirse NEXUS çalışmaya devam eder.
	private void RestoreOnExit()
	{
		if (Program.ShotDir != null || Program.FsTest || DemoMode || (passive && !resetting))
		{
			return;
		}
		// Sıradaki mod değişiklikleri geçersiz; kilit bilerek bırakılmaz, arka plan bir daha donanıma yazamaz.
		Interlocked.Increment(ref applyGen);
		govStop = true;
		bool got = Monitor.TryEnter(applyLock, 6000);
		bool persist = cfg.OcPersist && (cfg.OcCore != 0 || cfg.OcMem != 0);
		NvOc.Release(persist ? cfg.OcCore : 0, persist ? cfg.OcMem : 0);
		PowerCtl.Release();
		if (!got)
		{
			return;
		}
		if (HpBios.Available)
		{
			// HP varsayılanı: BIOS kendi başına kaldığında da ctgp=0, ppab=1 değerine dönüyor (gpu_guc.txt).
			HpBios.SetThermal(0);
			HpBios.SetGpuPower(ctgp: false, ppab: true);
			HpBios.SetCpuPower(0, 0, HpBios.ProfileConcurrent());
		}
		if (RyzenSmu.Ready && smuCapped)
		{
			RestoreHpLimits(PowerCtl.Modes[1]);
		}
	}

	private Icon MakeIcon()
	{
		using Bitmap bitmap = Amblem.IconBitmap(32, T.Red, Color.FromArgb(13, 15, 21));
		// FromHandle tutamağı serbest bırakmaz: her tema değişiminde bir simge sızıyordu.
		IntPtr handle = bitmap.GetHicon();
		try
		{
			using Icon icon = Icon.FromHandle(handle);
			return (Icon)icon.Clone();
		}
		finally
		{
			XNative.DestroyIcon(handle);
		}
	}

	private void StartKeyWatcher()
	{
		if (!cfg.OmenKey || keyWatcher != null)
		{
			return;
		}
		try
		{
			keyWatcher = new ManagementEventWatcher(new ManagementScope("\\\\.\\root\\wmi"), new WqlEventQuery("SELECT * FROM hpqBEvnt WHERE eventData = 8613 AND eventId = 29"));
			keyWatcher.EventArrived += (object param0, EventArrivedEventArgs param1) =>
			{
				UI(() =>
				{
					ToggleApp();
				});
			};
			keyWatcher.Start();
		}
		catch
		{
			keyWatcher = null;
		}
		try
		{
			File.AppendAllText(Path.Combine(U.AppDir, "donanim.txt"), "OMEN tusu dinleyici: " + ((keyWatcher != null) ? "AKTIF (hpqBEvnt 29/8613)" : "BASLATILAMADI") + "\r\n", Encoding.UTF8);
		}
		catch
		{
		}
		U.Bg((object param0) =>
		{
			StringBuilder stringBuilder = new StringBuilder("--- HP BIOS pil/sarj ayarlari\r\n");
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("root\\HP\\InstrumentedBIOS", "SELECT * FROM HP_BIOSEnumeration").Get())
				{
					string text = Convert.ToString(item["Name"]);
					if (Regex.IsMatch(text, "Batt|Charg|Health|Extender|Care|Power", RegexOptions.IgnoreCase))
					{
						string text2 = "";
						try
						{
							if (item["PossibleValues"] is string[] value)
							{
								text2 = string.Join(" | ", value);
							}
						}
						catch
						{
						}
						stringBuilder.AppendLine(text + " = " + Convert.ToString(item["CurrentValue"]) + "   [" + text2 + "]");
					}
				}
			}
			catch (Exception ex)
			{
				stringBuilder.AppendLine("okunamadi: " + ex.Message);
			}
			try
			{
				File.AppendAllText(Path.Combine(U.AppDir, "donanim.txt"), stringBuilder.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		});
	}

	private void StopKeyWatcher()
	{
		ManagementEventWatcher old = keyWatcher;
		keyWatcher = null;
		if (old != null)
		{
			// Stop() 2-3 sn sürebiliyor; arayüzü bekletmesin.
			U.Bg((object param0) =>
			{
				old.Stop();
				old.Dispose();
			});
		}
	}

	private void WriteDiag()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("NEXUS - donanim raporu " + DateTime.Now);
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
				stringBuilder.AppendLine(string.Concat("Board=", registryKey.GetValue("BaseBoardProduct"), " BIOS=", registryKey.GetValue("BIOSVersion"), " Model=", registryKey.GetValue("SystemProductName")));
			}
			catch
			{
			}
			stringBuilder.AppendLine("HP BIOS WMI: " + (HpBios.Available ? "OK" : ("YOK - " + HpBios.InitError)));
			stringBuilder.AppendLine("Islemci: " + HwInfo.CpuName + " · " + HwInfo.Aile + " · SMU=" + (RyzenSmu.Ready ? "OK" : RyzenSmu.Err));
			stringBuilder.AppendLine("Ekran karti: " + string.Join(" + ", HwInfo.Gpus.ToArray()));
			stringBuilder.AppendLine("Profil: " + HpModel.Summary());
			if (HpBios.Available)
			{
				bool t0 = HpBios.Tacho(0, out var r0);
				bool t1 = HpBios.Tacho(1, out var r1);
				stringBuilder.AppendLine("Sicaklik (0x23): kasa=" + HpBios.TempAt(0) + " islemci=" + HpBios.TempAt(1) + " [2]=" + HpBios.TempAt(2) + "  adaptor (0x0F): " + HpBios.Adapter());
				stringBuilder.AppendLine("Devir sayaci (0x11): " + (t0 ? r0.ToString() : "yok") + " / " + (t1 ? r1.ToString() : "yok") + "  klavye turu (0x2B): " + HpBios.KbdType() + "  RGB=" + Kbd.Available);
				stringBuilder.AppendLine("SystemData: " + U.Hex(HpBios.SysData, 16) + "  thermalPolicy=" + HpBios.ThermalPolicy + " mux=" + HpBios.MuxSupported);
				stringBuilder.AppendLine("FanTable: " + HpBios.FanTableHex + "  maxCpu=" + HpBios.MaxCpu + " maxGpu=" + HpBios.MaxGpu);
				stringBuilder.AppendLine("GpuPower: ok=" + HpBios.GetGpuPower(out var ctgp, out var ppab, out var dstate, out var slow) + " ctgp=" + ctgp + " ppab=" + ppab + " dstate=" + dstate + " slow=" + slow);
				stringBuilder.AppendLine("FanRpm: ok=" + HpBios.GetFanRpm(out var cpu, out var gpu) + " cpu=" + cpu + " gpu=" + gpu);
				stringBuilder.AppendLine("GpuMode(0x52): " + HpBios.GetGpuMode());
			}
			stringBuilder.AppendLine("NVAPI: init=" + NvOc.Init() + " get=" + NvOc.Get(out var coreMhz, out var memMhz) + " core=" + coreMhz + " mem=" + memMhz);
			stringBuilder.AppendLine("NVML: " + Nvml.Init());
			Directory.CreateDirectory(U.AppDir);
			File.WriteAllText(Path.Combine(U.AppDir, "donanim.txt"), stringBuilder.ToString(), Encoding.UTF8);
		}
		catch
		{
		}
	}

	private Label MkLabel(Control parent, string text, Font f, Color c, int x, int y, int w, int h)
	{
		Label label = new LLabel();
		label.UseMnemonic = false;
		label.Text = text;
		label.Font = f;
		label.ForeColor = c;
		label.BackColor = ((parent is ArtPanel && ((ArtPanel)parent).HasArt) ? Color.Transparent : parent.BackColor);
		label.Location = new Point(U.S(x), U.S(y));
		label.Size = new Size(U.S(w), U.S(h));
		parent.Controls.Add(label);
		return label;
	}

	private T2 Place<T2>(Control parent, T2 c, int x, int y, int w, int h) where T2 : Control
	{
		Point location = new Point(U.S(x), U.S(y));
		c.Location = location;
		Size size = new Size(U.S(w), U.S(h));
		c.Size = size;
		parent.Controls.Add(c);
		return c;
	}

	private void Header(Panel p, string title, string sub)
	{
		MkLabel(p, title, T.H1, T.Text, 28, 0, 420, 36);
		// Uzun metin (çeviriler) sağdaki düğmelerin altından geçecek kadar aşağı alınır ve sayfa boyunca uzar; yoksa kesiliyordu.
		bool wide = TextRenderer.MeasureText(I18n.L(sub), T.Small).Width > U.S(556f);
		MkLabel(p, sub, T.Small, T.Sub, 30, wide ? 43 : 38, wide ? CW : 560, wide ? 19 : 20).AutoEllipsis = true;
	}

	private void BuildSide()
	{
		ArtPanel artPanel = (ArtPanel)(sidePanel = new ArtPanel(0, 0, 220, 720, sidebar: true));
		artPanel.BackColor = T.Side;
		artPanel.Location = new Point(0, 0);
		artPanel.Size = new Size(U.S(220f), U.S(720f));
		Controls.Add(artPanel);
		Panel panel = new Panel();
		panel.BackColor = T.Line;
		panel.Location = new Point(U.S(220f) - 1, 0);
		panel.Size = new Size(1, U.S(720f));
		artPanel.Controls.Add(panel);
		Logo logo = Place(artPanel, new Logo(), 6, 4, 206, 80);
		logo.MouseDown += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				Native.DragWindow(this);
			}
		};
		string[] array = new string[16]
		{
			"Kontrol Paneli", "Fan & Soğutma", "GPU & Overclock", "Klavye Işığı", "Optimizasyon", "Başlangıç", "Ayarlar", "CPU Güç", "Oyun & Performans", "İnternet Boost",
			"Alan Boşaltma", "Temalar", "NEXUS × AI", "Pil · AEGIS", "Kare Oluşturma", "Akıcılık · FALCON"
		};
		int[] array2 = new int[16]
		{
			0, 3, 4, 5, 9, 10, 12, -1, -1, 7,
			8, 11, 1, 2, -1, 6
		};
		string[] array3 = new string[16]
		{
			"\ue80f", "\ue9ca", "\ue964", "\ue765", "\ue945", "\ue7e8", "\ue713", "\ue9d9", "\ue7fc", "\ue701",
			"\ue74d", "\ue790", "\ue950", "\ue83f", "\ue7fc", "\ue7b3"
		};
		nav = new NavItem[array.Length];
		for (int num = 0; num < array.Length; num++)
		{
			int k = num;
			NavItem navItem = Place(artPanel, new NavItem(array[num], array3[num]), 14, 88 + Math.Max(0, array2[num]) * 40, 192, 36);
			if (array2[num] < 0)
			{
				navItem.Visible = false;
			}
			navItem.Click += (object param0, EventArgs param1) =>
			{
				ShowPageSmooth(k);
			};
			nav[num] = navItem;
		}
		sideStatus = Place(artPanel, new SideStatus(), 14, 608, 192, 94);
	}

	private void BuildTitleBar()
	{
		ArtPanel artPanel = new ArtPanel(0, 0, 880, 720, sidebar: false);
		artPanel.BackColor = T.Bg;
		artPanel.Location = new Point(U.S(220f), 0);
		artPanel.Size = new Size(U.S(880f), U.S(44f));
		artPanel.MouseDown += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				Native.DragWindow(this);
			}
		};
		Controls.Add(artPanel);
		WinBtn winBtn = new WinBtn(close: true);
		winBtn.Location = new Point(artPanel.Width - winBtn.Width - 1, 1);
		winBtn.Click += (object param0, EventArgs param1) =>
		{
			Close();
		};
		artPanel.Controls.Add(winBtn);
		WinBtn winBtn2 = new WinBtn(close: false);
		winBtn2.Location = new Point(winBtn.Left - winBtn2.Width, 1);
		winBtn2.Click += (object param0, EventArgs param1) =>
		{
			WindowState = FormWindowState.Minimized;
		};
		artPanel.Controls.Add(winBtn2);
		Label label = MkLabel(artPanel, "\u200bNEXUS " + U.Version + "  ·  " + HwInfo.ShortModel(), T.Small, T.Dim, 30, 14, 176, 20);
		label.AutoEllipsis = true;
		label.MouseDown += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				Native.DragWindow(this);
			}
		};
		BuildTitleExtras(artPanel, winBtn2.Left);
	}

	private Panel NewPage()
	{
		ArtPanel artPanel = new ArtPanel(0, 44, 880, 720, sidebar: false);
		artPanel.BackColor = T.Bg;
		artPanel.Location = new Point(U.S(220f), U.S(44f));
		artPanel.Size = new Size(U.S(880f) - 1, U.S(676f) - 1);
		artPanel.Visible = false;
		Controls.Add(artPanel);
		return artPanel;
	}

	private Panel BuildDashboard()
	{
		Panel panel = NewPage();
		Header(panel, "Kontrol Paneli", "Bir mod seç: Windows güç planı + HP BIOS termal modu + GPU gücü birlikte ayarlanır.");
		chipGame = Place(panel, new Chip(), 680, 8, 170, 30);
		chipPower = Place(panel, new Chip(), 500, 8, 170, 30);
		chipGame.Set("Oyun yok", T.Dim);
		Mode[] modes = PowerCtl.Modes;
		cards = new ModeCard[modes.Length];
		int num = (CW - 36) / 4;
		for (int i = 0; i < modes.Length; i++)
		{
			int k = i;
			ModeCard modeCard = Place(panel, new ModeCard(modes[i]), 30 + i * (num + 12), 72, num, 186);
			modeCard.Click += (object param0, EventArgs param1) =>
			{
				UserPick(k);
			};
			cards[i] = modeCard;
		}
		MkLabel(panel, "CANLI DURUM", T.Tiny, T.Sub, 30, 276, 200, 18);
		MkLabel(panel, "Telemetri oyun açıkken durur — FPS'e dokunmaz", T.Small, T.Dim, 490, 274, 360, 18).TextAlign = ContentAlignment.TopRight;
		tCpu = new StatTile("CPU KULLANIM", T.Cyan, 100f);
		tClk = new StatTile("CPU FREKANS", T.Purple, 5300f);
		tRam = new StatTile("BELLEK", T.Amber, 100f);
		tFan = new StatTile("FANLAR", T.Blue, 6000f);
		tGpu = new StatTile("GPU KULLANIM", T.Cyan, 100f);
		tGTemp = new StatTile("GPU SICAKLIK", T.Amber, 100f);
		tGPow = new StatTile("GPU GÜÇ", T.Red, 140f);
		tGClk = new StatTile("GPU SAAT", T.Purple, 3000f);
		tCTemp = new StatTile("CPU SICAKLIK", T.Amber, 100f);
		tCPow = new StatTile("CPU GÜÇ", T.Red, 70f);
		StatTile[] array = new StatTile[10] { tCpu, tCTemp, tCPow, tClk, tRam, tGpu, tGTemp, tGPow, tGClk, tFan };
		int num2 = (CW - 48) / 5;
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			Place(panel, array[num3], 30 + num3 % 5 * (num2 + 12), 298 + num3 / 5 * 120, num2, 108);
		}
		aiBar = Place(panel, new AiBar(), 30, 612, CW, 52);
		aiBar.Tg.On = cfg.AiOn;
		aiBar.Set(cfg.AiOn ? "Başlatılıyor…" : "Kapalı — modu sen seçiyorsun", "", cfg.AiOn);
		aiBar.Tg.Changed += (object param0, EventArgs param1) =>
		{
			SetAi(aiBar.Tg.On);
		};
		aiBar.Cursor = Cursors.Hand;
		aiBar.Click += (object param0, EventArgs param1) =>
		{
			ShowPage(12);
		};
		info = Place(panel, new InfoBar(), 30, 546, CW, 54);
		info.RightText = "OMEN tuşu: aç / gizle  ·  kapatınca tepside çalışır";
		info.Notify = ShowToast;
		return panel;
	}

	private Toast toast;

	private void ShowToast(string msg, Color dot)
	{
		if (curPage == 0 || pages == null || curPage >= pages.Length || !Visible || WindowState == FormWindowState.Minimized || exiting || Program.ShotDir != null || !ClickWatch.Recent)
		{
			return;
		}
		if (toast == null || toast.IsDisposed)
		{
			toast = new Toast();
			Controls.Add(toast);
		}
		toast.Pop(msg, dot, pages[curPage].Bounds);
	}

	private Panel BuildFans()
	{
		Panel panel = NewPage();
		Header(panel, "Fan & Soğutma", "HP BIOS üzerinden doğrudan fan kontrolü. Ayarlar 60 sn'de bir tazelenir (BIOS 120 sn'de geri alır).");
		chipBios = Place(panel, new Chip(), 620, 8, 230, 30);
		chipBios.Set("BIOS kontrol ediliyor…", T.Dim);
		int num = (CW - 42) / 4;
		gCpuFan = Place(panel, new Gauge(), 30, 70, num, 196);
		gCpuFan.Label = "CPU FANI";
		gCpuFan.Accent = T.Cyan;
		gGpuFan = Place(panel, new Gauge(), 30 + num + 14, 70, num, 196);
		gGpuFan.Label = "GPU FANI";
		gGpuFan.Accent = T.Purple;
		gTemp = Place(panel, new Gauge(), 30 + 2 * (num + 14), 70, num, 196);
		gTemp.Label = "GPU SICAKLIK";
		gTemp.Accent = T.Amber;
		gTemp.Max = 100.0;
		gTemp.Unit = "°C";
		gCpuTemp = Place(panel, new Gauge(), 30 + 3 * (num + 14), 70, num, 196);
		gCpuTemp.Label = "CPU SICAKLIK";
		gCpuTemp.Accent = T.Amber;
		gCpuTemp.Max = 105.0;
		gCpuTemp.Unit = "°C";
		MkLabel(panel, "FAN MODU", T.Tiny, T.Sub, 30, 280, 90, 18);
		fanTestBtn = Place(panel, new FlatBtn("Fan testi ve rapor"), 124, 272, 150, 24);
		fanTestBtn.Click += (object param0, EventArgs param1) =>
		{
			StartFanTest();
		};
		Tip(fanTestBtn, "Fanları üç hızda dener, sonucu ve donanım bilgisini masaüstüne rapor olarak yazar. Yaklaşık 35 saniye sürer.", "Tries the fans at three speeds and saves a report with the hardware info to the desktop. Takes about 35 seconds.");
		fanStatus = MkLabel(panel, "", T.Small, T.Dim, 430, 278, 420, 18);
		fanStatus.TextAlign = ContentAlignment.TopRight;
		string[,] array = new string[6, 2]
		{
			{ "Otomatik", "Dengeli eğri · serinken en düşük hız" },
			{ "Maksimum", "Tüm fanlar tam hız ~5500 rpm" },
			{ "Manuel", "CPU / GPU fanını sabit hıza al" },
			{ "Akıllı Eğri", "Sıcaklığa göre senin eğrin" },
			{ "AI", "Isı ve yüke göre AI yönetir" },
			{ "Sessiz", "55°C'ye kadar en fazla 2500 rpm" }
		};
		Color[] array2 = new Color[6]
		{
			T.Green,
			T.Red,
			T.Cyan,
			T.Purple,
			T.Amber,
			T.Blue
		};
		fanBtns = new SegBtn[6];
		int num2 = (CW - 50) / 6;
		int[] array3 = new int[6] { 0, 2, 3, 4, 5, 1 };
		for (int i = 0; i < 6; i++)
		{
			int k = i;
			fanBtns[i] = Place(panel, new SegBtn(array[i, 0], array[i, 1], array2[i]), 30 + array3[i] * (num2 + 10), 300, num2, 62);
			if (i < 4)
			{
				fanBtns[i].Click += (object param0, EventArgs param1) =>
				{
					SetFanMode(k);
				};
			}
			else if (i == 4)
			{
				fanBtns[i].Click += (object param0, EventArgs param1) =>
				{
					SetFanAi();
				};
			}
			else
			{
				fanBtns[i].Click += (object param0, EventArgs param1) =>
				{
					SetFanMode(4);
				};
			}
		}
		fanBtns[4].Badge = "ÖNERİLEN";
		fanManual = Place(panel, new Card(), 30, 376, CW, 216);
		((Card)fanManual).Title = "MANUEL HIZ";
		sCpu = Place(fanManual, new Slider(), 16, 40, CW - 32, 50);
		sCpu.Caption = "CPU fanı";
		sCpu.Min = 0;
		sCpu.Max = 100;
		sCpu.Step = 5;
		sCpu.Value = cfg.CpuPct;
		sCpu.Accent = T.Cyan;
		sCpu.Fmt = (int v) => (v > 0) ? ("%" + v + "  ·  " + HpBios.LevelText(FanCtl.Lvl(v, gpu: false))) : (HpModel.ZeroOk ? I18n.L("Kapalı · 0 rpm") : ("%0  ·  " + I18n.L("en düşük hız")));
		sGpu = Place(fanManual, new Slider(), 16, 106, CW - 32, 50);
		sGpu.Caption = "GPU fanı";
		sGpu.Min = 0;
		sGpu.Max = 100;
		sGpu.Step = 5;
		sGpu.Value = cfg.GpuPct;
		sGpu.Accent = T.Purple;
		sGpu.Fmt = (int v) => (v > 0) ? ("%" + v + "  ·  " + HpBios.LevelText(FanCtl.Lvl(v, gpu: true))) : (HpModel.ZeroOk ? I18n.L("Kapalı · 0 rpm") : ("%0  ·  " + I18n.L("en düşük hız")));
		EventHandler sl = (object param0, EventArgs param1) =>
		{
			cfg.CpuPct = sCpu.Value;
			cfg.GpuPct = sGpu.Value;
			FanLater();
		};
		sCpu.Changed += sl;
		sGpu.Changed += sl;
		FlatBtn flatBtn = Place(fanManual, new FlatBtn("İkisini eşitle"), 16, 176, 130, 32);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			sGpu.Value = sCpu.Value;
			sGpu.Invalidate();
			sl(null, null);
		};
		Panel panel2 = new Panel();
		panel2.BackColor = T.Bg;
		fanCurve = Place(panel, panel2, 30, 376, CW, 214);
		curve = Place(fanCurve, new CurveEditor(), 0, 0, CW, 214);
		curve.Ts = (int[])cfg.CurveT.Clone();
		curve.Ps = (int[])cfg.CurveP.Clone();
		curve.Changed += (object param0, EventArgs param1) =>
		{
			cfg.CurveP = (int[])curve.Ps.Clone();
			FanLater();
		};
		fanInfoPanel = Place(panel, new Card(), 30, 376, CW, 214);
		fanInfoLabel = MkLabel(fanInfoPanel, "", T.Body, T.Sub, 18, 18, CW - 36, 180);
		FanCtl.StopOn = true;
		MkLabel(panel, "Serinken (CPU 38°C altı) fanlar durur ya da en düşük hıza iner, 42°C'de NEXUS hızı yeniden yükseltir · CPU 92°C / GPU 85°C'de her modda tam hız", T.Small, T.Dim, 30, 600, CW, 20);
		UpdateFanUi();
		return panel;
	}

	private System.Windows.Forms.Timer fanLater;

	// Sürgü çekilirken her adımda BIOS'a komut gidiyor, komutlar kuyrukta birikiyordu: el durunca bir kez gönderilir.
	private void FanLater()
	{
		if (fanLater == null)
		{
			fanLater = new System.Windows.Forms.Timer
			{
				Interval = 200
			};
			fanLater.Tick += (object param0, EventArgs param1) =>
			{
				fanLater.Stop();
				cfg.Save();
				if (fanModeV == 2 || fanModeV == 3)
				{
					ApplyFanAsync();
				}
			};
		}
		fanLater.Stop();
		fanLater.Start();
	}

	private void UpdateFanUi()
	{
		bool fanAiActive = FanAiActive;
		bool fanLocked = FanLocked;
		int num;
		if (fanAiActive)
		{
			num = -1;
		}
		else
		{
			num = ((fanLocked && cfg.FanMode != 2) ? 4 : cfg.FanMode);
		}
		for (int i = 0; i < fanBtns.Length; i++)
		{
			ref bool selected = ref fanBtns[i].Selected;
			bool flag;
			if (fanAiActive)
			{
				flag = i == 4;
			}
			else
			{
				flag = ((i == 5) ? (num == 4) : (i < 4 && i == num));
			}
			selected = flag;
			ref string badge = ref fanBtns[i].Badge;
			string text;
			if (fanLocked && i != 5 && i != 2)
			{
				text = "KİLİTLİ";
			}
			else
			{
				text = ((i == 4) ? "ÖNERİLEN" : null);
			}
			badge = text;
			fanBtns[i].Invalidate();
		}
		if (fanAiActive)
		{
			fanManual.Visible = false;
			fanCurve.Visible = false;
			fanInfoPanel.Visible = true;
			string[] array = new string[5] { "Otomatik", "Maksimum", "Manuel", "Akıllı Eğri", "Sessiz" };
			int val = EffectiveFanMode();
			fanInfoLabel.Text = I18n.L("Fanları NEXUS × AI yönetiyor · şu an: ") + I18n.L(array[Math.Max(0, Math.Min(4, val))]) + "\n\n" + I18n.L("Serinken fanlar durur ya da en düşük hıza iner (~1800 / 2100 rpm); 60°C altında Sessiz (en fazla 2500 rpm), ısınınca (72°C üstü) ya da oyunda Akıllı Eğri, 88°C üstünde MAX. Sıcaklık yumuşatılır ve mod en az 45 sn korunur: fan inip çıkmaz. Maksimum modda fanlar MAX.") + "\n\n" + I18n.L("Başka bir fan modu seçersen AI fan yönetimini bırakır; NEXUS × AI menüsündeki \"Fan yönetimi\" ile geri açabilirsin.");
			fanStatus.Text = FanCtl.LastMsg;
			return;
		}
		fanManual.Visible = num == 2;
		fanCurve.Visible = num == 3;
		fanInfoPanel.Visible = num == 0 || num == 1 || num == 4;
		if (num == 4)
		{
			fanInfoLabel.Text = "Sessiz: 48°C altında fanlar durur ya da en düşük hıza iner, 52–55°C arasında en fazla 2500 rpm'e çıkar. 55°C üstünde güvenlik için normal eğriye geçer, soğuyunca yine sessize döner.\n\nDevir yükselirken hemen, düşerken 20 sn bekleyerek değişir: fan sesi inip çıkmaz. Gece, film, tarayıcı ve hafif işler için.";
		}
		switch (num)
		{
		case 0:
			fanInfoLabel.Text = "NEXUS'un dengeli eğrisi: serinken en düşük hız, 55°C üstünde sıcaklıkla birlikte artar (65°C'de %70, 85°C'de tam hız). Devir düşerken 20 sn bekler, fan sesi inip çıkmaz.\n\nİpucu: Oyunda sıcaklık 80°C üstüne çıkıyorsa \"Akıllı Eğri\" veya \"Maksimum\" kullan; GPU daha uzun süre yüksek boost'ta kalır = daha stabil FPS.";
			break;
		case 1:
			fanInfoLabel.Text = "Tüm fanlar tam hızda (yaklaşık 5500 rpm). En serin ve en gürültülü ayar.\n\nUzun oyun oturumlarında GPU/CPU'nun ısıdan dolayı hız düşürmesini (throttling) en aza indirir.\nUygulama kapanınca fanlar otomatik olarak BIOS kontrolüne geri döner.";
			break;
		}
		if (cfg.MaxFanInMax && curMode == 3 && num != 1)
		{
			fanStatus.Text = "Maksimum mod aktif → fanlar şu an MAX (Ayarlar'dan değiştirilebilir)";
		}
		else if (fanLocked)
		{
			fanStatus.Text = "NEXUS × AEGIS · pilde: fan Sessiz'de kilitli (Manuel serbest) · " + FanCtl.LastMsg;
		}
		else
		{
			fanStatus.Text = FanCtl.LastMsg;
		}
	}

	private void StartFanTest()
	{
		if (FanTest.Running)
		{
			return;
		}
		if (gameRunning)
		{
			info.Set("Fan testi oyun açıkken yapılmaz", T.Amber);
			return;
		}
		if (HpBios.Available && !GhostBox.Ask(this, "Fan testi", "Fanlar yaklaşık 35 saniye boyunca yavaş, hızlı ve tam hızda çalışacak. Sesin değişip değişmediğine dikkat et; sonunda soracağım.\n\nSonuç, donanım bilgisiyle birlikte masaüstüne rapor olarak kaydedilir.", "Testi başlat", "Vazgeç", MessageBoxIcon.Asterisk))
		{
			return;
		}
		fanTestBtn.Enabled = false;
		U.Bg((object param0) =>
		{
			string verdict = "";
			string log;
			try
			{
				log = FanTest.Run((int p) =>
				{
					UI(() =>
					{
						fanTestBtn.Text = "\u200b" + I18n.L("Test ediliyor") + " · %" + p;
					info.Quiet("Fan testi: %" + p, T.Cyan);
					});
				}, out verdict);
			}
			catch (Exception ex)
			{
				log = "Fan testi hatasi: " + ex.Message + "\r\n";
			}
			WriteDiag();
			UI(() =>
			{
				fanTestBtn.Text = "Fan testi ve rapor";
				fanTestBtn.Enabled = true;
				ApplyFanAsync();
				FinishFanTest(log, verdict);
			});
		});
	}

	private void FinishFanTest(string log, string verdict)
	{
		string heard = "sorulmadi";
		if (HpBios.Available && !HpModel.NoFan)
		{
			heard = GhostBox.Ask(this, "Fan testi", I18n.L(verdict) + ".\n\n" + I18n.L("Fanların hızlanıp yavaşladığını duydun mu?"), "Evet", "Hayır", MessageBoxIcon.Question) ? "evet" : "hayir";
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "NEXUS_rapor.txt");
		try
		{
			string diag = "";
			try
			{
				diag = File.ReadAllText(Path.Combine(U.AppDir, "donanim.txt"), Encoding.UTF8);
			}
			catch
			{
			}
			StringBuilder stringBuilder = new StringBuilder(diag).AppendLine().Append(log);
			stringBuilder.AppendLine("kullanici fanlari duydu: " + heard);
			stringBuilder.AppendLine("mod=" + curMode + " fan modu=" + EffectiveFanMode() + " AI=" + cfg.AiOn + " · son fan iletisi: " + FanCtl.LastMsg);
			stringBuilder.AppendLine("adaptor durumu=" + adapterState + " · enerji tasarrufu=" + EnergySaver.On);
			File.WriteAllText(path, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			info.Set("Rapor masaüstüne kaydedildi: NEXUS_rapor.txt", T.Green);
			try
			{
				System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + path + "\"");
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			info.Set("Rapor yazılamadı: " + ex.Message, T.Red);
		}
	}

	private void SetFanAi()
	{
		LeavePassive();
		if (AegisOn)
		{
			info.Set("NEXUS × AEGIS açık: AI kilitli · fan için Otomatik / Maksimum seç", T.Amber);
			return;
		}
		if (!HpBios.Available)
		{
			info.Set("HP BIOS fan kontrolü kullanılamıyor", T.Red);
			return;
		}
		cfg.XS("aifans", "1");
		cfg.Save();
		aiFanMode = -1;
		aiFanT = -1.0;
		if (!cfg.AiOn)
		{
			SetAi(on: true);
		}
		info.Set("Fanları artık NEXUS × AI yönetiyor", T.Green);
		UpdateFanUi();
		RefreshAiPage();
		ApplyFanAsync();
	}

	// "Her şeyi geri al"dan sonra: kullanıcı bir mod ya da fan ayarı seçene kadar NEXUS sisteme hiç dokunmaz.
	private volatile bool passive;

	private bool resetting;

	private void LeavePassive()
	{
		if (passive && !resetting)
		{
			passive = false;
			cfg.XR("pasif");
			cfg.Save();
		}
	}

	private void FactoryReset()
	{
		if (resetting)
		{
			return;
		}
		if (gameRunning)
		{
			info.Set("Önce oyunu kapat, sonra geri al", T.Amber);
			GhostBox.Show(this, "Oyun açıkken geri alınamaz. Önce oyunu kapat.", "Her şeyi geri al");
			return;
		}
		string text = UndoText();
		GhostBoxForm.NextWidth = 600;
		if (!GhostBox.Ask(this, "Her şeyi geri al", "\u200b" + text, "Geri al ve kapat", "Vazgeç", MessageBoxIcon.Exclamation))
		{
			return;
		}
		resetting = true;
		if (AegisOn)
		{
			AegisSet(on: false);
		}
		if (cfg.AiOn)
		{
			SetAi(on: false);
		}
		KbFx.Enabled = false;
		cfg.KbOn = false;
		cfg.AutoGame = false;
		cfg.GameOc = false;
		cfg.OcPersist = false;
		cfg.OcCore = 0;
		cfg.OcMem = 0;
		cfg.FanMode = 0;
		cfg.CpuFixW = 0;
		cfg.BatterySilent = false;
		cfg.MemClean = false;
		cfg.BatLimit = 100;
		foreach (string key in new string[6] { "netmode", "smooth", "ch_on", "forcemax", "ochold", "aegis" })
		{
			cfg.XS(key, "0");
		}
		foreach (string key2 in new string[4] { "netprio", "netlimit", "gpufixw", "gpuapps" })
		{
			cfg.XR(key2);
		}
		cfg.XS("pasif", "1");
		cfg.Save();
		passive = true;
		curMode = -1;
		curModeV = -1;
		Interlocked.Increment(ref applyGen);
		UpdateModeUi();
		info.Set("Her şey geri alınıyor…", T.Amber);
		U.Bg((object param0) =>
		{
			Vault.Report report;
			// Kapatılan özelliklerin son işleri (Hz, klavye) bitsin.
			Thread.Sleep(2500);
			lock (applyLock)
			{
				NvOc.Set(0, 0);
				NetBoost.Clear();
				report = Vault.RestoreAll(dry: false);
				PowerCtl.Forget();
			}
			Program.WriteUndoReport(report, dry: false);
			UI(() =>
			{
				string text2 = report.ToString();
				if (text2.Length > 1400)
				{
					text2 = text2.Substring(0, 1400) + "…\n" + Program.UndoReportPath;
				}
				if (text2.Trim().Length == 0)
				{
					text2 = I18n.L("Geri alınacak bir değişiklik bulunamadı.");
				}
				GhostBoxForm.NextWidth = 600;
				GhostBox.Show(this, "\u200b" + text2 + "\n" + I18n.L("NEXUS şimdi kapanacak. Yeniden açarsan sen bir mod seçene kadar hiçbir ayara dokunmaz."), (report.Failed.Count == 0) ? "Geri alma tamam" : "Geri alma bitti, bazıları başarısız");
				ExitNow();
			});
		});
	}

	private void SetFanMode(int m)
	{
		LeavePassive();
		if (!HpBios.Available)
		{
			info.Set("HP BIOS fan kontrolü kullanılamıyor", T.Red);
			return;
		}
		if (FanLocked && m != 4 && m != 2)
		{
			string[] array = new string[5] { "Otomatik", "Maksimum", "Manuel", "Akıllı Eğri", "Sessiz" };
			Form owner = (OverlayOpen ? ((Form)ovForm) : ((Form)this));
			if (!GhostBox.Ask(owner, "NEXUS × AEGIS pili koruyor", "Pildeyken AEGIS açık olduğu için fanlar Sessiz modda kilitli; yalnızca Manuel seçilebilir.\n\n\"" + array[Math.Max(0, Math.Min(4, m))] + "\" fan modunu kullanmak için AEGIS'i kapatıp bu modu seçebilirim.", "AEGIS'i kapat ve seç", "Vazgeç", MessageBoxIcon.Asterisk))
			{
				UpdateFanUi();
				return;
			}
			AegisSet(on: false);
		}
		if (FanAiActive)
		{
			cfg.XS("aifans", "0");
			aiFanMode = -1;
			RefreshAiPage();
		}
		cfg.FanMode = m;
		cfg.Save();
		UpdateFanUi();
		ApplyFanAsync();
	}

	private int EffectiveFanMode()
	{
		if (FanLocked)
		{
			if (cfg.FanMode != 2)
			{
				return 4;
			}
			return 2;
		}
		if (aiFanBoost)
		{
			return 1;
		}
		if (profFan >= 0)
		{
			return profFan;
		}
		if (FanAiActive && aiFanMode >= 0)
		{
			return aiFanMode;
		}
		if (!cfg.MaxFanInMax || curMode != 3)
		{
			return cfg.FanMode;
		}
		return 1;
	}

	private void ApplyFanAsync()
	{
		if (passive)
		{
			return;
		}
		int m = EffectiveFanMode();
		bool same = m == fanModeV;
		fanModeV = m;
		int c = cfg.CpuPct;
		int g = cfg.GpuPct;
		int[] ts = (int[])cfg.CurveT.Clone();
		int[] ps = (int[])cfg.CurveP.Clone();
		bool gpuOk = U.OnAc() || curModeV != 0;
		U.Bg((object param0) =>
		{
			if (same)
			{
				FanCtl.Resend();
			}
			else
			{
				FanCtl.Reset();
			}
			double temp = ((m == 3 || m == 4) ? Math.Max(Math.Max(gpuOk ? Nvml.Temp() : (-1.0), HpBios.Temp()), cpuT) : (-1.0));
			FanCtl.Tick(m, c, g, ts, ps, temp);
			UI(() =>
			{
				UpdateFanUi();
			});
		});
	}

	private Panel BuildCpu()
	{
		Panel panel = (cpuPage = NewPage());
		Header(panel, "CPU & GPU Güç", "Watt'ı sabitle, mod planına bırak ya da AI yönetsin. Watt düştükçe sistem serinler ve pil uzar.");
		chipCpu = Place(panel, new Chip(), 550, 8, 300, 30);
		chipCpu.Set("Ölçülüyor…", T.Dim);
		Card card = Place(panel, new Card(), 30, 66, CW, 88);
		card.Title = "ÇALIŞMA ŞEKLİ";
		string[,] array = new string[3, 2]
		{
			{ "Plana göre", "Her mod kendi watt'ı" },
			{ "Sabit watt", "Seçtiğin watt tüm modlarda" },
			{ "AI yönetsin", "Yüke ve ısıya göre, en verimli" }
		};
		Color[] array2 = new Color[3]
		{
			T.Blue,
			T.Amber,
			T.Purple
		};
		cpuWayBtns = new SegBtn[3];
		int num = (CW - 32 - 24) / 3;
		for (int i = 0; i < 3; i++)
		{
			int k = i;
			cpuWayBtns[i] = Place(card, new SegBtn(array[i, 0], array[i, 1], array2[i]), 16 + i * (num + 12), 30, num, 48);
			cpuWayBtns[i].Click += (object param0, EventArgs param1) =>
			{
				SetCpuWay(k);
			};
		}
		Tip(cpuWayBtns[0], "Her mod kendi watt'ını kullanır. İstediğin an buna dönebilirsin.", "Each mode uses its own wattage.");
		Tip(cpuWayBtns[1], "Aşağıda seçtiğin watt'ta sabitler; mod değişse de aynı kalır.", "Locks the wattage you pick below.");
		cpuWayBtns[2].Badge = "ÖNERİLEN";
		Tip(cpuWayBtns[2], "Akıllı Mod açılır; boşta çok az, yoğun işte ve oyunda çok watt verir, ısınınca kendisi düşürür. GPU gücünü de yönetir.", "Smart Mode manages CPU and GPU power.");
		Card card2 = Place(panel, new Card(), 30, 162, CW, 198);
		card2.Title = "CPU WATT (" + HwInfo.ShortCpu() + ")";
		wattBar = Place(card2, new WattBar(), 16, 28, CW - 32, 84);
		wattBar.Value = ((cfg.CpuFixW > 0) ? cfg.CpuFixW : 25);
		wattBar.Changed += (object param0, EventArgs param1) =>
		{
			UpdateCpuSel();
		};
		wattBar.MouseUp += (object param0, MouseEventArgs param1) =>
		{
			SetFixedWatt(wattBar.Value);
		};
		Tip(wattBar, "Çubuğa tıkla / sürükle. Beyaz noktalı çizgi = şu an çekilen watt.", "Click / drag. Dotted line = current draw.");
		wattBtns = new FlatBtn[wattPresets.Length];
		int num2 = (CW - 32 - (wattPresets.Length - 1) * 8) / wattPresets.Length;
		for (int num3 = 0; num3 < wattPresets.Length; num3++)
		{
			int w = wattPresets[num3];
			wattBtns[num3] = Place(card2, new FlatBtn(w + " W"), 16 + num3 * (num2 + 8), 118, num2, 30);
			wattBtns[num3].Click += (object param0, EventArgs param1) =>
			{
				wattBar.Value = w;
				wattBar.Invalidate();
				SetFixedWatt(w);
			};
			Tip(wattBtns[num3], w + " W · " + WattZone(w) + " · sıcaklık sınırı " + TctlFor(w) + "°C", w + " W · " + WattZone(w));
		}
		cpuSel = MkLabel(card2, "", T.Bold, T.Sub, 16, 160, CW - 32, 22);
		Card card3 = Place(panel, new Card(), 30, 368, CW, 198);
		card3.Title = "GPU WATT (" + HwInfo.ShortGpu() + ")";
		gpuBar = Place(card3, new WattBar(), 16, 28, CW - 32, 84);
		gpuBar.Min = 40;
		gpuBar.Max = 125;
		gpuBar.edges = new int[2] { 70, 100 };
		gpuBar.Zones = new string[3] { "EKO · SERİN", "DENGELİ", "EN ÇOK FPS" };
		gpuBar.Snap = new int[5] { 50, 60, 80, 95, 120 };
		gpuBar.Value = ((cfg.XI("gpufixw", 0) > 0) ? cfg.XI("gpufixw", 0) : 95);
		gpuBar.Changed += (object param0, EventArgs param1) =>
		{
			UpdateGpuSel();
		};
		gpuBar.MouseUp += (object param0, MouseEventArgs param1) =>
		{
			SetGpuFixed(gpuBar.Value);
		};
		Tip(gpuBar, "HP BIOS 80 / 95 / 120 W kademelerini verir; 50 ve 60 W saat sınırıyla yaklaşık elde edilir.", "HP BIOS offers 80 / 95 / 120 W; 50 and 60 W are approximated with a clock limit.");
		gpuWBtns = new FlatBtn[gpuPresets.Length];
		int num4 = (CW - 32 - gpuPresets.Length * 8) / (gpuPresets.Length + 1);
		for (int num5 = 0; num5 < gpuPresets.Length; num5++)
		{
			int w2 = gpuPresets[num5];
			gpuWBtns[num5] = Place(card3, new FlatBtn((w2 == 0) ? "Plana göre" : (((w2 < 80) ? "~" : "") + w2 + " W")), 16 + num5 * (num4 + 8), 118, num4, 30);
			gpuWBtns[num5].Click += (object param0, EventArgs param1) =>
			{
				if (w2 > 0)
				{
					gpuBar.Value = w2;
					gpuBar.Invalidate();
				}
				SetGpuFixed(w2);
			};
			string text;
			if (w2 != 0)
			{
				if (w2 == 50)
				{
					text = "Eko · saat sınırı";
				}
				else if (w2 == 60)
				{
					text = "Serin · saat sınırı";
				}
				else if (w2 == 80)
				{
					text = "Temel (TGP)";
				}
				else
				{
					text = ((w2 == 95) ? "Dynamic Boost" : "cTGP + Dynamic Boost · en çok FPS");
				}
			}
			else
			{
				text = "Mod / AI belirler";
			}
			Tip(gpuWBtns[num5], text, text);
		}
		gpuAiBtn = Place(card3, new FlatBtn("AI"), 16 + gpuPresets.Length * (num4 + 8), 118, num4, 30);
		gpuAiBtn.Click += (object param0, EventArgs param1) =>
		{
			SetGpuAi();
		};
		Tip(gpuAiBtn, "AI yönetsin: oyunda darboğaza göre 80 / 95 / 120 W, ısınınca bir kademe düşer, oyun dışında 80 W.", "AI manages it: 80 / 95 / 120 W by bottleneck in games, one step down when hot, 80 W outside games.");
		gpuSel = MkLabel(card3, "", T.Bold, T.Sub, 16, 160, CW - 32, 22);
		SettingRow settingRow = Place(panel, new SettingRow("Zorla tam hız (sabit watt seçiliyken)", "CPU yavaşlamaz, GPU saatleri en yükseğe kilitlenir. Watt bir TAVANDIR: çekilen güç yüke bağlıdır."), 30, 574, CW, 50);
		tgForce = settingRow.Tg;
		tgForce.On = cfg.XB("forcemax", def: false);
		tgForce.Changed += (object param0, EventArgs param1) =>
		{
			cfg.XS("forcemax", tgForce.On ? "1" : "0");
			cfg.Save();
			ApplyCpuNow();
		};
		cpuPlanLbl = MkLabel(panel, "", T.Small, T.Sub, 30, 632, CW - 170, 36);
		FlatBtn flatBtn = Place(panel, new FlatBtn("Plana dön"), 30 + CW - 150, 632, 150, 32);
		flatBtn.Primary = true;
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			cfg.XS("gpufixw", "0");
			SetCpuWay(0);
		};
		Tip(flatBtn, "Sabit CPU ve GPU watt'ını kaldırır, her mod kendi planına döner.", "Removes fixed CPU / GPU wattage.");
		RefreshCpuPage();
		return panel;
	}

	private int CpuWay()
	{
		if (!cfg.AiOn || !cfg.AiWatt)
		{
			if (cfg.CpuFixW <= 0)
			{
				return 0;
			}
			return 1;
		}
		return 2;
	}

	private void SetCpuWay(int way)
	{
		if (CpuCapBlock != null)
		{
			info.Set(CpuCapBlock, T.Amber);
			return;
		}
		if (way == 2)
		{
			if (!cfg.AiOn)
			{
				info.Set("AI kapalı · NEXUS × AI menüsünden AI'yi açın.", T.Amber);
				ShowPage(12);
				return;
			}
			if (!cfg.AiWatt)
			{
				SetAiF("aiwatt", v: true);
			}
			RefreshCpuPage();
			return;
		}
		if (CpuAiLocked)
		{
			info.Set("CPU gücünü şu an AI yönetiyor · NEXUS × AI menüsünden 'CPU güç yönetimi'ni kapatın.", T.Amber);
			return;
		}
		cfg.CpuCap = true;
		switch (way)
		{
		case 0:
			cfg.CpuFixW = 0;
			break;
		case 1:
			cfg.CpuFixW = wattBar.Value;
			break;
		}
		cfg.Save();
		RefreshCpuPage();
		ApplyCpuNow();
	}

	private void SetFixedWatt(int w)
	{
		if (CpuCapBlock != null)
		{
			info.Set(CpuCapBlock, T.Amber);
			RefreshCpuPage();
			return;
		}
		if (CpuAiLocked)
		{
			info.Set("CPU gücünü şu an AI yönetiyor · NEXUS × AI menüsünden 'CPU güç yönetimi'ni kapatın.", T.Amber);
			RefreshCpuPage();
			return;
		}
		cfg.CpuCap = true;
		cfg.CpuFixW = w;
		cfg.Save();
		RefreshCpuPage();
		ApplyCpuNow();
	}

	private void UpdateGpuSel()
	{
		if (gpuSel != null)
		{
			int num = cfg.XI("gpufixw", 0);
			int value = gpuBar.Value;
			string text;
			if (value <= 60)
			{
				text = "Eko / serin (saat sınırı)";
			}
			else if (value <= 80)
			{
				text = "Temel güç (TGP)";
			}
			else
			{
				text = ((value <= 95) ? "Dynamic Boost" : "cTGP + Dynamic Boost · en çok FPS");
			}
			Label label = gpuSel;
			Color foreColor;
			if (num <= 0)
			{
				foreColor = T.Dim;
			}
			else if (value <= 60)
			{
				foreColor = T.Green;
			}
			else
			{
				foreColor = ((value <= 95) ? T.Amber : T.Red);
			}
			label.ForeColor = foreColor;
			gpuSel.Text = ((num > 0) ? "Sabit: " : "Plana göre (seçmek için çubuğa tıkla): ") + ((value < 80) ? "~" : "") + value + " W  ·  " + text;
		}
	}

	private void UpdateCpuSel()
	{
		int value = wattBar.Value;
		Color color;
		if (value <= 25)
		{
			color = T.Green;
		}
		else
		{
			color = ((value <= 45) ? T.Amber : T.Red);
		}
		cpuSel.ForeColor = ((cfg.CpuFixW > 0) ? color : T.Dim);
		cpuSel.Text = ((cfg.CpuFixW > 0) ? "Sabit: " : "Seçili (uygulamak için bırak / tıkla): ") + value + " W  ·  " + WattZone(value) + "  ·  sıcaklık sınırı " + TctlFor(value) + "°C" + ((value > 45) ? "  ·  soğutucu / stand önerilir" : "");
	}

	private void RefreshCpuPage()
	{
		if (cpuWayBtns == null)
		{
			return;
		}
		int num = CpuWay();
		for (int i = 0; i < 3; i++)
		{
			cpuWayBtns[i].Selected = i == num;
			cpuWayBtns[i].Invalidate();
		}
		wattBar.Dim = num != 1;
		for (int j = 0; j < wattBtns.Length; j++)
		{
			wattBtns[j].Primary = num == 1 && wattPresets[j] == cfg.CpuFixW;
			wattBtns[j].Invalidate();
		}
		wattBar.Invalidate();
		UpdateCpuSel();
		StringBuilder stringBuilder = new StringBuilder("Plan: ");
		Mode[] modes = PowerCtl.Modes;
		foreach (Mode mode in modes)
		{
			stringBuilder.Append(((mode.Id == curMode) ? "▸" : "") + I18n.L(mode.Name) + " " + ((mode.CpuW > 0) ? (mode.CpuW + " W") : "HP 65 W") + ((mode.Id < 3) ? "  ·  " : ""));
		}
		cpuPlanLbl.Text = stringBuilder.ToString() + "\n" + num switch
		{
			1 => "Şu an SABİT watt kullanılıyor, plan beklemede.", 
			0 => "Plan kullanılıyor.", 
			_ => "AI yönetiyor (CPU + GPU) · değiştirmek için NEXUS × AI menüsü.", 
		};
		cpuPlanLbl.ForeColor = ((num == 2) ? T.Amber : T.Sub);
		if (CpuCapBlock != null)
		{
			cpuPlanLbl.Text = CpuCapBlock + "\nPlanlar yine çalışır: Windows güç planı + boost ayarı.";
			cpuPlanLbl.ForeColor = T.Amber;
		}
		bool cpuAiLocked = CpuAiLocked;
		bool gpuAiLocked = GpuAiLocked;
		SegBtn obj = cpuWayBtns[0];
		Cursor cursor = (cpuWayBtns[1].Cursor = (cpuAiLocked ? Cursors.No : Cursors.Hand));
		obj.Cursor = cursor;
		cpuWayBtns[2].Badge = (cfg.AiOn ? "ÖNERİLEN" : "AI KAPALI");
		cpuWayBtns[2].Cursor = Cursors.Hand;
		bool flag = CpuCapBlock != null;
		wattBar.Enabled = !cpuAiLocked && !flag;
		wattBar.Dim = num != 1 || flag;
		FlatBtn[] array = wattBtns;
		foreach (FlatBtn flatBtn in array)
		{
			flatBtn.Enabled = !cpuAiLocked && !flag;
		}
		for (int m = 0; m < 2; m++)
		{
			if (flag)
			{
				cpuWayBtns[m].Cursor = Cursors.No;
			}
		}
		int num2 = cfg.XI("gpufixw", 0);
		bool flag2 = GpuCapBlock != null;
		for (int n = 0; n < gpuWBtns.Length; n++)
		{
			gpuWBtns[n].Primary = !gpuAiLocked && !flag2 && gpuPresets[n] == num2;
			gpuWBtns[n].Enabled = !flag2;
			gpuWBtns[n].Invalidate();
		}
		if (gpuAiBtn != null)
		{
			gpuAiBtn.Primary = gpuAiLocked;
			gpuAiBtn.Enabled = !flag2;
			gpuAiBtn.Invalidate();
		}
		gpuBar.Enabled = !gpuAiLocked && !flag2;
		gpuBar.Dim = gpuAiLocked || flag2 || num2 <= 0;
		gpuBar.Invalidate();
		UpdateGpuSel();
		if (flag2)
		{
			gpuSel.Text = GpuCapBlock;
			gpuSel.ForeColor = T.Amber;
		}
		if (gpuAiLocked)
		{
			if (aiGpuW > 0 && gpuBar.Value != aiGpuW)
			{
				gpuBar.Value = aiGpuW;
			}
			gpuBar.Enabled = !flag2;
			gpuBar.Dim = false;
			gpuBar.Invalidate();
			gpuSel.Text = I18n.L("AI yönetiyor") + ((aiGpuW > 0) ? (" · " + I18n.L("şu an ") + aiGpuW + " W") : "") + "  ·  " + I18n.L("elle bir watt seçersen AI GPU yönetimini bırakır");
			gpuSel.ForeColor = T.Red;
		}
		if (tgForce != null)
		{
			tgForce.On = cfg.XB("forcemax", def: false);
			tgForce.Locked = cpuAiLocked;
		}
	}

	private void TickCpuPage(float w, float lim, float t)
	{
		if (cpuPage == null || !cpuPage.Visible)
		{
			return;
		}
		wattBar.Live = w;
		wattBar.Invalidate();
		if (w > 0f)
		{
			Mode m = ((curModeV >= 0 && curModeV < PowerCtl.Modes.Length) ? PowerCtl.Modes[curModeV] : null);
			int num = EffW(m);
			string text;
			if (cfg.CpuFixW > 0)
			{
				text = "sabit";
			}
			else if (AiWattActive)
			{
				text = "AI";
			}
			else
			{
				text = ((num > 0) ? "plan" : "HP");
			}
			Chip chip = chipCpu;
			string text2 = "Şu an " + w.ToString("0") + " W · sınır " + ((lim > 0f) ? lim.ToString("0") : "--") + " W (" + text + ") · " + t.ToString("0") + "°C";
			Color dot;
			if (t >= 90f)
			{
				dot = T.Red;
			}
			else
			{
				dot = ((t >= 80f) ? T.Amber : T.Green);
			}
			chip.Set(text2, dot);
		}
	}

	private Panel BuildGpu()
	{
		Panel panel = NewPage();
		Header(panel, "GPU & Overclock", "Ekran kartı güç limiti (HP BIOS) ve saat ofsetleri (NVIDIA NVAPI). Afterburner gerekmez.");
		chipOc = Place(panel, new Chip(), 620, 8, 230, 30);
		chipOc.Set("NVAPI kontrol ediliyor…", T.Dim);
		Card card = Place(panel, new Card(), 30, 70, CW, 150);
		card.Title = "GPU GÜÇ LİMİTİ (TGP)";
		card.Desc = "cTGP = HP'nin özel güç sınırı, Dynamic Boost = CPU'dan GPU'ya güç aktarımı. İkisi açıkken ekran kartı en yüksek watt'ı çeker = en çok FPS. Modlar bunu otomatik ayarlar, burada elle değiştirebilirsin.";
		gpuPowState = MkLabel(card, "", T.Bold, T.Sub, CW - 300, 10, 284, 18);
		gpuPowState.TextAlign = ContentAlignment.TopRight;
		string[,] array = new string[3, 2]
		{
			{ "Temel", "cTGP kapalı · DB kapalı" },
			{ "Dynamic Boost", "cTGP kapalı · DB açık" },
			{ "Maksimum", "cTGP açık · DB açık" }
		};
		Color[] array2 = new Color[3]
		{
			T.Blue,
			T.Green,
			T.Red
		};
		gpuPowBtns = new SegBtn[3];
		int num = (CW - 32 - 24) / 3;
		for (int i = 0; i < 3; i++)
		{
			int k = i;
			gpuPowBtns[i] = Place(card, new SegBtn(array[i, 0], array[i, 1], array2[i]), 16 + i * (num + 12), 76, num, 58);
			gpuPowBtns[i].Click += (object param0, EventArgs param1) =>
			{
				SetGpuPowerManual(k);
			};
		}
		Card card2 = Place(panel, new Card(), 30, 234, CW, 262);
		card2.Title = "OVERCLOCK (P0 SAAT OFSETİ)";
		card2.Desc = "Önce \"Güvenli\" ile başla, oyunda çökme/artefakt yoksa artır. Ofsetler yeniden başlatınca sıfırlanır; \"açılışta uygula\" açıksa uygulama tekrar uygular.";
		ocState = MkLabel(card2, "", T.Bold, T.Sub, CW - 300, 10, 284, 18);
		ocState.TextAlign = ContentAlignment.TopRight;
		sCore = Place(card2, new Slider(), 16, 72, CW - 32, 50);
		sCore.Caption = "Çekirdek saati";
		sCore.Min = -200;
		sCore.Max = 250;
		sCore.Step = 5;
		sCore.Value = cfg.OcCore;
		sCore.Accent = T.Red;
		sCore.Fmt = (int v) => ((v > 0) ? "+" : "") + v + " MHz";
		sMem = Place(card2, new Slider(), 16, 130, CW - 32, 50);
		sMem.Caption = "Bellek saati";
		sMem.Min = -500;
		sMem.Max = 1500;
		sMem.Step = 25;
		sMem.Value = cfg.OcMem;
		sMem.Accent = T.Purple;
		sMem.Fmt = (int v) => ((v > 0) ? "+" : "") + v + " MHz";
		string[] array3 = new string[4] { "Stok", "Güvenli", "Performans", "Agresif" };
		int[,] pv = new int[4, 2]
		{
			{ 0, 0 },
			{ 100, 500 },
			{ 150, 800 },
			{ 200, 1000 }
		};
		for (int num2 = 0; num2 < 4; num2++)
		{
			int k2 = num2;
			FlatBtn flatBtn = Place(card2, new FlatBtn(array3[num2]), 16 + num2 * 92, 206, 86, 34);
			flatBtn.Click += (object param0, EventArgs param1) =>
			{
				sCore.Value = pv[k2, 0];
				sMem.Value = pv[k2, 1];
				sCore.Invalidate();
				sMem.Invalidate();
				ApplyOc(pv[k2, 0], pv[k2, 1]);
			};
			string[] array4 = new string[4] { "Fabrika saatleri: OC yok (0 / 0). Sorun yaşarsan buna dön.", "Güvenli OC: çekirdek +100, bellek +500 MHz. Çoğu RTX kartta sorunsuz, ilk deneme için.", "Performans OC: çekirdek +150, bellek +800 MHz. Güvenli'de sorun yoksa bunu dene.", "Agresif OC: çekirdek +200, bellek +1000 MHz. En çok FPS ama çökme / görüntü bozulması riski var; oyunda test et." };
			string[] array5 = new string[4] { "Factory clocks: no OC (0 / 0). Go back to this if you have problems.", "Safe OC: core +100, memory +500 MHz. Works on most RTX cards, start here.", "Performance OC: core +150, memory +800 MHz. Try this if Safe is stable.", "Aggressive OC: core +200, memory +1000 MHz. Most FPS but may crash / show artifacts; test in a game." };
			Tip(flatBtn, array4[num2], array5[num2]);
		}
		MkLabel(card2, "Stok 0/0 · Güvenli +100/+500 · Performans +150/+800 · Agresif +200/+1000 MHz (çekirdek / bellek) — butonlar hemen uygular", T.Small, T.Dim, 16, 244, CW - 32, 16);
		FlatBtn flatBtn2 = Place(card2, new FlatBtn("Uygula"), CW - 16 - 120, 206, 120, 34);
		flatBtn2.Primary = true;
		flatBtn2.Click += (object param0, EventArgs param1) =>
		{
			ApplyOc(sCore.Value, sMem.Value);
		};
		FlatBtn flatBtn3 = Place(card2, new FlatBtn("Sıfırla"), CW - 16 - 120 - 110, 206, 100, 34);
		flatBtn3.Click += (object param0, EventArgs param1) =>
		{
			sCore.Value = 0;
			sMem.Value = 0;
			sCore.Invalidate();
			sMem.Invalidate();
			ApplyOc(0, 0);
		};
		MkLabel(card2, "Açılışta uygula", T.Small, T.Sub, 384, 214, 104, 20).TextAlign = ContentAlignment.TopRight;
		tgOcPersist = Place(card2, new Toggle(), 494, 211, 44, 24);
		tgOcPersist.On = cfg.OcPersist;
		tgOcPersist.Changed += (object param0, EventArgs param1) =>
		{
			cfg.OcPersist = tgOcPersist.On;
			cfg.Save();
		};
		Tip(flatBtn2, "Sürgülerdeki çekirdek / bellek ofsetini GPU'ya uygular.", "Applies the core / memory offsets from the sliders to the GPU.");
		Tip(flatBtn3, "OC'yi kaldırır, GPU fabrika saatlerine döner.", "Removes the OC, GPU returns to factory clocks.");
		Tip(tgOcPersist, "Açıksa OC her Windows açılışında ve uykudan dönüşte otomatik uygulanır.", "When on, the OC is re-applied at every startup and after sleep.");
		Tip(sCore, "GPU çekirdek saatine eklenen MHz. Yükseldikçe FPS artar, fazlası çökme yapar.", "MHz added to the GPU core clock. Higher = more FPS, too high = crashes.");
		Tip(sMem, "Ekran kartı belleğine eklenen MHz. Yüksek çözünürlükte FPS'e yardım eder.", "MHz added to video memory. Helps FPS at high resolutions.");
		Card card3 = Place(panel, new Card(), 30, 510, CW, 96);
		card3.Title = "MSI AFTERBURNER ÇAKIŞMASI";
		card3.TitleColor = T.Amber;
		abWarn = MkLabel(card3, "", T.Small, T.Sub, 16, 32, CW - 200, 56);
		abBtn = Place(card3, new FlatBtn("Devre dışı bırak"), CW - 16 - 150, 32, 150, 34);
		abBtn.Click += (object param0, EventArgs param1) =>
		{
			if (GhostBox.Show(this, I18n.L("Afterburner stoka döndürülüp kapatılacak ve Windows açılışında başlamayacak. OC artık bu uygulamadan yapılacak. Devam?"), "NEXUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				abBtn.Enabled = false;
				U.Bg((object obj) =>
				{
					AB.Disable();
					UI(() =>
					{
						abBtn.Enabled = true;
						RefreshGpuPage();
						info.Set("Afterburner devre dışı bırakıldı", T.Green);
					});
				});
			}
		};
		return panel;
	}

	private void RefreshGpuPage()
	{
		U.Bg((object param0) =>
		{
			bool ok = false;
			bool c = false;
			bool pp = false;
			if (HpBios.Available)
			{
				ok = HpBios.GetGpuPower(out c, out pp, out var _, out var _);
			}
			bool nv = NvOc.Get(out var core, out var mem);
			bool abRun = AB.Running;
			bool abAuto = AB.Exists && AB.AutoStartOn();
			string abOc = AB.StartupOc();
			UI(() =>
			{
				int num = ((!ok) ? (-1) : ((c && pp) ? 2 : (pp ? 1 : 0)));
				for (int i = 0; i < 3; i++)
				{
					gpuPowBtns[i].Selected = i == num;
					gpuPowBtns[i].Enabled = HpBios.Available;
					gpuPowBtns[i].Invalidate();
				}
				gpuPowState.Text = ((!HpBios.Available) ? "HP BIOS erişimi yok" : (ok ? ((cfg.AiOn ? "AI yönetiyor · " : "Şu an: ") + "cTGP " + (c ? "AÇIK" : "kapalı") + " · DB " + (pp ? "AÇIK" : "kapalı")) : "okunamadı"));
				gpuPowState.ForeColor = ((num == 2) ? T.Green : T.Sub);
				ocState.Text = NvOc.Hold ? "Kapanma koruması: OC beklemede, Uygula ile aç" : (nv ? ("Şu an: çekirdek " + ((core >= 0) ? "+" : "") + core + " · bellek " + ((mem >= 0) ? "+" : "") + mem + " MHz") : "NVAPI okunamadı");
				chipOc.Set(nv ? "NVAPI hazır · OC yapılabilir" : "NVAPI yok", nv ? T.Green : T.Red);
				if (!AB.Exists)
				{
					abWarn.Text = "Afterburner yüklü değil, çakışma yok.";
					abBtn.Visible = false;
				}
				else
				{
					abWarn.Text = (abRun ? "Afterburner ÇALIŞIYOR" : "Afterburner kapalı") + (abAuto ? ", Windows açılışında başlıyor" : "") + ((abOc != null) ? (". Açılışta GPU'ya " + abOc + " OC uyguluyor.") : ".") + " Kendi eğrisi bu uygulamanın OC'sinin üstüne eklenir; ikisini aynı anda kullanma.";
					abBtn.Visible = abRun || abAuto;
				}
			});
		});
	}

	// H5: GPU güç ayarı (ctgp / ppab) dışarıdan geri alınırsa yeniden yaz ve kaydet (gpu_guc.txt).
	private int gpuGuardTries;

	private string gpuGuardKey = "";

	private void GpuPowerGuard()
	{
		if (!Monitor.TryEnter(applyLock))
		{
			return;
		}
		try
		{
			// İstek kilit içinde okunur: arada AI yeni bir değer yazdıysa eskisini geri yazmayalım.
			if (!HpBios.GetGpuWant(out var c, out var p, out var at) || (DateTime.Now - at).TotalSeconds < 20.0)
			{
				return;
			}
			string key = c + "|" + p;
			if (key != gpuGuardKey)
			{
				gpuGuardKey = key;
				gpuGuardTries = 0;
			}
			if (!HpBios.GetGpuPower(out var rc, out var rp, out var _, out var _))
			{
				return;
			}
			if (rc == c && rp == p)
			{
				// BIOS değeri tutuyor: sayaç "üst üste başarısız deneme" sayar.
				gpuGuardTries = 0;
				return;
			}
			// Üst üste 3 kez geri alındıysa BIOS bunu kabul etmiyor demektir: yeni istek gelene kadar dur.
			if (gpuGuardTries >= 3)
			{
				return;
			}
			int sec = (int)(DateTime.Now - at).TotalSeconds;
			int w = HpBios.SetGpuPower(c, p);
			gpuGuardTries++;
			try
			{
				{
					U.Log("gpu_guc.txt", DateTime.Now.ToString("dd.MM HH:mm:ss") + " beklenen ctgp=" + (c ? 1 : 0) + " ppab=" + (p ? 1 : 0) + " · okunan ctgp=" + (rc ? 1 : 0) + " ppab=" + (rp ? 1 : 0) + " · son yazmadan " + sec + " sn sonra · yeniden yazıldı (kod " + w + ")" + (gameRunning ? " · oyunda" : "") + "\r\n");
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
		finally
		{
			Monitor.Exit(applyLock);
		}
	}

	private void SetGpuPowerManual(int lvl)
	{
		if (!HpBios.Available)
		{
			return;
		}
		bool c = lvl == 2;
		bool p = lvl >= 1;
		U.Bg((object param0) =>
		{
			int rc;
			lock (applyLock)
			{
				rc = HpBios.SetGpuPower(c, p);
			}
			UI(() =>
			{
				info.Set((rc == 0) ? "GPU güç limiti güncellendi (sonraki mod seçimine kadar geçerli)" : ("GPU güç limiti ayarlanamadı (kod " + rc + ")"), (rc == 0) ? T.Green : T.Red);
				RefreshGpuPage();
			});
		});
	}

	private void ApplyOc(int core, int mem)
	{
		cfg.OcCore = core;
		cfg.OcMem = mem;
		cfg.XS("ochold", "0");
		NvOc.Hold = false;
		cfg.Save();
		U.Bg((object param0) =>
		{
			string err = NvOc.Set(core, mem);
			UI(() =>
			{
				info.Set((err == null) ? ("OC uygulandı: çekirdek " + ((core >= 0) ? "+" : "") + core + " / bellek " + ((mem >= 0) ? "+" : "") + mem + " MHz") : ("OC uygulanamadı: " + err), (err == null) ? T.Green : T.Red);
				RefreshGpuPage();
			});
		});
	}

	private void Balloon(int ms, string title, string text, ToolTipIcon icon)
	{
		tray.ShowBalloonTip(ms, I18n.L(title), I18n.L(text), icon);
	}

	private void RefreshBatCard()
	{
		if (batHealth == null || batCardBusy || !IsHandleCreated)
		{
			return;
		}
		batCardBusy = true;
		U.Bg((object param0) =>
		{
			int h = -1;
			string v = null;
			string st = null;
			double full = -1.0;
			double design = -1.0;
			int cyc = -1;
			try
			{
				h = HpBios.BatteryHealth();
			}
			catch
			{
			}
			try
			{
				v = HpBios.GetBiosSetting("Adaptive Battery Extender");
				st = HpBios.GetBiosSetting("Adaptive Battery Extender Status");
			}
			catch
			{
			}
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("root\\wmi", "SELECT FullChargedCapacity FROM BatteryFullChargedCapacity").Get())
				{
					full = Convert.ToDouble(item["FullChargedCapacity"]);
				}
				foreach (ManagementObject item2 in new ManagementObjectSearcher("root\\wmi", "SELECT DesignedCapacity FROM BatteryStaticData").Get())
				{
					design = Convert.ToDouble(item2["DesignedCapacity"]);
				}
				foreach (ManagementObject item3 in new ManagementObjectSearcher("root\\wmi", "SELECT CycleCount FROM BatteryCycleCount").Get())
				{
					cyc = Convert.ToInt32(item3["CycleCount"]);
				}
			}
			catch
			{
			}
			UI(() =>
			{
				batCardBusy = false;
				batHealth.Text = ((h > 0) ? ("Pil sağlığı: %" + h + ((full > 0.0 && design > 0.0) ? (" · " + (full / 1000.0).ToString("0.0") + " / " + (design / 1000.0).ToString("0.0") + " Wh") : "") + ((cyc > 0) ? (" · " + cyc + " döngü") : "")) : "Pil sağlığı okunamadı");
				batHealth.ForeColor = ((h >= 80) ? T.Green : ((h >= 60) ? T.Amber : ((h > 0) ? T.Red : T.Dim)));
				if (abeTg != null)
				{
					abeTg.On = v == "Enable";
					abeTg.Locked = v == null;
				}
				if (abeLbl != null)
				{
					abeLbl.Text = ((v == null) ? "Bu bilgisayarda HP Adaptive Battery Extender BIOS ayarı bulunamadı." : ((v == "Enable") ? ("Açık" + (string.IsNullOrEmpty(st) ? "" : (" (" + st + ")")) + " · adaptörde günlerce kalınca HP şarjı ~%80'de tutar; ne zaman başlayacağına HP karar verir. Kesin sınır için aşağıdaki uyarıyı kullan.") : "Kapalı · şarj her zaman %100'e kadar dolar."));
				}
				BatTick(force: true);
			});
		});
	}

	private void BatTick(bool force)
	{
		lock (batLock)
		{
			int L = cfg.BatLimit;
			int num = 100;
			bool flag = U.OnAc();
			try
			{
				num = (int)Math.Round(SystemInformation.PowerStatus.BatteryLifePercent * 100f);
			}
			catch
			{
			}
			bool notify = false;
			string st;
			if (L >= 100)
			{
				st = "Uyarı kapalı.";
			}
			else if (!flag)
			{
				batWarned = false;
				st = "Pilde çalışıyor (%" + num + ").";
			}
			else if (num >= L)
			{
				st = "Pil %" + num + " — uyarı seviyesi (%" + L + ") aşıldı: adaptörü çıkarabilirsin.";
				if (!batWarned)
				{
					batWarned = true;
					notify = true;
				}
			}
			else
			{
				if (num < L - 5)
				{
					batWarned = false;
				}
				st = "Şarj oluyor: %" + num + " · %" + L + "'e gelince haber verilecek.";
			}
			int b = num;
			UI(() =>
			{
				if (batStatus != null)
				{
					batStatus.Text = st;
					batStatus.ForeColor = ((L >= 100) ? T.Dim : ((b >= L && U.OnAc()) ? T.Amber : T.Green));
				}
				if (notify)
				{
					try
					{
						Balloon(8000, "Pil %" + b, "Pil sağlığı için adaptörü çıkarabilirsin (uyarı seviyesi %" + cfg.BatLimit + ").", ToolTipIcon.Info);
					}
					catch
					{
					}
				}
				UpdatePowerChip();
			});
		}
	}

	private void UpdateAiLinkRow()
	{
		if (aiLinkRow != null)
		{
			aiLinkRow.LinkOn = cfg.AiOn;
			aiLinkRow.LinkState = (cfg.AiOn ? "AÇIK" : "KAPALI");
			aiLinkRow.Invalidate();
		}
	}

	private void LoadLearned()
	{
		learned = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		string[] array = (cfg.AiLearned ?? "").Split(';');
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0 && int.TryParse(text.Substring(num + 1), out var result) && result >= 0 && result <= 3)
			{
				learned[text.Substring(0, num)] = result;
			}
		}
	}

	private void SaveLearned()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> item in learned)
		{
			list.Add(item.Key + "=" + item.Value);
		}
		cfg.AiLearned = string.Join(";", list.ToArray());
		cfg.Save();
	}

	private void SetAi(bool on)
	{
		if (on)
		{
			LeavePassive();
		}
		if (on && AegisOn)
		{
			info.Set("NEXUS × AEGIS açık: NEXUS × AI kilitli", T.Amber);
			ShowPage(12);
			UpdateAiLock();
			if (aiBar != null)
			{
				aiBar.Tg.On = false;
			}
			return;
		}
		cfg.AiOn = on;
		cfg.Save();
		aiFanT = -1.0;
		if (tgAi != null)
		{
			tgAi.On = on;
		}
		UpdateAiLinkRow();
		aiBar.Tg.On = on;
		aiGameTicks = (aiHeavyTicks = (aiIdleTicks = (aiHotTicks = 0)));
		if (on)
		{
			aiDownSince = DateTime.MinValue;
			aiLastSwitch = DateTime.MinValue;
			aiFirst = true;
			aiFanBoost = false;
			aiBoostAt = DateTime.MinValue;
			aiCoolTicks = 0;
			aiFanMode = -1;
			aiFanChangedAt = DateTime.MinValue;
			if (Native.GetSystemTimes(out var idle, out var kernel, out var user))
			{
				aiPIdle = idle;
				aiPKer = kernel;
				aiPUsr = user;
			}
			aiKick = true;
			ApplyFanAsync();
		}
		if (!on)
		{
			bool? flag = aiLowHz;
			if (flag == true && flag.HasValue && Sys.Refresh(out var cur, out var max) && cur != max)
			{
				Sys.SetRefreshAsync(max);
			}
		}
		aiWatt = 0;
		aiThermalCut = 0;
		aiDownTicks = 0;
		aiLowHz = null;
		aiGpuW = 0;
		UpdateAiCardLine();
		if (!on)
		{
			ApplyCpuNow();
		}
		if (!on)
		{
			U.Bg((object param0) =>
			{
				BgGovernor.RestoreAll();
			});
		}
		if (!on)
		{
			aiFanBoost = false;
			aiFanMode = -1;
			ApplyFanAsync();
		}
		if (cpuWayBtns != null)
		{
			RefreshCpuPage();
		}
		UpdateAiLocks();
		if (!on && aiOcOn)
		{
			AiOc(on: false);
		}
		aiBar.Set(on ? "İzleniyor… (birkaç saniye içinde karar verir)" : "Kapalı — modu sen seçiyorsun", "", on);
		info.Set(on ? "Akıllı Mod açık: mod ve fanlar otomatik yönetilecek" : "Akıllı Mod kapalı", on ? T.Purple : T.Sub);
		UpdateModeUi();
	}

	private void AiTick()
	{
		try
		{
			AiTickCore();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			AiErr("AiTick", ex2);
			UI(() =>
			{
				if (aiBar != null)
				{
					aiBar.Set("AI bir hatayla karşılaştı, devam ediyor (" + ex2.GetType().Name + ")", "", on: true);
				}
			});
		}
	}

	public void AiErr(string where, Exception ex)
	{
		try
		{
			U.Log("ai_hata.txt", string.Concat(DateTime.Now, " ", where, ": ", ex, "\r\n\r\n"));
		}
		catch
		{
		}
	}

	private void AiTickCore()
	{
		string text = Native.Foreground(out var fullscreen);
		bool flag = text?.Equals(selfName, StringComparison.OrdinalIgnoreCase) ?? false;
		if (text != null && !flag && !aiIgnore.Contains(text))
		{
			lastFgExe = text;
		}
		double num = 0.0;
		if (Native.GetSystemTimes(out var idle, out var kernel, out var user))
		{
			long num2 = idle - aiPIdle;
			long num3 = kernel - aiPKer + (user - aiPUsr);
			if (aiPKer != 0 && num3 > 0)
			{
				num = Math.Max(0.0, Math.Min(100.0, 100.0 * (double)(num3 - num2) / (double)num3));
			}
			aiPIdle = idle;
			aiPKer = kernel;
			aiPUsr = user;
		}
		bool flag2 = U.OnAc();
		int bat = 100;
		try
		{
			bat = (int)Math.Round(SystemInformation.PowerStatus.BatteryLifePercent * 100f);
		}
		catch
		{
		}
		GpuSample gpuSample = ((flag2 || curModeV != 0) ? GpuTel.Read() : null);
		aiGpuSample = gpuSample;
		double num4 = ((gpuSample != null) ? Math.Max(0.0, gpuSample.Load) : 0.0);
		double num5 = gpuSample?.Temp ?? (-1.0);
		if (RyzenSmu.Ready)
		{
			float[] array = RyzenSmu.PmTable(out var _);
			if (array != null)
			{
				aiCpuT = array[17];
			}
		}
		else
		{
			// SMU okunamayan (Intel) işlemcide izleme döngüsünün ölçtüğü sıcaklık.
			aiCpuT = (cpuT > 0f) ? cpuT : (-1.0);
		}
		bool flag3 = text != null && !flag && (IsGameExe(text) || (fullscreen && num4 >= 50.0));
		aiGameTicks = (flag3 ? (aiGameTicks + 1) : 0);
		aiHeavyTicks = ((num >= 55.0 || num4 >= 45.0) ? (aiHeavyTicks + ((!(num >= 85.0) && !(num4 >= 85.0)) ? 1 : 2)) : 0);
		aiIdleTicks = ((num < 12.0 && num4 < 10.0) ? (aiIdleTicks + 1) : 0);
		bool flag4 = aiCpuT >= 90.0 || num5 >= 84.0;
		bool flag5 = aiCpuT < 78.0 && num5 < 72.0;
		aiHotTicks = (flag4 ? (aiHotTicks + 1) : 0);
		aiCoolTicks = (flag5 ? (aiCoolTicks + 1) : 0);
		bool flag6 = aiFanBoost;
		if (aiHotTicks >= 2)
		{
			flag6 = true;
		}
		else if (aiCoolTicks >= 10 && (DateTime.Now - aiBoostAt).TotalSeconds >= 120.0)
		{
			flag6 = false;
		}
		if (text == null || flag || !learned.TryGetValue(text, out var value))
		{
			value = -1;
		}
		double ema = ((aiEma < 0.0) ? num : (aiEma * 0.6 + num * 0.4));
		int num6 = AiDecide2(flag2, bat, aiGameTicks >= 2, ema, num4, aiHeavyTicks, aiIdleTicks, IdleSeconds(), value, text, fullscreen, aiCpuT, num5, out var why);
		string text2 = "";
		bool flag7 = cfg.AiWatt && RyzenSmu.Ready && profActive == null;
		aiPreFan = false;
		if (!flag7)
		{
			aiEma = ema;
		}
		if (flag7)
		{
			int num7 = AiWattDecide(flag2, aiGameTicks >= 2, aiHeavyTicks, num, num4, out var bn, aiBusiest = CoreLoad.Busiest());
			try
			{
				num7 = AiV3(num7, flag2, bat, text, flag, aiGameTicks >= 2, num, ref bn);
			}
			catch (Exception ex)
			{
				AiErr("AiV3", ex);
			}
			if (!AiF("aifan"))
			{
				aiThermalCut = 0;
			}
			else if (aiCpuT >= 92.0)
			{
				if (aiThermalCut < 25)
				{
					AiLog("CPU " + aiCpuT.ToString("0") + "°C → güç " + (aiThermalCut + 5) + " W kısıldı");
				}
				aiThermalCut = Math.Min(25, aiThermalCut + 5);
			}
			else if (aiCpuT > 0.0 && aiCpuT < 82.0)
			{
				aiThermalCut = Math.Max(0, aiThermalCut - 5);
			}
			int val;
			if (aiGameTicks >= 2)
			{
				val = 25;
			}
			else
			{
				val = (flag2 ? 8 : 6);
			}
			// Performans adaptörde: yük azken 10-15 W'a inmek CPU'yu 0,6-0,7 GHz'e düşürüyordu. Sınır modun kendi
			// watt'ında kalır, yalnızca ısınınca kısılır; boştaki tüketimi bu sınır değil Windows belirler.
			int modeW = PowerCtl.Modes[2].CpuW;
			if (flag2 && curModeV == 2 && num7 < modeW)
			{
				num7 = modeW;
				bn = "";
			}
			num7 = Math.Max(val, num7 - aiThermalCut);
			int num8 = aiWatt;
			if (num8 <= 0 || num7 > num8)
			{
				aiWatt = num7;
				aiDownTicks = 0;
			}
			else if (num7 < num8)
			{
				if (++aiDownTicks >= 3)
				{
					aiWatt = num7;
					aiDownTicks = 0;
				}
			}
			else
			{
				aiDownTicks = 0;
			}
			if (aiWatt != num8)
			{
				KickCpuCap();
			}
			text2 = "  ·  CPU " + aiWatt + " W" + ((bn.Length > 0) ? (" (" + bn + ")") : "") + ((aiThermalCut > 0) ? (" −" + aiThermalCut + " ısı") : "");
			bool flag8 = aiGameTicks >= 2;
			int num9;
			if (flag2)
			{
				if (flag8)
				{
					num9 = ((num4 >= 85.0) ? 120 : 95);
				}
				else
				{
					num9 = ((num4 >= 40.0) ? 95 : 80);
				}
			}
			else
			{
				num9 = 80;
			}
			if (num5 >= 86.0 && num9 > 95)
			{
				num9 = 95;
			}
			if (!AiF("aigpu"))
			{
				if (aiGpuW != 0)
				{
					aiGpuW = 0;
					ApplyCpuNow();
				}
			}
			else if (num9 != aiGpuW)
			{
				aiGpuW = num9;
				int num10 = curModeV;
				if (num10 >= 0)
				{
					_ = PowerCtl.Modes[num10];
					U.Bg((object param0) =>
					{
						lock (applyLock)
						{
							int num16 = curModeV;
							if (num16 >= 0)
							{
								ApplyGpuCap(PowerCtl.Modes[num16], FullSpeed(num16));
							}
						}
					});
				}
			}
			if (aiGpuW > 0)
			{
				object obj2 = text2;
				text2 = string.Concat(obj2, " · GPU ", aiGpuW, " W");
			}
		}
		else
		{
			aiWatt = 0;
			aiGpuW = 0;
		}
		if (aiPreFan)
		{
			flag6 = true;
			aiCoolTicks = 0;
		}
		if (FanAiActive)
		{
			double num11 = Math.Max(aiCpuT, num5);
			ref double reference = ref aiFanT;
			double num12;
			if (aiFanT <= 0.0)
			{
				num12 = num11;
			}
			else
			{
				num12 = ((num11 > aiFanT) ? (aiFanT * 0.6 + num11 * 0.4) : (aiFanT * 0.9 + num11 * 0.1));
			}
			reference = num12;
			double num13 = aiFanT;
			if (aiGameTicks >= 2)
			{
				aiFanGameAt = DateTime.Now;
			}
			bool flag9 = (DateTime.Now - aiFanGameAt).TotalSeconds < 60.0;
			int num14 = ((aiFanMode < 0) ? 4 : aiFanMode);
			if (cfg.MaxFanInMax && curModeV == 3 && (num13 >= 72.0 || aiHeavyTicks >= 2 || aiGameTicks >= 2))
			{
				num14 = 1;
			}
			else if (num13 >= 88.0)
			{
				num14 = 1;
			}
			else if (num14 == 1 && num13 >= 78.0)
			{
				num14 = 1;
			}
			else if (num13 >= 72.0 || flag9)
			{
				num14 = 3;
			}
			else if (num13 > 0.0 && num13 < 60.0)
			{
				num14 = 4;
			}
			else if (num14 == 1)
			{
				num14 = 3;
			}
			bool flag10 = num14 == 1 || aiFanMode < 0 || aiFanMode == 1;
			if (num14 != aiFanMode && !flag10 && (DateTime.Now - aiFanChangedAt).TotalSeconds < 45.0)
			{
				num14 = aiFanMode;
			}
			if (num14 != aiFanMode)
			{
				aiFanChangedAt = DateTime.Now;
				string[] array2 = new string[5] { "otomatik (BIOS)", "MAX", "manuel", "akıllı eğri", "sessiz" };
				if (aiFanMode >= 0)
				{
					AiLog("Fan → " + array2[num14] + " (" + num13.ToString("0") + "°C)");
				}
				aiFanMode = num14;
				UI(() =>
				{
					ApplyFanAsync();
				});
			}
		}
		else
		{
			aiFanMode = -1;
			aiFanT = -1.0;
		}
		if (!AiF("aifan"))
		{
			flag6 = false;
		}
		try
		{
			if (cfg.XB("aieco", def: true))
			{
				BgGovernor.Fg();
			}
			if (cfg.XB("aieco", def: true) && ++aiGovTick % 5 == 0)
			{
				BgGovernor.Tick(GameKeep(), !flag2);
				if (BgGovernor.Count > 0)
				{
					object obj2 = text2;
					text2 = string.Concat(obj2, " · ", BgGovernor.Count, " arka plan uygulaması verimli modda");
				}
			}
		}
		catch (Exception ex2)
		{
			AiErr("BgGovernor", ex2);
		}
		if (cfg.AiDisplay)
		{
			bool flag11 = !flag2 && aiGameTicks < 2;
			if (!aiLowHz.HasValue || aiLowHz.Value != flag11)
			{
				if (Sys.Refresh(out var cur, out var max) && max > 60)
				{
					int num15 = (flag11 ? 60 : max);
					if (cur != num15)
					{
						Sys.SetRefresh(num15);
					}
				}
				aiLowHz = flag11;
			}
		}
		why += text2;
		string text3 = "CPU %" + num.ToString("0") + ((aiCpuT > 0.0) ? (" · " + aiCpuT.ToString("0") + "°C") : "") + "  ·  GPU %" + num4.ToString("0") + ((num5 > 0.0) ? (" · " + num5.ToString("0") + "°C") : "");
		int tg = num6;
		bool fb = flag6;
		string w = why;
		string st = text3;
		UI(() =>
		{
			AiApply(tg, w, fb, st);
		});
	}

	public static int AiWattDecide(bool ac, bool game, int heavyTicks, double load, double gpu, out string bn, double busiest = -1.0)
	{
		int w = AiWattDecideCore(ac, game, heavyTicks, load, gpu, out bn);
		// Tek çekirdekli yük toplam yüzdede küçük görünür; en yoğun çekirdek doluysa gücü kısma.
		int floor = ac ? ((busiest >= 85.0) ? 35 : ((busiest >= 60.0) ? 25 : 0)) : ((busiest >= 70.0) ? 15 : 0);
		if (w < floor)
		{
			w = floor;
			bn = "tek çekirdek yoğun (%" + busiest.ToString("0") + ")";
		}
		return w;
	}

	private static int AiWattDecideCore(bool ac, bool game, int heavyTicks, double load, double gpu, out string bn)
	{
		bn = "";
		if (!ac)
		{
			if (game)
			{
				bn = "pilde oyun";
				return 25;
			}
			if (heavyTicks >= 2)
			{
				bn = "pilde yoğun";
				return 18;
			}
			if (load >= 25.0)
			{
				bn = "orta yük";
				return 12;
			}
			if (load >= 8.0)
			{
				bn = "hafif";
				return 10;
			}
			bn = "boşta";
			return 8;
		}
		if (game)
		{
			if (gpu >= 85.0 && load < 60.0)
			{
				bn = "GPU darboğazı";
				return 35;
			}
			bn = "CPU darboğazı";
			return 54;
		}
		if (heavyTicks >= 2)
		{
			bn = "yoğun iş";
			return 45;
		}
		if (load >= 25.0)
		{
			bn = "orta yük";
			return 25;
		}
		if (load >= 8.0)
		{
			bn = "hafif";
			return 15;
		}
		bn = "boşta";
		return 10;
	}

	public static int AiDecide2(bool ac, int bat, bool game, double ema, double gpu, int heavyTicks, int idleTicks, int idleSec, int learnedMode, string fg, bool full, double cpuT, double gpuT, out string why)
	{
		bool flag = cpuT >= 90.0 || gpuT >= 86.0;
		bool flag2 = heavyTicks >= 2 && (ema >= 45.0 || gpu >= 40.0);
		string text = fg ?? "-";
		if (!ac)
		{
			if (bat < 20)
			{
				why = "Pil %" + bat + " → Sessiz (pil koruma)";
				return 0;
			}
			if (game)
			{
				why = "Pilde oyun: " + text + ((bat > 40) ? " → Performans" : " → Dengeli");
				if (bat <= 40)
				{
					return 1;
				}
				return 2;
			}
			if (flag2)
			{
				why = "Pilde yoğun iş → Dengeli";
				return 1;
			}
			why = "Pilde · " + ((ema < 10.0) ? "boşta" : "hafif iş") + " → Sessiz";
			return 0;
		}
		if (game)
		{
			why = "Oyun: " + text + (full ? " (tam ekran)" : "") + (flag ? " · ısı yüksek" : "") + " → Performans";
			return 2;
		}
		if (learnedMode >= 0)
		{
			int num = Math.Min(2, learnedMode);
			why = "Öğrenilen: " + text + " → " + PowerCtl.Modes[num].Name;
			return num;
		}
		if (flag2)
		{
			why = "Yoğun iş (CPU %" + ema.ToString("0") + ", GPU %" + gpu.ToString("0") + ") → Performans";
			return 2;
		}
		if (idleSec >= 120 && ema < 8.0)
		{
			why = "Uzun süre boşta → Sessiz";
			return 0;
		}
		if (ema < 10.0 && idleTicks >= 4)
		{
			why = "Boşta → Dengeli";
			return 1;
		}
		why = "Günlük kullanım (CPU %" + ema.ToString("0") + ") → Dengeli";
		return 1;
	}

	public static int AiDecide(bool ac, int bat, int gameTicks, int heavyTicks, int idleTicks, bool selfFg, string fg, bool full, int learnedMode, double load, double gpu, out string why)
	{
		int result = -1;
		if (!ac)
		{
			if (bat < 20)
			{
				result = 0;
				why = "Pil %" + bat + " → Sessiz (pil koruma)";
			}
			else if (gameTicks >= 2)
			{
				result = 2;
				why = "Pilde oyun: " + fg + " → Performans";
			}
			else if (heavyTicks >= 5)
			{
				result = 1;
				why = "Pilde yoğun iş → Dengeli";
			}
			else
			{
				result = 0;
				why = "Pilde → Sessiz (pil tasarrufu)";
			}
		}
		else if (gameTicks >= 2)
		{
			result = 2;
			why = "Oyun: " + fg + (full ? " (tam ekran)" : "") + " → Performans";
		}
		else if (learnedMode >= 0)
		{
			result = Math.Min(2, learnedMode);
			why = "Öğrenilen: " + fg + " → " + PowerCtl.Modes[learnedMode].Name;
		}
		else if (heavyTicks >= 5)
		{
			result = 2;
			why = "Yoğun iş (CPU %" + load.ToString("0") + ", GPU %" + gpu.ToString("0") + ") → Performans";
		}
		else if (idleTicks >= 20)
		{
			result = 1;
			why = "Boşta → Dengeli";
		}
		else
		{
			why = "İzleniyor: " + (fg ?? "-") + (selfFg ? " (bu panel)" : "");
		}
		if (selfFg)
		{
			result = -1;
		}
		return result;
	}

	private void AiApply(int target, string why, bool fanBoost, string stats)
	{
		if (!cfg.AiOn)
		{
			return;
		}
		bool flag = aiFirst;
		aiFirst = false;
		if (fanBoost != aiFanBoost)
		{
			if (fanBoost)
			{
				aiBoostAt = DateTime.Now;
			}
			aiFanBoost = fanBoost;
			ApplyFanAsync();
		}
		if (profActive != null)
		{
			aiBar.Set("Oyun profili: " + profActive + (aiFanBoost ? "  ·  ısı koruması: fanlar MAX" : ""), stats, on: true);
			return;
		}
		if (target > 2)
		{
			target = 2;
		}
		string text = "";
		if (target >= 0 && target < curMode)
		{
			if (aiDownSince == DateTime.MinValue)
			{
				aiDownSince = DateTime.Now;
			}
		}
		else
		{
			aiDownSince = DateTime.MinValue;
		}
		double num = Math.Min((DateTime.Now - aiLastSwitch).TotalSeconds, (aiDownSince == DateTime.MinValue) ? 0.0 : (DateTime.Now - aiDownSince).TotalSeconds);
		if (flag || (curMode == 3 && target >= 0))
		{
			num = 8.0;
		}
		if (AiF("aiplan") && target >= 0 && target < curMode && num < 8.0)
		{
			text = "  ·  " + (int)Math.Ceiling(8.0 - num) + " sn içinde → " + I18n.L(PowerCtl.Modes[target].Name);
		}
		if (AiF("aiplan") && target >= 0 && target != curMode && (target > curMode || curMode < 0 || num >= 8.0))
		{
			aiLastSwitch = DateTime.Now;
			AiLog("Plan → " + PowerCtl.Modes[target].Name + " (" + why.Split(new string[1] { "  ·  " }, StringSplitOptions.None)[0] + ")");
			SetMode(target, save: false);
		}
		string ocWhy;
		int ocLvl = AiOcWant(target, out ocWhy);
		// Kademe en az 20 sn korunur (inip çıkmasın); sıcaklıktan kapatma beklemez.
		if (ocLvl != aiOcLvl && (ocLvl == 0 && aiOcHot || (DateTime.Now - aiOcChanged).TotalSeconds >= 20.0))
		{
			AiLog("GPU OC → " + ((ocLvl == 2) ? "tam" : ((ocLvl == 1) ? "yarım" : "kapalı")) + " (" + ocWhy + ")");
			AiOcSet(ocLvl);
		}
		int num2 = ((curMode < 0) ? 1 : curMode);
		// Dengeli modda GPU 80 W / 75°C ile sınırlanır (Dynamic Boost BIOS'ta kalıcı da değil, H5);
		// bu yüzden Sessiz gibi "temel güç" gösterilir.
		string text2 = ((num2 >= 2) ? "maks. güç" : "temel güç");
		string text3 = "GPU " + text2 + (aiOcOn ? (" + OC " + aiOcText) : "");
		aiBar.Set(why + text + "  ·  " + text3 + (aiFanBoost ? "  ·  ısı koruması: fanlar MAX" : ""), stats, on: true);
		UpdateAiCardLine();
		AiCoreStatus(why + text + "  ·  " + text3 + (aiFanBoost ? "  ·  ısı koruması: fanlar MAX" : ""), stats);
	}

	private void UpdateAiCardLine()
	{
		if (cards == null)
		{
			return;
		}
		if (aiGpuW != aiGpuShown)
		{
			aiGpuShown = aiGpuW;
			if (cpuPage != null && cpuPage.Visible)
			{
				RefreshCpuPage();
			}
		}
		string text = null;
		if (cfg.AiOn && curMode >= 0)
		{
			text = "AI · CPU " + (AiWattActive ? (aiWatt + " W") : I18n.L("plan")) + ((aiGpuW > 0) ? (" · GPU " + aiGpuW + " W") : "") + (aiOcOn ? (" · OC " + aiOcText) : "") + (aiFanBoost ? (" · " + I18n.L("fan MAX")) : "");
		}
		for (int i = 0; i < cards.Length; i++)
		{
			string text2 = ((i == curMode) ? text : null);
			if (cards[i].AiLine != text2)
			{
				cards[i].AiLine = text2;
				cards[i].Invalidate();
			}
		}
		if (text != null && text != aiCardLast && curMode >= 0)
		{
			info.Quiet(I18n.L(PowerCtl.Modes[curMode].Name) + " (" + I18n.L("AI seçti") + ")  ·  " + text.Substring(5), T.Green);
		}
		aiCardLast = text;
	}

	private volatile GpuSample aiGpuSample;

	private int aiOcLvl;

	// Son AI turunda en yoğun tek çekirdeğin yükü (%); derin boşta kısıtlaması buna saygı duyar.
	private double aiBusiest = -1.0;

	private bool aiOcHot;

	private DateTime aiOcChanged = DateTime.MinValue;

	// AI dinamik GPU OC: 0 kapalı, 1 yarım, 2 tam. Yalnızca kullanıcının GPU sayfasında seçtiği değer kullanılır:
	// eskiden "Fabrika (0 / 0)" seçiliyken de oyunda +100/+500 uygulanıyordu.
	private int AiOcWant(int target, out string why)
	{
		why = "";
		if (!AiF("aioc") || !gameRunning)
		{
			why = "oyun yok";
			return 0;
		}
		if (cfg.OcCore == 0 && cfg.OcMem == 0)
		{
			why = "hız aşırtma seçilmemiş (Fabrika)";
			return 0;
		}
		if (!U.OnAc())
		{
			why = "pilde";
			return 0;
		}
		int mode = (target >= 0) ? target : curMode;
		if (mode < 1)
		{
			why = "Sessiz mod";
			return 0;
		}
		GpuSample g = aiGpuSample;
		if (g == null || g.Temp < 0.0 || g.Load < 0.0)
		{
			why = "GPU ölçümü yok";
			return 0;
		}
		if (aiOcHot ? (g.Temp > 78.0) : (g.Temp >= 83.0))
		{
			aiOcHot = true;
			why = "GPU " + g.Temp.ToString("0") + "°C";
			return 0;
		}
		aiOcHot = false;
		if (g.Load < 55.0)
		{
			why = "GPU yükü %" + g.Load.ToString("0") + ": OC fayda etmez";
			return 0;
		}
		if (g.Temp >= 78.0)
		{
			why = "GPU " + g.Temp.ToString("0") + "°C";
			return 1;
		}
		if (mode == 1)
		{
			why = "Dengeli mod";
			return 1;
		}
		why = "GPU yükü %" + g.Load.ToString("0") + ", " + g.Temp.ToString("0") + "°C";
		return 2;
	}

	private void AiOc(bool on)
	{
		AiOcSet(on ? 2 : 0);
	}

	private void AiOcSet(int lvl)
	{
		aiOcLvl = lvl;
		aiOcChanged = DateTime.Now;
		bool on = lvl > 0;
		aiOcOn = on;
		int num = 0;
		int num2 = 0;
		if (on)
		{
			num = cfg.OcCore;
			num2 = cfg.OcMem;
			if (lvl == 1)
			{
				num /= 2;
				num2 /= 2;
			}
			aiOcText = NvOc.Hold ? "beklemede (kapanma koruması)" : ("+" + num + "/+" + num2 + ((lvl == 1) ? " (yarım)" : ""));
		}
		bool flag2 = cfg.OcPersist && (cfg.OcCore != 0 || cfg.OcMem != 0);
		if (!on && flag2)
		{
			// Kalıcı OC açıksa "kapalı" seviyesi kullanıcının kendi kalıcı değeridir (yarım OC'de takılı kalmasın).
			num = cfg.OcCore;
			num2 = cfg.OcMem;
		}
		int cc = num;
		int m2 = num2;
		U.Bg((object param0) =>
		{
			NvOc.Set(cc, m2);
			UI(() =>
			{
				if (pages[2].Visible)
				{
					RefreshGpuPage();
				}
			});
		});
	}

	private static Color ParseHex(string h)
	{
		try
		{
			return Color.FromArgb(Convert.ToInt32(h, 16) | -16777216);
		}
		catch
		{
			return Color.White;
		}
	}

	private static string ToHex(Color c)
	{
		return c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
	}

	private void ApplyKbCfg()
	{
		string[] array = cfg.KbColors.Split(',');
		for (int i = 0; i < 4 && i < array.Length; i++)
		{
			ref Color reference = ref KbFx.Base[i];
			reference = ParseHex(array[i]);
		}
		KbFx.Effect = cfg.KbEffect;
		KbFx.Speed = cfg.KbSpeed;
		KbFx.Bright = cfg.KbBright;
		KbFx.Enabled = cfg.KbOn;
		KbFx.Kick();
		if (cfg.KbOn && Sys.LightStudioRunning())
		{
			Sys.PauseLightStudio();
		}
	}

	private void TakeKbControl()
	{
		if (!Kbd.Available)
		{
			info.Set("Klavye ışığına erişilemiyor (HP BIOS)", T.Red);
			return;
		}
		bool flag = !cfg.KbOn;
		cfg.KbOn = true;
		cfg.KbColors = string.Join(",", Array.ConvertAll(KbFx.Base, (Color c) => ToHex(c)));
		cfg.Save();
		KbFx.Enabled = true;
		KbFx.Kick();
		if (!flag)
		{
			return;
		}
		U.Bg((object param0) =>
		{
			Sys.PauseLightStudio();
			UI(() =>
			{
				RefreshKbPage();
			});
		});
	}

	private Panel BuildKeyboard()
	{
		Panel panel = NewPage();
		Header(panel, "Klavye Işığı", "Victus 16 tek bölge RGB, doğrudan HP BIOS üzerinden. Oyunda efekt durur, takılma olmaz.");
		kbPrev = Place(panel, new KbPreview(), 30, 66, CW, 118);
		string[] array = cfg.KbColors.Split(',');
		for (int i = 0; i < 4; i++)
		{
			ref Color reference = ref kbPrev.Colors[i];
			reference = ParseHex(array[0]);
		}
		int[] array2 = new int[26]
		{
			21, 22, 23, 24, 25, 13, 15, 0, 1, 5,
			6, 3, 2, 20, 7, 18, 10, 14, 9, 16,
			17, 8, 19, 11, 12, 4
		};
		string[,] array3 = new string[26, 2]
		{
			{ "Müzik", "Sese göre yanar" },
			{ "Ekran Rengi", "Ekranla aynı renk" },
			{ "Plazma", "Akışkan renkler" },
			{ "Gökkuşağı Nefes", "Renk + nefes" },
			{ "Yıldızlar", "Parıltı" },
			{ "Kuzey Işığı", "Yeşil ↔ mor" },
			{ "Neon", "Camgöbeği / pembe" },
			{ "Sabit", "Renk 1" },
			{ "Nefes", "Söner / yanar" },
			{ "Kalp Atışı", "Tuk-tuk nabız" },
			{ "Flaş", "Hızlı çakma" },
			{ "İki Renk", "Renk 1 ↔ Renk 2" },
			{ "Renk Döngüsü", "Gökkuşağı" },
			{ "Rastgele", "Yeni renk geçişi" },
			{ "Ateş", "Titreyen alev" },
			{ "Lav", "Akan kızıl" },
			{ "Mum", "Sıcak titreşim" },
			{ "Gün Batımı", "Turuncu → mor" },
			{ "Okyanus", "Mavi dalgalar" },
			{ "Fırtına", "Şimşek çakar" },
			{ "Matrix", "Yeşil kod" },
			{ "Polis", "Kırmızı / mavi" },
			{ "CPU Yükü", "Yüke göre nabız" },
			{ "CPU Sıcaklık", "Yeşil → kırmızı" },
			{ "GPU Sıcaklık", "Yeşil → kırmızı" },
			{ "Kapalı", "Işık kapalı" }
		};
		Color[] array4 = new Color[26]
		{
			T.Red,
			T.Cyan,
			T.Purple,
			T.Green,
			T.Amber,
			T.Green,
			T.Purple,
			T.Cyan,
			T.Blue,
			T.Red,
			T.Amber,
			T.Purple,
			T.Green,
			T.Cyan,
			T.Red,
			T.Red,
			T.Amber,
			T.Amber,
			T.Blue,
			T.Blue,
			T.Green,
			T.Blue,
			T.Cyan,
			T.Amber,
			T.Green,
			T.Dim
		};
		Card card = Place(panel, new Card(), 30, 192, CW, 208);
		card.Title = "EFEKTLER  ·  ilk satır en iyileri";
		kbFxBtns = new SegBtn[array2.Length];
		kbFxIds = array2;
		int num = (CW - 32 - 36) / 7;
		for (int j = 0; j < array2.Length; j++)
		{
			int k = array2[j];
			kbFxBtns[j] = Place(card, new SegBtn(array3[j, 0], null, array4[j]), 16 + j % 7 * (num + 6), 30 + j / 7 * 44, num, 40);
			Tip(kbFxBtns[j], array3[j, 1], array3[j, 1]);
			kbFxBtns[j].Click += (object param0, EventArgs param1) =>
			{
				cfg.KbEffect = k;
				KbFx.Effect = k;
				TakeKbControl();
				UpdateKbButtons();
			};
		}
		MkLabel(panel, "RENK", T.Tiny, T.Sub, 30, 412, 60, 18);
		kbSlotBtns = new SegBtn[2];
		string[] array5 = new string[2] { "Renk 1  (ana)", "Renk 2  (İki Renk efekti)" };
		for (int num2 = 0; num2 < 2; num2++)
		{
			int s = num2;
			kbSlotBtns[num2] = Place(panel, new SegBtn(array5[num2], null, (num2 == 0) ? T.Red : T.Blue), 90 + num2 * 210, 406, 200, 30);
			kbSlotBtns[num2].Click += (object param0, EventArgs param1) =>
			{
				kbSlot = s;
				UpdateKbButtons();
			};
		}
		string[] array6 = new string[12]
		{
			"FF0055", "FF0000", "FF5A00", "FFB400", "FFFF00", "00FF40", "00FFC8", "00B4FF", "0040FF", "8000FF",
			"FF00C8", "FFFFFF"
		};
		for (int num3 = 0; num3 < array6.Length; num3++)
		{
			Color c = ParseHex(array6[num3]);
			Swatch swatch = Place(panel, new Swatch(c), 30 + num3 * 46, 442, 40, 36);
			swatch.Click += (object param0, EventArgs param1) =>
			{
				PickKbColor(c);
			};
		}
		FlatBtn flatBtn = Place(panel, new FlatBtn("Özel renk…"), 588, 444, 120, 32);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			using ColorDialog colorDialog = new ColorDialog();
			colorDialog.FullOpen = true;
			colorDialog.AnyColor = true;
			colorDialog.Color = KbFx.Base[kbSlot];
			if (colorDialog.ShowDialog(this) == DialogResult.OK)
			{
				PickKbColor(colorDialog.Color);
			}
		};
		FlatBtn flatBtn2 = Place(panel, new FlatBtn("OMEN teması"), 716, 444, 120, 32);
		flatBtn2.Click += (object param0, EventArgs param1) =>
		{
			ref Color reference2 = ref KbFx.Base[0];
			reference2 = ParseHex("FF0055");
			ref Color reference3 = ref KbFx.Base[1];
			reference3 = ParseHex("FFFFFF");
			cfg.KbEffect = (KbFx.Effect = 0);
			TakeKbControl();
			UpdateKbButtons();
		};
		sKbBright = Place(panel, new Slider(), 30, 484, (CW - 20) / 2, 50);
		sKbBright.Caption = "Parlaklık";
		sKbBright.Min = 5;
		sKbBright.Max = 100;
		sKbBright.Step = 5;
		sKbBright.Value = cfg.KbBright;
		sKbBright.Accent = T.Amber;
		sKbBright.Fmt = (int v) => "%" + v;
		sKbBright.Changed += (object param0, EventArgs param1) =>
		{
			cfg.KbBright = (KbFx.Bright = sKbBright.Value);
			TakeKbControl();
		};
		sKbSpeed = Place(panel, new Slider(), 30 + (CW - 20) / 2 + 20, 484, (CW - 20) / 2, 50);
		sKbSpeed.Caption = "Efekt hızı";
		sKbSpeed.Min = 0;
		sKbSpeed.Max = 100;
		sKbSpeed.Step = 5;
		sKbSpeed.Value = cfg.KbSpeed;
		sKbSpeed.Accent = T.Purple;
		sKbSpeed.Fmt = (int v) => (v >= 30) ? ((v >= 70) ? "hızlı" : "orta") : "yavaş";
		sKbSpeed.Changed += (object param0, EventArgs param1) =>
		{
			cfg.KbSpeed = (KbFx.Speed = sKbSpeed.Value);
			cfg.Save();
		};
		SettingRow settingRow = Place(panel, new SettingRow("Oyunda efekti durdur", "Oyun algılanınca efekt yazmayı bırakır, klavye sabit renkte kalır. Takılmayı önler, açık kalması önerilir."), 30, 538, CW, 56);
		tgKbPause = settingRow.Tg;
		tgKbPause.On = cfg.KbPauseGame;
		tgKbPause.Changed += (object param0, EventArgs param1) =>
		{
			cfg.KbPauseGame = tgKbPause.On;
			cfg.Save();
			if (!cfg.KbPauseGame)
			{
				KbFx.Paused = false;
			}
		};
		kbWarn = Place(panel, new Card(), 30, 602, CW, 60);
		kbWarn.Title = "OMEN LIGHT STUDIO";
		kbWarn.TitleColor = T.Amber;
		kbWarnLabel = MkLabel(kbWarn, "", T.Small, T.Sub, 16, 30, CW - 220, 24);
		kbWarnBtn = Place(kbWarn, new FlatBtn("Light Studio'yu kaldır"), CW - 16 - 180, 14, 180, 32);
		kbWarnBtn.Click += (object param0, EventArgs param1) =>
		{
			if (GhostBox.Show(this, I18n.L("OMEN Light Studio kaldırılacak; klavye ışığı artık bu uygulamadan yönetilecek (efektler dahil). Microsoft Store'dan tekrar kurulabilir. Devam edilsin mi?"), "NEXUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				kbWarnBtn.Enabled = false;
				U.Bg((object obj) =>
				{
					Sys.RemoveLightStudio();
					UI(() =>
					{
						kbWarnBtn.Enabled = true;
						TakeKbControl();
						RefreshKbPage();
						info.Set("OMEN Light Studio kaldırıldı, klavye ışığı bu uygulamada", T.Green);
					});
				});
			}
		};
		kbTimer = new System.Windows.Forms.Timer();
		kbTimer.Interval = 80;
		kbTimer.Tick += (object param0, EventArgs param1) =>
		{
			if (cfg.KbOn)
			{
				Color[] array7 = KbFx.Current;
				if (KbFx.Effect == 0 || KbFx.Paused || array7 == null || array7[0].IsEmpty)
				{
					double k2 = (double)KbFx.Bright / 100.0;
					array7 = Array.ConvertAll(KbFx.Base, (Color x) => Color.FromArgb((int)((double)(int)x.R * k2), (int)((double)(int)x.G * k2), (int)((double)(int)x.B * k2)));
				}
				kbPrev.Colors = array7;
				kbPrev.LightOff = KbFx.Effect == 4;
				kbPrev.Invalidate();
			}
		};
		UpdateKbButtons();
		return panel;
	}

	private void PickKbColor(Color c)
	{
		KbFx.Base[kbSlot] = c;
		if (kbSlot == 0)
		{
			KbFx.Base[2] = c;
			KbFx.Base[3] = c;
		}
		int effect = KbFx.Effect;
		if (effect != 0 && effect != 1 && effect != 5 && effect != 6 && effect != 3 && effect != 25)
		{
			cfg.KbEffect = (KbFx.Effect = ((kbSlot == 1) ? 3 : 0));
			UpdateKbButtons();
		}
		TakeKbControl();
	}

	private void UpdateKbButtons()
	{
		for (int i = 0; i < kbFxBtns.Length; i++)
		{
			kbFxBtns[i].Selected = cfg.KbOn && kbFxIds[i] == cfg.KbEffect;
			kbFxBtns[i].Invalidate();
		}
		if (kbSlotBtns != null)
		{
			for (int j = 0; j < 2; j++)
			{
				kbSlotBtns[j].Selected = j == kbSlot;
				kbSlotBtns[j].Invalidate();
			}
		}
	}

	private void RefreshKbPage()
	{
		UpdateKbButtons();
		U.Bg((object param0) =>
		{
			bool ls = Sys.LightStudioRunning() || Sys.LightStudioPresent();
			Color[] cur = ((Kbd.Available && !cfg.KbOn) ? Kbd.Read() : null);
			UI(() =>
			{
				kbWarn.Visible = ls;
				kbWarnLabel.Text = (cfg.KbOn ? "Yüklü. Bu uygulama klavyeyi yönettiği için Light Studio durduruldu; kaldırırsan açılışta tekrar başlamaz." : "Şu an klavyeyi Light Studio yönetiyor. Bir efekt veya renk seçince bu uygulama devralır.");
				if (cur != null)
				{
					kbPrev.Colors = cur;
					kbPrev.Invalidate();
				}
				if (!Kbd.Available)
				{
					info.Set("Klavye ışığı: HP BIOS erişimi yok", T.Red);
				}
			});
		});
	}

	private Panel BuildOptimize()
	{
		Panel panel = NewPage();
		Header(panel, "Optimizasyon", "Bilgisayarın tüm FPS'i etkileyen ayarları. Tek tıkla uygulanır, hepsi geri alınabilir.");
		FlatBtn flatBtn = Place(panel, new FlatBtn("Yenile"), 732, 10, 118, 32);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			RefreshTweaks();
		};
		Panel panel2 = new Panel();
		panel2.BackColor = T.Bg;
		panel2.AutoScroll = true;
		Place(panel, panel2, 30, 66, CW + 18, 600);
		List<Tweak> list = new List<Tweak>(BuildTweaks());
		// Hassas fare modu FALCON sekmesinde.
		list.RemoveAll((Tweak x) => x.Title.StartsWith("Hassas fare"));
		Tweak tweak = list.Find((Tweak x) => x.Title.StartsWith("Eski VictusMiniControl"));
		if (tweak != null)
		{
			list.Remove(tweak);
			list.Add(tweak);
		}
		Tweak[] array = list.ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			TweakRow rr;
			TweakRow tweakRow = (rr = Place(panel2, new TweakRow(array[num]), 0, num * 70, CW, 62));
			if (array[num] == tweak)
			{
				tweakRow.Visible = false;
				U.Bg((object param0) =>
				{
					bool flag = false;
					try
					{
						flag = Sys.OldFound();
					}
					catch
					{
					}
					if (flag)
					{
						UI(() =>
						{
							rr.Visible = true;
						});
					}
				});
			}
			tweakRow.Btn.Click += (object param0, EventArgs param1) =>
			{
				RunTweak(rr);
			};
			tweakRows.Add(tweakRow);
		}
		return panel;
	}

	// ---- FALCON: akıcılık, nişangâh, hassasiyet, sekme antrenmanı ----
	// Hepsi yalnızca Windows / ekran tarafında çalışır: oyunun belleğine ya da fare girişine dokunmaz.

	private System.Windows.Forms.Timer falconTm;

	private Panel falconPanel;

	// Pencere simge durumundan dönünce FALCON açıksa canlı verileri yeniden başlat.
	private void FalconWake()
	{
		if (falconTm == null || falconTm.Enabled || falconPanel == null || falconPanel.IsDisposed || !falconPanel.Visible || !Visible || WindowState == FormWindowState.Minimized)
		{
			return;
		}
		FalconAnim.Running = true;
		try
		{
			FpsEtw.Start();
		}
		catch
		{
		}
		falconTm.Start();
	}

	private System.Windows.Forms.Timer falconSaveTm;

	private System.Threading.Timer smoothTm;

	private bool smoothTimerRes;

	private bool smoothGov;

	private int falconPidName = -1;

	private string falconName = "";

	private static readonly Color[] FalconColors = new Color[6]
	{
		Color.FromArgb(0, 255, 0),
		Color.FromArgb(0, 230, 255),
		Color.FromArgb(255, 40, 60),
		Color.FromArgb(255, 220, 0),
		Color.FromArgb(255, 255, 255),
		Color.FromArgb(255, 80, 220)
	};

	private static readonly string[] SmoothKeep = new string[8] { "discord", "spotify", "obs64", "obs32", "streamlabs obs", "teamspeak", "ts3client_win64", "medal" };

	private void FalconSave()
	{
		if (falconSaveTm == null)
		{
			falconSaveTm = new System.Windows.Forms.Timer();
			falconSaveTm.Interval = 800;
			falconSaveTm.Tick += (object s, EventArgs e) =>
			{
				falconSaveTm.Stop();
				U.Bg((object o) =>
				{
					try
					{
						cfg.Save();
					}
					catch
					{
					}
				});
			};
		}
		falconSaveTm.Stop();
		falconSaveTm.Start();
	}

	// Oyun açık mı (nişangâhın "yalnızca oyunda" seçeneği için).
	private bool crossInGame;

	private void FalconCrossApply()
	{
		int ci = Math.Max(0, Math.Min(FalconColors.Length - 1, cfg.XI("ch_color", 0)));
		bool on = cfg.XB("ch_on", def: false) && (!cfg.XB("ch_game", def: true) || crossInGame);
		Crosshair.Apply(on, cfg.XI("ch_style", 1), cfg.XI("ch_size", 7), cfg.XI("ch_thick", 2), cfg.XI("ch_gap", 3), FalconColors[ci], cfg.XB("ch_outline", def: true), cfg.XI("ch_alpha", 100));
	}

	private string AimBestText()
	{
		string[] keys = new string[3] { "aim_best_flick", "aim_best_track", "aim_best_react" };
		string[] lv = new string[3] { "Kolay", "Orta", "Zor" };
		List<string> parts = new List<string>();
		for (int m = 0; m < 3; m++)
		{
			for (int l = 2; l >= 0; l--)
			{
				if (double.TryParse(cfg.X(keys[m] + "_" + l, ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) && v >= 0.0)
				{
					string val = (m == 0) ? (v.ToString("0") + " isabet") : ((m == 1) ? ("%" + v.ToString("0")) : (v.ToString("0") + " ms"));
					parts.Add(AimTrainer.Modes[m] + " " + val + " (" + lv[l] + ")");
					break;
				}
			}
		}
		return (parts.Count == 0) ? "Henüz skor yok. Bir mod seç ve başla." : ("En iyi skorlar:  " + string.Join("   ·   ", parts.ToArray()));
	}

	private Panel BuildFalcon()
	{
		Panel panel = NewPage();
		FalconHero hero = Place(panel, new FalconHero(), 30, 10, CW, 146);
		Panel sc = new Panel();
		sc.BackColor = T.Bg;
		sc.AutoScroll = true;
		Place(panel, sc, 30, 166, CW + 18, 500);
		List<FCard> cards = new List<FCard>();
		int y = 0;
		int iw = CW - 32;

		// 1) Akıcılık
		FCard c1 = Place(sc, new FCard(), 0, y, CW, 190);
		c1.Title = "AKICILIK";
		c1.Accent = T.Cyan;
		cards.Add(c1);
		SettingRow smooth = Place(c1, new SettingRow("Akıcılık modu (oyunda otomatik)", "Oyun açılınca: Windows zamanlayıcısı 0,5 ms, oyun önceliği yüksek, arka plan uygulamaları verimli modda (Discord / OBS / Spotify hariç). Oyun kapanınca hepsi geri alınır. Ağ ayarlarına dokunmaz."), 16, 48, iw, 64);
		smooth.Tg.On = cfg.XB("smooth", def: false);
		smooth.Tg.Changed += (object s, EventArgs e) =>
		{
			cfg.XS("smooth", smooth.Tg.On ? "1" : "0");
			FalconSave();
			if (gameRunning)
			{
				if (smooth.Tg.On)
				{
					SmoothStart(null);
				}
				else
				{
					SmoothStop();
				}
			}
			info.Set(smooth.Tg.On ? "Akıcılık modu açık · bir sonraki oyunda otomatik devreye girer" : "Akıcılık modu kapalı", smooth.Tg.On ? T.Green : T.Sub);
		};
		Label smoothState = MkLabel(c1, "", T.Small, T.Sub, 18, 122, iw, 20);
		Label tip = MkLabel(c1, "İpucu: oyunda FPS'i ekranın yenileme hızının biraz altına sabitlemek (ör. 165 Hz → 162) kare süresini en çok düzleştiren ayardır.", T.Small, T.Dim, 18, 148, iw, 34);
		y += 198;
		FrameGraph graph = Place(sc, new FrameGraph(), 0, y, CW, 150);
		y += 158;

		// 2) Hassas fare (eski "Nişan modu" Windows ayarı)
		Tweak aimTw = Array.Find(BuildTweaks(), (Tweak t) => t.Title.StartsWith("Hassas fare"));
		if (aimTw != null)
		{
			TweakRow rr = Place(sc, new TweakRow(aimTw), 0, y, CW, 62);
			rr.Btn.Click += (object s, EventArgs e) =>
			{
				RunTweak(rr);
			};
			tweakRows.Add(rr);
			y += 70;
		}

		// 3) Nişangâh
		FCard c2 = Place(sc, new FCard(), 0, y, CW, 470);
		c2.Title = "EKRAN NİŞANGÂHI";
		c2.Accent = T.Green;
		cards.Add(c2);
		int lw = 500;
		SettingRow chOn = Place(c2, new SettingRow("Ekranda nişangâh göster", "Sadece görüntü: tıklamaları geçirir, oyuna dokunmaz. Oyunda \"pencereli tam ekran\" seçili olmalı."), 16, 48, lw, 64);
		chOn.Tg.On = cfg.XB("ch_on", def: false);
		ChoiceBar chStyle = Place(c2, new ChoiceBar(), 16, 122, lw, 34);
		chStyle.Items = Crosshair.Styles;
		chStyle.Index = cfg.XI("ch_style", 1);
		ChoiceBar chColor = Place(c2, new ChoiceBar(), 16, 164, lw, 34);
		chColor.Swatches = FalconColors;
		chColor.Index = cfg.XI("ch_color", 0);
		Slider sSize = Place(c2, new Slider(), 16, 208, 240, 50);
		sSize.Caption = "Boyut";
		sSize.Min = 2;
		sSize.Max = 30;
		sSize.Value = cfg.XI("ch_size", 7);
		sSize.Accent = T.Green;
		Slider sThick = Place(c2, new Slider(), 276, 208, 240, 50);
		sThick.Caption = "Kalınlık";
		sThick.Min = 1;
		sThick.Max = 6;
		sThick.Value = cfg.XI("ch_thick", 2);
		sThick.Accent = T.Green;
		Slider sGap = Place(c2, new Slider(), 16, 266, 240, 50);
		sGap.Caption = "Boşluk";
		sGap.Min = 0;
		sGap.Max = 15;
		sGap.Value = cfg.XI("ch_gap", 3);
		sGap.Accent = T.Green;
		Slider sAlpha = Place(c2, new Slider(), 276, 266, 240, 50);
		sAlpha.Caption = "Görünürlük";
		sAlpha.Min = 30;
		sAlpha.Max = 100;
		sAlpha.Step = 5;
		sAlpha.Value = cfg.XI("ch_alpha", 100);
		sAlpha.Fmt = (int v) => "%" + v;
		sAlpha.Accent = T.Green;
		SettingRow chGame = Place(c2, new SettingRow("Yalnızca oyun açıkken göster", "Oyun algılanınca belirir, oyun kapanınca kaybolur. Kapalıysa masaüstünde de görünür."), 16, 324, lw, 64);
		chGame.Tg.On = cfg.XB("ch_game", def: true);
		SettingRow chOut = Place(c2, new SettingRow("Siyah kontur", "Açık ve karışık zeminlerde (kar, gökyüzü, duman) nişangâhın kaybolmasını önler."), 16, 396, lw, 64);
		chOut.Tg.On = cfg.XB("ch_outline", def: true);
		CrossPreview prev = Place(c2, new CrossPreview(), 536, 48, 268, 268);
		Action syncPrev = () =>
		{
			prev.Style = chStyle.Index;
			prev.Size2 = U.S(sSize.Value);
			prev.Thick = Math.Max(1, U.S(sThick.Value));
			prev.Gap = U.S(sGap.Value);
			prev.Color2 = FalconColors[chColor.Index];
			prev.Outline = chOut.Tg.On;
			prev.Alpha = sAlpha.Value;
			prev.Bump();
		};
		syncPrev();
		EventHandler chChanged = (object s, EventArgs e) =>
		{
			cfg.XS("ch_on", chOn.Tg.On ? "1" : "0");
			cfg.XS("ch_style", chStyle.Index.ToString());
			cfg.XS("ch_color", chColor.Index.ToString());
			cfg.XS("ch_size", sSize.Value.ToString());
			cfg.XS("ch_thick", sThick.Value.ToString());
			cfg.XS("ch_gap", sGap.Value.ToString());
			cfg.XS("ch_alpha", sAlpha.Value.ToString());
			cfg.XS("ch_game", chGame.Tg.On ? "1" : "0");
			cfg.XS("ch_outline", chOut.Tg.On ? "1" : "0");
			syncPrev();
			FalconCrossApply();
			FalconSave();
		};
		chOn.Tg.Changed += chChanged;
		chStyle.Changed += chChanged;
		chColor.Changed += chChanged;
		sSize.Changed += chChanged;
		sThick.Changed += chChanged;
		sGap.Changed += chChanged;
		sAlpha.Changed += chChanged;
		chGame.Tg.Changed += chChanged;
		chOut.Tg.Changed += chChanged;
		y += 478;

		// 4) Hassasiyet hesaplayıcı
		FCard c3 = Place(sc, new FCard(), 0, y, CW, 208);
		c3.Title = "HASSASİYET · cm/360";
		c3.Accent = T.Purple;
		cards.Add(c3);
		string[] gnames = Array.ConvertAll(SensCalc.Games, (SensCalc.Game g) => g.Name);
		ChoiceBar game = Place(c3, new ChoiceBar(), 16, 48, iw, 34);
		game.Items = gnames;
		game.Index = cfg.XI("sens_game", 0);
		MkLabel(c3, "Fare DPI", T.Small, T.Sub, 18, 94, 120, 20);
		MkLabel(c3, "Oyun içi hassasiyet", T.Small, T.Sub, 178, 94, 180, 20);
		TextBox tbDpi = Place(c3, new TextBox(), 18, 116, 140, 28);
		TextBox tbSens = Place(c3, new TextBox(), 178, 116, 140, 28);
		TextBox[] array = new TextBox[2] { tbDpi, tbSens };
		foreach (TextBox tb in array)
		{
			tb.BorderStyle = BorderStyle.None;
			tb.BackColor = T.CardHi;
			tb.ForeColor = T.Text;
			tb.Font = T.Body;
		}
		tbDpi.Text = cfg.X("sens_dpi", "800");
		tbSens.Text = cfg.X("sens_val", SensCalc.Games[game.Index].Def.ToString(System.Globalization.CultureInfo.CurrentCulture));
		Label big = MkLabel(c3, "", T.H1, T.Purple, 346, 100, 460, 44);
		Label conv = MkLabel(c3, "", T.Small, T.Sub, 18, 158, iw, 64);
		Action calc = () =>
		{
			int.TryParse(tbDpi.Text.Trim(), out var dpi);
			string sv = tbSens.Text.Trim().Replace("%", "");
			if (!double.TryParse(sv.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var sens))
			{
				sens = 0.0;
			}
			double cm = SensCalc.Cm360(game.Index, sens, dpi);
			if (cm <= 0.0)
			{
				big.Text = "DPI ve hassasiyet gir";
				conv.Text = "";
				return;
			}
			big.Text = cm.ToString("0.0") + " cm / 360°";
			string kind = (cm < 20.0) ? "çok hızlı (yakın dövüş, savunmada zor)" : ((cm < 30.0) ? "hızlı (Fortnite / Apex için yaygın)" : ((cm < 45.0) ? "dengeli (çoğu FPS oyuncusu burada)" : "yavaş (uzak mesafe, taktik FPS)"));
			StringBuilder sb = new StringBuilder("Fareyi " + cm.ToString("0.0") + " cm kaydırınca tam tur dönersin: " + kind + ".\r\nAynı hisse diğer oyunlarda: ");
			for (int i = 0; i < SensCalc.Games.Length; i++)
			{
				if (i != game.Index)
				{
					sb.Append(SensCalc.Games[i].Name + " " + SensCalc.Fmt(i, SensCalc.SensFor(i, cm, dpi)) + "   ");
				}
			}
			conv.Text = sb.ToString();
			cfg.XS("sens_game", game.Index.ToString());
			cfg.XS("sens_dpi", tbDpi.Text.Trim());
			cfg.XS("sens_val", tbSens.Text.Trim());
			FalconSave();
		};
		game.Changed += (object s, EventArgs e) =>
		{
			tbSens.Text = SensCalc.Games[game.Index].Def.ToString(System.Globalization.CultureInfo.CurrentCulture);
			calc();
		};
		tbDpi.TextChanged += (object s, EventArgs e) =>
		{
			calc();
		};
		tbSens.TextChanged += (object s, EventArgs e) =>
		{
			calc();
		};
		calc();
		y += 216;

		// 5) Antrenman merkezi
		FCard c4 = Place(sc, new FCard(), 0, y, CW, 168);
		c4.Title = "ANTRENMAN MERKEZİ";
		c4.Desc = "Ayrı pencerede, yalnızca kendi elinle çalışılan nişan alıştırmaları. Oyuna dokunmaz. Isınma için 3-5 dakika yeterli.";
		c4.Accent = T.Amber;
		cards.Add(c4);
		Label bestLbl = MkLabel(c4, AimBestText(), T.Small, T.Sub, 18, 130, CW - 36, 24);
		string[] tNames = new string[5] { "Flick", "Takip", "Reaksiyon", "Sekme", "Fare Hz testi" };
		int bw = (CW - 32 - 4 * 10) / 5;
		for (int i = 0; i < tNames.Length; i++)
		{
			int mi = i;
			FlatBtn tb = Place(c4, new FlatBtn(tNames[i]), 16 + i * (bw + 10), 80, bw, 38);
			tb.Primary = i == 0;
			tb.Click += (object s, EventArgs e) =>
			{
				Form f;
				if (mi <= 2)
				{
					f = new AimTrainer(mi, (string k) => cfg.X(k, ""), (string k, string v) =>
					{
						cfg.XS(k, v);
						FalconSave();
					});
				}
				else if (mi == 3)
				{
					f = new RecoilTrainer();
				}
				else
				{
					f = new MouseRateTest();
				}
				f.FormClosed += (object s2, FormClosedEventArgs e2) =>
				{
					if (!bestLbl.IsDisposed)
					{
						bestLbl.Text = AimBestText();
					}
				};
				f.Show();
			};
		}
		y += 176;

		// Canlı veriler: yalnızca sayfa açıkken
		falconPanel = panel;
		System.Windows.Forms.Timer ftm = new System.Windows.Forms.Timer();
		falconTm = ftm;
		ftm.Interval = 500;
		ftm.Tick += (object s, EventArgs e) =>
		{
			if (panel.IsDisposed || !panel.Visible || !Visible || WindowState == FormWindowState.Minimized)
			{
				FalconAnim.Running = false;
				ftm.Stop();
				return;
			}
			try
			{
				// Boşta kendiliğinden kapanan ölçüm oturumu sayfa açıkken yeniden açılsın.
				FpsEtw.Start();
			}
			catch
			{
			}
			FalconTick(hero, graph, smoothState);
		};
		panel.Disposed += (object s, EventArgs e) =>
		{
			ftm.Stop();
			ftm.Dispose();
		};
		panel.VisibleChanged += (object s, EventArgs e) =>
		{
			bool v = panel.Visible;
			FalconAnim.Running = v;
			if (v)
			{
				try
				{
					FpsEtw.Start();
				}
				catch
				{
				}
				for (int i = 0; i < cards.Count; i++)
				{
					cards[i].Reveal(i * 110);
				}
				ftm.Start();
				FalconTick(hero, graph, smoothState);
			}
			else
			{
				ftm.Stop();
			}
		};
		if (cfg.XB("ch_on", def: false))
		{
			UI(() =>
			{
				FalconCrossApply();
			});
		}
		return panel;
	}

	private void FalconTick(FalconHero hero, FrameGraph graph, Label smoothState)
	{
		int pid = 0;
		int fps = -1;
		// Oyun açıksa onu ölç; değilse en çok kare üreten uygulamayı.
		string gn = McJava.ProcOf(gameName);
		if (gameRunning && !string.IsNullOrEmpty(gn))
		{
			try
			{
				Process[] ps = Process.GetProcessesByName(gn);
				foreach (Process p2 in ps)
				{
					int f2 = FpsEtw.ForPid(p2.Id);
					if (f2 > fps)
					{
						fps = f2;
						pid = p2.Id;
					}
					p2.Dispose();
				}
			}
			catch
			{
			}
		}
		if (pid == 0)
		{
			try
			{
				fps = Fps.BusiestGame(out pid);
			}
			catch
			{
				pid = 0;
			}
		}
		if (pid != 0 && pid != FrameTimes.Pid)
		{
			FrameTimes.Pid = pid;
		}
		if (pid != 0 && pid != falconPidName)
		{
			falconPidName = pid;
			try
			{
				using Process p = Process.GetProcessById(pid);
				falconName = p.ProcessName;
			}
			catch
			{
				falconName = "";
			}
		}
		FrameTimes.Stats st = FrameTimes.Get(10.0, 240);
		bool live = pid != 0 && fps > 0 && st.Frames >= 10;
		hero.Live = live;
		if (live)
		{
			hero.Fps = st.AvgFps.ToString("0");
			hero.Low = st.Low1.ToString("0");
			hero.Stutter = st.Stutters.ToString();
			hero.Src = falconName.Replace("-Win64-Shipping", "") + "\r\nort. " + st.AvgMs.ToString("0.0") + " ms · en uzun " + st.MaxMs.ToString("0") + " ms";
		}
		else
		{
			hero.Fps = "--";
			hero.Low = "--";
			hero.Stutter = "--";
			hero.Src = "Oyun bekleniyor";
		}
		graph.Data = live ? st.Recent : new float[0];
		graph.Invalidate();
		string s;
		if (!cfg.XB("smooth", def: false))
		{
			s = "Kapalı";
		}
		else if (gameRunning && (smoothTimerRes || smoothGov))
		{
			s = "AKTİF · zamanlayıcı " + (timerResApplied ? "0,5 ms" : "varsayılan") + " · " + BgGovernor.Count + " arka plan uygulaması verimli modda";
		}
		else
		{
			s = "Hazır · oyun açılınca devreye girer";
		}
		smoothState.Text = "Durum: " + s;
	}

	private bool AiEcoActive()
	{
		return cfg.AiOn && cfg.XB("aieco", def: true);
	}

	private void SmoothStart(string name)
	{
		if (!cfg.XB("smooth", def: false))
		{
			return;
		}
		smoothTimerRes = true;
		TimerResSync();
		string gname = McJava.ProcOf(name);
		U.Bg((object o) =>
		{
			Thread.Sleep(4000);
			if (string.IsNullOrEmpty(gname))
			{
				return;
			}
			try
			{
				Process[] ps = Process.GetProcessesByName(gname);
				foreach (Process p in ps)
				{
					try
					{
						if (p.PriorityClass == ProcessPriorityClass.Normal)
						{
							p.PriorityClass = ProcessPriorityClass.AboveNormal;
						}
					}
					catch
					{
					}
					p.Dispose();
				}
			}
			catch
			{
			}
		});
		if (smoothTm == null)
		{
			smoothTm = new System.Threading.Timer((object o) =>
			{
				// AI zaten arka planı yönetiyorsa karışma.
				if (AiEcoActive() || !gameRunning || smoothTm == null)
				{
					return;
				}
				try
				{
					HashSet<string> keep = GameKeep();
					string[] smoothKeep = SmoothKeep;
					foreach (string k in smoothKeep)
					{
						keep.Add(k);
					}
					BgGovernor.Fg();
					BgGovernor.Tick(keep, battery: false);
					if (smoothTm == null)
					{
						// Bu tur çalışırken oyun bitti: az önce kısılanları geri al.
						BgGovernor.RestoreAll();
					}
					else
					{
						smoothGov = true;
					}
				}
				catch
				{
				}
			}, null, 5000, 5000);
		}
	}

	private void SmoothStop()
	{
		System.Threading.Timer t = smoothTm;
		smoothTm = null;
		try
		{
			t?.Dispose();
		}
		catch
		{
		}
		if (smoothGov && !AiEcoActive())
		{
			U.Bg((object o) =>
			{
				try
				{
					BgGovernor.RestoreAll();
				}
				catch
				{
				}
			});
		}
		smoothGov = false;
		smoothTimerRes = false;
		TimerResSync();
	}

	private Panel BuildStartup()
	{
		Panel panel = NewPage();
		Header(panel, "Başlangıç Uygulamaları", "Windows açılışında çalışan programlar. Kapatılanlar RAM ve CPU'yu oyuna bırakır.");
		FlatBtn flatBtn = Place(panel, new FlatBtn("Yenile"), 732, 10, 118, 32);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			RefreshStartup();
		};
		startupList = new Panel();
		startupList.BackColor = T.Bg;
		startupList.AutoScroll = true;
		Place(panel, startupList, 30, 66, CW + 18, 600);
		return panel;
	}

	private void RefreshStartup()
	{
		List<StartupItem> list = StartupApps.List();
		startupList.SuspendLayout();
		ClearDispose(startupList);
		int num = 0;
		foreach (StartupItem item in list)
		{
			string desc = ((item.Command.Length > 110) ? (item.Command.Substring(0, 107) + "…") : item.Command);
			SettingRow settingRow = Place(startupList, new SettingRow(item.Show ?? item.Name, desc), 0, num, CW, 56);
			settingRow.Hint = item.Hint;
			settingRow.Tg.On = item.Enabled;
			StartupItem cur = item;
			SettingRow row = settingRow;
			settingRow.Tg.Changed += (object param0, EventArgs param1) =>
			{
				string name = cur.Show ?? cur.Name;
				if (!StartupApps.Set(cur, row.Tg.On))
				{
					row.Tg.On = cur.Enabled;
					info.Set("\u200b" + name + ": " + I18n.L("başlangıç ayarı değiştirilemedi"), T.Red);
					return;
				}
				info.Set("\u200b" + name + I18n.L(row.Tg.On ? " açılışta başlayacak" : " artık açılışta başlamayacak"), T.Green);
			};
			num += 62;
		}
		startupList.ResumeLayout();
	}

	private Panel BuildSettings()
	{
		Panel panel = NewPage();
		Header(panel, "Ayarlar", "Otomasyon, OMEN tuşu ve başlangıç seçenekleri.");
		FlatBtn flatBtn = Place(panel, new FlatBtn("Donanım uyumluluğu"), 660, 10, 190, 32);
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			ShowCompat(firstTime: false);
		};
		FlatBtn resetBtn = Place(panel, new FlatBtn("Her şeyi geri al"), 490, 10, 160, 32);
		resetBtn.Click += (object param0, EventArgs param1) =>
		{
			FactoryReset();
		};
		Tip(resetBtn, "Fabrika ayarları: NEXUS'un bu bilgisayarda yaptığı bütün değişiklikleri geri alır.", "Factory reset: undoes every change NEXUS made to this PC.");
		Panel panel2 = new Panel();
		panel2.BackColor = T.Bg;
		panel2.AutoScroll = true;
		Place(panel, panel2, 30, 66, CW + 18, 600);
		string[,] array = new string[15, 2]
		{
			{ "Windows açılışında başlat", "Oturum açılınca tepside, yönetici olarak sessizce başlar (pilde de). OMEN tuşu için gerekli." },
			{ "OMEN tuşu bu uygulamayı açsın", "Klavyedeki OMEN tuşu paneli açar / gizler. OMEN Gaming Hub'ı kaldırırsan yalnızca bu uygulama açılır." },
			{ "Oyun açılınca otomatik MAKSİMUM", "Listeden bir oyun algılanınca (adaptör takılıysa) Maksimum moda geçer, oyun kapanınca önceki moda döner." },
			{ "Maksimum modunda fanlar MAX", "Maksimum moddayken fanlar tam hızda döner (en serin, en stabil boost). Kapalıysa Fan sayfasındaki mod kullanılır." },
			{ "CPU güç ve sıcaklık sınırları (Dengeli 80°C · Performans 45 W / 80°C · Maksimum 65–80 W / 100°C)", "Ryzen SMU üzerinden her modun güç ve sıcaklık sınırını uygular; HP geri alırsa 3 sn'de bir yeniden yazar." },
			{ "Oyunda OMEN Light Studio'yu duraklat", "Oyun açılınca klavye ışığı uygulaması durur (klavye son rengini korur, takılma yapmaz); oyun kapanınca efektler geri gelir." },
			{ "Oyun sırasında GPU OC", "Oyun algılanınca GPU sayfasındaki OC değerleri uygulanır, oyun kapanınca stoka döner." },
			{ "Adaptör çıkınca otomatik DENGELİ", "Pile geçince Dengeli moda, adaptör takılınca önceki moda döner. Pil ömrü için NEXUS × AEGIS'i kullan." },
			{ "Canlı telemetri", "Panel açıkken CPU/GPU/fan değerlerini gösterir. Oyun sırasında ve pencere gizliyken zaten durur." },
			{ "Akıllı Mod (AI)", "Ön plandaki uygulamayı, tam ekranı, CPU/GPU yükünü, sıcaklığı ve pili izler; modu ve fanları kendisi seçer. Elle seçtiğin modu uygulamaya göre öğrenir." },
			{ "AI: pilde ekranı 60 Hz yap", "Akıllı Mod açıkken pile geçince (oyun yoksa) ekranı 60 Hz'e alır, adaptör takılınca en yüksek Hz'e döner. Pil ömrünü belirgin uzatır." },
			{ "AI: arka plan uygulamalarını verimli çalıştır", "Ön planda olmayan uygulamalar Windows Verimlilik moduna (EcoQoS) alınır. İndirme / disk işi yapanlara, oyunlara ve sisteme dokunulmaz." },
			{ "Açılış animasyonu", "Uygulama açılırken 7 saniyelik NEXUS giriş animasyonu (tıkla / tuşa bas: geç). Tepside başlarken gösterilmez." },
			{ "Animasyon sesleri", "Açılış ve kapanış animasyonlarına eşlik eden sinematik sesler (darbeler, yıldırım, kül). Kapalıysa animasyonlar sessiz oynar." },
			{ "Kapanış animasyonu", "Pencereyi kapatınca yıldırım düşer, pencere yanıp kül olarak savrulur (yaklaşık 2 sn)." }
		};
		Toggle[] array2 = new Toggle[array.GetLength(0)];
		for (int num = 0; num < array2.Length; num++)
		{
			SettingRow settingRow = Place(panel2, new SettingRow(array[num, 0], array[num, 1]), 0, 252 + num * 66, CW, 58);
			array2[num] = settingRow.Tg;
			if (num == 10 || num == 11)
			{
				aiRows.Add(settingRow);
			}
			if (num >= 9 && num <= 11)
			{
				settingRow.Hint = "önerilen";
			}
			if (num == 9)
			{
				settingRow.Link = true;
				settingRow.Desc = "AI'yi NEXUS × AI sekmesinden aç, kapat ve ayarla. Plan, watt, fan ve oyun yönetimini birlikte üstlenir.";
				settingRow.Click += (object param0, EventArgs param1) =>
				{
					ShowPageSmooth(12);
				};
				aiLinkRow = settingRow;
			}
		}
		tgStartup = array2[0];
		tgKey = array2[1];
		tgAuto = array2[2];
		tgMaxFan = array2[3];
		Toggle tgCpu = array2[4];
		Toggle tgLight = array2[5];
		tgOc = array2[6];
		tgBatt = array2[7];
		tgTele = array2[8];
		tgAi = array2[9];
		Toggle tgCfx = array2[14];
		tgCfx.On = cfg.XB("closefx", def: true);
		tgCfx.Changed += (object param0, EventArgs param1) =>
		{
			cfg.XS("closefx", tgCfx.On ? "1" : "0");
			cfg.Save();
		};
		Toggle tgSnd = array2[13];
		tgSnd.On = cfg.XB("splashsnd", def: true);
		tgSnd.Changed += (object param0, EventArgs param1) =>
		{
			cfg.XS("splashsnd", tgSnd.On ? "1" : "0");
			cfg.Save();
		};
		Toggle tgSplash = array2[12];
		tgSplash.On = cfg.XB("splash", def: true);
		tgSplash.Changed += (object param0, EventArgs param1) =>
		{
			cfg.XS("splash", tgSplash.On ? "1" : "0");
			cfg.Save();
		};
		Toggle tgEco = array2[11];
		tgEco.On = cfg.XB("aieco", def: true);
		tgEco.Changed += (object param0, EventArgs param1) =>
		{
			cfg.XS("aieco", tgEco.On ? "1" : "0");
			cfg.Save();
			if (!tgEco.On)
			{
				U.Bg((object obj) =>
				{
					BgGovernor.RestoreAll();
				});
			}
		};
		Toggle tgHz = array2[10];
		tgHz.On = cfg.AiDisplay;
		tgHz.Changed += (object param0, EventArgs param1) =>
		{
			cfg.AiDisplay = tgHz.On;
			cfg.Save();
			aiLowHz = null;
		};
		tgAi.On = cfg.AiOn;
		UpdateAiLinkRow();
		UpdateAiLocks();
		tgCpu.On = cfg.CpuCap;
		tgLight.On = cfg.PauseLight;
		tgLight.Changed += (object param0, EventArgs param1) =>
		{
			cfg.PauseLight = tgLight.On;
			cfg.Save();
		};
		tgCpu.Changed += (object param0, EventArgs param1) =>
		{
			cfg.CpuCap = tgCpu.On;
			cfg.Save();
			ApplyCpuNow();
		};
		tgKey.On = cfg.OmenKey;
		tgAuto.On = cfg.AutoGame;
		tgMaxFan.On = cfg.MaxFanInMax;
		tgOc.On = cfg.GameOc;
		tgBatt.On = cfg.BatterySilent;
		tgTele.On = cfg.Telemetry;
		RefreshStartupToggle();
		tgStartup.Changed += (object param0, EventArgs param1) =>
		{
			bool want = tgStartup.On;
			U.Bg((object obj) =>
			{
				bool ok = Sys.SetStartup(want);
				bool now = Sys.StartupOn();
				UI(() =>
				{
					tgStartup.On = now;
					info.Set((!ok || now != want) ? "Başlangıç görevi ayarlanamadı" : (want ? "Windows açılışında başlatma etkin" : "Windows açılışında başlatma kapatıldı"), ok ? T.Green : T.Red);
				});
			});
		};
		tgKey.Changed += (object param0, EventArgs param1) =>
		{
			cfg.OmenKey = tgKey.On;
			cfg.Save();
			if (cfg.OmenKey)
			{
				StartKeyWatcher();
			}
			else
			{
				StopKeyWatcher();
			}
		};
		tgAuto.Changed += (object param0, EventArgs param1) =>
		{
			cfg.AutoGame = tgAuto.On;
			cfg.Save();
			UpdateModeUi();
		};
		tgMaxFan.Changed += (object param0, EventArgs param1) =>
		{
			cfg.MaxFanInMax = tgMaxFan.On;
			cfg.Save();
			ApplyFanAsync();
		};
		tgOc.Changed += (object param0, EventArgs param1) =>
		{
			cfg.GameOc = tgOc.On;
			cfg.Save();
		};
		tgBatt.Changed += (object param0, EventArgs param1) =>
		{
			cfg.BatterySilent = tgBatt.On;
			cfg.Save();
		};
		tgTele.Changed += (object param0, EventArgs param1) =>
		{
			cfg.Telemetry = tgTele.On;
			cfg.Save();
		};
		int num2 = 252 + array2.Length * 66;
		Card card = Place(panel2, new Card(), 0, 0, CW, 242);
		card.Title = "DİL";
		card.TitleColor = T.Red;
		int num3 = (CW - 32 - 24) / 4;
		for (int num4 = 0; num4 < Diller.Codes.Length; num4++)
		{
			string code = Diller.Codes[num4];
			LangBtn langBtn = Place(card, new LangBtn(code, Diller.Names[num4]), 16 + num4 % 4 * (num3 + 8), 32 + num4 / 4 * 40, num3, 34);
			langBtn.Selected = cfg.Lang == code;
			langBtn.Click += (object param0, EventArgs param1) =>
			{
				SetLanguage(code);
			};
		}
		Card card2 = Place(panel2, new Card(), 0, num2, CW, 176);
		card2.Title = "PİL SAĞLIĞI";
		card2.TitleColor = T.Green;
		batHealth = MkLabel(card2, "Pil sağlığı ölçülüyor…", T.Small, T.Sub, CW - 330, 10, 314, 18);
		batHealth.TextAlign = ContentAlignment.TopRight;
		MkLabel(card2, "HP Adaptive Battery Extender", T.Bold, T.Text, 16, 32, 400, 20);
		Label label = MkLabel(card2, "Adaptörde uzun süre kalınca HP şarjı kendisi ~%80'de sınırlar (BIOS ayarı).", T.Small, T.Sub, 16, 52, CW - 90, 30);
		Toggle tgAbe = Place(card2, new Toggle(), CW - 16 - 44, 38, 44, 24);
		abeTg = tgAbe;
		abeLbl = label;
		tgAbe.Changed += (object param0, EventArgs param1) =>
		{
			bool want = tgAbe.On;
			U.Bg((object obj) =>
			{
				Vault.Touch("bios|Adaptive Battery Extender", HpBios.GetBiosSetting("Adaptive Battery Extender"), want ? "Enable" : "Disable");
				int rc = HpBios.SetBiosSetting("Adaptive Battery Extender", want ? "Enable" : "Disable");
				string now = HpBios.GetBiosSetting("Adaptive Battery Extender");
				UI(() =>
				{
					tgAbe.On = now == "Enable";
					info.Set((rc == 0) ? ("Adaptive Battery Extender " + (want ? "açıldı" : "kapatıldı") + " (yeniden başlatınca kesinleşir)") : ("BIOS ayarı değiştirilemedi (kod " + rc + ")"), (rc == 0) ? T.Green : T.Red);
				});
			});
		};
		sBat = Place(card2, new Slider(), 16, 82, CW - 32, 50);
		sBat.Caption = "Şarj uyarısı: pil bu seviyeye gelince haber ver";
		sBat.Min = 50;
		sBat.Max = 100;
		sBat.Step = 5;
		sBat.Value = cfg.BatLimit;
		sBat.Accent = T.Green;
		sBat.Fmt = (int v) => (v < 100) ? ("%" + v) : "Kapalı";
		sBat.Changed += (object param0, EventArgs param1) =>
		{
			cfg.BatLimit = sBat.Value;
			cfg.Save();
			U.Bg((object obj) =>
			{
				BatTick(force: true);
			});
		};
		batStatus = MkLabel(card2, "", T.Small, T.Dim, 16, 140, CW - 32, 20);
		num2 += 188;
		num2 += BuildGpuPrefCard(panel2, num2);
		num2 += BuildGamesCard(panel2, num2);
		return panel;
	}

	private void AskRestart(string what)
	{
		Form d = new Form();
		try
		{
			d.Text = "NEXUS";
			d.FormBorderStyle = FormBorderStyle.FixedDialog;
			Form form = d;
			bool maximizeBox = (d.MinimizeBox = false);
			form.MaximizeBox = maximizeBox;
			d.ShowInTaskbar = false;
			d.StartPosition = FormStartPosition.CenterParent;
			d.BackColor = T.Bg;
			d.ForeColor = T.Text;
			d.Font = T.Body;
			d.AutoScaleMode = AutoScaleMode.None;
			d.ClientSize = new Size(U.S(460f), U.S(170f));
			Label label = new LLabel();
			label.Text = I18n.L(what);
			label.Font = T.H2;
			label.ForeColor = T.Text;
			label.BackColor = T.Bg;
			label.Location = new Point(U.S(20f), U.S(18f));
			label.Size = new Size(U.S(420f), U.S(26f));
			d.Controls.Add(label);
			Label label2 = new LLabel();
			label2.Text = "Bu değişiklik bilgisayar yeniden başlatılınca geçerli olur. Açık işlerini kaydet.";
			label2.Font = T.Body;
			label2.ForeColor = T.Sub;
			label2.BackColor = T.Bg;
			label2.Location = new Point(U.S(20f), U.S(50f));
			label2.Size = new Size(U.S(420f), U.S(44f));
			d.Controls.Add(label2);
			FlatBtn flatBtn = new FlatBtn(I18n.L("Şimdi yeniden başlat"));
			flatBtn.Primary = true;
			flatBtn.Location = new Point(U.S(250f), U.S(112f));
			flatBtn.Size = new Size(U.S(190f), U.S(38f));
			flatBtn.Click += (object param0, EventArgs param1) =>
			{
				d.DialogResult = DialogResult.Yes;
			};
			FlatBtn flatBtn2 = new FlatBtn(I18n.L("Daha sonra"));
			flatBtn2.Location = new Point(U.S(108f), U.S(112f));
			flatBtn2.Size = new Size(U.S(130f), U.S(38f));
			flatBtn2.Click += (object param0, EventArgs param1) =>
			{
				d.DialogResult = DialogResult.No;
			};
			d.Controls.Add(flatBtn);
			d.Controls.Add(flatBtn2);
			if (d.ShowDialog(this) == DialogResult.Yes)
			{
				info.Set("Bilgisayar yeniden başlatılıyor…", T.Amber);
				try
				{
					ProcessStartInfo processStartInfo = new ProcessStartInfo("shutdown.exe", "/r /t 3 /c \"NEXUS\"");
					processStartInfo.CreateNoWindow = true;
					processStartInfo.UseShellExecute = false;
					Process.Start(processStartInfo);
					return;
				}
				catch
				{
					return;
				}
			}
			info.Set("Değişiklik bir sonraki yeniden başlatmada geçerli olacak", T.Amber);
		}
		finally
		{
			if (d != null)
			{
				((IDisposable)d).Dispose();
			}
		}
	}

	private void AddTips()
	{
		string[,] array = new string[4, 2]
		{
			{ "Sessiz: turbo kapalı, CPU 20 W (pilde 12 W), GPU temel güçte. Pilde en uzun süre ve en serin.", "Quiet: turbo off, CPU 20 W (12 W on battery), GPU at base power. Longest battery life, coolest." },
			{ "Dengeli: 3,0–3,8 GHz, turbo kapalı, en fazla 80°C, GPU en fazla 80 W. Günlük kullanım.", "Balanced: 3.0–3.8 GHz, turbo off, max 80°C, GPU max 80 W. Everyday use." },
			{ "Performans: HP performans modu, CPU 45 W, GPU tam güç (cTGP + Dynamic Boost), agresif CPU boost. Çoğu oyun için.", "Performance: HP performance mode, CPU 45 W, full GPU power (cTGP + Dynamic Boost), aggressive CPU boost. For most games." },
			{ "Maksimum: her şey tavanda, CPU sürekli uyanık, fanlar MAX. Adaptör takılıyken en çok FPS.", "Maximum: everything maxed, CPU always awake, fans MAX. Most FPS on the charger." }
		};
		for (int i = 0; i < cards.Length; i++)
		{
			Tip(cards[i], array[i, 0], array[i, 1]);
		}
		string[,] array2 = new string[4, 2]
		{
			{ "Otomatik: NEXUS'un dengeli eğrisi; serinken en düşük hız, ısındıkça artar.", "Auto: NEXUS' balanced curve; lowest speed when cool, rises with temperature." },
			{ "Maksimum: iki fan da tam hız (~5800 / 6100 rpm). En serin, en gürültülü.", "Maximum: both fans at full speed (~5800 / 6100 rpm). Coolest, loudest." },
			{ "Manuel: CPU ve GPU fanını sürgülerle sabit bir hıza ayarla.", "Manual: set the CPU and GPU fans to a fixed speed with the sliders." },
			{ "Akıllı Eğri: sıcaklığa göre fan hızı; noktaları yukarı / aşağı sürükle.", "Smart Curve: fan speed by temperature; drag the points up / down." }
		};
		for (int j = 0; j < fanBtns.Length && j < array2.GetLength(0); j++)
		{
			Tip(fanBtns[j], array2[j, 0], array2[j, 1]);
		}
		if (fanBtns.Length > 4)
		{
			Tip(fanBtns[4], "AI: sıcaklık ve yüke göre fanları kendisi yönetir (serinken sessiz, ısınınca akıllı eğri, çok sıcakta MAX).", "AI: manages the fans by temperature and load (quiet when cool, smart curve when warm, MAX when hot).");
		}
		Tip(sCpu, "CPU fanının sabit hızı (yüzde ve rpm).", "Fixed CPU fan speed (percent and rpm).");
		Tip(sGpu, "GPU fanının sabit hızı (yüzde ve rpm).", "Fixed GPU fan speed (percent and rpm).");
		Tip(curve, "Her nokta bir sıcaklıkta fanın yüzde kaç döneceğini belirler. Sarı çizgi şu anki sıcaklık.", "Each point sets the fan percent at a temperature. The yellow line is the current temperature.");
		string[,] array3 = new string[3, 2]
		{
			{ "Temel: cTGP ve Dynamic Boost kapalı (~80 W). Daha serin ve sessiz, daha az FPS.", "Base: cTGP and Dynamic Boost off (~80 W). Cooler and quieter, fewer FPS." },
			{ "Dynamic Boost: CPU boştayken gücünü GPU'ya aktarır (~90 W).", "Dynamic Boost: shifts idle CPU power to the GPU (~90 W)." },
			{ "Maksimum: cTGP + Dynamic Boost açık, ekran kartı izin verilen en yüksek watt'ı çeker. En çok FPS.", "Maximum: cTGP + Dynamic Boost on, the GPU draws its highest allowed wattage. Most FPS." }
		};
		for (int k = 0; k < gpuPowBtns.Length; k++)
		{
			Tip(gpuPowBtns[k], array3[k, 0], array3[k, 1]);
		}
		Tip(abBtn, "MSI Afterburner'ı stoka döndürür, kapatır ve açılışta başlamasını engeller (OC çakışmasın).", "Resets MSI Afterburner to stock, closes it and removes it from startup (avoids OC conflicts).");
		if (kbSlotBtns != null)
		{
			Tip(kbSlotBtns[0], "Ana renk: Sabit, Nefes, Kalp Atışı ve Flaş efektleri bu rengi kullanır.", "Main colour: used by Static, Breathing, Heartbeat and Strobe.");
			Tip(kbSlotBtns[1], "İkinci renk: İki Renk efekti ana renk ile bu renk arasında geçiş yapar.", "Second colour: Two Colours fades between the main colour and this one.");
		}
		Tip(sKbBright, "Klavye ışığının parlaklığı.", "Keyboard light brightness.");
		Tip(sKbSpeed, "Hareketli efektlerin hızı.", "Speed of animated effects.");
		Tip(aiBar.Tg, "Akıllı Mod: oyunu, yükü, sıcaklığı ve pili izleyip modu, GPU gücünü, OC'yi ve fanları kendisi ayarlar.", "Smart Mode: watches games, load, temperature and battery and sets the mode, GPU power, OC and fans itself.");
	}

	private void Tip(Control c, string tr, string en)
	{
		if (tips == null)
		{
			tips = new ToolTip();
			tips.AutoPopDelay = 20000;
			tips.InitialDelay = 350;
			tips.ReshowDelay = 150;
		}
		string r;
		if (I18n.Lang == "tr")
		{
			r = tr;
		}
		else if (I18n.Lang == "en")
		{
			r = en;
		}
		else if (!AutoTr.TryGet(I18n.Lang, tr, out r))
		{
			AutoTr.Need(I18n.Lang, tr);
			r = en;
		}
		tips.SetToolTip(c, r);
	}

	private void BuildTray()
	{
		trayMenu = new ContextMenuStrip();
		trayMenu.Renderer = new ToolStripProfessionalRenderer(new DarkColors());
		trayMenu.ForeColor = T.Text;
		trayMenu.Font = T.Body;
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("Paneli aç", null, (object param0, EventArgs param1) =>
		{
			ShowApp();
		});
		toolStripMenuItem.Font = T.Bold;
		toolStripMenuItem.ForeColor = T.Text;
		trayMenu.Items.Add(toolStripMenuItem);
		trayMenu.Items.Add(new ToolStripSeparator());
		trayModes = new ToolStripMenuItem[PowerCtl.Modes.Length];
		for (int num = 0; num < PowerCtl.Modes.Length; num++)
		{
			int k = num;
			trayModes[num] = new ToolStripMenuItem(PowerCtl.Modes[num].Name + "  —  " + PowerCtl.Modes[num].Tag.ToLower(new CultureInfo("tr-TR")), null, (object param0, EventArgs param1) =>
			{
				UserPick(k);
			});
			trayModes[num].ForeColor = T.Text;
			trayMenu.Items.Add(trayModes[num]);
		}
		ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem("Pil kalkanı (NEXUS × AEGIS) aç / kapat", null, (object param0, EventArgs param1) =>
		{
			AegisSet(!AegisOn);
		});
		toolStripMenuItem2.ForeColor = T.Text;
		trayMenu.Items.Add(toolStripMenuItem2);
		trayMenu.Items.Add(new ToolStripSeparator());
		ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem("Fanlar: Maksimum", null, (object param0, EventArgs param1) =>
		{
			SetFanMode(1);
		});
		ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem("Fanlar: Otomatik", null, (object param0, EventArgs param1) =>
		{
			SetFanMode(0);
		});
		ToolStripMenuItem toolStripMenuItem5 = new ToolStripMenuItem("Fanlar: Sessiz", null, (object param0, EventArgs param1) =>
		{
			SetFanMode(4);
		});
		ToolStripMenuItem toolStripMenuItem6 = new ToolStripMenuItem("Fanlar: AI", null, (object param0, EventArgs param1) =>
		{
			SetFanAi();
		});
		toolStripMenuItem3.ForeColor = T.Text;
		toolStripMenuItem4.ForeColor = T.Text;
		toolStripMenuItem6.ForeColor = T.Text;
		toolStripMenuItem5.ForeColor = T.Text;
		trayMenu.Items.Add(toolStripMenuItem3);
		trayMenu.Items.Add(toolStripMenuItem4);
		trayMenu.Items.Add(toolStripMenuItem5);
		trayMenu.Items.Add(toolStripMenuItem6);
		trayMenu.Items.Add(new ToolStripSeparator());
		ToolStripMenuItem toolStripMenuItem7 = new ToolStripMenuItem("Çıkış", null, (object param0, EventArgs param1) =>
		{
			ExitApp();
		});
		toolStripMenuItem7.ForeColor = T.Text;
		trayMenu.Items.Add(toolStripMenuItem7);
		for (int num2 = 0; num2 < trayModes.Length; num2++)
		{
			trayModes[num2].Text = I18n.L(PowerCtl.Modes[num2].Name);
		}
		foreach (ToolStripItem item in trayMenu.Items)
		{
			if (!(item is ToolStripSeparator))
			{
				item.Text = I18n.L(item.Text);
			}
		}
		tray = new NotifyIcon();
		tray.Icon = Icon;
		tray.Text = "NEXUS Performans Merkezi";
		tray.ContextMenuStrip = trayMenu;
		tray.Visible = true;
		tray.MouseClick += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				ShowApp();
			}
		};
	}

	private void ShowPage(int i)
	{
		if (i == 11)
		{
			EnsureThemeGrid();
		}
		if (i == 13)
		{
			RefreshAegisPage();
			U.Bg((object param0) =>
			{
				AegisTick();
			});
		}
		if (i == 12 && AegisOn && IsHandleCreated)
		{
			BeginInvoke((MethodInvoker)(() =>
			{
				UpdateAiLock(resnap: true);
			}));
		}
		for (int num = 0; num < pages.Length; num++)
		{
			pages[num].Visible = num == i;
			nav[num].Selected = num == i;
			nav[num].Invalidate();
		}
		fanPageVisible = i == 1;
		if (i == 1)
		{
			UpdateFanUi();
		}
		if (i == 2)
		{
			RefreshGpuPage();
		}
		if (i == 3)
		{
			RefreshKbPage();
		}
		if (i == 4)
		{
			RefreshTweaks();
		}
		if (i == 5)
		{
			RefreshStartup();
		}
		if (i == 6)
		{
			RefreshStartupToggle();
		}
		if (i == 7)
		{
			RefreshCpuPage();
		}
		if (curPage != i)
		{
			ThemeScrollbars(pages[i]);
		}
		curPage = i;
		ExtraShowPage(i);
		if (kbTimer != null)
		{
			kbTimer.Enabled = i == 3;
		}
	}

	private void RefreshStartupToggle()
	{
		U.Bg((object param0) =>
		{
			bool on = Sys.StartupOn();
			UI(() =>
			{
				tgStartup.On = on;
			});
		});
	}

	private void UpdateBiosUi()
	{
		bool available = HpBios.Available;
		bool fans = available && !HpModel.NoFan;
		bool level = fans && !FanCtl.LevelBroken;
		string text = "HP BIOS erişimi yok";
		if (available)
		{
			text = (!fans) ? "Bu modelde fanlar yönetilmiyor" : (level ? "HP BIOS fan kontrolü hazır" : "Yalnız Otomatik / Maksimum");
		}
		chipBios.Set(text, level ? T.Green : (fans ? T.Amber : T.Red));
		for (int i = 0; i < fanBtns.Length; i++)
		{
			// 0 Otomatik ve 1 Maksimum, kademe komutunu tanımayan modellerde de çalışır.
			fanBtns[i].Enabled = (i < 2) ? fans : level;
		}
		sCpu.Enabled = level;
		sGpu.Enabled = level;
		if (!available)
		{
			fanStatus.Text = HpBios.InitError;
		}
	}

	private void UserPick(int id)
	{
		LeavePassive();
		if (AegisOn)
		{
			Form owner = (OverlayOpen ? ((Form)ovForm) : ((Form)this));
			if (!GhostBox.Ask(owner, "NEXUS × AEGIS pili koruyor", "AEGIS açıkken plan pil kalkanında kilitli.\n\n\"" + PowerCtl.Modes[id].Name + "\" planını kullanmak için AEGIS'i kapatıp bu planı seçebilirim.", "AEGIS'i kapat ve seç", "Vazgeç", MessageBoxIcon.Asterisk))
			{
				return;
			}
			AegisSet(on: false);
		}
		if (cfg.AiOn)
		{
			int choice = AskAiPlan(id, lastFgExe);
			if (choice != 1)
			{
				return;
			}
			SetAi(on: false);
		}
		prevModeGame = -1;
		prevModeBattery = -1;
		SetMode(id, save: true);
	}

	// 0: vazgeçti ya da AI'ye öğretildi (AI açık kalır), 1: AI kapatılıp mod elle seçilecek.
	private int AskAiPlan(int id, string app)
	{
		Form owner = (OverlayOpen ? ((Form)ovForm) : ((Form)this));
		string mode = I18n.L(PowerCtl.Modes[id].Name);
		// AI Maksimum'u hiç kendisi seçmez; oyunları da ayrı kuralla yönetir: ikisi de öğretilmez.
		bool teach = id < 3 && app != null && learned != null && !IsGameExe(app);
		string text = I18n.L("Planları şu an AI seçiyor; yüke, ısıya ve pile bakarak en verimli olanı kendisi ayarlıyor.") + "\n\n" + string.Format(I18n.L("\"{0}\" planını elle kullanmak için Akıllı Mod'u kapatabilirim. Kontrol Paneli'nin altındaki anahtardan yeniden açarsın."), mode);
		if (teach)
		{
			text = text + "\n\n" + string.Format(I18n.L("Ya da AI'ye öğretebilirim: AI açık kalır, {0} öndeyken (adaptörde) hep {1} seçer."), app, mode);
			GhostBoxForm.NextWidth = 620;
		}
		DialogResult dialogResult;
		using (GhostBoxForm ghostBoxForm = new GhostBoxForm("\u200b" + text, "Akıllı Mod şu an direksiyonda", teach ? MessageBoxButtons.YesNoCancel : MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk, "Akıllı Modu kapat ve seç", teach ? "AI'ye öğret" : "Vazgeç"))
		{
			if (owner.Visible)
			{
				dialogResult = ghostBoxForm.ShowDialog(owner);
			}
			else
			{
				ghostBoxForm.StartPosition = FormStartPosition.CenterScreen;
				dialogResult = ghostBoxForm.ShowDialog();
			}
		}
		if (dialogResult == DialogResult.Yes)
		{
			return 1;
		}
		if (teach && dialogResult == DialogResult.No)
		{
			// İzleme iş parçacığı da okuyor: yeni sözlük hazırlanıp tek adımda değiştirilir.
			learned = new Dictionary<string, int>(learned, StringComparer.OrdinalIgnoreCase)
			{
				[app] = id
			};
			SaveLearned();
			aiKick = true;
			AiLog(app + " → " + mode + " " + I18n.L("öğrenildi"));
			info.Set("\u200b" + I18n.L("AI öğrendi: ") + app + " → " + mode + I18n.L(" (bu uygulamaya dönünce otomatik)"), T.Purple);
		}
		return 0;
	}

	private void SetMode(int id, bool save)
	{
		if (id < 0 || id >= PowerCtl.Modes.Length)
		{
			id = 2;
		}
		// Beklemedeyken hiçbir otomatik istek (AI, oyun, fiş) mod uygulayamaz; kullanıcının tıklaması önce beklemeyi kaldırır.
		if (resetting || passive)
		{
			return;
		}
		curMode = id;
		curModeV = id;
		freqBoostW = 0;
		fgOkTicks = 0;
		if (save)
		{
			cfg.Mode = id;
			cfg.Save();
		}
		Mode m = PowerCtl.Modes[id];
		cards[id].Busy = true;
		UpdateModeUi();
		string mName = ((AegisOn && id == 0) ? "NEXUS × AEGIS" : m.Name);
		info.Set(mName + " modu uygulanıyor…", T.Amber);
		if (Program.ShotDir != null || Program.FsTest)
		{
			cards[id].Busy = false;
			return;
		}
		int gen = Interlocked.Increment(ref applyGen);
		U.Bg((object param0) =>
		{
			string err = null;
			string cap = "";
			bool stale = false;
			int rcMode = 0;
			int rcGpu = 0;
			lock (applyLock)
			{
				if (gen != applyGen)
				{
					stale = true;
				}
				else
				{
					if (PowerCtl.PrevPlan == Guid.Empty && Guid.TryParse(cfg.X("prevplan", ""), out var saved))
					{
						PowerCtl.PrevPlan = saved;
					}
					// Önce CPU sınırı: plan ve BIOS adımları sürerken eski modun sınırında kalmasın (sonda yeniden doğrulanır).
					capFails = 0;
					EnforceCpuCap(null);
					err = PowerCtl.Apply((AegisOn && id == 0) ? PowerCtl.Aegis : m);
					string prev = PowerCtl.PrevPlan.ToString();
					if (PowerCtl.PrevPlan != Guid.Empty && cfg.X("prevplan", "") != prev)
					{
						cfg.XS("prevplan", prev);
						cfg.Save();
					}
					if (HpBios.Available)
					{
						rcMode = HpBios.SetThermal(m.Thermal);
						rcGpu = HpBios.SetGpuPower(m.Ctgp, m.Ppab);
						if (id == 3 && cfg.CpuBoost)
						{
							HpBios.SetCpuPower(54, 65, 45);
						}
						else
						{
							Thread.Sleep(300);
							HpBios.SetCpuPower(0, 0, HpBios.ProfileConcurrent());
						}
					}
					cap = ApplyCpuCap(m);
					WatchLimits(20);
				}
			}
			UI(() =>
			{
				cards[id].Busy = false;
				cards[id].Invalidate();
				if (!stale)
				{
					ApplyFanAsync();
					if (pages[2].Visible)
					{
						RefreshGpuPage();
					}
					if (err == null)
					{
						string text = (HpBios.Available ? (((rcMode == 0) ? ("  ·  BIOS " + ((m.Thermal == 1) ? "performans" : "varsayılan")) : "  ·  BIOS modu kabul etmedi") + ((rcGpu == 0) ? (", GPU " + (m.Ctgp ? "maksimum" : (m.Ppab ? "DB" : "temel"))) : "")) : "");
						text += cap;
						string text2 = ((id >= 2 && !U.OnAc()) ? "  ·  Uyarı: pilde çalışıyorsun" : "");
						info.Set(mName + " modu uygulandı" + text + text2, (text2.Length > 0) ? T.Amber : T.Green);
					}
					else
					{
						info.Set("Hata: " + err, T.Red);
					}
				}
			});
		});
	}

	private void KickCpuCap()
	{
		int num = curModeV;
		if (num < 0 || num >= PowerCtl.Modes.Length || !RyzenSmu.Ready)
		{
			return;
		}
		Mode m = PowerCtl.Modes[num];
		capFails = 0;
		U.Bg((object param0) =>
		{
			try
			{
				if (!Monitor.TryEnter(applyLock, 1500))
				{
					return;
				}
				try
				{
					int num2 = curModeV;
					Mode m2 = ((num2 >= 0 && num2 < PowerCtl.Modes.Length) ? PowerCtl.Modes[num2] : m);
					int num3 = EffW(m2);
					if (num3 > 0)
					{
						RyzenSmu.SetLimits(num3, num3, num3, EffTctl(m2));
					}
					smuCapped = true;
				}
				finally
				{
					Monitor.Exit(applyLock);
				}
			}
			catch
			{
			}
		});
	}

	private bool BatteryCap(Mode m, out int w, out int tctl)
	{
		w = 0;
		tctl = 0;
		if (m == null || m.Id > 1 || U.OnAc())
		{
			return false;
		}
		if (m.Id == 0 && AegisOn)
		{
			w = PowerCtl.Aegis.CpuW;
			tctl = PowerCtl.Aegis.CpuTctl;
			return true;
		}
		if (m.Id == 0)
		{
			w = 12;
			tctl = 55;
			return true;
		}
		w = 15;
		tctl = 60;
		return true;
	}

	private int EffW(Mode m)
	{
		int num = EffWCore(m);
		// AI, oyun profili ya da sabit watt H serisine göre seçilmiş olabilir.
		return (HwInfo.LowPower && num > 28) ? 28 : num;
	}

	private int EffWCore(Mode m)
	{
		int num = EffWRaw(m);
		if (m != null && m.Id == 0)
		{
			num = (AegisOn ? PowerCtl.Aegis.CpuW : m.CpuW);
		}
		else if (m != null && m.Id == 1)
		{
			num = 0;
		}
		if (m != null && BatteryCap(m, out var w, out var _))
		{
			num = w;
		}
		else if (m != null && m.Id == 2)
		{
			num = ((num <= 0) ? m.CpuW : Math.Min(num, m.CpuW));
			if (profWatt <= 0 && AiWattActive && U.OnAc())
			{
				// Moda yeni geçildiğinde AI'nin önceki moddan kalan düşük watt'ı uygulanmaz.
				num = Math.Max(num, m.CpuW - aiThermalCut);
			}
		}
		else if (m != null && m.Id == 3)
		{
			num = 0;
		}
		return num;
	}

	// Dengeli: HP'nin varsayılan 30/30/24 W'ı; düşük güçlü işlemcide kendi sınıfında kalır.
	private static int BalW => HwInfo.LowPower ? 25 : 30;

	private static int BalSlow => HwInfo.LowPower ? 20 : 24;

	private int EffWRaw(Mode m)
	{
		if (m == null)
		{
			return 0;
		}
		if (profWatt > 0)
		{
			return profWatt;
		}
		if (AiWattActive)
		{
			return aiWatt + freqBoostW;
		}
		if (!cfg.CpuCap)
		{
			return 0;
		}
		if (cfg.CpuFixW > 0)
		{
			return cfg.CpuFixW + freqBoostW;
		}
		return m.CpuW + freqBoostW;
	}

	// BIOS'un takılı adaptör hükmü (HpBios.Adapter); -1 bilinmiyor.
	private volatile int adapterState = -1;

	private int adapterBad;

	private bool adapterWarned;

	private bool levelShown;

	private void AdapterGuard()
	{
		if (!HpBios.Available || !U.OnAc())
		{
			adapterState = -1;
			adapterBad = 0;
			adapterWarned = false;
			return;
		}
		int st = HpBios.Adapter();
		adapterState = st;
		// Fiş yeni takılırken kısa süre yanlış okunabilir: üst üste iki kez istenir.
		adapterBad = ((st == 2 || st == 4) ? (adapterBad + 1) : 0);
		if (adapterBad < 2 || adapterWarned)
		{
			return;
		}
		adapterWarned = true;
		UI(() =>
		{
			info.Set("Adaptör yetersiz: HP BIOS takılı adaptörün gücünü az buluyor, performans düşer", T.Amber);
			Balloon(8000, "NEXUS", "HP BIOS takılı adaptörü yetersiz buluyor. İşlemci ve ekran kartı yavaşlayabilir. Laptopun kendi adaptörünü kullan, prizi ve fişi kontrol et.", ToolTipIcon.Warning);
		});
	}

	// Bazı OMEN'ler performans modunu 120 sn sonra kendiliğinden bırakıyor.
	private void KeepThermal()
	{
		if (!Monitor.TryEnter(applyLock))
		{
			return;
		}
		try
		{
			HpBios.SetThermal(PowerCtl.Modes[curModeV].Thermal);
			FanCtl.Resend();
		}
		finally
		{
			Monitor.Exit(applyLock);
		}
	}

	// Oturum açılışında WMI ya da PawnIO henüz hazır olmayabilir: bir süre sonra yeniden denenir.
	private void LateInit()
	{
		if (HwInfo.HasNvidia)
		{
			Nvml.Retry();
			NvOc.Retry();
		}
		bool bios = !HpBios.Available && HwInfo.IsHp && HpBios.Init();
		bool smu = !RyzenSmu.Ready && HwInfo.SmuSet != 0 && RyzenSmu.Init();
		if (!bios && !smu)
		{
			return;
		}
		MaxDefaults();
		if (bios && Kbd.Init())
		{
			ApplyKbCfg();
			KbFx.Start();
		}
		WriteDiag();
		UI(() =>
		{
			UpdateBiosUi();
			RefreshGpuPage();
			if (curMode >= 0)
			{
				SetMode(curMode, save: false);
			}
		});
	}

	private int saverWarned = -1;

	// Performans / Maksimum'da CPU'yu 2,5 GHz'te tutar; NEXUS'un planı bunu aşamaz, yalnızca kullanıcı kapatabilir.
	private bool SaverBlocks => EnergySaver.On && curModeV >= 2 && U.OnAc();

	private void SaverGuard()
	{
		EnergySaver.Start();
		if (!SaverBlocks)
		{
			saverWarned = -1;
			return;
		}
		int num = curModeV;
		if (saverWarned == num || Program.ShotDir != null || Program.FsTest)
		{
			return;
		}
		saverWarned = num;
		UI(() =>
		{
			info.Set("Windows Enerji Tasarrufu açık: CPU 2,5 GHz'te kalıyor · Win + A ile kapat", T.Amber);
			Balloon(8000, "NEXUS", "Windows Enerji Tasarrufu açık olduğu için CPU tam hıza çıkamıyor. Win + A tuşlarına basıp Enerji tasarrufu düğmesini kapat.", ToolTipIcon.Warning);
		});
	}

	private void PlanGuard()
	{
		int num = curModeV;
		if (num < 0 || num >= PowerCtl.Modes.Length || Program.ShotDir != null || Program.FsTest || !Monitor.TryEnter(applyLock))
		{
			return;
		}
		string why;
		try
		{
			why = PowerCtl.Verify((AegisOn && num == 0) ? PowerCtl.Aegis : PowerCtl.Modes[num]);
		}
		finally
		{
			Monitor.Exit(applyLock);
		}
		if (why != null)
		{
			Mode m = PowerCtl.Modes[num];
			try
			{
				U.Log("plan_bekci.txt", DateTime.Now.ToString("dd.MM HH:mm:ss") + "  " + m.Name + ": " + why + " → düzeltildi\r\n");
			}
			catch
			{
			}
			UI(() =>
			{
				info.Set(((AegisOn && m.Id == 0) ? "NEXUS × AEGIS" : m.Name) + " planı geri yüklendi (" + why + ")", T.Amber);
			});
		}
	}

	private void FreqDiag(double load, double fast)
	{
		if (fast >= 1500.0 || load < 10.0 || (DateTime.Now - fdLast).TotalSeconds < 20.0)
		{
			return;
		}
		fdLast = DateTime.Now;
		double num = -1.0;
		double num2 = -1.0;
		try
		{
			if (pfLimit == null)
			{
				pfLimit = new PerformanceCounter("Processor Information", "% Performance Limit", "_Total");
				pfFlags = new PerformanceCounter("Processor Information", "Performance Limit Flags", "_Total");
				pfLimit.NextValue();
				pfFlags.NextValue();
				Thread.Sleep(200);
			}
			num = pfLimit.NextValue();
			num2 = pfFlags.NextValue();
		}
		catch
		{
		}
		bool flag = U.OnAc();
		int num3 = curModeV;
		string why = default;
		ref string reference = ref why;
		string text;
		if (cpuT >= 90f)
		{
			text = "ısı (" + cpuT.ToString("0") + "°C)";
		}
		else if (cpuLimT > 0f && cpuT >= cpuLimT - 1f)
		{
			text = "sıcaklık sınırına dayandı (" + cpuT.ToString("0") + "/" + cpuLimT.ToString("0") + "°C)";
		}
		else if ((cpuLimS > 0f && cpuLimS < 12f) || (cpuLimF > 0f && cpuLimF < 12f))
		{
			text = "SMU güç sınırı çok düşük (" + ((cpuLimS > 0f && cpuLimF > 0f) ? Math.Min(cpuLimS, cpuLimF) : Math.Max(cpuLimS, cpuLimF)).ToString("0") + " W)";
		}
		else if (cpuLimS > 0f && cpuW >= cpuLimS - 1f)
		{
			text = "güç sınırına dayandı (" + cpuW.ToString("0") + "/" + cpuLimS.ToString("0") + " W)";
		}
		else if (EnergySaver.On)
		{
			text = "Windows Enerji Tasarrufu açık";
		}
		else
		{
			text = ((!flag) ? "pilde HP güç kısıtlaması" : "HP donanım frenlemesi (EC / PROCHOT) — adaptör gücü yetersiz olabilir");
		}
		reference = text;
		string text2 = DateTime.Now.ToString("dd.MM HH:mm:ss") + "  mod " + ((num3 >= 0 && num3 < PowerCtl.Modes.Length) ? PowerCtl.Modes[num3].Name : "?") + " · " + (fast / 1000.0).ToString("0.00") + " GHz · yük %" + load.ToString("0") + " · " + cpuT.ToString("0") + "°C · CPU " + cpuW.ToString("0.0") + " W · SMU sınır " + cpuLimS.ToString("0") + "/" + cpuLimF.ToString("0") + " W · sıcaklık sınırı " + ((cpuLimT > 0f) ? cpuLimT.ToString("0") : "?") + "°C · " + (flag ? "adaptör" : "pil") + " · Windows sınırı %" + num.ToString("0") + " bayrak " + num2.ToString("0") + " → " + why;
		try
		{
			U.Log("frekans_kayit.txt", text2 + "\r\n");
		}
		catch
		{
		}
		UI(() =>
		{
			info.Set("Frekans " + (fast / 1000.0).ToString("0.00") + " GHz'e düştü · sebep: " + why, T.Amber);
		});
	}

	private static double FloorFor(int id)
	{
		return id switch
		{
			1 => 3000, 
			0 => 2400, 
			_ => 2700, 
		};
	}

	private void FreqGuard()
	{
		double num = -1.0;
		if (Native.GetSystemTimes(out var idle, out var kernel, out var user))
		{
			long num2 = idle - fgIdle;
			long num3 = kernel - fgKer + (user - fgUsr);
			if (fgKer != 0 && num3 > 0)
			{
				num = 100.0 * (double)(num3 - num2) / (double)num3;
			}
			fgIdle = idle;
			fgKer = kernel;
			fgUsr = user;
		}
		double fast = CoreFreq.Max();
		if (num < 0.0 || fast <= 0.0)
		{
			return;
		}
		try
		{
			FreqDiag(num, fast);
		}
		catch
		{
		}
		int num4 = curModeV;
		Mode mode = ((num4 >= 0 && num4 < PowerCtl.Modes.Length) ? PowerCtl.Modes[num4] : null);
		// Eskiden "Id != 0 && != 1 && != 2" koşulu yüzünden hiçbir modda çalışmıyordu (Maksimum'da CpuW = 0).
		bool flag = mode != null && mode.Id != 3 && mode.CpuW > 0 && profWatt <= 0 && (AiWattActive || cfg.CpuCap) && EffW(mode) > 0;
		int num5 = ((num4 != 0) ? 15 : 0);
		if (!flag)
		{
			freqBoostW = 0;
			fgOkTicks = 0;
		}
		else if (num >= 10.0 && fast < FloorFor(num4) && cpuT < 88f)
		{
			fgOkTicks = 0;
			int num6 = EffW(mode);
			if (freqBoostW >= num5 || num6 >= ((num4 == 1) ? mode.CpuW : 999))
			{
				return;
			}
			freqBoostW = Math.Min(num5, freqBoostW + 5);
			if (EffW(mode) > num6)
			{
				capFails = 0;
				UI(() =>
				{
					info.Set("Frekans koruması: CPU " + (fast / 1000.0).ToString("0.00") + " GHz'e düştü, güç sınırı geçici +" + freqBoostW + " W", T.Amber);
				});
			}
		}
		else if (freqBoostW > 0 && (num < 10.0 || fast >= ((mode.MaxMhz > 0) ? (0.85 * (double)mode.MaxMhz) : 2400.0) || cpuT >= 90f) && (++fgOkTicks >= 3 || cpuT >= 90f))
		{
			freqBoostW = Math.Max(0, freqBoostW - 5);
			fgOkTicks = 0;
		}
	}

	public static int TctlFor(int w)
	{
		if (w > 15)
		{
			if (w > 25)
			{
				if (w > 45)
				{
					return 95;
				}
				return 90;
			}
			return 85;
		}
		return 75;
	}

	private int EffTctl(Mode m)
	{
		int num = EffW(m);
		if (num <= 0)
		{
			if (m == null || m.Id != 3)
			{
				return 0;
			}
			return m.CpuTctl;
		}
		if (BatteryCap(m, out var _, out var tctl))
		{
			return tctl;
		}
		if (m.Id == 0 && AegisOn)
		{
			return PowerCtl.Aegis.CpuTctl;
		}
		if (m.Id <= 2)
		{
			return m.CpuTctl;
		}
		if (cfg.CpuFixW <= 0 && profWatt <= 0 && !AiWattActive)
		{
			return m.CpuTctl;
		}
		return TctlFor(num);
	}

	public static string WattZone(int w)
	{
		string s;
		if (w <= 25)
		{
			s = "Güvenli";
		}
		else
		{
			s = ((w <= 45) ? "Performans" : "Soğutucu şart");
		}
		return I18n.L(s);
	}

	private string ApplyCpuCapCore(Mode m)
	{
		int num = EffW(m);
		int num2 = EffTctl(m);
		if (!RyzenSmu.Ready)
		{
			return "";
		}
		if (coOn && (m == null || m.Id != 3))
		{
			RyzenSmu.ApplyCo(0);
			coOn = false;
		}
		if (num > 0)
		{
			int num3 = RyzenSmu.SetLimits(num, num, num, num2);
			smuCapped = true;
			capFails = 0;
			float[] array = null;
			long version;
			for (int i = 0; i < 5; i++)
			{
				Thread.Sleep(250);
				array = RyzenSmu.PmTable(out version);
				if (array != null && (double)Math.Abs(array[2] - (float)num) < 1.5)
				{
					break;
				}
				if (i == 2)
				{
					num3 = RyzenSmu.SetLimits(num, num, num, num2);
				}
			}
			if (num3 != 1 || array == null || !((double)Math.Abs(array[2] - (float)num) < 1.5))
			{
				Thread.Sleep(1500);
				num3 = RyzenSmu.SetLimits(num, num, num, num2);
				Thread.Sleep(400);
				array = RyzenSmu.PmTable(out version);
			}
			if (num3 == 1 && array != null && (double)Math.Abs(array[2] - (float)num) < 1.5)
			{
				return ", CPU " + num + " W / " + num2 + "°C" + ((cfg.CpuFixW > 0) ? " (sabit)" : (AiWattActive ? " (AI)" : ""));
			}
			return ", CPU sınırı uygulanamadı (SMU " + num3 + ((array != null) ? (", okunan " + array[2].ToString("0") + " W") : "") + ")";
		}
		if (m != null && m.Id == 1)
		{
			int num4 = (BatteryCap(m, out var w, out var tctl) ? RyzenSmu.SetLimits(w, w, w, tctl) : RyzenSmu.SetLimits(BalW, BalW, BalSlow, m.CpuTctl));
			smuCapped = true;
			if (num4 != 1)
			{
				return ", sıcaklık sınırı uygulanamadı (SMU " + num4 + ")";
			}
			return ", CPU HP gücü · en fazla " + m.CpuTctl + "°C";
		}
		if (m != null && m.Id == 3)
		{
			int num5 = RyzenSmu.SetLimits(MaxStapm, MaxFast, MaxSlow, MaxTctl);
			smuCapped = true;
			int num6 = cfg.XI("maxco", 0);
			if (!CoTestRunning && (num6 != 0 || coOn))
			{
				int num7 = RyzenSmu.ApplyCo(num6);
				coOn = num6 != 0 && num7 == 1;
			}
			if (num5 != 1)
			{
				return ", CPU sınırı yükseltilemedi (SMU " + num5 + ")";
			}
			return (HpModel.Tested ? ", CPU watt sınırı yok · maks " : (", CPU en fazla " + MaxFast + " W · maks ")) + MaxTctl + "°C" + (coOn ? (" · CO " + num6) : "");
		}
		if (smuCapped)
		{
			RestoreHpLimits(m);
		}
		return "";
	}

	private void RestoreHpLimits(Mode m)
	{
		bool flag = m == null || m.Thermal == 1;
		if (HwInfo.LowPower)
		{
			RyzenSmu.SetLimits(flag ? 28 : 25, flag ? 28 : 25, flag ? 28 : 20, MaxTctl);
			smuCapped = false;
			return;
		}
		RyzenSmu.SetLimits(flag ? 65 : 30, flag ? 65 : 30, flag ? 60 : 24, Math.Max(MaxTctl, 95));
		smuCapped = false;
	}

	// Adaptör / uyku / mod değişiminde HP sınırları birkaç saniye boyunca yeniden yazıyor (10 W ya da eski modun
	// sıcaklık sınırı kalıyor, CPU 0,5 GHz'e düşüyor). Bu süre boyunca 3 saniyede bir yerine her saniye bakılır.
	private long limWatch;

	private void WatchLimits(int seconds)
	{
		long t = DateTime.UtcNow.AddSeconds(seconds).Ticks;
		if (t > Interlocked.Read(ref limWatch))
		{
			Interlocked.Exchange(ref limWatch, t);
		}
	}

	private void EnforceCpuCap(float[] pm)
	{
		int num = curModeV;
		if (num < 0 || num >= PowerCtl.Modes.Length)
		{
			return;
		}
		Mode mode = PowerCtl.Modes[num];
		int num2 = EffW(mode);
		if (mode.Id == 1)
		{
			if (!Monitor.TryEnter(applyLock))
			{
				return;
			}
			try
			{
				if (BatteryCap(mode, out var w, out var tctl))
				{
					if (RyzenSmu.Ensure(w, w, w, tctl, pm) != 0)
					{
						WatchLimits(20);
					}
				}
				else if (RyzenSmu.Ensure(BalW, BalW, BalSlow, mode.CpuTctl, pm) != 0)
				{
					WatchLimits(20);
				}
				smuCapped = true;
				return;
			}
			finally
			{
				Monitor.Exit(applyLock);
			}
		}
		if (mode.Id == 3)
		{
			if (!Monitor.TryEnter(applyLock))
			{
				return;
			}
			try
			{
				int num3 = RyzenSmu.Ensure(MaxStapm, MaxFast, MaxSlow, MaxTctl, pm);
				smuCapped = true;
				if (coOn && !CoTestRunning && (num3 == 1 || ++coTick % 10 == 0))
				{
					RyzenSmu.ApplyCo(cfg.XI("maxco", 0));
				}
				return;
			}
			finally
			{
				Monitor.Exit(applyLock);
			}
		}
		if (num2 <= 0 && !smuCapped)
		{
			return;
		}
		if (capFails > 5)
		{
			if (++capSkip % 10 != 0)
			{
				return;
			}
			capFails = 3;
		}
		if (!Monitor.TryEnter(applyLock))
		{
			return;
		}
		try
		{
			if (num2 <= 0)
			{
				RestoreHpLimits(mode);
				return;
			}
			int num4 = RyzenSmu.Ensure(num2, num2, num2, EffTctl(mode), pm);
			smuCapped = true;
			if (num4 != 0)
			{
				WatchLimits(20);
			}
			if (num4 == 0 || num4 == 1)
			{
				capFails = 0;
			}
			else
			{
				capFails++;
			}
		}
		finally
		{
			Monitor.Exit(applyLock);
		}
	}

	private void ApplyCpuNow()
	{
		int num = curModeV;
		if (num < 0 || num >= PowerCtl.Modes.Length)
		{
			return;
		}
		Mode m = PowerCtl.Modes[num];
		capFails = 0;
		U.Bg((object param0) =>
		{
			string r;
			lock (applyLock)
			{
				int num2 = curModeV;
				Mode m2 = ((num2 >= 0 && num2 < PowerCtl.Modes.Length) ? PowerCtl.Modes[num2] : m);
				r = ApplyCpuCap(m2);
			}
			UI(() =>
			{
				info.Set((r.Length > 0) ? ("CPU güç sınırı güncellendi" + r) : "CPU güç sınırı kaldırıldı (HP varsayılanı)", r.Contains("uygulanamadı") ? T.Red : T.Green);
				if (cpuPage != null && cpuPage.Visible)
				{
					RefreshCpuPage();
				}
			});
		});
	}

	private void UpdateModeUi()
	{
		for (int i = 0; i < cards.Length; i++)
		{
			cards[i].Active = i == curMode;
			cards[i].Locked = cfg.AiOn;
			cards[i].Cursor = Cursors.Hand;
			cards[i].Invalidate();
		}
		for (int j = 0; j < trayModes.Length; j++)
		{
			trayModes[j].Checked = j == curMode;
		}
		if (curMode >= 0)
		{
			Mode mode = PowerCtl.Modes[curMode];
			bool flag = AegisOn && curMode == 0;
			sideStatus.ModeName = (flag ? "NEXUS × AEGIS" : mode.Name);
			sideStatus.ModeColor = (flag ? Color.FromArgb(240, 185, 60) : mode.Accent);
			string text = "NEXUS · " + (flag ? "AEGIS" : I18n.L(mode.Name));
			SetTrayText(text);
		}
		else
		{
			sideStatus.ModeName = "Windows varsayılanı";
			sideStatus.ModeColor = T.Amber;
			SetTrayText("NEXUS · " + I18n.L("Windows varsayılanı"));
		}
		string[] array = new string[5] { "otomatik", "MAX", "manuel", "eğri", "sessiz" };
		sideStatus.Line1 = I18n.L("Fan: ") + I18n.L(array[Math.Max(0, Math.Min(4, EffectiveFanMode()))]) + I18n.L("  ·  Oyun alg.: ") + I18n.L(cfg.AutoGame ? "açık" : "kapalı");
		sideStatus.Line2 = ((gameRunning && gameName != null) ? (I18n.L("Oyunda: ") + gameName) : I18n.L(HpBios.Available ? "HP BIOS bağlı" : "Yönetici yetkisi aktif"));
		sideStatus.Invalidate();
	}

	// Tepsi yazısını değiştirmek Gezgin'i bekler (190 ms donma kaydı var): aynıysa hiç dokunulmaz.
	private void SetTrayText(string text)
	{
		text = ((text.Length > 63) ? text.Substring(0, 63) : text);
		if (tray.Text != text)
		{
			tray.Text = text;
		}
	}

	private void OnGameStart(string name)
	{
		gameName = name;
		chipGame.Set("Oyunda: " + name, T.Red);
		bool flag = U.OnAc();
		if (!ExtraGameStart(name, flag) && cfg.AutoGame && !cfg.AiOn && flag && curMode != 3)
		{
			prevModeGame = curMode;
			SetMode(3, save: false);
			try
			{
				Balloon(1500, "NEXUS", name + " algılandı → MAKSİMUM", ToolTipIcon.Info);
			}
			catch
			{
			}
		}
		GameFpsStart(name);
		// AI "Dinamik GPU OC" açıksa hızı yüke ve ısıya göre o ayarlar; burada tam OC yazmak onun kararını eziyordu.
		if (cfg.GameOc && flag && !(cfg.AiOn && AiF("aioc")) && (cfg.OcCore != 0 || cfg.OcMem != 0))
		{
			ocByGame = true;
			// Eskiden 100/500 ile sınırlıydı: kalıcı OC daha yüksekse oyun açılınca OC düşüyor ve geri gelmiyordu.
			int c = cfg.OcCore;
			int m = cfg.OcMem;
			U.Bg((object param0) =>
			{
				NvOc.Set(c, m);
			});
		}
		// Dosya açma disk meşgulken arayüzü 7 sn dondurmuştu; arka planda yapılır.
		string modeName = (curMode >= 0) ? PowerCtl.Modes[curMode].Name : "?";
		U.Bg((object param0) =>
		{
			if (gameName == name)
			{
				GameLog.Start(name, modeName);
			}
		});
		if (cfg.MemClean)
		{
			U.Bg((object param0) =>
			{
				MemClean.Purge();
			});
		}
		if (cfg.PauseLight && !cfg.KbOn)
		{
			U.Bg((object param0) =>
			{
				if (Sys.PauseLightStudio())
				{
					lsPaused = true;
				}
			});
		}
		if (cfg.KbPauseGame)
		{
			KbFx.Paused = true;
		}
		KbFx.GameThrottle = true;
		SmoothStart(name);
		crossInGame = true;
		FalconCrossApply();
		UpdateModeUi();
	}

	private void OnGameEnd()
	{
		if (lsPaused)
		{
			lsPaused = false;
			U.Bg((object param0) =>
			{
				Thread.Sleep(3000);
				Sys.ResumeLightStudio();
			});
		}
		KbFx.Paused = false;
		KbFx.GameThrottle = false;
		SmoothStop();
		crossInGame = false;
		FalconCrossApply();
		U.Bg((object param0) =>
		{
			string text = GameLog.Stop();
			if (text == null)
			{
				return;
			}
			UI(() =>
			{
				info.Set(text, T.Cyan);
				RefreshGamePage();
				try
				{
					Balloon(6000, "Oyun analizi", text, ToolTipIcon.Info);
				}
				catch
				{
				}
			});
		});
		gameName = null;
		GameFpsEnd();
		chipGame.Set("Oyun yok", T.Dim);
		ExtraGameEnd();
		if (prevModeGame >= 0 && curMode == 3)
		{
			SetMode(prevModeGame, save: false);
		}
		prevModeGame = -1;
		if (ocByGame && !cfg.OcPersist)
		{
			U.Bg((object param0) =>
			{
				NvOc.Set(0, 0);
			});
		}
		ocByGame = false;
		UpdateModeUi();
	}

	// "Adaptör çıkınca otomatik DENGELİ": fiş çekilince Dengeli'ye iner, takılınca önceki moda döner. -1: değişiklik yok.
	// (Eskiden ayarın adı Dengeli derken Sessiz uygulanıyordu.)
	private int BatterySwap(bool ac)
	{
		if (!cfg.BatterySilent)
		{
			return -1;
		}
		if (!ac)
		{
			if (curMode <= 1)
			{
				return -1;
			}
			// Oyunun açtığı Maksimum değil, ondan önceki mod saklanır: oyun pilde kapanınca fiş takılınca Maksimum'da kalıyordu.
			prevModeBattery = (prevModeGame >= 0) ? prevModeGame : curMode;
			prevModeGame = -1;
			return 1;
		}
		if (prevModeBattery < 0)
		{
			return -1;
		}
		int back = prevModeBattery;
		prevModeBattery = -1;
		if (gameRunning && cfg.AutoGame && !cfg.AiOn && !AegisOn)
		{
			prevModeGame = back;
			return 3;
		}
		return back;
	}

	private void OnPowerModeChanged(object s, PowerModeChangedEventArgs e)
	{
		PowerModes pm = e.Mode;
		WatchLimits(30);
		UI(() =>
		{
			bool flag = U.OnAc();
			bool flag2 = flag != lastAc;
			lastAc = flag;
			UpdatePowerChip();
			if (flag2 && AegisOn)
			{
				UpdateFanUi();
				ApplyFanAsync();
			}
			if (pm == PowerModes.Resume && curMode >= 0)
			{
				// Uykudayken fiş çekildiyse / takıldıysa bu olay onu da taşır; ayrı bir olay gelmeyebilir.
				int swap = flag2 ? BatterySwap(flag) : (-1);
				if (swap >= 0)
				{
					curMode = swap;
				}
				// Klavye uykudan sönük ya da eski renkle dönebilir.
				KbFx.Kick();
				int m = curMode;
				U.Bg((object param0) =>
				{
					Thread.Sleep(3000);
					if (cfg.OcPersist && (cfg.OcCore != 0 || cfg.OcMem != 0))
					{
						NvOc.Set(cfg.OcCore, cfg.OcMem);
					}
					UI(() =>
					{
						SetMode(m, save: false);
					});
				});
			}
			else if (flag2 && BatterySwap(flag) is int swap2 and >= 0)
			{
				SetMode(swap2, save: false);
			}
			else if (flag2 && curMode >= 0)
			{
				int m2 = curMode;
				U.Bg((object param0) =>
				{
					Thread.Sleep(2000);
					UI(() =>
					{
						SetMode(m2, save: false);
					});
				});
			}
		});
	}

	private void UpdatePowerChip()
	{
		try
		{
			PowerStatus powerStatus = SystemInformation.PowerStatus;
			int num = (int)Math.Round(powerStatus.BatteryLifePercent * 100f);
			if (powerStatus.PowerLineStatus != PowerLineStatus.Offline)
			{
				chipPower.Set("Adaptör  ·  %" + num, T.Green);
			}
			else
			{
				chipPower.Set("Pilde  ·  %" + num, (num < 20) ? T.Red : T.Amber);
			}
		}
		catch
		{
		}
	}

	private void MonitorLoop()
	{
		Prof.Register("izleme");
		if (Program.FsTest)
		{
			return;
		}
		long idle = 0L;
		long kernel = 0L;
		long user = 0L;
		Native.GetSystemTimes(out idle, out kernel, out user);
		PerformanceCounter performanceCounter = null;
		object perfBox = null;
		U.Bg((object param0) =>
		{
			try
			{
				PerformanceCounter performanceCounter2 = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
				performanceCounter2.NextValue();
				Interlocked.Exchange(ref perfBox, performanceCounter2);
			}
			catch
			{
			}
		});
		int num = 0;
		while (true)
		{
			try
			{
				if (num % 3 == 0)
				{
					CheckGames();
				}
				if (gameRunning && num % 2 == 0)
				{
					int gm = curModeV;
					GameLog.Sample(baseMhz, (gm >= 0 && gm < PowerCtl.Modes.Length) ? PowerCtl.Modes[gm].Name : "?", cpuT);
					GameLog.SampleFps();
				}
				if (gameRunning && cfg.MemClean && num % 15 == 7 && (DateTime.Now - MemClean.Last).TotalSeconds > 120.0)
				{
					Native.MEMSTAT m = new Native.MEMSTAT
					{
						dwLength = (uint)Marshal.SizeOf(typeof(Native.MEMSTAT))
					};
					if (Native.GlobalMemoryStatusEx(ref m) && m.dwMemoryLoad >= 85)
					{
						MemClean.Purge();
					}
				}
				if (cfg.AiOn && !passive && learned != null && (num % 3 == 1 || aiKick))
				{
					aiKick = false;
					AiTick();
				}
				if (num % 15 == 4 && Program.ShotDir == null)
				{
					int mv = curModeV;
					CrashGuard.Beat(((mv >= 0 && mv < PowerCtl.Modes.Length) ? PowerCtl.Modes[mv].Name : "?") + " · " + (U.OnAc() ? ("adaptör" + ((adapterState > 1) ? (" (durum " + adapterState + ")") : "")) : "pil") + " · CPU " + cpuT.ToString("0") + "°C " + cpuW.ToString("0") + " W · GPU " + FanCtl.LastGpuTemp.ToString("0") + "°C · fan " + lastFanC + "/" + lastFanG + " · GPU OC " + NvOc.Last + ((gameRunning && gameName != null) ? (" · " + gameName) : ""));
				}
				if (num % 20 == 10 && cfg.BatLimit < 100 && Program.ShotDir == null)
				{
					BatTick(force: false);
				}
				// Pencere kapalıyken de gerçek devir izlenir (yoksa durum kaydında açılıştaki değer kalıyordu).
				if (num % 15 == 3 && HpBios.Available && !winLive && HpBios.GetFanRpm(out var bgC, out var bgG))
				{
					lastFanC = bgC;
					lastFanG = bgG;
				}
				if (num % 30 == 17 && HpBios.Available && Program.ShotDir == null)
				{
					GpuPowerGuard();
				}
				if (num % 15 == 9 && Program.ShotDir == null)
				{
					AdapterGuard();
				}
				if (num % 60 == 31 && HpModel.Timed && curModeV >= 2 && HpBios.Available && Program.ShotDir == null)
				{
					KeepThermal();
				}
				if ((num == 20 || num == 60 || num == 180) && Program.ShotDir == null)
				{
					LateInit();
				}
				if (levelShown != FanCtl.LevelBroken)
				{
					levelShown = FanCtl.LevelBroken;
					UI(UpdateBiosUi);
				}
				float[] array = null;
				bool limFast = RyzenSmu.Ready && Program.ShotDir == null && DateTime.UtcNow.Ticks < Interlocked.Read(ref limWatch);
				if (RyzenSmu.Ready && (num % 3 == 2 || limFast || (winLive && num % 2 == 0)))
				{
					array = RyzenSmu.PmTable(out var _);
					if (array != null)
					{
						cpuW = array[3];
						cpuT = array[17];
						FanCtl.LastTemp = array[17];
						FanCtl.LastTempAt = DateTime.Now;
						cpuLimS = array[0];
						cpuLimF = array[2];
						cpuLimT = array[16];
					}
				}
				if (num % 3 == 2 && RyzenSmu.Ready)
				{
					try
					{
						FreqGuard();
					}
					catch
					{
					}
					EnforceCpuCap(array);
				}
				else if (limFast)
				{
					EnforceCpuCap(array);
				}
				if (num % 10 == 7 && !forceWas)
				{
					PlanGuard();
				}
				if (num % 3 == 1)
				{
					SaverGuard();
				}
				if (!RyzenSmu.Ready && num % 3 == 2)
				{
					float num2 = (cpuT = CpuTempAlt.Read());
					if (num2 > 0f)
					{
						FanCtl.LastTemp = num2;
						FanCtl.LastTempAt = DateTime.Now;
					}
				}
				int num3 = fanModeV;
				if (HpBios.Available && num % 3 == 0)
				{
					FanCtl.Busy = gameRunning || cpuW >= 20f || curModeV == 3;
					FanCtl.LastGpuTemp = ((U.OnAc() || curModeV != 0) ? ((float)Nvml.Temp()) : (-1f));
				}
				int cpu;
				int gpu;
				bool fanHw = HpBios.Available && Program.ShotDir == null && !passive;
				if (fanHw && num3 != 0 && num % 3 == 0)
				{
					double temp = ((num3 == 3 || num3 == 4) ? Math.Max(Math.Max((U.OnAc() || curModeV != 0) ? Nvml.Temp() : (-1.0), HpBios.Temp()), cpuT) : (-1.0));
					FanCtl.Tick(num3, cfg.CpuPct, cfg.GpuPct, cfg.CurveT, cfg.CurveP, temp);
				}
				else if (fanHw && num3 == 0 && num % 3 == 0)
				{
					// Devir okunamasa da otomatik mod çalışır (rpm = -1).
					if (HpBios.GetFanRpm(out cpu, out gpu))
					{
						lastFanC = cpu;
						lastFanG = gpu;
					}
					bool flag = (DateTime.Now - FanCtl.LastTempAt).TotalSeconds <= 10.0;
					double val = ((cpuT > 0f && flag) ? cpuT : ((float)HpBios.Temp()));
					val = Math.Max(val, FanCtl.LastGpuTemp);
					if (FanCtl.autoRepair)
					{
						FanCtl.autoRepair = false;
						FanCtl.Reset();
						FanCtl.Tick(0, 0, 0, null, null, val);
					}
					FanCtl.AutoTick(cpu, gpu, val);
				}
				if (num % 2 == 1)
				{
					GpuGovTick();
				}
				if (OvOpenFlag)
				{
					coreFast = CoreFreq.Max();
				}
				if (winLive && cfg.Telemetry && (!gameRunning || winFocused))
				{
					double load = -1.0;
					if (Native.GetSystemTimes(out var idle2, out var kernel2, out var user2))
					{
						long num4 = idle2 - idle;
						long num5 = kernel2 - kernel + (user2 - user);
						if (num5 > 0)
						{
							load = Math.Max(0.0, Math.Min(100.0, 100.0 * (double)(num5 - num4) / (double)num5));
						}
						idle = idle2;
						kernel = kernel2;
						user = user2;
					}
					double mhz = -1.0;
					if (performanceCounter == null)
					{
						performanceCounter = Interlocked.CompareExchange(ref perfBox, null, null) as PerformanceCounter;
					}
					if (performanceCounter != null)
					{
						try
						{
							mhz = baseMhz * (double)performanceCounter.NextValue() / 100.0;
						}
						catch
						{
						}
					}
					Native.MEMSTAT ms = default;
					ms.dwLength = (uint)Marshal.SizeOf(typeof(Native.MEMSTAT));
					bool memOk = Native.GlobalMemoryStatusEx(ref ms);
					bool flag2 = U.OnAc();
					bool gpuSleep = !flag2 && curModeV == 0;
					GpuSample gs = (gpuSleep ? null : GpuTel.Read());
					int fc = -1;
					int fg = -1;
					if (HpBios.Available && (num % 2 == 0 || fanPageVisible))
					{
						HpBios.GetFanRpm(out fc, out fg);
					}
					coreFast = CoreFreq.Max();
					UI(() =>
					{
						ShowSample(load, mhz, memOk, ms, gpuSleep, gs, fc, fg);
					});
				}
			}
			catch
			{
			}
			num++;
			Thread.Sleep(1000);
		}
	}

	private volatile string runningGame;

	private bool IsGameExe(string exe)
	{
		if (McJava.IsJava(exe))
		{
			return McJava.IsLauncher(runningGame);
		}
		return !McJava.IsLauncher(exe) && gameSet.Contains(exe);
	}

	// Arka plan freninin dokunmayacağı oyun süreçleri.
	private HashSet<string> GameKeep()
	{
		HashSet<string> keep = new HashSet<string>(gameSet, StringComparer.OrdinalIgnoreCase);
		McJava.AddTo(keep);
		return keep;
	}

	private void CheckGames()
	{
		HashSet<string> hashSet = gameSet;
		string text = null;
		bool alive = false;
		Process[] processes = Process.GetProcesses();
		Process[] array = processes;
		foreach (Process process in array)
		{
			try
			{
				string processName = process.ProcessName;
				string hit = null;
				if (McJava.IsJava(processName))
				{
					if (hashSet.Contains(McJava.Name) && McJava.IsGame(process))
					{
						hit = McJava.Name;
					}
				}
				else if (!McJava.IsLauncher(processName) && hashSet.Contains(processName))
				{
					hit = processName;
				}
				if (hit != null)
				{
					text = text ?? hit;
					alive |= hit.Equals(runningGame, StringComparison.OrdinalIgnoreCase);
				}
			}
			catch
			{
			}
			process.Dispose();
		}
		if (text != null && !gameRunning)
		{
			gameRunning = true;
			runningGame = text;
			string n = text;
			UI(() =>
			{
				OnGameStart(n);
			});
		}
		// Biten oyunun yerine hemen başka bir oyun açıldıysa bu turda biri kapanır, sonraki turda öteki başlar
		// (eskiden iki oturum tek oyun sayılıyordu).
		else if (!alive && gameRunning)
		{
			gameRunning = false;
			runningGame = null;
			UI(() =>
			{
				OnGameEnd();
			});
		}
	}

	private void ShowSample(double load, double mhz, bool memOk, Native.MEMSTAT ms, bool gpuSleep, GpuSample g, int fc, int fg)
	{
		Stopwatch stopwatch = (Prof.On ? Stopwatch.StartNew() : null);
		try
		{
			ShowSampleCore(load, mhz, memOk, ms, gpuSleep, g, fc, fg);
		}
		finally
		{
			if (stopwatch != null)
			{
				Prof.Add("ShowSample (veri)", stopwatch.Elapsed.TotalMilliseconds);
			}
		}
	}

	private void ShowSampleCore(double load, double mhz, bool memOk, Native.MEMSTAT ms, bool gpuSleep, GpuSample g, int fc, int fg)
	{
		string foot = Environment.ProcessorCount + " iş parçacığı";
		tCpu.Push(load, (load < 0.0) ? "--" : load.ToString("0"), "%", foot);
		float num = cpuT;
		float num2 = cpuW;
		float num3 = cpuLimS;
		float lim = cpuLimF;
		float num4 = cpuLimT;
		if (num > 0f)
		{
			Mode m = ((curModeV >= 0 && curModeV < PowerCtl.Modes.Length) ? PowerCtl.Modes[curModeV] : null);
			int num5 = EffTctl(m);
			int num6;
			if (num5 > 0)
			{
				num6 = num5;
			}
			else
			{
				num6 = ((num4 > 60f && num4 < 110f) ? ((int)Math.Round(num4)) : 100);
			}
			ref Color accent = ref tCTemp.Accent;
			Color color;
			if (num >= 90f)
			{
				color = T.Red;
			}
			else
			{
				color = ((num >= 80f) ? T.Amber : T.Green);
			}
			accent = color;
			tCTemp.Push(num, num.ToString("0"), "°C", "sınır " + num6 + "°C");
			StatTile statTile = tCPow;
			double v = num2;
			string value = num2.ToString("0");
			string foot2;
			if (AiWattActive)
			{
				foot2 = "AI hedef " + aiWatt + " W" + ((num3 > 0f && (double)Math.Abs(num3 - (float)aiWatt) >= 1.5) ? (" · sınır " + num3.ToString("0") + " W") : "");
			}
			else
			{
				foot2 = ((num3 > 0f) ? ("sabit " + num3.ToString("0") + " · maks " + lim.ToString("0") + " W") : "");
			}
			// SMU'suz (Intel) işlemcide sıcaklık okunur ama güç okunmaz: "-1 W" yazıyordu.
			if (num2 > 0f)
			{
				statTile.Push(v, value, "W", foot2);
			}
			else
			{
				statTile.Idle("--", RyzenSmu.Ready ? "" : CpuShortNote());
			}
		}
		TickCpuPage(num2, lim, num);
		if (num <= 0f)
		{
			tCTemp.Idle("--", RyzenSmu.Ready ? "" : CpuShortNote());
			tCPow.Idle("--", RyzenSmu.Ready ? "" : CpuShortNote());
		}
		// Büyük sayı = en hızlı mantıksal çekirdeğin gerçek (efektif) saati (CoreFreq.Max, çekirdek başına
		// "% Processor Performance"); alt satır = tüm çekirdeklerin ortalaması (_Total, Görev Yöneticisi'ndeki
		// "Hız" ile aynı sayaç). Başlık eskiden hep "CPU FREKANS"tı, büyük sayının ortalama sanılmasına yol açıyordu.
		double num7 = coreFast;
		if (num7 > 0.0)
		{
			tClk.Label = "CPU EN HIZLI ÇEKİRDEK";
			tClk.Push(num7, (num7 / 1000.0).ToString("0.00"), "GHz", SaverBlocks ? "Enerji Tasarrufu açık" : ("ortalama " + ((mhz < 0.0) ? "--" : (mhz / 1000.0).ToString("0.00")) + " GHz"));
		}
		else
		{
			tClk.Label = "CPU FREKANS";
			tClk.Push(mhz, (mhz < 0.0) ? "--" : (mhz / 1000.0).ToString("0.00"), "GHz", "ortalama · taban " + (baseMhz / 1000.0).ToString("0.00"));
		}
		if (memOk)
		{
			double num8 = (double)ms.ullTotalPhys / 1073741824.0;
			double num9 = (double)(ms.ullTotalPhys - ms.ullAvailPhys) / 1073741824.0;
			tRam.Push(ms.dwMemoryLoad, num9.ToString("0.0"), "/ " + num8.ToString("0") + " GB", "%" + ms.dwMemoryLoad);
		}
		if (fc >= 0)
		{
			lastFanC = fc;
			lastFanG = fg;
		}
		if (lastFanC >= 0)
		{
			tFan.Push(Math.Max(lastFanC, lastFanG), lastFanC.ToString(), "rpm", "GPU " + lastFanG);
		}
		else
		{
			tFan.Idle("--", HpBios.Available ? "" : "BIOS yok");
		}
		UpdatePowerChip();
		if (gpuBar != null && cpuPage != null && cpuPage.Visible)
		{
			gpuBar.Live = ((g != null && !gpuSleep) ? ((float)g.Power) : (-1f));
			gpuBar.Invalidate();
		}
		if (gpuSleep)
		{
			StatTile[] array = new StatTile[3] { tGpu, tGTemp, tGClk };
			foreach (StatTile statTile2 in array)
			{
				statTile2.Idle("Uykuda", "pil tasarrufu");
			}
			Mode mode = ((curModeV >= 0 && curModeV < PowerCtl.Modes.Length) ? PowerCtl.Modes[curModeV] : null);
			tGPow.Idle("Uykuda", (mode == null) ? "pil tasarrufu" : ("maks ~" + ((gpuMaxW > 0.0 && mode.Ctgp) ? gpuMaxW : ((double)(mode.Ctgp ? 120 : (mode.Ppab ? 95 : 80)))).ToString("0") + " W (adaptörde)"));
		}
		else if (g == null)
		{
			StatTile[] array2 = new StatTile[4] { tGpu, tGTemp, tGPow, tGClk };
			foreach (StatTile statTile3 in array2)
			{
				statTile3.Idle("--", "NVML yok");
			}
		}
		else
		{
			string foot3 = ((g.VramTotal > 0.0) ? ("VRAM " + (g.VramUsed / 1024.0).ToString("0.0") + "/" + (g.VramTotal / 1024.0).ToString("0") + " GB") : "");
			tGpu.Push(g.Load, (g.Load < 0.0) ? "--" : g.Load.ToString("0"), "%", foot3);
			ref Color accent2 = ref tGTemp.Accent;
			Color color2;
			if (g.Temp >= 85.0)
			{
				color2 = T.Red;
			}
			else
			{
				color2 = ((g.Temp >= 75.0) ? T.Amber : T.Green);
			}
			accent2 = color2;
			Mode mode2 = ((curModeV >= 0 && curModeV < PowerCtl.Modes.Length) ? GovPlan(PowerCtl.Modes[curModeV]) : null);
			bool flag = gpuClockState == -1;
			int num10 = ((mode2 != null && !flag) ? mode2.GpuTctl : 0);
			tGTemp.Push(g.Temp, (g.Temp < 0.0) ? "--" : g.Temp.ToString("0"), "°C", (g.Temp < 0.0) ? "" : (((g.Temp >= 85.0) ? "SICAK" : ((g.Temp >= 75.0) ? "ılık" : "normal")) + ((num10 > 0) ? (" · sınır " + num10 + "°C") : "")));
			if (g.MaxLimit > 0.0 && g.MaxLimit > gpuMaxW)
			{
				gpuMaxW = g.MaxLimit;
			}
			double num11 = Math.Max(g.MaxLimit, g.Limit);
			int num12 = govCap;
			string text = govWhy;
			string foot4;
			if (num12 > 0 && text != null)
			{
				foot4 = "sınır: " + text + " · " + num12 + " MHz";
			}
			else
			{
				foot4 = ((g.Limit > 0.0) ? ("sabit " + g.Limit.ToString("0") + ((num11 > g.Limit + 0.5) ? (" · maks " + num11.ToString("0")) : "") + " W") : "");
			}
			if (num12 <= 0 && mode2 != null && !flag && curModeV >= 0)
			{
				int num13 = GovWattCap(mode2, curModeV);
				if (num13 > 0)
				{
					foot4 = "plan " + num13 + " W" + ((num11 > 0.0) ? (" · maks " + num11.ToString("0") + " W") : "");
				}
			}
			tGPow.Push(g.Power, (g.Power < 0.0) ? "--" : g.Power.ToString("0"), "W", foot4);
			tGClk.Push(g.Clock, (g.Clock < 0.0) ? "--" : g.Clock.ToString("0"), "MHz", (g.MemClock >= 0.0) ? ("bellek " + g.MemClock.ToString("0")) : "");
		}
		if (fanPageVisible)
		{
			gCpuFan.Max = HpBios.LevelRpm(HpBios.MaxCpu);
			gGpuFan.Max = HpBios.LevelRpm(HpBios.MaxGpu);
			gCpuFan.Set(lastFanC, "maks ~" + HpBios.LevelRpm(HpBios.MaxCpu) + " rpm");
			gGpuFan.Set(lastFanG, "maks ~" + HpBios.LevelRpm(HpBios.MaxGpu) + " rpm");
			double num14 = g?.Temp ?? (-1.0);
			ref Color accent3 = ref gTemp.Accent;
			Color color3;
			if (num14 >= 85.0)
			{
				color3 = T.Red;
			}
			else
			{
				color3 = ((num14 >= 75.0) ? T.Amber : T.Green);
			}
			accent3 = color3;
			Gauge gauge = gTemp;
			string foot5;
			if (num14 < 0.0)
			{
				foot5 = (gpuSleep ? "uykuda (pil tasarrufu)" : "GPU uykuda");
			}
			else if (num14 >= 85.0)
			{
				foot5 = "sıcak";
			}
			else
			{
				foot5 = ((num14 >= 75.0) ? "ılık" : "normal");
			}
			gauge.Set(num14, foot5);
			double num15 = cpuT;
			ref Color accent4 = ref gCpuTemp.Accent;
			Color color4;
			if (num15 >= 92.0)
			{
				color4 = T.Red;
			}
			else
			{
				color4 = ((num15 >= 80.0) ? T.Amber : T.Green);
			}
			accent4 = color4;
			Gauge gauge2 = gCpuTemp;
			double v2 = ((num15 > 0.0) ? num15 : (-1.0));
			string foot6;
			if (num15 <= 0.0)
			{
				foot6 = (RyzenSmu.Ready ? "" : CpuShortNote());
			}
			else if (num15 >= 92.0)
			{
				foot6 = "sıcak";
			}
			else
			{
				foot6 = ((num15 >= 80.0) ? "ılık" : "normal");
			}
			gauge2.Set(v2, foot6);
			curve.CurTemp = Math.Max(num14, num15);
			curve.Invalidate();
			UpdateFanUi();
		}
	}

	private static TweakView V(string s, Color c, string b, Action a)
	{
		return new TweakView(s, c, b, a);
	}

	private static void SetMux(byte mode)
	{
		int before = HpBios.GetGpuMode();
		if (before >= 0)
		{
			Vault.Touch("mux", before.ToString(), mode.ToString());
		}
		HpBios.SetGpuMode(mode);
	}

	private Tweak[] BuildTweaks()
	{
		return new Tweak[13]
		{
			new Tweak
			{
				Title = "OMEN ile ilgili her şeyi kaldır (NEXUS yerine geçer)",
				Desc = "OMEN Gaming Hub, OMEN Light Studio, HP Omen HSA servisi ve OMEN Overlay / Install Monitor görevlerini kaldırır. Fan, mod, GPU, klavye ışığı ve OMEN tuşu NEXUS'ta.",
				Confirm = "OMEN Gaming Hub, OMEN Light Studio, HP Omen servisi ve OMEN görevleri kaldırılacak.\n\nBunların hepsini NEXUS yönetir (fan, performans modu, GPU gücü, klavye ışığı, OMEN tuşu). Microsoft Store'dan tekrar kurulabilir.\n\nDevam edilsin mi?",
				Eval = () =>
				{
					int num = Sys.OmenLeftovers();
					return (num > 0) ? V(num + " BİLEŞEN BULUNDU", T.Amber, "Hepsini kaldır", () =>
					{
						Sys.RemoveAllOmen();
					}) : V("TEMİZ", T.Green, null, null);
				}
			},
			new Tweak
			{
				Title = "Otomatik bellek temizleme (oyunlar için)",
				Desc = "Oyun açılınca ve oyun sırasında boş RAM azalınca Windows'un bekleme belleğini boşaltır; uzun oyunlarda takılmayı ve RAM dolmasını azaltır.",
				Eval = () => (!cfg.MemClean) ? V("KAPALI", T.Amber, "Aç", () =>
				{
					cfg.MemClean = true;
					cfg.Save();
					MemClean.Purge();
				}) : V("AÇIK", T.Green, "Kapat", () =>
				{
					cfg.MemClean = false;
					cfg.Save();
				})
			},
			new Tweak
			{
				Title = "NVIDIA genel 3D ayarları (en yüksek FPS)",
				Desc = "NVIDIA App / Denetim Masası genel profili: güç yönetimi maksimum performans, düşük gecikme açık, doku filtreleme yüksek performans, V-Sync kapalı, FPS sınırı yok, gölgelendirici önbelleği sınırsız.",
				Eval = () =>
				{
					int num = NvDrs.Matching();
					if (num < 0)
					{
						return V("NVAPI YOK", T.Dim, null, null);
					}
					return (num == NvDrs.Ids.Length) ? V("OPTİMUM " + num + "/" + num, T.Green, "Varsayılana dön", () =>
					{
						NvDrs.Restore();
					}) : V(num + "/" + NvDrs.Ids.Length + " AYARLI", T.Amber, "Uygula", () =>
					{
						NvDrs.Apply();
					});
				}
			},
			new Tweak
			{
				Title = "Ekran yenileme hızı",
				Desc = "Oyunda ekranın en yüksek Hz'i, pilde / günlük kullanımda 60 Hz pil ömrünü uzatır. Tek tıkla ikisi arasında geçiş yapar.",
				Eval = () =>
				{
					if (!Sys.Refresh(out var cur, out var max))
					{
						return V("OKUNAMADI", T.Dim, null, null);
					}
					int mx = max;
					return (cur >= max) ? V(cur + " Hz · EN YÜKSEK", T.Green, "60 Hz yap", () =>
					{
						Sys.SetRefresh(60);
					}) : V(cur + " Hz", (cur <= 60) ? T.Blue : T.Amber, max + " Hz yap", () =>
					{
						Sys.SetRefresh(mx);
					});
				}
			},
			new Tweak
			{
				Title = "GPU modu: Discrete (MUX)",
				Restart = true,
				Desc = "Ekranı doğrudan NVIDIA karta bağlar; Radeon üzerinden kopyalama olmaz, CS2 gibi oyunlarda FPS artar ve gecikme düşer. Pil ömrü kısalır. Yeniden başlatma gerekir.",
				Confirm = "GPU modu değiştirilecek. Değişiklik yeniden başlattıktan sonra geçerli olur. Devam edilsin mi?",
				Eval = () =>
				{
					if (!HpBios.Available)
					{
						return V("BIOS YOK", T.Dim, null, null);
					}
					int gpuMode = HpBios.GetGpuMode();
					if (gpuMode < 0 || !HpBios.MuxSupported)
					{
						return V("DESTEKLENMİYOR", T.Dim, null, null);
					}
					string s;
					switch (gpuMode)
					{
					case 1:
						return V("DISCRETE", T.Green, "Hibrite dön", () =>
						{
							SetMux(0);
						});
					default:
						s = "HİBRİT";
						break;
					case 2:
						s = "OPTIMUS";
						break;
					}
					return V(s, T.Amber, "Discrete yap", () =>
					{
						SetMux(1);
					});
				}
			},
			new Tweak
			{
				Title = "Xbox arka plan kaydını kapat (Game DVR)",
				Desc = "Oyun sırasında sürekli arka planda video kaydını kapatır. FPS ve kare süresi tutarlılığını artırır.",
				Eval = () => (!Sys.DvrOff()) ? V("AÇIK", T.Amber, "Kapat", () =>
				{
					Sys.SetDvrOff(off: true);
				}) : V("KAPALI", T.Green, "Geri aç", () =>
				{
					Sys.SetDvrOff(off: false);
				})
			},
			new Tweak
			{
				Title = "Windows Oyun Modu",
				Desc = "Oyun açıkken arka plan güncellemelerini ve bildirimleri kısar. Açık kalması önerilir.",
				Eval = () => (!Sys.GameModeOn()) ? V("KAPALI", T.Amber, "Aç", () =>
				{
					Sys.SetGameMode(on: true);
				}) : V("AÇIK", T.Green, "Kapat", () =>
				{
					Sys.SetGameMode(on: false);
				})
			},
			new Tweak
			{
				Title = "Donanım hızlandırmalı GPU zamanlama (HAGS)",
				Restart = true,
				Desc = "Kare gecikmesini azaltır, DLSS Frame Generation için gerekli. Yeniden başlatma gerekir.",
				Eval = () => (!Sys.HagsOn()) ? V("KAPALI", T.Amber, "Aç", () =>
				{
					Sys.SetHags(on: true);
				}) : V("AÇIK", T.Green, "Kapat", () =>
				{
					Sys.SetHags(on: false);
				})
			},
			new Tweak
			{
				Title = "Hassas fare modu (ivme kapalı, 1:1)",
				Desc = "Fare ivmesi kapalı, imleç hızı 1:1 (Windows çarpanı yok), klavye tekrarı en hızlı ve gecikmesiz, oyunda açılan yapışkan / filtre tuşu kısayolları kapalı. Yalnızca Windows ayarı: oyuna dokunmaz, hile korumasıyla uyumlu.",
				Eval = () => (!Sys.AimOn()) ? V(Sys.MouseAccelOn() ? "KAPALI" : "KISMEN", T.Amber, "Aç", () =>
				{
					Sys.SetAim(on: true);
				}) : V("AÇIK", T.Green, "Kapat", () =>
				{
					Sys.SetAim(on: false);
				})
			},
			new Tweak
			{
				Title = "Bellek Bütünlüğü (VBS / HVCI)",
				Quiet = true,
				Desc = "Açıkken oyunlarda %5-10 FPS kaybı olabilir. Bir güvenlik özelliğidir: kapatıp kapatmamak senin kararın. Windows Güvenliği'nde açılır.",
				Eval = () =>
				{
					bool on = Sys.HvciOn();
					bool? run = Sys.HvciRunning();
					Action open = () =>
					{
						Process.Start("windowsdefender://coreisolation");
					};
					if (run.HasValue && run.Value != on)
					{
						return V(on ? "AÇILACAK · YENİDEN BAŞLAT" : "KAPANACAK · YENİDEN BAŞLAT", T.Amber, "Ayarı aç", open);
					}
					return (!on) ? V("KAPALI", T.Green, "Ayarı aç", open) : V("AÇIK", T.Amber, "Ayarı aç", open);
				}
			},
			new Tweak
			{
				Title = "GPU saat kilidini sıfırla",
				Desc = "nvidia-smi ile konmuş saat kilitlerini kaldırır; ekran kartı tekrar serbest boost yapar.",
				Eval = () => V("ARAÇ", T.Sub, "Sıfırla", () =>
				{
					Sys.GpuClockReset();
				})
			},
			new Tweak
			{
				Title = "Eski VictusMiniControl kalıntılarını temizle",
				Desc = "Eski başlangıç görevini ve eski güç planlarını siler, Dengeli planın bozulmuş değerlerini düzeltir.",
				Eval = () => (!Sys.OldFound()) ? V("TEMİZ", T.Green, null, null) : V("BULUNDU", T.Amber, "Temizle", () =>
				{
					Sys.CleanupOld();
				})
			},
			new Tweak
			{
				Title = "Her şeyi geri al (fabrika ayarları)",
				Quiet = true,
				Desc = "NEXUS'un güç planı, GPU, fan, fare, ağ ve Windows ayarlarında yaptığı bütün değişiklikleri ilk yedeğe göre geri alır.",
				Eval = () => V("ARAÇ", T.Sub, "Geri al", () =>
				{
					UI(FactoryReset);
				})
			}
		};
	}

	private void RefreshTweaks()
	{
		// Kopya üzerinde dönülür: dil ya da tam ekran değişince liste yenilenir, dönen iş parçacığı programı düşürürdü.
		TweakRow[] rows = tweakRows.ToArray();
		foreach (TweakRow tweakRow in tweakRows)
		{
			if (!tweakRow.Working)
			{
				tweakRow.SetView(null);
			}
		}
		U.Bg((object param0) =>
		{
			foreach (TweakRow tweakRow2 in rows)
			{
				TweakView v;
				try
				{
					v = tweakRow2.Tw.Eval();
				}
				catch
				{
					v = V("HATA", T.Red, null, null);
				}
				TweakRow rr = tweakRow2;
				UI(() =>
				{
					if (!rr.Working)
					{
						rr.SetView(v);
					}
				});
			}
		});
	}

	private void RunTweak(TweakRow r)
	{
		if (r.Working || r.View == null || r.View.Click == null || (r.Tw.Confirm != null && GhostBox.Show(this, I18n.L(r.Tw.Confirm), "NEXUS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes))
		{
			return;
		}
		Action act = r.View.Click;
		r.Working = true;
		r.SetView(r.View);
		U.Bg((object param0) =>
		{
			bool ok = true;
			try
			{
				lock (applyLock)
				{
					act();
				}
			}
			catch
			{
				ok = false;
			}
			TweakView v;
			try
			{
				v = r.Tw.Eval();
			}
			catch
			{
				v = V("HATA", T.Red, null, null);
			}
			UI(() =>
			{
				r.Working = false;
				r.SetView(v);
				if (!r.Tw.Quiet)
				{
					info.Set((ok ? "Uygulandı: " : "Başarısız: ") + r.Tw.Title, ok ? T.Green : T.Red);
				}
				if (ok && r.Tw.Restart)
				{
					AskRestart(r.Tw.Title);
				}
			});
		});
	}

	public void TakeShots(string dir)
	{
		curMode = cfg.Mode;
		curModeV = cfg.Mode;
		UpdateModeUi();
		info.Set("Performans modu uygulandı  ·  BIOS performans, GPU maksimum", T.Green);
		for (int i = 0; i < pages.Length; i++)
		{
			ShowPage(i);
			DateTime dateTime = DateTime.Now.AddSeconds((i == 0) ? 5 : 3);
			while (DateTime.Now < dateTime)
			{
				Application.DoEvents();
				Thread.Sleep(50);
			}
			using Bitmap bitmap = new Bitmap(Width, Height);
			DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
			bitmap.Save(Path.Combine(dir, "page" + i + ".png"));
			// Kaydırılabilir sayfaların alt kısımları da (page<i>_s<k>.png).
			Panel scroll = null;
			foreach (Control c in pages[i].Controls)
			{
				if (c is Panel sp && sp.AutoScroll && sp.VerticalScroll.Visible)
				{
					scroll = sp;
					break;
				}
			}
			for (int k = 1; scroll != null && k <= 4; k++)
			{
				int before = -scroll.AutoScrollPosition.Y;
				scroll.AutoScrollPosition = new Point(0, before + scroll.ClientSize.Height - U.S(40f));
				if (-scroll.AutoScrollPosition.Y == before)
				{
					break;
				}
				DateTime end = DateTime.Now.AddSeconds(1.0);
				while (DateTime.Now < end)
				{
					Application.DoEvents();
					Thread.Sleep(50);
				}
				using Bitmap b2 = new Bitmap(Width, Height);
				DrawToBitmap(b2, new Rectangle(0, 0, Width, Height));
				b2.Save(Path.Combine(dir, "page" + i + "_s" + k + ".png"));
			}
		}
	}

	private void GameFpsStart(string name)
	{
		if (passive)
		{
			return;
		}
		name = McJava.ProcOf(name);
		U.Bg((object param0) =>
		{
			try
			{
				if (agWpExe == null && weGamePaused == null && gameRunning)
				{
					string[] array = new string[2] { "wallpaper64", "wallpaper32" };
					foreach (string processName in array)
					{
						Process[] processesByName = Process.GetProcessesByName(processName);
						foreach (Process process in processesByName)
						{
							using (process)
							{
								string text = null;
								try
								{
									text = process.MainModule.FileName;
								}
								catch
								{
								}
								if (text != null && weGamePaused == null)
								{
									Process.Start(new ProcessStartInfo(text, "-control pause")
									{
										UseShellExecute = false,
										CreateNoWindow = true,
										WorkingDirectory = Path.GetDirectoryName(text)
									});
									weGamePaused = text;
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				Process[] processesByName2 = Process.GetProcessesByName(name);
				foreach (Process process2 in processesByName2)
				{
					using (process2)
					{
						string text2 = null;
						try
						{
							text2 = process2.MainModule.FileName;
						}
						catch
						{
						}
						if (text2 != null && GpuPref.Get(text2) == 0)
						{
							GpuPref.Set(text2, 2);
						}
					}
				}
			}
			catch
			{
			}
		});
	}

	private void GameFpsEnd()
	{
		string wp = weGamePaused;
		weGamePaused = null;
		if (wp == null || AegisOn)
		{
			return;
		}
		U.Bg((object param0) =>
		{
			try
			{
				Process.Start(new ProcessStartInfo(wp, "-control play")
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					WorkingDirectory = Path.GetDirectoryName(wp)
				});
			}
			catch
			{
			}
		});
	}

	private int BuildGamesCard(Panel scroll, int y)
	{
		Card card = Place(scroll, new Card(), 0, y, CW, 236);
		card.Title = "OYUNLAR";
		card.TitleColor = T.Red;
		MkLabel(card, "Listedeki bir oyun açılınca NEXUS Maksimum'a geçer (AI açıksa AI seçer), Wallpaper Engine duraklar ve oyun NVIDIA'da çalışır.", T.Small, T.Sub, 16, 28, CW - 32 - 260, 36);
		FlatBtn flatBtn = Place(card, new FlatBtn("Oyun tara"), CW - 16 - 120 - 8 - 120, 26, 120, 30);
		flatBtn.Primary = true;
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			ScanGames();
		};
		FlatBtn flatBtn2 = Place(card, new FlatBtn("Oyun ekle…"), CW - 16 - 120, 26, 120, 30);
		flatBtn2.Click += (object param0, EventArgs param1) =>
		{
			AddGameExe();
		};
		gameScanBtn = flatBtn;
		gamesLbl = MkLabel(card, "", T.Small, T.Sub, 16, 68, CW - 32 - 140, 18);
		FlatBtn histBtn = Place(card, new FlatBtn("Oyun karnesi"), CW - 16 - 120, 60, 120, 26);
		histBtn.Click += (object param0, EventArgs param1) =>
		{
			using GameHistoryForm f = new GameHistoryForm(GameHistory.Load());
			f.ShowDialog(this);
		};
		Tip(histBtn, "Oynadığın oyunların FPS, sıcaklık ve sınır bilgisi; önceki oturumla karşılaştırmalı.", "FPS, temperature and limits of your sessions, compared with the previous one.");
		gamesRows = new Panel();
		gamesRows.BackColor = T.Card;
		gamesRows.AutoScroll = true;
		Place(card, gamesRows, 16, 90, CW - 26, 136);
		scanView = Place(card, new ScanSpinner(), 16, 70, CW - 32, 150);
		scanView.Visible = false;
		if (scanning)
		{
			// Tarama sürerken dil ya da tam ekran değişti: yeni düğme de meşgul görünsün.
			gameScanBtn.Enabled = false;
			gameScanBtn.Text = "Taranıyor…";
			scanView.Visible = true;
			scanView.BringToFront();
			scanView.Start();
		}
		RefreshGamesCard();
		return 248;
	}

	private void RefreshGamesCard()
	{
		if (gamesLbl == null || gamesLbl.IsDisposed || gamesRows == null || gamesRows.IsDisposed)
		{
			return;
		}
		List<string> list = new List<string>(gameSet);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		gamesLbl.Text = ((list.Count == 0) ? I18n.L("Liste boş · \"Oyun tara\" ile bilgisayardaki oyunları bul") : (list.Count + " " + I18n.L("oyun")));
		gamesRows.SuspendLayout();
		int value = gamesRows.VerticalScroll.Value;
		gamesRows.AutoScrollPosition = new Point(0, 0);
		// Var olan satırlar yeniden kullanılır: her değişiklikte hepsini silip kurmak arayüzü 0,2-0,5 sn donduruyordu.
		while (gamesRows.Controls.Count > list.Count)
		{
			gamesRows.Controls[gamesRows.Controls.Count - 1].Dispose();
		}
		for (int i = 0; i < gamesRows.Controls.Count; i++)
		{
			ListRow old = (ListRow)gamesRows.Controls[i];
			if (old.Title != list[i])
			{
				old.Title = list[i];
				old.Invalidate();
			}
		}
		for (int j = gamesRows.Controls.Count; j < list.Count; j++)
		{
			ListRow listRow = new ListRow(list[j], null);
			listRow.Location = new Point(0, j * U.S(36f));
			listRow.Size = new Size(gamesRows.Width - U.S(20f), U.S(32f));
			FlatBtn flatBtn = new FlatBtn("×");
			flatBtn.Size = new Size(U.S(30f), U.S(26f));
			flatBtn.Location = new Point(listRow.Width - U.S(34f), U.S(3f));
			flatBtn.Click += (object param0, EventArgs param1) =>
			{
				RemoveGame(listRow.Title);
			};
			Tip(flatBtn, "Listeden kaldır (\"Oyun tara\" bunu tekrar eklemez; \"Oyun ekle…\" ile geri eklenebilir)", "Remove from list (\"Scan games\" won't re-add it; use \"Add game…\" to add it back)");
			listRow.Controls.Add(flatBtn);
			gamesRows.Controls.Add(listRow);
		}
		gamesRows.ResumeLayout();
		if (value <= 0)
		{
			return;
		}
		try
		{
			gamesRows.AutoScrollPosition = new Point(0, value);
		}
		catch
		{
		}
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		Bitmap bitmap = ((isFs && T.Theme >= 0 && T.Theme < T.Themes.Length && T.Themes[T.Theme].Art > 0) ? ArtPanel.Global(this, sideVeil: false) : null);
		if (bitmap == null)
		{
			base.OnPaintBackground(e);
			return;
		}
		Rectangle rectangle = Rectangle.Intersect(e.ClipRectangle, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
		if (rectangle.Width <= 0 || rectangle.Height <= 0)
		{
			base.OnPaintBackground(e);
			return;
		}
		e.Graphics.CompositingMode = CompositingMode.SourceCopy;
		e.Graphics.DrawImage(bitmap, rectangle, rectangle, GraphicsUnit.Pixel);
		e.Graphics.CompositingMode = CompositingMode.SourceOver;
	}

	private void StartPrewarm()
	{
		if (Program.ShotDir != null)
		{
			return;
		}
		if (warmTm != null)
		{
			warmTm.Stop();
			warmTm.Dispose();
		}
		warmQ = new Queue<Control>();
		if (pages != null)
		{
			Panel[] array = pages;
			foreach (Panel panel in array)
			{
				if (panel != null && !panel.Visible)
				{
					warmQ.Enqueue(panel);
				}
			}
		}
		warmTm = new System.Windows.Forms.Timer
		{
			Interval = 40
		};
		System.Windows.Forms.Timer me = warmTm;
		int delay = 0;
		me.Tick += (object param0, EventArgs param1) =>
		{
			if (++delay >= 25)
			{
				if (warmQ == null || warmQ.Count == 0 || IsDisposed)
				{
					me.Stop();
					me.Dispose();
					if (warmTm == me)
					{
						warmTm = null;
					}
				}
				else if (!fsBusy)
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					while (warmQ.Count > 0 && stopwatch.ElapsedMilliseconds < 10)
					{
						Control control = warmQ.Dequeue();
						if (!control.IsDisposed)
						{
							try
							{
								if (!control.IsHandleCreated)
								{
									_ = control.Handle;
								}
							}
							catch
							{
							}
							foreach (Control control2 in control.Controls)
							{
								warmQ.Enqueue(control2);
							}
						}
					}
				}
			}
		};
		me.Start();
	}

	public void PerfOverlay(string outFile)
	{
		int step = 0;
		StringBuilder sb = new StringBuilder();
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 1000
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			step++;
			try
			{
				if (step == 8)
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					OpenOverlay();
					sb.AppendLine("1. acilis: " + stopwatch.ElapsedMilliseconds + " ms (onceden hazirlandi mi: " + (ovForm != null) + ")");
				}
				else if (step == 10)
				{
					Rectangle bounds = ovForm.Bounds;
					using (Bitmap bitmap = ScreenShot(bounds))
					{
						bitmap.Save(Path.ChangeExtension(outFile, ".png"));
					}
					sb.AppendLine("FPS (RTSS): " + Fps.Foreground() + " · RTSS acik: " + Fps.Running + " · konum " + bounds.Location);
					CloseOverlay(anim: false);
				}
				else if (step == 11)
				{
					Stopwatch stopwatch2 = Stopwatch.StartNew();
					OpenOverlay();
					sb.AppendLine("2. acilis: " + stopwatch2.ElapsedMilliseconds + " ms");
				}
				else if (step == 13)
				{
					CloseOverlay(anim: false);
					t.Stop();
					sb.AppendLine("takilma (120 ms+): " + UiWatch.Count + " · en kotu " + UiWatch.Worst + " ms");
					File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
					exiting = true;
					Application.Exit();
				}
			}
			catch (Exception ex)
			{
				sb.AppendLine("HATA " + step + ": " + ex);
				File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
			}
		};
		UiWatch.Start(this, stacks: false);
		t.Start();
	}

	public void OvSelfTest()
	{
		string path = Path.Combine(U.AppDir, "ovtest.flag");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("NEXUS panel testi " + DateTime.Now);
		MethodInfo click = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
		bool aiOn = cfg.AiOn;
		bool aiWattO = cfg.AiWatt;
		bool fanAi = FanAiActive;
		bool gpuAi = GpuAiLocked;
		_ = cfg.KbOn;
		int fanO = cfg.FanMode;
		int cpuFix = cfg.CpuFixW;
		int gpuFix = cfg.XI("gpufixw", 0);
		int num = curMode;
		_ = cfg.KbEffect;
		sb.AppendLine("baslangic: AI " + aiOn + " · mod " + num + " · fan " + fanO + " (AI " + fanAi + ") · CPU sabit " + cpuFix + " (AI " + aiWattO + ") · GPU " + gpuFix + " (AI " + gpuAi + ")");
		List<KeyValuePair<string, Action>> steps = new List<KeyValuePair<string, Action>>();
		Action<string, Action> action = (string n, Action a) =>
		{
			steps.Add(new KeyValuePair<string, Action>(n, a));
		};
		Action<Control> press = (Control c) =>
		{
			click.Invoke(c, new object[1] { EventArgs.Empty });
		};
		action("panel ac (1)", () =>
		{
			ToggleOverlay();
		});
		action("FPS oku", () =>
		{
			sb.AppendLine("  FPS " + Fps.Foreground() + " · RTSS " + Fps.Running + " · " + Fps.LastName);
		});
		action("fan: Otomatik", () =>
		{
			press(ovFanBtns[0]);
		});
		action("fan: Sessiz", () =>
		{
			press(ovFanBtns[1]);
		});
		action("fan: Maksimum", () =>
		{
			press(ovFanBtns[2]);
		});
		action("fan: AI", () =>
		{
			press(ovFanBtns[3]);
		});
		action("panel kapat", () =>
		{
			CloseOverlay(anim: true);
		});
		action("panel ac (2)", () =>
		{
			ToggleOverlay();
		});
		action("panel kapat (2)", () =>
		{
			CloseOverlay(anim: true);
		});
		action("panel ac (3)", () =>
		{
			ToggleOverlay();
		});
		action("panel kapat (3)", () =>
		{
			CloseOverlay(anim: true);
		});
		action("geri al", () =>
		{
			if (fanAi)
			{
				if (!FanAiActive)
				{
					SetFanAi();
				}
			}
			else if (cfg.FanMode != fanO || FanAiActive)
			{
				SetFanMode(fanO);
			}
			if (aiWattO)
			{
				if (!cfg.AiWatt)
				{
					SetAiF("aiwatt", v: true);
				}
			}
			else
			{
				cfg.AiWatt = false;
				cfg.CpuFixW = cpuFix;
				cfg.Save();
				ApplyCpuNow();
			}
			if (gpuAi)
			{
				if (!GpuAiLocked)
				{
					SetGpuAi();
				}
			}
			else
			{
				SetGpuFixed(gpuFix);
			}
			if (cfg.AiOn != aiOn)
			{
				SetAi(aiOn);
			}
		});
		int idx = 0;
		_ = UiWatch.Worst;
		int cntBefore = UiWatch.Count;
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 1500
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			if (idx >= steps.Count)
			{
				t.Stop();
				t.Dispose();
				sb.AppendLine("bitis: AI " + cfg.AiOn + " · fan " + cfg.FanMode + " (AI " + FanAiActive + ") · CPU sabit " + cfg.CpuFixW + " (AI " + cfg.AiWatt + ") · GPU " + cfg.XI("gpufixw", 0) + " (AI " + GpuAiLocked + ")");
				sb.AppendLine("test boyunca 120 ms+ donma: " + (UiWatch.Count - cntBefore));
				try
				{
					File.WriteAllText(Path.Combine(U.AppDir, "ovtest.txt"), sb.ToString(), Encoding.UTF8);
					return;
				}
				catch
				{
					return;
				}
			}
			KeyValuePair<string, Action> st = steps[idx++];
			Stopwatch stopwatch = Stopwatch.StartNew();
			string err = "";
			try
			{
				st.Value();
			}
			catch (Exception ex)
			{
				err = "  HATA: " + ex.GetType().Name + " " + ex.Message;
			}
			long ms = stopwatch.ElapsedMilliseconds;
			Stopwatch sw2 = Stopwatch.StartNew();
			BeginInvoke((MethodInvoker)(() =>
			{
				sb.AppendLine($"{ms,5} ms  + {sw2.ElapsedMilliseconds,4} ms boyama  {st.Key}{err}");
			}));
		};
		t.Start();
	}

	public void PerfFs(string outFile)
	{
		cfg.AiOn = true;
		StringBuilder sb = new StringBuilder();
		Process me = Process.GetCurrentProcess();
		int step = 0;
		TimeSpan c0 = TimeSpan.Zero;
		int cnt0 = 0;
		int[] pagesToShot = new int[4] { 0, 12, 1, 8 };
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 1000
		};
		UiWatch.Start(this, stacks: true);
		t.Tick += (object param0, EventArgs param1) =>
		{
			step++;
			try
			{
				if (step == 3)
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					ToggleFullscreen();
					sb.AppendLine("tam ekrana gecis: " + stopwatch.ElapsedMilliseconds + " ms  (" + FsPhase + ")");
				}
				else if (step >= 5 && step < 18)
				{
					int num = step - 5;
					Stopwatch stopwatch2 = Stopwatch.StartNew();
					ShowPage(num);
					Update();
					sb.AppendLine("  sayfa " + num + ": " + stopwatch2.ElapsedMilliseconds + " ms");
				}
				else if (step >= 18 && step < 18 + pagesToShot.Length * 2)
				{
					int num2 = (step - 18) / 2;
					if ((step - 18) % 2 != 0)
					{
						using (Bitmap bitmap = ScreenShot(Bounds))
						{
							bitmap.Save(Path.Combine(Path.GetDirectoryName(outFile), "fs_" + pagesToShot[num2] + ".png"));
							return;
						}
					}
					ShowPage(pagesToShot[num2]);
				}
				else if (step == 27)
				{
					ShowPage(12);
					cnt0 = UiWatch.Count;
				}
				else if (step == 30)
				{
					me.Refresh();
					c0 = me.TotalProcessorTime;
				}
				else if (step == 40)
				{
					me.Refresh();
					double totalMilliseconds = (me.TotalProcessorTime - c0).TotalMilliseconds;
					sb.AppendLine("tam ekran AI sayfasi 10 sn: " + totalMilliseconds.ToString("0") + " ms = tek cekirdegin %" + (totalMilliseconds / 100.0).ToString("0.0") + " · takilma " + (UiWatch.Count - cnt0));
					Stopwatch stopwatch3 = Stopwatch.StartNew();
					ToggleFullscreen();
					sb.AppendLine("tam ekrandan cikis: " + stopwatch3.ElapsedMilliseconds + " ms");
				}
				else if (step == 42)
				{
					t.Stop();
					sb.AppendLine("takilma toplam: " + UiWatch.Count + " · en kotu " + UiWatch.Worst + " ms");
					lock (UiWatch.Report)
					{
						sb.Append(UiWatch.Report.ToString());
					}
					File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
					exiting = true;
					Application.Exit();
				}
			}
			catch (Exception ex)
			{
				sb.AppendLine("HATA " + step + ": " + ex.Message);
			}
		};
		t.Start();
	}

	public void FanSelfTest()
	{
		string path = Path.Combine(U.AppDir, "fantest.flag");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
		StringBuilder sb = new StringBuilder();
		string[] mn = new string[5] { "Otomatik", "Maksimum", "Manuel", "Egri", "Sessiz" };
		sb.AppendLine(string.Concat("NEXUS fan testi ", DateTime.Now, " · durdurma ", FanCtl.StopOn ? "acik" : "kapali", " · secili ", mn[Math.Max(0, Math.Min(4, cfg.FanMode))], FanAiActive ? " (AI)" : ""));
		int n = 0;
		U.Bg((object param0) =>
		{
			while (n++ < 40)
			{
				int cpu = -1;
				int gpu = -1;
				try
				{
					HpBios.GetFanRpm(out cpu, out gpu);
				}
				catch
				{
				}
				int num = -1;
				try
				{
					num = EffectiveFanMode();
				}
				catch
				{
				}
				lock (sb)
				{
					sb.AppendLine(string.Format("{0:HH:mm:ss}  CPU {1,4:0}°C  GPU {2,4:0}°C  {3,5:0} W  fan {4,5} / {5,5} rpm  mod {6}  durdu {7}  mesgul {8}  | {9}", DateTime.Now, cpuT, FanCtl.LastGpuTemp, cpuW, cpu, gpu, (num >= 0 && num < 5) ? mn[num] : "?", FanCtl.Stopped ? "EVET" : "hayir", FanCtl.Busy ? "evet" : "hayir", FanCtl.LastMsg));
				}
				Thread.Sleep(3000);
			}
			lock (sb)
			{
				try
				{
					File.WriteAllText(Path.Combine(U.AppDir, "fantest.txt"), sb.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
			}
		});
	}

	public void PerfAegis(string outFile)
	{
		AegisDry = true;
		cfg.AiOn = false;
		TopMost = true;
		string dir = Path.GetDirectoryName(outFile);
		StringBuilder sb = new StringBuilder();
		int step = 0;
		Action<string> shot = (string n) =>
		{
			using Bitmap bitmap = ScreenShot(Bounds);
			bitmap.Save(Path.Combine(dir, n));
		};
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 1000
		};
		UiWatch.Start(this, stacks: true);
		t.Tick += (object param0, EventArgs param1) =>
		{
			step++;
			try
			{
				if (step == 3)
				{
					ShowPage(13);
				}
				else if (step == 6)
				{
					shot("ag_kapali.png");
					AegisSet(on: true);
				}
				else if (step == 8)
				{
					shot("ag_acik.png");
					sb.AppendLine("pil: %" + AgBat.Pct + " · " + AgBat.RateW + " W · saglik %" + AgBat.Health + " · dongu " + AgBat.Cycles + " · " + AgBat.FullWh + "/" + AgBat.DesignWh + " Wh · kalan " + AgBat.MinutesLeft + " dk · uygulama " + AgHogs.Count);
					ShowPage(12);
				}
				else if (step == 10)
				{
					shot("ag_kilit.png");
					sb.AppendLine("sayfa " + curPage + " · kilit gorunur: " + (aiLock != null && aiLock.Visible) + " · aiCore gizli: " + (aiCore != null && !aiCore.Visible) + " · gizlenen kontrol: " + lockHidden.Count);
					SetAi(on: true);
					sb.AppendLine("kilitliyken SetAi(true) -> AI " + cfg.AiOn);
				}
				else if (step == 11)
				{
					AegisSet(on: false);
					System.Windows.Forms.Timer t2 = new System.Windows.Forms.Timer
					{
						Interval = 220
					};
					t2.Tick += (object obj, EventArgs e) =>
					{
						t2.Stop();
						t2.Dispose();
						shot("ag_cikis.png");
					};
					t2.Start();
				}
				else if (step == 13)
				{
					shot("ag_acildi.png");
					sb.AppendLine("kilit kalkti: " + (aiLock == null || !aiLock.Visible) + " · aiCore gorunur: " + (aiCore != null && aiCore.Visible));
					OpenOverlay();
				}
				else if (step == 15)
				{
					using (Bitmap bitmap = ScreenShot(ovForm.Bounds))
					{
						bitmap.Save(Path.Combine(dir, "ag_panel.png"));
					}
					CloseOverlay(anim: false);
				}
				else if (step == 16)
				{
					t.Stop();
					sb.AppendLine("takilma: " + UiWatch.Count + " · en kotu " + UiWatch.Worst + " ms");
					lock (UiWatch.Report)
					{
						sb.Append(UiWatch.Report.ToString());
					}
					File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
					exiting = true;
					Application.Exit();
				}
			}
			catch (Exception ex)
			{
				sb.AppendLine("HATA " + step + ": " + ex);
			}
		};
		t.Start();
	}

	public void AegisSelfTest()
	{
		string path = Path.Combine(U.AppDir, "aegistest.flag");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
		StringBuilder sb = new StringBuilder();
		Func<string> durum = () =>
		{
			string text = (Sys.Refresh(out var cur, out var max) ? (cur + "/" + max + " Hz") : "?");
			string text2 = U.Run("powercfg.exe", "/getactivescheme").Trim();
			int num = 0;
			try
			{
				num = EffW(PowerCtl.Modes[Math.Max(0, curModeV)]);
			}
			catch
			{
			}
			int num2 = 0;
			try
			{
				num2 = Process.GetProcessesByName("wallpaper32").Length + Process.GetProcessesByName("wallpaper64").Length;
			}
			catch
			{
			}
			return "mod " + curMode + " · AI " + cfg.AiOn + " · " + text + " · CPU siniri " + num + " W · wallpaper surec " + num2 + " · " + text2.Substring(Math.Max(0, text2.IndexOf('(')));
		};
		sb.AppendLine("once:  " + durum());
		int step = 0;
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 5000
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			step++;
			try
			{
				if (step == 1)
				{
					AegisSet(on: true);
					sb.AppendLine("AEGIS acildi");
				}
				else if (step == 6)
				{
					sb.AppendLine("acik:  " + durum());
					lock (AgLog)
					{
						foreach (string item in AgLog)
						{
							sb.AppendLine("   log: " + item);
						}
					}
					foreach (AgHog agHog in AgHogs)
					{
						sb.AppendLine("   tuketen: " + agHog.Name + " %" + agHog.Cpu.ToString("0.0") + " " + agHog.State);
					}
					AegisSet(on: false);
					sb.AppendLine("AEGIS kapatildi");
				}
				else if (step == 9)
				{
					sb.AppendLine("sonra: " + durum());
					t.Stop();
					File.WriteAllText(Path.Combine(U.AppDir, "aegistest.txt"), sb.ToString(), Encoding.UTF8);
				}
			}
			catch (Exception ex)
			{
				sb.AppendLine("HATA: " + ex.Message);
			}
		};
		t.Start();
	}

	public void MaxSelfTest()
	{
		string path = Path.Combine(U.AppDir, "maxtest.flag");
		if (!File.Exists(path))
		{
			return;
		}
		int num = 66;
		try
		{
			if (int.TryParse(File.ReadAllText(path).Trim(), out var result) && result >= 15 && result <= 600)
			{
				num = result;
			}
		}
		catch
		{
		}
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
		int prev = curMode;
		bool ai = cfg.AiOn;
		if (ai)
		{
			cfg.AiOn = false;
		}
		SetMode(3, save: false);
		StringBuilder sb = new StringBuilder();
		string outF = Path.Combine(U.AppDir, "maxtest.txt");
		int n = 0;
		int total = (num + 2) / 3;
		int after = 5;
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 3000
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			n++;
			if (!Nvml.Quick(out var temp, out var power, out var clock, out var load))
			{
				temp = (power = (clock = (load = -1.0)));
			}
			sb.AppendLine(string.Format("{0:HH:mm:ss}  {7} · {1:0}°C · CPU {2:0.0} W · SMU sürekli {3:0} / anlık {4:0} W · sıcaklık sınırı {5:0} · en hızlı çekirdek {6:0} MHz · GPU {8:0} MHz {9:0} W {10:0}°C %{11:0} · kilit {12}", DateTime.Now, cpuT, cpuW, cpuLimS, cpuLimF, cpuLimT, CoreFreq.Max(), (n <= total) ? "MAKS" : ("geri(" + PowerCtl.Modes[Math.Max(0, curModeV)].Name + ")"), clock, power, temp, load, gpuClockState));
			if (n == total)
			{
				cfg.AiOn = ai;
				SetMode(prev, save: false);
				sb.AppendLine("--- onceki moda donuldu");
			}
			try
			{
				File.WriteAllText(outF, sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
			if (n >= total + after)
			{
				t.Stop();
				t.Dispose();
			}
		};
		t.Start();
	}

	public void PerfAi(string outFile)
	{
		cfg.AiOn = true;
		ShowPage(12);
		Process me = Process.GetCurrentProcess();
		TimeSpan c0 = TimeSpan.Zero;
		int step = 0;
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 1000
		};
		t.Tick += (object param0, EventArgs param1) =>
		{
			step++;
			me.Refresh();
			if (step == 3)
			{
				c0 = me.TotalProcessorTime;
			}
			if (step == 13)
			{
				t.Stop();
				double totalMilliseconds = (me.TotalProcessorTime - c0).TotalMilliseconds;
				File.WriteAllText(outFile, "AI sayfasi 10 sn: " + totalMilliseconds.ToString("0") + " ms islemci = tek cekirdegin %" + (totalMilliseconds / 100.0).ToString("0.0") + "'i", Encoding.UTF8);
				exiting = true;
				Application.Exit();
			}
		};
		t.Start();
	}

	public void PerfWalk(string outFile)
	{
		UiWatch.Start(this, stacks: true);
		int step = 0;
		int[] order = new int[16]
		{
			0, 12, 8, 1, 2, 7, 3, 4, 9, 10,
			5, 11, 6, 0, 12, 0
		};
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
		{
			Interval = 1400
		};
		Stopwatch total = Stopwatch.StartNew();
		t.Tick += (object param0, EventArgs param1) =>
		{
			try
			{
				if (step < order.Length)
				{
					ShowPageSmooth(order[step]);
					lock (UiWatch.Report)
					{
						UiWatch.Report.AppendLine("--- sayfa " + order[step]);
					}
				}
				else if (step == order.Length)
				{
					lock (UiWatch.Report)
					{
						UiWatch.Report.AppendLine("--- tema");
					}
					PickThemeTile(T.IndexOf("Siber"));
				}
				else if (step == order.Length + 1)
				{
					lock (UiWatch.Report)
					{
						UiWatch.Report.AppendLine("--- tam ekran");
					}
					ToggleFullscreen();
				}
				else if (step == order.Length + 3)
				{
					ShowPageSmooth(12);
				}
				else if (step == order.Length + 5)
				{
					ToggleFullscreen();
				}
				else if (step >= order.Length + 7)
				{
					t.Stop();
					File.WriteAllText(outFile, "sure " + (int)total.Elapsed.TotalSeconds + " sn · 50 ms ustu: " + UiWatch.Over50 + " · 120 ms ustu donma: " + UiWatch.Count + " · en kotu " + UiWatch.Worst + " ms\r\n\r\n" + UiWatch.Report, Encoding.UTF8);
					exiting = true;
					Application.Exit();
				}
			}
			catch (Exception ex)
			{
				lock (UiWatch.Report)
				{
					UiWatch.Report.AppendLine("HATA adim " + step + ": " + ex.Message);
				}
			}
			step++;
		};
		t.Start();
	}

	public void PmDumpSelfTest()
	{
		string path = Path.Combine(U.AppDir, "pmdump.flag");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
		Thread thread = new Thread(() =>
		{
			StringBuilder stringBuilder = new StringBuilder();
			long v = 0L;
			Func<float[]> func = () => RyzenSmu.PmTable(out v);
			float[] array = func();
			bool stop = false;
			ulong x = 1uL;
			Thread thread2 = new Thread(() =>
			{
				SetThreadAffinityMask(GetCurrentThread(), (UIntPtr)4096uL);
				while (!stop)
				{
					for (int i = 0; i < 100000; i++)
					{
						x ^= x << 13;
						x ^= x >> 7;
						x ^= x << 17;
					}
				}
			})
			{
				IsBackground = true,
				Priority = ThreadPriority.Highest
			};
			thread2.Start();
			float[] array2 = new float[704];
			for (int num = 0; num < 40; num++)
			{
				Thread.Sleep(100);
				float[] array3 = func();
				if (array3 != null)
				{
					for (int num2 = 0; num2 < array3.Length; num2++)
					{
						array2[num2] = Math.Max(array2[num2], array3[num2]);
					}
				}
			}
			stop = true;
			thread2.Join();
			stringBuilder.AppendLine("PM tablo sürümü 0x" + v.ToString("X") + " · tek çekirdek (6) yük altında en yüksek değerler");
			for (int num3 = 0; num3 < 704; num3++)
			{
				float num4 = ((array == null) ? 0f : array[num3]);
				float num5 = array2[num3];
				bool flag = num5 > 3f && num5 < 5.6f;
				bool flag2 = num5 > 3000f && num5 < 5600f;
				if (flag || flag2)
				{
					stringBuilder.AppendLine($"[{num3}] boşta {num4:0.000} · yükte en yüksek {num5:0.000}");
				}
			}
			try
			{
				File.WriteAllText(Path.Combine(U.AppDir, "pmdump.txt"), stringBuilder.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private static Bitmap ScreenShot(Rectangle r)
	{
		Bitmap bitmap = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppPArgb);
		try
		{
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.CopyFromScreen(r.Location, Point.Empty, r.Size);
		}
		catch
		{
		}
		return bitmap;
	}

	private static Bitmap MakeBackdrop(int w, int h)
	{
		Bitmap bitmap = new Bitmap(Math.Max(1, w), Math.Max(1, h));
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.Clear(T.Bg);
		T.Def def = T.Themes[T.Theme];
		if (def.Art > 0)
		{
			ThemeArt.Draw(graphics, new RectangleF(0f, 0f, w, h), def, T.Bg);
		}
		float num = (float)h * 0.62f;
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse((float)w / 2f - num, (float)h / 2f - num * 0.8f, num * 2f, num * 1.6f);
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = U.A(T.Red, 34);
			pathGradientBrush.SurroundColors = new Color[1] { U.A(T.Red, 0) };
			graphics.FillPath(pathGradientBrush, graphicsPath);
		}
		Logo.DrawGhost(graphics, ((float)w - num) / 2f, ((float)h - num) / 2f, num, U.A(T.Red, 16), U.A(T.Bg, 30));
		return bitmap;
	}

	private void ToggleFullscreen()
	{
		if (!fsBusy && Visible && WindowState == FormWindowState.Normal && Program.ShotDir == null)
		{
			fsBusy = true;
			if (fsBaseK < 0f)
			{
				fsBaseK = U.K;
			}
			bool flag = !isFs;
			Rectangle rectangle = (flag ? Screen.FromControl(this).Bounds : fsScreen);
			_ = Bounds;
			CloseOverlay(anim: false);
			if (flag)
			{
				fsSavedLoc = Location;
				fsScreen = rectangle;
			}
			Opacity = 0.0;
			float num = (flag ? ((float)rectangle.Height / (720f * fsBaseK)) : 1f);
			U.K = fsBaseK * num;
			T.FontScale = num;
			T.Init();
			Font = T.Body;
			isFs = flag;
			Stopwatch stopwatch = Stopwatch.StartNew();
			if (Program.PerfFile != null)
			{
				BuildLog = new StringBuilder();
			}
			long num2 = 0L;
			long num3 = 0L;
			try
			{
				SuspendLayout();
				RebuildUi();
				num2 = stopwatch.ElapsedMilliseconds;
				ResumeLayout(performLayout: true);
				num3 = stopwatch.ElapsedMilliseconds;
				Refresh();
			}
			catch
			{
				fsBusy = false;
				FadeIn(230);
				return;
			}
			if (BuildLog != null)
			{
				FsPhase = "kurulum " + num2 + " · yerlesim " + (num3 - num2) + " · cizim " + (stopwatch.ElapsedMilliseconds - num3) + " ms |" + BuildLog;
				BuildLog = null;
			}
			fsBusy = false;
			FadeIn(230);
			try
			{
				Activate();
			}
			catch
			{
			}
			if (FsTestLog != null)
			{
				FsTestLog = FsTestLog + (flag ? "GIRIS" : "CIKIS") + " tamam\r\n";
			}
		}
	}

	private void FsLayout()
	{
		if (!isFs)
		{
			BackgroundImage = null;
			ClientSize = new Size(U.S(1100f), U.S(720f));
			if (fsBaseK > 0f && fsSavedLoc != Point.Empty)
			{
				Location = fsSavedLoc;
			}
			return;
		}
		Bounds = fsScreen;
		int num = U.S(220f);
		int num2 = Math.Max(0, (Height - U.S(720f)) / 2);
		int num3 = Math.Max(0, (Width - num - U.S(880f)) / 2);
		foreach (Control control in Controls)
		{
			if (control == sidePanel)
			{
				control.Location = new Point(0, 0);
				control.Height = Height;
			}
			else
			{
				bool flag = pages != null && Array.IndexOf(pages, control as Panel) >= 0;
				control.Location = new Point(num + num3, num2 + (flag ? U.S(44f) : 0));
			}
		}
		if (FsTestLog != null)
		{
			object fsTestLog = FsTestLog;
			FsTestLog = string.Concat(fsTestLog, "FsLayout: pencere ", Width, "x", Height, ", sag bosluk ", num3, ", U.K ", U.K, "\r\n");
		}
		BackColor = T.Bg;
		BackgroundImageLayout = ImageLayout.None;
		BackgroundImage = null;
		Invalidate(invalidateChildren: false);
	}

	public void FsTestRun(string dir)
	{
		FsTestLog = "";
		int step = 0;
		System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
		t.Interval = 1600;
		t.Tick += (object param0, EventArgs param1) =>
		{
			step++;
			try
			{
				if (step == 1)
				{
					ToggleFullscreen();
				}
				else if (step == 2)
				{
					using (Bitmap bitmap = ScreenShot(Screen.FromControl(this).Bounds))
					{
						bitmap.Save(Path.Combine(dir, "fs_on.png"));
					}
					ShowPage(11);
				}
				else if (step == 3)
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					int theme = T.Theme;
					int i = T.IndexOf("Siber");
					Color[] oldP = ThemePal();
					T.Apply(i);
					Recolor(oldP, ThemePal());
					object fsTestLog = FsTestLog;
					FsTestLog = string.Concat(fsTestLog, "tema degisimi (yerinde boya): ", stopwatch.ElapsedMilliseconds, " ms\r\n");
					using (Bitmap bitmap2 = ScreenShot(Screen.FromControl(this).Bounds))
					{
						bitmap2.Save(Path.Combine(dir, "fs_theme.png"));
					}
					oldP = ThemePal();
					T.Apply(theme);
					Recolor(oldP, ThemePal());
				}
				else if (step == 4)
				{
					ToggleFullscreen();
				}
				else
				{
					if (step == 5)
					{
						using (Bitmap bitmap3 = ScreenShot(Bounds))
						{
							bitmap3.Save(Path.Combine(dir, "fs_off.png"));
							return;
						}
					}
					t.Stop();
					File.WriteAllText(Path.Combine(dir, "fs_log.txt"), string.Concat(FsTestLog, "pencere: ", Bounds, "\r\n"));
					exiting = true;
					Application.Exit();
				}
			}
			catch (Exception ex)
			{
				object fsTestLog2 = FsTestLog;
				FsTestLog = string.Concat(fsTestLog2, "HATA adim ", step, ": ", ex, "\r\n");
			}
		};
		Shown += (object param0, EventArgs param1) =>
		{
			t.Start();
		};
	}

	private void FsInit()
	{
		KeyPreview = true;
		KeyDown += (object s, KeyEventArgs e) =>
		{
			if (e.KeyCode == Keys.F11)
			{
				ToggleFullscreen();
				e.Handled = true;
			}
		};
	}

	private static string CpuCapReason()
	{
		HwInfo.Detect();
		if (HwInfo.IsIntel)
		{
			return "Intel işlemcide watt sınırı yok · Windows güç planı kullanılıyor";
		}
		if (HwInfo.IsAmd && HwInfo.SmuSet == 0)
		{
			return "Bu Ryzen ailesinde watt sınırı desteklenmiyor · Windows güç planı kullanılıyor";
		}
		if (RyzenSmu.Err.IndexOf("PawnIO", StringComparison.Ordinal) >= 0)
		{
			return "PawnIO sürücüsü kurulu değil · kurulum dosyasını yeniden çalıştırın";
		}
		return "CPU güç sınırı kullanılamıyor";
	}

	private static string CpuShortNote()
	{
		HwInfo.Detect();
		if (HwInfo.IsIntel)
		{
			return "Intel · ölçülemiyor";
		}
		if (HwInfo.IsAmd && HwInfo.SmuSet == 0)
		{
			return "desteklenmiyor";
		}
		return "PawnIO yok";
	}

	private List<HwRow> HwRows()
	{
		HwInfo.Detect();
		List<HwRow> list = new List<HwRow>();
		bool ready = RyzenSmu.Ready;
		bool flag = Nvml.Init();
		bool available = HpBios.Available;
		list.Add(new HwRow
		{
			Name = "CPU güç sınırı (watt)",
			State = (ready ? ((!HwInfo.SmuVerified) ? 1 : 2) : 0),
			Detail = ((!ready) ? CpuCapReason() : (HwInfo.SmuVerified ? (HwInfo.Aile + " · tam destek") : (HwInfo.Aile + " · deneysel destek")))
		});
		list.Add(new HwRow
		{
			Name = "CPU sıcaklık / güç ölçümü",
			State = (ready ? 2 : ((CpuTempAlt.Read() > 0f) ? 1 : 0)),
			Detail = (ready ? "Ryzen SMU" : ((CpuTempAlt.Read() > 0f) ? ("yalnız sıcaklık (" + (available ? "HP BIOS" : "ACPI") + ")") : "bu sistemde okunamıyor"))
		});
		list.Add(new HwRow
		{
			Name = "Curve Optimizer",
			State = ((ready && HwInfo.SmuVerified) ? 2 : 0),
			Detail = ((ready && HwInfo.SmuVerified) ? "destekleniyor" : "yalnız Ryzen 7040 / 8040 (Phoenix, Hawk Point)")
		});
		list.Add(new HwRow
		{
			Name = "Ekran kartı ölçümü",
			State = (flag ? 2 : ((GpuGeneric.Read() != null) ? 1 : 0)),
			Detail = (flag ? "NVIDIA · sıcaklık, güç, saat, bellek" : ((GpuGeneric.Read() != null) ? "kullanım + bellek (Windows sayaçları)" : "okunamıyor"))
		});
		list.Add(new HwRow
		{
			Name = "GPU overclock",
			State = (NvOc.Init() ? 2 : 0),
			Detail = (NvOc.Init() ? "NVIDIA NVAPI" : "yalnız NVIDIA ekran kartlarında")
		});
		list.Add(new HwRow
		{
			Name = "Fan kontrolü + termal mod",
			State = ((!available || HpModel.NoFan) ? 0 : (HpModel.Tested ? 2 : 1)),
			Detail = ((!available) ? "yalnız HP OMEN / Victus · fanları üretici yönetir" : (HpModel.NoFan ? "OMEN masaüstünde fanlar bu yoldan yönetilmiyor" : (HpModel.Tested ? "HP BIOS" : (FanCtl.LevelBroken ? "HP BIOS · yalnız Otomatik / Maksimum" : (HpModel.Known ? "HP BIOS · model tanındı, deneysel" : "HP BIOS · bu modelde kısmi olabilir")))))
		});
		list.Add(new HwRow
		{
			Name = "GPU güç modu (cTGP / Dynamic Boost)",
			State = ((available && flag) ? 2 : 0),
			Detail = ((available && flag) ? "HP BIOS" : "HP OMEN / Victus + NVIDIA gerekli")
		});
		list.Add(new HwRow
		{
			Name = "Klavye ışığı (RGB)",
			State = (Kbd.Available ? 2 : 0),
			Detail = (Kbd.Available ? "HP BIOS" : "bu klavyede desteklenmiyor")
		});
		bool flag2 = SystemInformation.PowerStatus.BatteryChargeStatus != BatteryChargeStatus.NoSystemBattery && !HwInfo.SimHas("nobat");
		list.Add(new HwRow
		{
			Name = "Pil özellikleri",
			State = (flag2 ? ((!available) ? 1 : 2) : 0),
			Detail = ((!flag2) ? "pil yok (masaüstü)" : (available ? "pil + şarj sınırı (HP)" : "pil modu (şarj sınırı yok)"))
		});
		list.Add(new HwRow
		{
			Name = "Güç planı, AI, oyun modu, ağ, temizlik",
			State = 2,
			Detail = "tüm bilgisayarlarda"
		});
		return list;
	}

	private static string HwSignature()
	{
		HwInfo.Detect();
		return (HwInfo.CpuName + "|" + HwInfo.Maker + "|" + HwInfo.Model + "|" + string.Join("+", HwInfo.Gpus.ToArray())).Replace("\r", "").Replace("\n", "");
	}

	private bool CompatAdapt()
	{
		string text = HwSignature();
		if (cfg.X("hwsig", "") == text)
		{
			return false;
		}
		bool ready = RyzenSmu.Ready;
		bool flag = Nvml.Init();
		bool available = HpBios.Available;
		if (!ready)
		{
			cfg.CpuFixW = 0;
			cfg.XR("cpuco");
		}
		if (!available)
		{
			cfg.FanMode = 0;
		}
		if (!Kbd.Available)
		{
			cfg.KbOn = false;
		}
		if (!NvOc.Init())
		{
			cfg.OcPersist = false;
			cfg.GameOc = false;
			cfg.OcCore = 0;
			cfg.OcMem = 0;
		}
		if (!flag)
		{
			cfg.XR("gpufixw");
		}
		cfg.XS("hwsig", text);
		cfg.Save();
		return true;
	}

	private void ShowCompat(bool firstTime)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (firstTime)
		{
			stringBuilder.AppendLine(I18n.L("NEXUS bu bilgisayara uyarlandı.")).AppendLine();
		}
		stringBuilder.AppendLine(HwInfo.Summary().Replace("İşlemci:", I18n.L("İşlemci:")).Replace("Bilgisayar:", I18n.L("Bilgisayar:"))
			.Replace("Ekran kartı:", I18n.L("Ekran kartı:")));
		stringBuilder.AppendLine();
		foreach (HwRow item in HwRows())
		{
			string text;
			if (item.State == 2)
			{
				text = "●  ";
			}
			else
			{
				text = ((item.State == 1) ? "◐  " : "○  ");
			}
			stringBuilder.AppendLine(text + I18n.L(item.Name) + "  —  " + I18n.L(item.Detail));
		}
		stringBuilder.AppendLine();
		stringBuilder.Append(I18n.L("● tam   ◐ kısmi / yedek yol   ○ bu cihazda yok (kilitli, sistemi etkilemez)"));
		GhostBoxForm.NextWidth = 640;
		GhostBox.Show(this, "\u200b" + stringBuilder.ToString(), "Donanım uyumluluğu", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	public static string CompatText(MainForm f)
	{
		StringBuilder stringBuilder = new StringBuilder(HwInfo.Summary() + "\r\nSMU set=" + HwInfo.SmuSet + " dogrulandi=" + HwInfo.SmuVerified + " · RyzenSmu=" + RyzenSmu.Ready + " " + RyzenSmu.Err + "\r\n\r\n");
		foreach (HwRow item in f.HwRows())
		{
			string text;
			if (item.State == 2)
			{
				text = "[TAM]   ";
			}
			else
			{
				text = ((item.State == 1) ? "[KISMI] " : "[YOK]   ");
			}
			stringBuilder.AppendLine(text + item.Name + " — " + item.Detail);
		}
		return stringBuilder.ToString();
	}
}
