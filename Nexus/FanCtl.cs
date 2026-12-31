using System;

namespace Nexus;

internal static class FanCtl
{
	public const int Auto = 0;

	public const int Max = 1;

	public const int Manual = 2;

	public const int Curve = 3;

	public const int Quiet = 4;

	public const int QUIET_T = 55;

	public const int QUIET_RPM = 2500;

	public const int QUIET_STOP = 48;

	public const int QUIET_START = 52;

	public const int STOP_T = 38;

	public const int START_T = 42;

	public const int GPU_STOP_T = 50;

	public const int GPU_START_T = 58;

	private static bool quietOff;

	private static DateTime quietCool = DateTime.MinValue;

	private static double smT = -1.0;

	private static DateTime smAt = DateTime.MinValue;

	private static DateTime lastLvlChange = DateTime.MinValue;

	private static readonly object lk = new object();

	// Kapanışta fanlar BIOS'a bırakıldıktan sonra hiçbir iş parçacığı fana yazamaz (lk ile korunur).
	private static bool released;

	private static int sentMode = -1;

	private static int sentC = -1;

	private static int sentG = -1;

	private static DateTime lastSend = DateTime.MinValue;

	private static bool lastMaxAc = true;

	public static string LastMsg = "";

	public static volatile bool StopOn = true;

	public static volatile bool Busy;

	public static volatile float LastGpuTemp = -1f;

	public static DateTime LastTempAt = DateTime.MinValue;

	private static bool coolStop;

	private static bool stopSent;

	private static DateTime coolSince = DateTime.MinValue;

	private static DateTime runSince = DateTime.MinValue;

	private static readonly int[] defT = new int[5] { 45, 55, 65, 75, 85 };

	private static readonly int[] defP = new int[5] { 20, 40, 70, 90, 100 };

	private static bool floorOn;

	// BIOS fan kademesi komutunu (0x2E) üst üste reddettiyse: yalnızca Otomatik ve Maksimum kullanılabilir.
	public static volatile bool LevelBroken;

	private static int levelFails;

	private static DateTime levelRetryAt = DateTime.MinValue;

	// Fan testi sürerken döngü fana yazmaz.
	public static volatile bool TestHold;

	private static int floorC = -1;

	private static int floorG = -1;

	public static volatile float LastTemp = -1f;

	public static volatile bool autoRepair;

	public static bool Stopped => stopSent;

	private static double Smooth(double t)
	{
		if (t <= 0.0)
		{
			if (!((DateTime.Now - smAt).TotalSeconds > 10.0))
			{
				return smT;
			}
			return -1.0;
		}
		if (smT <= 0.0 || (DateTime.Now - smAt).TotalSeconds > 10.0)
		{
			smT = t;
			smAt = DateTime.Now;
			return smT;
		}
		smAt = DateTime.Now;
		smT = ((t > smT) ? (smT * 0.6 + t * 0.4) : (smT * 0.9 + t * 0.1));
		return smT;
	}

	private static int QuietLvl(double t, int max, int min)
	{
		int num = Math.Max(min, Math.Min(max, HpModel.Percent ? 45 : 25));
		if (t < 0.0 || t < 52.0)
		{
			return min;
		}
		if (t < 55.0)
		{
			return min + (int)Math.Round((double)(num - min) * (t - 52.0) / 3.0);
		}
		return Math.Max(num, Math.Max(min, (int)Math.Round(CurvePct(defT, defP, t) / 100.0 * max)));
	}

	public static int Lvl(int pct, bool gpu)
	{
		int min = gpu ? HpBios.MinGpu : HpBios.MinCpu;
		if (pct <= 0)
		{
			// Elle 0: ölçülmemiş modelde fan durup geri gelmeyebiliyor, en düşük hız verilir.
			return HpModel.ZeroOk ? 0 : min;
		}
		return Math.Max(min, (int)Math.Round(Math.Min(100, pct) / 100.0 * (gpu ? HpBios.MaxGpu : HpBios.MaxCpu)));
	}

