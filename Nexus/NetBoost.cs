using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Nexus;

internal static class NetBoost
{
	private const string RemoveAll = "Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'GHOST_*' -or $_.Name -like 'NEXUS_*' } | Remove-NetQosPolicy -PolicyStore ActiveStore -Confirm:$false -ErrorAction SilentlyContinue; ";

	public static readonly string[] AutoLimit = new string[15]
	{
		"OneDrive", "Dropbox", "GoogleDriveFS", "EpicGamesLauncher", "Battle.net", "EADesktop", "Origin", "upc", "UbisoftConnect", "qbittorrent",
		"uTorrent", "BitTorrent", "MicrosoftEdgeUpdate", "GoogleUpdate", "iCloudDrive"
	};

	public static string Status = "Kapalı";

	public static int PrioCount;

	public static int LimitCount;

	// NEXUS zorla kapatılırsa 2 Mbps sınırları Windows'ta kalıyordu; bu işaret sayesinde sonraki açılışta silinir.
	private static string FlagPath => System.IO.Path.Combine(U.AppDir, "ag_kurali.flag");

	private static string applied = System.IO.File.Exists(FlagPath) ? null : "";

	private static int applyFails;


	private static string failText;

	private static readonly object lk = new object();

	private static readonly Dictionary<int, ProcessPriorityClass> changed = new Dictionary<int, ProcessPriorityClass>();

	private static string Safe(string s)
	{
		return Regex.Replace(s ?? "", "[^A-Za-z0-9._ -]", "");
	}

	public static void Apply(List<string> prio, List<string> limit)
	{
		prio.Sort(StringComparer.OrdinalIgnoreCase);
		limit.Sort(StringComparer.OrdinalIgnoreCase);
		string text = string.Join(",", prio.ToArray()) + "|" + string.Join(",", limit.ToArray());
		bool flag;
		lock (lk)
		{
			flag = text != applied;
			applied = text;
			// Yeni bir kural listesi kendi deneme hakkıyla başlar.
			if (text != failText)
			{
				failText = text;
				applyFails = 0;
			}
		}
		if (flag)
		{
			if (prio.Count + limit.Count > 0)
			{
				try
				{
					Vault.RegSet("HKLM", "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\QoS", "Do not use NLA", "1", RegistryValueKind.String);
				}
				catch
				{
				}
			}
			try
			{
				System.IO.File.WriteAllText(FlagPath, "");
			}
			catch
			{
			}
			StringBuilder stringBuilder = new StringBuilder("Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'GHOST_*' -or $_.Name -like 'NEXUS_*' } | Remove-NetQosPolicy -PolicyStore ActiveStore -Confirm:$false -ErrorAction SilentlyContinue; ");
			foreach (string item in prio)
			{
				stringBuilder.Append("New-NetQosPolicy -Name 'NEXUS_P_" + Safe(item) + "' -AppPathNameMatchCondition '" + Safe(item) + ".exe' -DSCPAction 46 -NetworkProfile All -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Out-Null; ");
			}
			foreach (string item2 in limit)
			{
				stringBuilder.Append("New-NetQosPolicy -Name 'NEXUS_L_" + Safe(item2) + "' -AppPathNameMatchCondition '" + Safe(item2) + ".exe' -ThrottleRateActionBitsPerSecond 2000000 -NetworkProfile All -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Out-Null; ");
			}
			stringBuilder.Append("@(Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'NEXUS_*' }).Count");
			string psOut = U.Ps(stringBuilder.ToString()) ?? "";
			// Kurallar oluşmadıysa "uygulandı" işaretini geri al: bir sonraki turda yeniden denensin.
			string[] lines = psOut.Trim().Split('\n');
			HashSet<string> want = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string p in prio)
			{
				want.Add("P_" + Safe(p));
			}
			foreach (string l in limit)
			{
				want.Add("L_" + Safe(l));
			}
			bool ok = int.TryParse(lines[lines.Length - 1].Trim(), out var made) && made >= want.Count;
			lock (lk)
			{
				if (ok)
				{
					applyFails = 0;
				}
				else if (applied == text && ++applyFails <= 3)
				{
					applied = null;
				}
			}
		}
		PrioCount = prio.Count;
		LimitCount = limit.Count;
		Priorities(prio, limit);
		Status = ((prio.Count + limit.Count == 0) ? "Beklemede (öncelik verilecek uygulama yok)" : ("Aktif · " + prio.Count + " öncelikli, " + limit.Count + " sınırlı uygulama"));
	}

	private static void Priorities(List<string> prio, List<string> limit)
	{
		foreach (string item in prio)
		{
			SetPrio(item, ProcessPriorityClass.AboveNormal);
		}
		foreach (string item2 in limit)
		{
			SetPrio(item2, ProcessPriorityClass.BelowNormal);
		}
	}

	private static void SetPrio(string name, ProcessPriorityClass pc)
	{
		Process[] processesByName;
		try
		{
			processesByName = Process.GetProcessesByName(name);
		}
		catch
		{
			return;
		}
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			try
			{
				ProcessPriorityClass priorityClass = process.PriorityClass;
				if (priorityClass == ProcessPriorityClass.Normal && priorityClass != pc)
				{
					lock (lk)
					{
						if (!changed.ContainsKey(process.Id))
						{
							changed[process.Id] = priorityClass;
						}
					}
					process.PriorityClass = pc;
				}
			}
			catch
			{
			}
			process.Dispose();
		}
	}

	public static void Clear()
	{
		bool flag;
		lock (lk)
		{
			flag = applied != "";
			applied = "";
		}
		if (flag)
		{
			U.Ps("Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'GHOST_*' -or $_.Name -like 'NEXUS_*' } | Remove-NetQosPolicy -PolicyStore ActiveStore -Confirm:$false -ErrorAction SilentlyContinue; ");
			try
			{
				System.IO.File.Delete(FlagPath);
			}
			catch
			{
			}
		}
		Dictionary<int, ProcessPriorityClass> dictionary;
		lock (lk)
		{
			dictionary = new Dictionary<int, ProcessPriorityClass>(changed);
			changed.Clear();
		}
		foreach (KeyValuePair<int, ProcessPriorityClass> item in dictionary)
		{
			try
			{
				using Process process = Process.GetProcessById(item.Key);
				process.PriorityClass = item.Value;
			}
			catch
			{
			}
		}
		PrioCount = (LimitCount = 0);
		Status = "Kapalı";
	}
}
