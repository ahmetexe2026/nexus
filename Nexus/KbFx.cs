using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;

namespace Nexus;

internal static class KbFx
{
	public const int Static = 0;

	public const int Breath = 1;

	public const int Cycle = 2;

	public const int Blend = 3;

	public const int Off = 4;

	public const int Heart = 5;

	public const int Strobe = 6;

	public const int Fire = 7;

	public const int Police = 8;

	public const int Ocean = 9;

	public const int Candle = 10;

	public const int Thermal = 11;

	public const int GpuTemp = 12;

	public const int Aurora = 13;

	public const int Sunset = 14;

	public const int Neon = 15;

	public const int Storm = 16;

	public const int Matrix = 17;

	public const int Lava = 18;

	public const int CpuLoad = 19;

	public const int RandomFx = 20;

	public const int Music = 21;

	public const int Ambient = 22;

	public const int Plasma = 23;

	public const int RainbowBreath = 24;

	public const int Sparkle = 25;

	public const int Last = 25;

	private static double musicLvl;

	private static double musicHue;

	private static double sparkle;

	private static Color ambient = Color.Black;

	private static double storm = 0.0;

	private static double matrix = 0.5;

	private static double lastLoad = 0.0;

	private static long kIdle;

	private static long kKer;

	private static long kUsr;

	private static DateTime lastLoadRead = DateTime.MinValue;

	private static Color rndFrom = Color.Red;

	private static Color rndTo = Color.Blue;

	private static int rndStep = -1;

	private static readonly Random rnd = new Random();

	private static double flick = 0.5;

	private static double candle = 0.8;

	private static double lastTemp = -1.0;

	private static double lastGpuTemp = -1.0;

	private static DateTime lastTempRead = DateTime.MinValue;

	public static volatile int Effect = 0;

	public static volatile int Speed = 50;

	public static volatile int Bright = 100;

	public static volatile bool Enabled;

	public static volatile bool Paused;

	// Oyun açıkken BIOS (WMI) çağrı sıklığını düşür: fan/mod komutlarıyla aynı kilidi paylaşıyor.
	public static volatile bool GameThrottle;

	public static Color[] Base = new Color[4]
	{
		Color.FromArgb(255, 0, 85),
		Color.FromArgb(0, 180, 255),
		Color.FromArgb(255, 0, 85),
		Color.FromArgb(255, 0, 85)
	};

	public static Color[] Current = new Color[4];

	private static Color sent = Color.Empty;

	private static bool lightOn = true;

	private static Thread th;

	private static void ReadLoad()
	{
		if ((DateTime.Now - lastLoadRead).TotalMilliseconds < 400.0)
		{
			return;
		}
		lastLoadRead = DateTime.Now;
		if (Native.GetSystemTimes(out var idle, out var kernel, out var user))
		{
			long num = idle - kIdle;
			long num2 = kernel - kKer + (user - kUsr);
			if (kKer != 0 && num2 > 0)
			{
				lastLoad = lastLoad * 0.5 + 0.5 * Math.Max(0.0, Math.Min(100.0, 100.0 * (double)(num2 - num) / (double)num2));
			}
			kIdle = idle;
			kKer = kernel;
			kUsr = user;
		}
	}

	private static double Pulse(double x, double c, double w)
	{
		double num = x - c;
		return Math.Exp((0.0 - num * num) / w);
	}

	private static void ReadTemps()
	{
		if (!((DateTime.Now - lastTempRead).TotalSeconds < 2.0))
		{
			lastTempRead = DateTime.Now;
			float[] array = (RyzenSmu.Ready ? RyzenSmu.PmTable(out var _) : null);
			lastTemp = ((array != null) ? array[17] : ((float)HpBios.Temp()));
			lastGpuTemp = Nvml.Temp();
		}
	}

	public static void Start()
	{
		if (th == null)
		{
			th = new Thread(Loop);
			th.IsBackground = true;
			th.Priority = ThreadPriority.BelowNormal;
			th.Start();
		}
	}

	public static void Kick()
	{
		sent = Color.Empty;
	}

	private static Color Scale(Color c, double k)
	{
		k = Math.Max(0.0, Math.Min(1.0, k));
		return Color.FromArgb((int)((double)(int)c.R * k), (int)((double)(int)c.G * k), (int)((double)(int)c.B * k));
	}

	private static Color Lerp(Color a, Color b, double f)
	{
		return Color.FromArgb((int)((double)(int)a.R + (double)(b.R - a.R) * f), (int)((double)(int)a.G + (double)(b.G - a.G) * f), (int)((double)(int)a.B + (double)(b.B - a.B) * f));
	}

	public static Color Hsv(double h, double s, double v)
	{
		h = (h % 360.0 + 360.0) % 360.0;
		double num = v * s;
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
		return Color.FromArgb((int)((num4 + num3) * 255.0), (int)((num5 + num3) * 255.0), (int)((num6 + num3) * 255.0));
	}

