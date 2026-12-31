using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Nexus;

// Minecraft Java sürümü javaw.exe içinde çalışır; "Minecraft" adlı süreç yalnızca başlatıcıdır. Listedeki "Minecraft"
// eskiden başlatıcıyı oyun sanıyor, gerçek oyunu ise hiç görmüyordu.
internal static class McJava
{
	public const string Name = "Minecraft";

	private const string Proc = "javaw";

	private static int okPid;

	public static bool IsLauncher(string exe)
	{
		return string.Equals(exe, Name, StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsJava(string exe)
	{
		return string.Equals(exe, Proc, StringComparison.OrdinalIgnoreCase);
	}

	// Listedeki oyun adından gerçek süreç adına.
	public static string ProcOf(string game)
	{
		return IsLauncher(game) ? Proc : game;
	}

	public static void AddTo(HashSet<string> set)
	{
		if (set.Contains(Name))
		{
			set.Add(Proc);
		}
	}

	// Başlık yalnızca eşleşene kadar okunur; sonra süreç numarası yeter.
	public static bool IsGame(Process p)
	{
		if (p.Id == okPid)
		{
			return true;
		}
		string title = p.MainWindowTitle ?? "";
		if (!title.StartsWith("Minecraft", StringComparison.OrdinalIgnoreCase) || title.IndexOf("server", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("launcher", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return false;
		}
		okPid = p.Id;
		return true;
	}
}
