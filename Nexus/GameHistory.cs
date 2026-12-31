using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Nexus;

internal class GameSession
{
	public DateTime Start;

	public string Game = "";

	public string Mode = "";

	public int Minutes;

	// -1: ölçülemedi
	public int Fps = -1;

	public int FpsLow = -1;

	public int Gpu;

	public int Core;

	public int GpuMax;

	public int CpuAvg;

	public int CpuMax;

	public string Oc = "0/0";

	public string Limit
	{
		get
		{
			if (Gpu >= 90)
			{
				return "GPU sınırda";
			}
			return (Core >= 85) ? "CPU sınırda" : "FPS sınırı / V-Sync olabilir";
		}
	}
}

// Oyun karnesi: her oturumdan tek satır (oyun_gecmisi.csv).
internal static class GameHistory
{
	private static readonly object lk = new object();

	public static string FilePath => Path.Combine(U.AppDir, "oyun_gecmisi.csv");

	public static string ToLine(GameSession s)
	{
		return string.Join(";", s.Start.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), s.Game.Replace(';', ' '), s.Mode.Replace(';', ' '), s.Minutes, s.Fps, s.FpsLow, s.Gpu, s.Core, s.GpuMax, s.CpuAvg, s.CpuMax, s.Oc);
	}

	public static GameSession Parse(string line)
	{
		string[] p = line.Trim('\uFEFF', ' ', '\r').Split(';');
		if (p.Length < 12 || !DateTime.TryParseExact(p[0], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
		{
			return null;
		}
		int[] v = new int[8];
		for (int i = 0; i < v.Length; i++)
		{
			if (!int.TryParse(p[3 + i], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out v[i]))
			{
				return null;
			}
		}
		return new GameSession
		{
			Start = t, Game = p[1], Mode = p[2], Minutes = v[0], Fps = v[1], FpsLow = v[2], Gpu = v[3], Core = v[4], GpuMax = v[5], CpuAvg = v[6], CpuMax = v[7], Oc = p[11]
		};
	}

	public static void Add(GameSession s)
	{
		lock (lk)
		{
			try
			{
				File.AppendAllText(FilePath, ToLine(s) + "\r\n", Encoding.UTF8);
			}
			catch
			{
			}
		}
	}

	// En yeni oturum başta.
	public static List<GameSession> Load()
	{
		List<GameSession> list = new List<GameSession>();
		lock (lk)
		{
			try
			{
				if (File.Exists(FilePath))
				{
					foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
					{
						GameSession s = Parse(line);
						if (s != null)
						{
							list.Add(s);
						}
					}
				}
			}
			catch
			{
			}
		}
		list.Reverse();
		return list;
	}

	// Aynı oyunun FPS'i ölçülmüş bir önceki oturumu; yoksa null.
	public static GameSession Previous(List<GameSession> newestFirst, int i)
	{
		for (int j = i + 1; j < newestFirst.Count; j++)
		{
			if (newestFirst[j].Fps > 0 && newestFirst[j].Game.Equals(newestFirst[i].Game, StringComparison.OrdinalIgnoreCase))
			{
				return newestFirst[j];
			}
		}
		return null;
	}
}