	public static Color Frame(int fx, double t, out int sleep)
	{
		sleep = 70;
		double num = (double)Bright / 100.0;
		double num2 = 0.15 + (double)Speed / 100.0 * 1.6;
		if (!Paused)
		{
			switch (fx)
			{
			case 0:
				break;
			case 1:
			{
				double num7 = Math.Pow((Math.Sin(t * num2 * 2.2) + 1.0) / 2.0, 1.6);
				return Scale(Base[0], num * (0.05 + 0.95 * num7));
			}
			case 2:
				return Hsv(t * num2 * 40.0, 1.0, num);
			case 3:
			{
				double f = (Math.Sin(t * num2 * 1.6) + 1.0) / 2.0;
				return Scale(Lerp(Base[0], Base[1], f), num);
			}
			case 5:
			{
				double x = t * num2 * 0.9 % 1.0;
				double num15 = Math.Max(Pulse(x, 0.1, 0.0018), 0.65 * Pulse(x, 0.28, 0.0018));
				return Scale(Base[0], num * (0.05 + 0.95 * num15));
			}
			case 6:
			{
				sleep = 30;
				double num14 = t * num2 * 3.0 % 1.0;
				if (!(num14 < 0.14))
				{
					return Color.Black;
				}
				return Scale(Base[0], num);
			}
			case 7:
				sleep = 60;
				flick = Math.Max(0.0, Math.Min(1.0, flick + (rnd.NextDouble() - 0.5) * (0.3 + num2 * 0.2)));
				return Hsv(3.0 + flick * 30.0, 1.0, num * (0.5 + 0.5 * flick));
			case 10:
				sleep = 80;
				candle += (0.85 + rnd.NextDouble() * 0.15 - candle) * 0.3 + ((rnd.NextDouble() < 0.06) ? (-0.35) : 0.0);
				candle = Math.Max(0.35, Math.Min(1.0, candle));
				return Hsv(30.0 + 6.0 * candle, 0.95, num * candle);
			case 8:
			{
				sleep = 35;
				double num26 = t * num2 * 1.8 % 1.0;
				double num27 = num26 % 0.5 / 0.5;
				if (!(num27 < 0.18) && (!(num27 > 0.3) || !(num27 < 0.48)))
				{
					return Color.Black;
				}
				if (!(num26 < 0.5))
				{
					return Color.FromArgb(0, (int)(40.0 * num), (int)(255.0 * num));
				}
				return Color.FromArgb((int)(255.0 * num), 0, 0);
			}
			case 9:
			{
				double num24 = Math.Sin(t * num2 * 1.2);
				double num25 = Math.Sin(t * num2 * 0.53 + 1.3);
				return Hsv(195.0 + 22.0 * num24, 0.85 + 0.15 * num25, num * (0.55 + 0.45 * (num24 + 1.0) / 2.0));
			}
			case 11:
			case 12:
			{
				ReadTemps();
				double num20 = ((fx == 11) ? lastTemp : lastGpuTemp);
				double num21 = ((fx == 11) ? 55 : 45);
				double num22 = ((fx == 11) ? 90 : 85);
				double h2 = ((num20 < 0.0) ? 120.0 : Math.Max(0.0, Math.Min(120.0, 120.0 - (num20 - num21) * (120.0 / (num22 - num21)))));
				bool flag2 = num20 >= num22 + 2.0;
				sleep = (flag2 ? 70 : 250);
				return Hsv(h2, 1.0, num * (flag2 ? (0.5 + 0.5 * (Math.Sin(t * 8.0) + 1.0) / 2.0) : 1.0));
			}
			case 13:
			{
				double num18 = Math.Sin(t * num2 * 0.7);
				double num19 = Math.Sin(t * num2 * 0.31 + 2.1);
				return Hsv(150.0 + 65.0 * num18 + 25.0 * num19, 0.9, num * (0.6 + 0.4 * (Math.Sin(t * num2 * 1.3) + 1.0) / 2.0));
			}
			case 14:
			{
				double num23 = (Math.Sin(t * num2 * 0.6) + 1.0) / 2.0;
				return Hsv(20.0 - 75.0 * num23, 0.95, num * (0.75 + 0.25 * (1.0 - num23)));
			}
			case 15:
			{
				sleep = 40;
				double num12 = t * num2 * 0.8 % 1.0;
				bool flag = num12 < 0.5;
				double num13 = Math.Min(num12 % 0.5, 0.5 - num12 % 0.5) / 0.5;
				return Hsv(flag ? 185 : 315, 1.0, num * (0.35 + 0.65 * Math.Min(1.0, num13 * 5.0)));
			}
			case 16:
			{
				sleep = 40;
				if (storm <= 0.02 && rnd.NextDouble() < 0.012 + num2 * 0.01)
				{
					storm = 1.0;
				}
				storm *= 0.78;
				Color a2 = Hsv(225.0, 0.9, num * 0.22);
				return Lerp(a2, Scale(Color.FromArgb(200, 220, 255), num), Math.Min(1.0, storm));
			}
			case 17:
				sleep = 70;
				matrix = Math.Max(0.15, Math.Min(1.0, matrix + (rnd.NextDouble() - 0.5) * 0.5));
				return Hsv(125.0, 1.0, num * matrix);
			case 18:
			{
				double num5 = Math.Sin(t * num2 * 0.45);
				double num6 = Math.Sin(t * num2 * 1.1 + 0.7);
				return Hsv(8.0 + 14.0 * (num5 + 1.0) / 2.0, 1.0, num * (0.55 + 0.3 * (num5 + 1.0) / 2.0 + 0.15 * num6));
			}
			case 19:
			{
				ReadLoad();
				double num16 = lastLoad / 100.0;
				double h = ((num16 < 0.1) ? 200.0 : (120.0 - 120.0 * Math.Min(1.0, (num16 - 0.1) / 0.8)));
				double num17 = (Math.Sin(t * (1.2 + 7.0 * num16)) + 1.0) / 2.0;
				sleep = 60;
				return Hsv(h, 1.0, num * (0.45 + 0.55 * ((num16 < 0.1) ? (num17 * 0.6 + 0.4) : (0.6 + 0.4 * num17))));
			}
			case 21:
			{
				sleep = 25;
				double num11 = Math.Min(1.0, (double)AudioPeak.Get() * 1.6);
				if (num11 > musicLvl)
				{
					if (num11 - musicLvl > 0.35)
					{
						musicHue += 40.0 + num2 * 20.0;
					}
					musicLvl += (num11 - musicLvl) * 0.75;
				}
				else
				{
					musicLvl *= 0.86;
				}
				musicHue += 0.3 + num2 * 0.6;
				return Hsv(musicHue, 1.0, num * (0.06 + 0.94 * Math.Pow(musicLvl, 0.8)));
			}
			case 22:
			{
				sleep = 60;
				Color b = ScreenColor.Get();
				ambient = Lerp(ambient, b, 0.35);
				return Scale(ambient, num);
			}
			case 23:
			{
				double num10 = Math.Sin(t * num2 * 0.9) + Math.Sin(t * num2 * 1.37 + 1.1) + Math.Sin(t * num2 * 0.53 + 2.3);
				return Hsv(t * num2 * 25.0 + num10 * 60.0, 0.9 + 0.1 * Math.Sin(t), num * (0.7 + 0.3 * (num10 + 3.0) / 6.0));
			}
			case 24:
			{
				double num8 = Math.Pow((Math.Sin(t * num2 * 2.0) + 1.0) / 2.0, 1.5);
				double num9 = Math.Floor(t * num2 * 2.0 / (Math.PI * 2.0));
				return Hsv(num9 * 47.0 + t * 6.0, 1.0, num * (0.04 + 0.96 * num8));
			}
			case 25:
			{
				sleep = 35;
				if (sparkle < 0.05 && rnd.NextDouble() < 0.05 + num2 * 0.05)
				{
					sparkle = 1.0;
				}
				sparkle *= 0.82;
				Color a = Scale(Base[0], num * 0.18);
				return Lerp(a, Scale(Color.White, num), sparkle);
			}
			case 20:
			{
				double val = 2.5 - num2 * 0.9;
				int num3 = (int)(t / Math.Max(0.6, val));
				if (num3 != rndStep)
				{
					rndStep = num3;
					rndFrom = rndTo;
					rndTo = Hsv(rnd.Next(360), 1.0, 1.0);
				}
				double num4 = t / Math.Max(0.6, val) - (double)num3;
				return Scale(Lerp(rndFrom, rndTo, Math.Min(1.0, num4 * 2.5)), num);
			}
			default:
				sleep = 300;
				return Scale(Base[0], num);
			}
		}
		sleep = 300;
		return Scale(Base[0], num);
	}

	private static void Loop()
	{
		Prof.Register("klavye-efekt");
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			int sleep = 70;
			try
			{
				if (!Enabled || !Kbd.Available)
				{
					Thread.Sleep(250);
					continue;
				}
				int effect = Effect;
				if (effect == 4)
				{
					if (lightOn)
					{
						Kbd.Backlight(on: false);
						lightOn = false;
					}
					Current = new Color[4]
					{
						Color.Black,
						Color.Black,
						Color.Black,
						Color.Black
					};
					Thread.Sleep(300);
					continue;
				}
				if (!lightOn)
				{
					Kbd.Backlight(on: true);
					lightOn = true;
					sent = Color.Empty;
				}
				Color color = Frame(effect, stopwatch.Elapsed.TotalSeconds, out sleep);
				Current = new Color[4] { color, color, color, color };
				if (sent.IsEmpty || sent.ToArgb() != color.ToArgb())
				{
					Kbd.Set(Current);
					sent = color;
				}
			}
			catch
			{
			}
			Thread.Sleep(GameThrottle ? Math.Max(sleep, 150) : sleep);
		}
	}
}