	// NEXUS bu oturumda fana hiç yazmadıysa çıkışta da yazmaz.
	private static bool wrote;

	private static int Level(int c, int g)
	{
		int rc = HpBios.FanLevel((byte)c, (byte)g);
		if (rc == 0)
		{
			levelFails = 0;
			LevelBroken = false;
		}
		else if (++levelFails >= 5)
		{
			LevelBroken = true;
			levelRetryAt = DateTime.Now.AddMinutes(HpModel.Tested ? 1.0 : 5.0);
		}
		return rc;
	}

	// Kademe komutunu tanımayan model: fanı BIOS yönetir, çok ısınınca ya da Maksimum'da tam hız verilir.
	private static void BiosOnly(int mode)
	{
		bool max = HotGuard() || mode == 1;
		int key = max ? 101 : 100;
		if (sentMode != key || (max && (DateTime.Now - lastSend).TotalSeconds >= 60.0))
		{
			HpBios.Trigger();
			int rc = HpBios.FanMax(max);
			sentMode = key;
			lastSend = (rc == 0) ? DateTime.Now : DateTime.MinValue;
			stopSent = false;
			floorOn = false;
			LastMsg = max ? "Fanlar MAKSİMUM" : "Bu modelde fan hızı BIOS'ta: yalnız Otomatik ve Maksimum";
		}
		if (DateTime.Now >= levelRetryAt)
		{
			// Geçici bir ret olabilir: arada bir yeniden dene.
			LevelBroken = false;
			levelFails = 4;
			sentMode = -1;
		}
	}

	public static int CurvePct(int[] ts, int[] ps, double t)
	{
		if (t < 0.0)
		{
			return ps[ps.Length / 2];
		}
		if (t <= (double)ts[0])
		{
			return ps[0];
		}
		for (int i = 1; i < ts.Length; i++)
		{
			if (t <= (double)ts[i])
			{
				double num = (t - (double)ts[i - 1]) / (double)Math.Max(1, ts[i] - ts[i - 1]);
				return (int)Math.Round((double)ps[i - 1] + num * (double)(ps[i] - ps[i - 1]));
			}
		}
		return ps[ps.Length - 1];
	}

	public static void Reset()
	{
		lock (lk)
		{
			sentMode = -1;
			stopSent = false;
		}
	}

	public static void Resend()
	{
		lock (lk)
		{
			lastSend = DateTime.MinValue;
		}
	}

	private static bool WantStop(double cpu)
	{
		DateTime now = DateTime.Now;
		if ((now - LastTempAt).TotalSeconds > 10.0)
		{
			cpu = -1.0;
		}
		if (!StopOn || Busy || cpu <= 0.0)
		{
			if (coolStop)
			{
				runSince = now;
			}
			coolStop = false;
			coolSince = DateTime.MinValue;
			return false;
		}
		float lastGpuTemp = LastGpuTemp;
		if (coolStop)
		{
			if (cpu >= 42.0 || lastGpuTemp >= 58f)
			{
				coolStop = false;
				runSince = now;
				coolSince = DateTime.MinValue;
			}
		}
		else if (cpu <= 38.0 && (lastGpuTemp <= 0f || lastGpuTemp <= 50f))
		{
			if (coolSince == DateTime.MinValue)
			{
				coolSince = now;
			}
			if ((now - coolSince).TotalSeconds >= 15.0 && (now - runSince).TotalSeconds >= 30.0)
			{
				coolStop = true;
			}
		}
		else
		{
			coolSince = DateTime.MinValue;
		}
		return coolStop;
	}

