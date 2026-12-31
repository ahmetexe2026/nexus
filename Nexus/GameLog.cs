using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace Nexus;

internal static class GameLog
{
	private static readonly object lk = new object();

	private static StreamWriter w;

	private static PerformanceCounter total;

	private static PerformanceCounter perf;

	private static PerformanceCounter[] cores;

	private static volatile bool ready;

	private static DateTime start;

	private static int n;

	private static double sGpu;

	private static double sCore;

	private static double sCpu;

	private static double sTemp;

	private static double sCw;

	private static int nT;

	private static int hot;

	private static string game;

	private static string gameMode = "";

	// Oturum boyunca her modda geçen örnek sayısı: AI modu oyun açıldıktan sonra değiştiriyor, karnede en uzun kullanılan yazar.
	private static readonly Dictionary<string, int> modes = new Dictionary<string, int>();

	private static long sFps;

	private static int nFps;

	private static int fpsLow;

	private static int gpuMax;

	private static int cpuMax;

	public static string Path => System.IO.Path.Combine(U.AppDir, "oyun_kaydi.csv");

	public static void Prepare()
	{
		if (ready)
		{
			return;
		}
		U.Bg((object param0) =>
		{
			try
			{
				total = new PerformanceCounter("Processor Information", "% Processor Utility", "_Total");
				total.NextValue();
				perf = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
				perf.NextValue();
				List<PerformanceCounter> list = new List<PerformanceCounter>();
				string[] instanceNames = new PerformanceCounterCategory("Processor Information").GetInstanceNames();
				foreach (string text in instanceNames)
				{
					if (!text.Contains("_Total"))
					{
						PerformanceCounter performanceCounter = new PerformanceCounter("Processor Information", "% Processor Utility", text);
						performanceCounter.NextValue();
						list.Add(performanceCounter);
					}
				}
				cores = list.ToArray();
				ready = true;
			}
			catch
			{
			}
		});
	}

