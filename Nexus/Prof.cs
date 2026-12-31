using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Nexus;

internal static class Prof
{
	private static readonly Dictionary<int, string> names = new Dictionary<int, string>();

	public static volatile bool On;

	private static readonly Dictionary<string, double[]> spans = new Dictionary<string, double[]>();

	public static void Add(string what, double ms)
	{
		if (!On)
		{
			return;
		}
		lock (spans)
		{
			if (!spans.TryGetValue(what, out var value))
			{
				value = (spans[what] = new double[2]);
			}
			value[0] += ms;
			value[1]++;
		}
	}

	public static void Register(string name)
	{
		lock (names)
		{
			names[AppDomain.GetCurrentThreadId()] = name;
		}
	}

	public static void MaybeStart()
	{
		string path = Path.Combine(U.AppDir, "profil.flag");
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
			Thread.Sleep(20000);
			Register("profil");
			Process currentProcess = Process.GetCurrentProcess();
			Dictionary<int, double> dictionary = new Dictionary<int, double>();
			foreach (ProcessThread thread3 in currentProcess.Threads)
			{
				try
				{
					dictionary[thread3.Id] = thread3.TotalProcessorTime.TotalMilliseconds;
				}
				catch
				{
				}
			}
			TimeSpan totalProcessorTime = currentProcess.TotalProcessorTime;
			On = true;
			Thread.Sleep(30000);
			On = false;
			currentProcess.Refresh();
			List<KeyValuePair<string, double>> list = new List<KeyValuePair<string, double>>();
			foreach (ProcessThread thread4 in currentProcess.Threads)
			{
				double num;
				try
				{
					num = thread4.TotalProcessorTime.TotalMilliseconds - (dictionary.ContainsKey(thread4.Id) ? dictionary[thread4.Id] : 0.0);
				}
				catch
				{
					continue;
				}
				if (!(num < 20.0))
				{
					string text;
					lock (names)
					{
						text = (names.ContainsKey(thread4.Id) ? names[thread4.Id] : "?");
					}
					list.Add(new KeyValuePair<string, double>(string.Concat(text, " #", thread4.Id, " (oncelik ", thread4.PriorityLevel, ", ", thread4.StartTime.ToString("HH:mm:ss"), ")"), num));
				}
			}
			list.Sort((KeyValuePair<string, double> x, KeyValuePair<string, double> y) => y.Value.CompareTo(x.Value));
			StringBuilder stringBuilder = new StringBuilder("30 sn toplam islemci: " + (currentProcess.TotalProcessorTime - totalProcessorTime).TotalMilliseconds.ToString("0") + " ms\r\n");
			foreach (KeyValuePair<string, double> item in list)
			{
				stringBuilder.AppendLine($"{item.Value,7:0} ms  {item.Key}");
			}
			stringBuilder.AppendLine("\r\n--- arayuz isleri (30 sn, toplam / adet / ortalama)");
			List<KeyValuePair<string, double[]>> list2;
			lock (spans)
			{
				list2 = new List<KeyValuePair<string, double[]>>(spans);
			}
			list2.Sort((KeyValuePair<string, double[]> x, KeyValuePair<string, double[]> y) => y.Value[0].CompareTo(x.Value[0]));
			foreach (KeyValuePair<string, double[]> item2 in list2)
			{
				stringBuilder.AppendLine($"{item2.Value[0],7:0} ms  {item2.Value[1],5:0} kez  {item2.Value[0] / Math.Max(1.0, item2.Value[1]),6:0.00} ms  {item2.Key}");
			}
			try
			{
				File.WriteAllText(Path.Combine(U.AppDir, "profil.txt"), stringBuilder.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Name = "Prof";
		Thread thread2 = thread;
		thread2.Start();
	}
}