	private static void SendStop(double cpu)
	{
		// En düşük hız yazıldıysa BIOS'un 120 sn'lik süresi dolmadan yenile.
		if (!stopSent || (!HpModel.ZeroOk && (DateTime.Now - lastSend).TotalSeconds >= 60.0))
		{
			HpBios.FanMax(on: false);
			if (HpModel.ZeroOk)
			{
				Level(0, 0);
			}
			else
			{
				Level(HpBios.MinCpu, HpBios.MinGpu);
			}
			stopSent = true;
			lastSend = DateTime.Now;
			LastMsg = "Serin (" + cpu.ToString("0") + "°C): fanlar durdu ya da en düşük hızda · " + 42 + "°C'de NEXUS kontrolü geri alır";
		}
	}

	private static bool hotOn;

	private static DateTime noTempSince = DateTime.MinValue;

	// Elle seçilen hız ya da eğri ne olursa olsun: CPU 92 / GPU 85°C'de fanlar tam hıza çıkar, 82 / 76°C altına inince bırakır.
	private static bool HotGuard()
	{
		float cpu = ((DateTime.Now - LastTempAt).TotalSeconds <= 15.0) ? LastTemp : -1f;
		float gpu = LastGpuTemp;
		if (cpu >= 92f || gpu >= 85f)
		{
			hotOn = true;
		}
		else if ((cpu > 0f || gpu > 0f) && cpu < 82f && gpu < 76f)
		{
			hotOn = false;
		}
		return hotOn;
	}