	public static void Start(string name, string mode)
	{
		lock (lk)
		{
			Stop();
			try
			{
				Directory.CreateDirectory(U.AppDir);
				w = new StreamWriter(Path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				w.WriteLine("oyun;" + name + ";mod;" + mode + ";baslangic;" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				w.WriteLine("sn;cpu_%;en_yogun_cekirdek_%;cpu_ghz;gpu_%;gpu_mhz;gpu_bellek_mhz;gpu_w;gpu_limit_w;gpu_c;cpu_w;cpu_c");
				start = DateTime.Now;
				n = 0;
				sGpu = (sCore = (sCpu = (sTemp = (sCw = 0.0))));
				nT = (hot = 0);
				game = name;
				gameMode = mode;
				modes.Clear();
				sFps = 0L;
				nFps = (gpuMax = (cpuMax = 0));
				fpsLow = int.MaxValue;
			}
			catch
			{
				w = null;
			}
		}
	}

	// 2 saniyede bir çağrılır. ETW ölçümü sürekli açık kalmasın diye her 2 dakikada yalnızca yaklaşık 10 saniye sorulur
	// (sorulmayınca 20 sn sonra kendisi kapanır).
	public static void SampleFps()
	{
		double t;
		string name;
		lock (lk)
		{
			if (w == null)
			{
				return;
			}
			t = (DateTime.Now - start).TotalSeconds;
			name = game;
		}
		double phase = t % 120.0;
		if (t < 60.0 || phase < 60.0 || phase > 72.0)
		{
			return;
		}
		FpsEtw.Start();
		if (phase < 64.0)
		{
			return;
		}
		int best = -1;
		try
		{
			foreach (Process p in Process.GetProcessesByName(McJava.ProcOf(name)))
			{
				using (p)
				{
					best = Math.Max(best, FpsEtw.ForPid(p.Id));
				}
			}
		}
		catch
		{
		}
		// Simge durumunda / yükleme ekranında birkaç kare çizilir; oyun FPS'i sayılmaz.
		if (best < 10)
		{
			return;
		}
		lock (lk)
		{
			sFps += best;
			nFps++;
			fpsLow = Math.Min(fpsLow, best);
		}
	}

	public static void Sample(double baseMhz, string mode, double cpuTemp)
	{
		lock (lk)
		{
			if (w == null || !ready)
			{
				return;
			}
			try
			{
				double num = Math.Min(100f, total.NextValue());
				double num2 = baseMhz * (double)perf.NextValue() / 100.0;
				double num3 = 0.0;
				PerformanceCounter[] array = cores;
				foreach (PerformanceCounter performanceCounter in array)
				{
					num3 = Math.Max(num3, Math.Min(100f, performanceCounter.NextValue()));
				}
				GpuSample gpuSample = Nvml.Read() ?? new GpuSample();
				double num4 = Nvml.PowerLimit();
				double num5 = -1.0;
				double num6 = -1.0;
				float[] array2 = (RyzenSmu.Ready ? RyzenSmu.PmTable(out var _) : null);
				if (array2 != null)
				{
					num5 = array2[3];
					num6 = array2[17];
				}
				else if (cpuTemp > 0.0)
				{
					// SMU okunamayan (Intel) işlemcide izleme döngüsünün ölçtüğü sıcaklık.
					num6 = cpuTemp;
				}
				modes.TryGetValue(mode, out var seen);
				modes[mode] = seen + 1;
				w.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0:0};{1:0};{2:0};{3:0.00};{4:0};{5:0};{6:0};{7:0.0};{8:0};{9:0};{10:0.0};{11:0}", (DateTime.Now - start).TotalSeconds, num, num3, num2 / 1000.0, gpuSample.Load, gpuSample.Clock, gpuSample.MemClock, gpuSample.Power, num4, gpuSample.Temp, num5, num6));
				w.Flush();
				if (!((DateTime.Now - start).TotalSeconds > 20.0))
				{
					return;
				}
				n++;
				gpuMax = Math.Max(gpuMax, (int)gpuSample.Temp);
				cpuMax = Math.Max(cpuMax, (int)num6);
				sGpu += Math.Max(0.0, gpuSample.Load);
				sCore += num3;
				sCpu += num;
				if (num6 > 0.0)
				{
					nT++;
					sTemp += num6;
					sCw += Math.Max(0.0, num5);
					if (num6 >= 95.0)
					{
						hot++;
					}
				}
			}
			catch
			{
			}
		}
	}

	public static string Stop()
	{
		lock (lk)
		{
			if (w == null)
			{
				return null;
			}
			string text = null;
			foreach (KeyValuePair<string, int> item in modes)
			{
				if (!modes.TryGetValue(gameMode, out var most) || item.Value > most)
				{
					gameMode = item.Key;
				}
			}
			if (n >= 5)
			{
				double num = sGpu / (double)n;
				double num2 = sCore / (double)n;
				double num3 = sCpu / (double)n;
				string text2;
				if (num >= 90.0)
				{
					text2 = "GPU darboğazı (GPU tam yükte: daha fazla FPS için GPU OC / ayarları düşür)";
				}
				else
				{
					text2 = ((num2 >= 85.0) ? "CPU darboğazı (tek çekirdek dolu: GPU OC FPS'i artırmaz, CPU gücü / oyun ayarları önemli)" : "Darboğaz yok gibi (FPS sınırı, V-Sync veya oyun motoru sınırı olabilir)");
				}
				double min = (DateTime.Now - start).TotalMinutes;
				if (min >= 2.0)
				{
					GameHistory.Add(new GameSession
					{
						Start = start,
						Game = game,
						Mode = gameMode,
						Minutes = (int)Math.Round(min),
						Fps = (nFps > 0) ? (int)Math.Round((double)sFps / nFps) : (-1),
						FpsLow = (nFps > 0) ? fpsLow : (-1),
						Gpu = (int)Math.Round(num),
						Core = (int)Math.Round(num2),
						GpuMax = gpuMax,
						CpuAvg = (nT > 0) ? (int)Math.Round(sTemp / nT) : 0,
						CpuMax = cpuMax,
						Oc = NvOc.Last
					});
				}
				text = $"{game}: ort. GPU %{num:0}, en yoğun çekirdek %{num2:0}, CPU %{num3:0} → {text2}";
				if (nT > 0)
				{
					text += " | CPU ort. " + ((sCw > 0.0) ? $"{sCw / (double)nT:0} W, " : "") + $"{sTemp / (double)nT:0}°C";
					if (hot * 100 / nT >= 20)
					{
						object obj = text;
						text = string.Concat(obj, " — ISIDAN KISILIYOR (sürenin %", hot * 100 / nT, "'inde ≥95°C): soğutma / termal macun");
					}
				}
				try
				{
					w.WriteLine("ozet;" + text);
				}
				catch
				{
				}
			}
			try
			{
				w.Dispose();
			}
			catch
			{
			}
			w = null;
			if (text != null)
			{
				try
				{
					File.WriteAllText(System.IO.Path.Combine(U.AppDir, "son_analiz.txt"), text, Encoding.UTF8);
				}
				catch
				{
				}
			}
			return text;
		}
	}
}
