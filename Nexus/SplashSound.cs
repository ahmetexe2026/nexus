using System;
using System.IO;
using System.Media;
using System.Text;

namespace Nexus;

internal static class SplashSound
{
	private const int SR = 44100;

	private static SoundPlayer player;

	private static MemoryStream wav;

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

	public static void Stop()
	{
		try
		{
			if (player != null)
			{
				player.Stop();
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
		int num = 308700;
		double[] array = new double[num];
		double[] array2 = new double[num];
		Random random = new Random(7);
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = 0; i < num; i++)
		{
			double num4 = (double)i / 44100.0;
			double num5 = Math.Min(1.0, num4 / 0.7) * ((num4 > 6.1) ? Math.Max(0.0, 1.0 - (num4 - 6.1) / 0.9) : 1.0);
			double num6 = 0.6 + 0.4 * Math.Sin(num4 * 0.9);
			double num7 = 0.16 * Math.Sin(Math.PI * 110.0 * num4) + 0.09 * Math.Sin(517.734469311598 * num4 + Math.Sin(num4 * 0.7)) + 0.05 * Math.Sin(Math.PI * 220.0 * num4);
			double num8 = random.NextDouble() * 2.0 - 1.0;
			num2 += 0.012 * (num8 - num2);
			num3 += 0.012 * (random.NextDouble() * 2.0 - 1.0 - num3);
			double num9 = num7 * num6 * num5 * 0.8;
			array[i] += num9 + num2 * 0.9 * num5;
			array2[i] += num9 + num3 * 0.9 * num5;
		}
		for (int j = 0; j < 5; j++)
		{
			double t = 0.7 + (double)j * 0.3 + 0.28;
			double pitch = 1.0 + (double)j * 0.06;
			double pan = -0.5 + (double)j * 0.25;
			AddHit(array, array2, t, pitch, pan, 0.9, random);
		}
		int num10 = 107163;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 0.0;
		for (int k = 0; k < 158760 && num10 + k < num; k++)
		{
			double num14 = (double)k / 44100.0;
			double num15 = random.NextDouble() * 2.0 - 1.0;
			num13 += 0.5 * (num15 - num13);
			double num16 = (num15 - num13) * Math.Exp((0.0 - num14) * 22.0) * 1.1;
			double num17 = ((num14 < 0.35) ? ((double)((random.NextDouble() < 0.02) ? 1 : 0) * Math.Exp((0.0 - num14) * 8.0)) : 0.0);
			num11 += 0.006 * (num15 - num11);
			num12 += 0.02 * (num11 - num12);
			double num18 = num12 * 9.0 * Math.Exp((0.0 - num14) * 1.1) * (0.7 + 0.3 * Math.Sin(num14 * 13.0 + Math.Sin(num14 * 3.0)));
			double num19 = 70.0 * Math.Exp((0.0 - num14) * 1.5) + 28.0;
			double num20 = Math.Sin(Math.PI * 2.0 * num19 * num14) * Math.Exp((0.0 - num14) * 2.2) * 0.75;
			double num21 = num16 + num17 * 0.8 + num18 + num20;
			array[num10 + k] += num21 * 0.95;
			array2[num10 + k] += num21 * (1.0 + 0.05 * Math.Sin(num14 * 5.0));
		}
		for (int l = 0; l < 26; l++)
		{
			double num22 = 2.55 + random.NextDouble() * 1.3;
			int num23 = (int)(num22 * 44100.0);
			int num24 = (int)(44100.0 * (0.01 + random.NextDouble() * 0.04));
			double num25 = 0.25 * (1.0 - (num22 - 2.55) / 1.4);
			double num26 = random.NextDouble() * 2.0 - 1.0;
			double num27 = 0.0;
			for (int m = 0; m < num24 && num23 + m < num; m++)
			{
				double num28 = random.NextDouble() * 2.0 - 1.0;
				num27 += 0.6 * (num28 - num27);
				double num29 = (num28 - num27) * num25 * Math.Exp((double)(-m) / (double)num24 * 4.0) * ((random.NextDouble() < 0.5) ? 1.0 : 0.3);
				array[num23 + m] += num29 * (1.0 - num26 * 0.5);
				array2[num23 + m] += num29 * (1.0 + num26 * 0.5);
			}
		}
		double[] array3 = new double[6] { 110.0, 164.8, 220.0, 261.6, 329.6, 440.0 };
		double[] array4 = new double[6] { 0.1, 0.07, 0.07, 0.06, 0.05, 0.03 };
		for (int n = 136710; n < num; n++)
		{
			double num30 = (double)n / 44100.0;
			double num31 = num30 - 3.1;
			double num32 = Math.Min(1.0, num31 / 1.6) * ((num30 > 6.1) ? Math.Max(0.0, 1.0 - (num30 - 6.1) / 0.9) : 1.0);
			double num33 = 0.0;
			double num34 = 0.0;
			for (int num35 = 0; num35 < array3.Length; num35++)
			{
				double num36 = 1.0 + 0.003 * Math.Sin(Math.PI * 10.0 * num30 + (double)num35);
				num33 += array4[num35] * Math.Sin(Math.PI * 2.0 * array3[num35] * num36 * num30);
				num34 += array4[num35] * Math.Sin(Math.PI * 2.0 * array3[num35] * 1.003 * num36 * num30 + 0.7);
			}
			double num37 = 0.02 * Math.Sin(Math.PI * 3520.0 * num30) * (0.5 + 0.5 * Math.Sin(num30 * 6.0)) + 0.015 * Math.Sin(Math.PI * 5274.0 * num30) * (0.5 + 0.5 * Math.Sin(num30 * 4.3 + 1.0));
			array[n] += (num33 + num37) * num32;
			array2[n] += (num34 + num37) * num32;
		}
		double num38 = 0.0;
		for (int num39 = 189630; num39 < 269010 && num39 < num; num39++)
		{
			double num40 = (double)num39 / 44100.0;
			double num41 = (num40 - 4.3) / 1.8;
			double num42 = random.NextDouble() * 2.0 - 1.0;
			num38 += (0.02 + 0.25 * num41 * num41) * (num42 - num38);
			double num43 = num38 * 0.35 * num41 * num41;
			array[num39] += num43;
			array2[num39] += num43;
		}
		AddHit(array, array2, 6.1, 0.8, 0.0, 0.55, random);
		return ToWav(array, array2);
	}

	public static MemoryStream ToWav(double[] L, double[] R)
	{
		int num = L.Length;
		double num2 = 1E-06;
		for (int i = 0; i < num; i++)
		{
			num2 = Math.Max(num2, Math.Max(Math.Abs(L[i]), Math.Abs(R[i])));
		}
		double num3 = 0.85 / num2;
		MemoryStream memoryStream = new MemoryStream(44 + num * 4);
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(Encoding.ASCII.GetBytes("RIFF"));
		binaryWriter.Write(36 + num * 4);
		binaryWriter.Write(Encoding.ASCII.GetBytes("WAVE"));
		binaryWriter.Write(Encoding.ASCII.GetBytes("fmt "));
		binaryWriter.Write(16);
		binaryWriter.Write((short)1);
		binaryWriter.Write((short)2);
		binaryWriter.Write(44100);
		binaryWriter.Write(176400);
		binaryWriter.Write((short)4);
		binaryWriter.Write((short)16);
		binaryWriter.Write(Encoding.ASCII.GetBytes("data"));
		binaryWriter.Write(num * 4);
		for (int j = 0; j < num; j++)
		{
			double num4 = Math.Min(1.0, (double)j / 441.0);
			double num5 = Math.Min(1.0, (double)(num - j) / 2205.0);
			binaryWriter.Write((short)(Math.Tanh(L[j] * num3 * 1.15) * 30000.0 * num4 * num5));
			binaryWriter.Write((short)(Math.Tanh(R[j] * num3 * 1.15) * 30000.0 * num4 * num5));
		}
		binaryWriter.Flush();
		return memoryStream;
	}

	private static void AddHit(double[] L, double[] R, double t0, double pitch, double pan, double amp, Random rnd)
	{
		int num = (int)(t0 * 44100.0);
		int num2 = L.Length;
		double num3 = 0.0;
		double num4 = 0.0;
		for (int i = 0; i < 61739 && num + i < num2; i++)
		{
			double num5 = (double)i / 44100.0;
			double num6 = (40.0 + 110.0 * Math.Exp((0.0 - num5) * 18.0)) * pitch;
			num3 += Math.PI * 2.0 * num6 / 44100.0;
			double num7 = Math.Sin(num3) * Math.Exp((0.0 - num5) * 4.5);
			double num8 = rnd.NextDouble() * 2.0 - 1.0;
			num4 += 0.35 * (num8 - num4);
			double num9 = (num8 - num4) * Math.Exp((0.0 - num5) * 60.0) * 0.7;
			double num10 = (Math.Sin(Math.PI * 1640.0 * pitch * num5) * 0.5 + Math.Sin(Math.PI * 2462.0 * pitch * num5) * 0.35 + Math.Sin(Math.PI * 3294.0 * pitch * num5) * 0.25) * Math.Exp((0.0 - num5) * 7.0) * 0.22;
			double num11 = (num7 + num9 + num10) * amp;
			L[num + i] += num11 * (1.0 - pan * 0.4);
			R[num + i] += num11 * (1.0 + pan * 0.4);
		}
	}
}
