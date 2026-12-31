using System;
using System.IO;
using System.Media;

namespace Nexus;

internal static class CloseSound
{
	private const int SR = 44100;

	private static MemoryStream wav;

	private static SoundPlayer player;

	private static readonly object lk = new object();

	public static void Prepare()
	{
		lock (lk)
		{
			if (wav != null)
			{
				return;
			}
			try
			{
				wav = Build();
			}
			catch
			{
				wav = null;
			}
		}
	}

	public static void Play()
	{
		try
		{
			Prepare();
			if (wav != null)
			{
				wav.Position = 0L;
				player = new SoundPlayer(wav);
				player.Play();
			}
		}
		catch
		{
		}
	}

	public static void Save(string path)
	{
		Prepare();
		if (wav != null)
		{
			File.WriteAllBytes(path, wav.ToArray());
		}
	}

	private static MemoryStream Build()
	{
		int num = 85995;
		double[] array = new double[num];
		double[] array2 = new double[num];
		Random random = new Random(11);
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		for (int i = 0; i < num; i++)
		{
			double num6 = (double)i / 44100.0;
			double num7 = random.NextDouble() * 2.0 - 1.0;
			num2 += 0.45 * (num7 - num2);
			double num8 = (num7 - num2) * Math.Exp((0.0 - num6) * 28.0) * 1.2;
			num3 += 0.008 * (num7 - num3);
			num4 += 0.03 * (num3 - num4);
			double num9 = num4 * 7.0 * Math.Exp((0.0 - num6) * 2.4);
			double num10 = 80.0 * Math.Exp((0.0 - num6) * 3.0) + 30.0;
			num5 += Math.PI * 2.0 * num10 / 44100.0;
			double num11 = Math.Sin(num5) * Math.Exp((0.0 - num6) * 3.2) * 0.8;
			double num12 = num8 + num9 + num11;
			array[i] += num12;
			array2[i] += num12 * 0.92;
		}
		for (int j = 0; j < 900; j++)
		{
			double num13 = 0.15 + Math.Pow(random.NextDouble(), 0.8) * 1.3;
			double num14 = Math.Sin(Math.PI * Math.Min(1.0, (num13 - 0.15) / 1.3));
			if (!(random.NextDouble() > num14))
			{
				int num15 = (int)(num13 * 44100.0);
				int num16 = (int)(44100.0 * (0.0015 + random.NextDouble() * 0.006));
				double num17 = 0.1 + random.NextDouble() * 0.18;
				double num18 = Math.Min(1.0, (num13 - 0.15) / 1.3) * 1.4 - 0.5 + (random.NextDouble() - 0.5) * 0.6;
				double num19 = 0.0;
				for (int k = 0; k < num16 && num15 + k < num; k++)
				{
					double num20 = random.NextDouble() * 2.0 - 1.0;
					num19 += 0.5 * (num20 - num19);
					double num21 = (num20 - num19) * num17 * Math.Exp((double)(-k) / (double)num16 * 5.0);
					array[num15 + k] += num21 * (1.0 - num18 * 0.5);
					array2[num15 + k] += num21 * (1.0 + num18 * 0.5);
				}
			}
		}
		double num22 = 0.0;
		double num23 = 0.0;
		for (int l = 3528; l < num; l++)
		{
			double num24 = (double)l / 44100.0;
			double num25 = (num24 - 0.08) / 1.75;
			double num26 = Math.Sin(Math.PI * Math.Min(1.0, num25)) * (double)((num25 < 1.0) ? 1 : 0);
			double num27 = 0.01 + 0.09 * Math.Sin(Math.PI * Math.Min(1.0, num25));
			double num28 = random.NextDouble() * 2.0 - 1.0;
			num22 += num27 * (num28 - num22);
			num23 += num27 * (num22 - num23);
			double num29 = num23 * 2.2 * num26;
			double num30 = -0.7 + 1.4 * Math.Min(1.0, num25);
			array[l] += num29 * (1.0 - num30 * 0.6);
			array2[l] += num29 * (1.0 + num30 * 0.6);
		}
		return SplashSound.ToWav(array, array2);
	}
}