	public static void Tick(int mode, int cpuPct, int gpuPct, int[] ts, int[] ps, double temp)
	{
		if (!HpBios.Available || HpModel.NoFan)
		{
			return;
		}
		lock (lk)
		{
			if (released || TestHold)
			{
				return;
			}
			wrote = true;
			if (LevelBroken)
			{
				BiosOnly(mode);
				return;
			}
			bool flag = (DateTime.Now - lastSend).TotalSeconds >= 60.0;
			switch (mode)
			{
			case 0:
				if (sentMode != 0)
				{
					HpBios.FanMax(on: false);
					sentMode = 0;
					sentC = (sentG = -1);
					floorC = (floorG = -1);
					stopSent = false;
					if (WantStop(LastTemp))
					{
						floorOn = false;
						SendStop(LastTemp);
					}
					else
					{
						floorOn = true;
						SendFloor(LastTemp, force: true);
					}
				}
				return;
			case 1:
			{
				bool flag2 = U.OnAc();
				if (sentMode != 1 || flag || flag2 != lastMaxAc)
				{
					HpBios.Trigger();
					int rcMax;
					if (flag2)
					{
						rcMax = HpBios.FanMax(on: true);
					}
					else
					{
						HpBios.FanMax(on: false);
						rcMax = Level(HpBios.MaxCpu, HpBios.MaxGpu);
					}
					sentMode = 1;
					// BIOS reddettiyse 60 sn beklemeden bir sonraki turda yeniden dene.
					lastSend = (rcMax == 0) ? DateTime.Now : DateTime.MinValue;
					lastMaxAc = flag2;
					stopSent = false;
					coolStop = false;
					coolSince = DateTime.MinValue;
					runSince = DateTime.Now;
					LastMsg = "Fanlar MAKSİMUM" + (flag2 ? "" : " (pilde: manuel tam hız)");
				}
				return;
			}
			}
			if (mode != 2 && WantStop(LastTemp))
			{
				SendStop(LastTemp);
				sentMode = mode;
				sentC = (sentG = 0);
				return;
			}
			if (mode == 2)
			{
				coolStop = false;
				coolSince = DateTime.MinValue;
			}
			bool flag3 = mode == 4 && !Busy && StopOn;
			if (flag3)
			{
				double num = Smooth((temp > 0.0) ? temp : ((double)LastTemp));
				DateTime now = DateTime.Now;
				if (quietOff)
				{
					if (num >= 52.0)
					{
						quietOff = false;
						quietCool = DateTime.MinValue;
					}
				}
				else if (num > 0.0 && num <= 48.0)
				{
					if (quietCool == DateTime.MinValue)
					{
						quietCool = now;
					}
					if ((now - quietCool).TotalSeconds >= 15.0)
					{
						quietOff = true;
					}
				}
				else
				{
					quietCool = DateTime.MinValue;
				}
				if (quietOff)
				{
					SendStop(num);
					sentMode = mode;
					sentC = (sentG = 0);
					LastMsg = "Sessiz · " + num.ToString("0") + "°C: fanlar durdu ya da en düşük hızda · " + 52 + "°C'de NEXUS kontrolü geri alır";
					return;
				}
			}
			else
			{
				quietOff = false;
			}
			if (stopSent)
			{
				stopSent = false;
				sentC = (sentG = -1);
			}
			int num2;
			int num3;
			bool hot = HotGuard();
			if (mode == 2)
			{
				num2 = Lvl(cpuPct, gpu: false);
				num3 = Lvl(gpuPct, gpu: true);
			}
			else
			{
				double t = (flag3 ? smT : Smooth(temp));
				if (mode == 4)
				{
					num2 = QuietLvl(t, HpBios.MaxCpu, HpBios.MinCpu);
					num3 = QuietLvl(t, HpBios.MaxGpu, HpBios.MinGpu);
				}
				else
				{
					int pct = CurvePct(ts, ps, t);
					num2 = Lvl(pct, gpu: false);
					num3 = Lvl(pct, gpu: true);
				}
				if (!hot && ((sentMode == mode && !flag && num2 >= sentC && num3 >= sentG && num2 - sentC < 2 && num3 - sentG < 2 && (num2 > sentC || num3 > sentG)) || (sentMode == mode && num2 <= sentC && num3 <= sentG && (num2 < sentC || num3 < sentG) && (DateTime.Now - lastLvlChange).TotalSeconds < 20.0)))
				{
					return;
				}
			}
			if (hot)
			{
				num2 = HpBios.MaxCpu;
				num3 = HpBios.MaxGpu;
			}
			if (sentMode != mode || num2 != sentC || num3 != sentG || flag)
			{
				if (sentMode != mode)
				{
					HpBios.FanMax(on: false);
				}
				HpBios.Trigger();
				int rcLvl = Level(num2, num3);
				if (num2 != sentC || num3 != sentG)
				{
					lastLvlChange = DateTime.Now;
				}
				sentMode = mode;
				sentC = num2;
				sentG = num3;
				lastSend = (rcLvl == 0) ? DateTime.Now : DateTime.MinValue;
				LastMsg = (hot ? "Isı koruması: tam hız · " : "") + ((mode == 4) ? "Sessiz · " : "") + "Hedef: CPU " + HpBios.LevelText(num2) + " / GPU " + HpBios.LevelText(num3);
			}
		}
	}

	private static void SendFloor(double temp, bool force)
	{
		// Anlık sıcaklık sıçramalarında fan inip çıkmasın: yumuşatılır, düşüş 20 sn bekler.
		FloorLevel((temp > 0.0) ? Smooth(temp) : temp, out var c, out var g);
		if (HotGuard())
		{
			c = HpBios.MaxCpu;
			g = HpBios.MaxGpu;
		}
		DateTime now = DateTime.Now;
		if (!force && (now - lastSend).TotalSeconds < 60.0)
		{
			if (c == floorC && g == floorG)
			{
				return;
			}
			bool up = c > floorC || g > floorG;
			if (up ? (c - floorC < 2 && g - floorG < 2) : ((now - lastLvlChange).TotalSeconds < 20.0))
			{
				return;
			}
		}
		HpBios.Trigger();
		int rc = Level(c, g);
		if (c != floorC || g != floorG)
		{
			lastLvlChange = now;
		}
		floorC = c;
		floorG = g;
		// BIOS reddettiyse 60 sn beklemeden bir sonraki turda yeniden dene.
		lastSend = (rc == 0) ? now : DateTime.MinValue;
		LastMsg = "Otomatik · CPU " + HpBios.LevelText(c) + " / GPU " + HpBios.LevelText(g);
	}

