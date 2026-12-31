using System;

namespace Nexus;

// Oyun içi hassasiyet <-> cm/360 hesabı. Yalnızca hesap: hiçbir oyuna ya da fareye yazmaz.
internal static class SensCalc
{
	public struct Game
	{
		public string Name;
		public double Yaw;   // hassasiyet 1.0 iken fare sayımı başına derece
		public string Unit;
		public double Def;

		public Game(string n, double y, string u, double d)
		{
			Name = n;
			Yaw = y;
			Unit = u;
			Def = d;
		}
	}

	public static readonly Game[] Games = new Game[5]
	{
		new Game("Fortnite", 0.005555, "%", 6.5),
		new Game("Valorant", 0.07, "", 0.4),
		new Game("CS2", 0.022, "", 1.2),
		new Game("Apex Legends", 0.022, "", 1.5),
		new Game("Overwatch 2", 0.0066, "", 5.0)
	};

	public static double Cm360(int game, double sens, int dpi)
	{
		if (sens <= 0.0 || dpi <= 0)
		{
			return 0.0;
		}
		return 360.0 / (Games[game].Yaw * sens) / dpi * 2.54;
	}

	public static double SensFor(int game, double cm360, int dpi)
	{
		if (cm360 <= 0.0 || dpi <= 0)
		{
			return 0.0;
		}
		return 360.0 / (Games[game].Yaw * (cm360 / 2.54 * dpi));
	}

	public static string Fmt(int game, double sens)
	{
		return sens.ToString((sens < 1.0) ? "0.000" : "0.00") + Games[game].Unit;
	}
}