	// 55°C altında en düşük hız, üstünde varsayılan eğri. Sıcaklık okunamıyorsa (< 0) orta bir hız.
	private static void FloorLevel(double temp, out int c, out int g)
	{
		if (temp > 0.0 && temp < 55.0)
		{
			c = HpBios.MinCpu;
			g = HpBios.MinGpu;
			return;
		}
		// Açılışta ilk ölçüm gelene kadar sessiz; 15 sn'den uzun süredir ölçüm yoksa güvenli bir hız.
		bool blind = noTempSince != DateTime.MinValue && (DateTime.Now - noTempSince).TotalSeconds > 15.0;
		int pct = CurvePct(defT, defP, (temp > 0.0) ? temp : (blind ? 60.0 : 50.0));
		c = Lvl(pct, gpu: false);
		g = Lvl(pct, gpu: true);
	}

	// Otomatik: eskiden 65°C üstünde FanLevel(0, 0) ile "BIOS'a bırakılıyordu"; 0 aslında "dur" demek olduğundan
	// fanlar tam ısınırken ~15 sn duruyordu. Artık her sıcaklıkta hızı NEXUS yazar, takılırsa BIOS 120 sn'de devralır.
	public static void AutoTick(int rpmC, int rpmG, double temp)
	{
		if (!HpBios.Available || HpModel.NoFan)
		{
			return;
		}
		lock (lk)
		{
			if (released || TestHold)
			{
				return;
			}
			wrote = true;
			if (LevelBroken)
			{
				BiosOnly(0);
				return;
			}
			if (sentMode != 0)
			{
				autoRepair = true;
				return;
			}
			if (temp > 0.0 && WantStop(temp))
			{
				SendStop(temp);
				floorOn = false;
				return;
			}
			bool stalled = rpmC >= 0 && rpmC < 500 && rpmG < 500 && (DateTime.Now - lastSend).TotalSeconds > 8.0;
			bool force = !floorOn || stopSent || stalled;
			stopSent = false;
			floorOn = true;
			if (temp > 0.0)
			{
				noTempSince = DateTime.MinValue;
			}
			else if (noTempSince == DateTime.MinValue)
			{
				noTempSince = DateTime.Now;
			}
			SendFloor(temp, force);
		}
	}

	public static void HandBack()
	{
		if (!HpBios.Available || HpModel.NoFan || !wrote)
		{
			return;
		}
		lock (lk)
		{
			released = true;
			// Bu modelde FanLevel(0, 0) "BIOS'a bırak" değil "dur" demek: fanlar 0 rpm'de kalıyor, yük altında CPU 91°C'ye çıktı.
			// BIOS son yazılan hızı 120 sn tutup sonra kendi otomatiğine geçiyor (22.12.2026'da ölçüldü).
			// Bu yüzden arada fanları döndürecek güvenli bir hız bırakılır. BIOS kabul etmezse yeniden denenir.
			byte c = (byte)Math.Min(35, HpBios.MaxCpu);
			byte g = (byte)Math.Min(37, HpBios.MaxGpu);
			for (int i = 0; i < 3; i++)
			{
				int num = HpBios.FanMax(on: false);
				// Yüzde kademeli modelde yazılan kademe elle denetim sayılır; orada tam hızı bırakmak yeterli.
				int num2 = (HpModel.Percent || LevelBroken) ? 0 : HpBios.FanLevel(c, g);
				if (num == 0 && num2 == 0)
				{
					break;
				}
			}
			sentMode = 0;
			floorOn = false;
			stopSent = false;
		}
	}

	// Windows kapanışı başka bir program yüzünden iptal olduysa fan denetimi geri alınır.
	public static void TakeBack()
	{
		lock (lk)
		{
			if (released)
			{
				released = false;
				sentMode = -1;
			}
		}
	}
}
