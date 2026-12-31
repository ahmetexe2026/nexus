using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Nexus;

internal static class CoreFreq
{
	private static PerformanceCounter[] cores;

	private static volatile bool ready;

	private static volatile bool started;

	public static double BaseMhz = 3801.0;

	private static readonly object lk = new object();

	private static int lastT;

	private static double last;

	public static void Prepare()
	{
		if (started)
		{
			return;
		}
		started = true;
		U.Bg((object param0) =>
		{
			try
			{
				List<PerformanceCounter> list = new List<PerformanceCounter>();
				string[] instanceNames = new PerformanceCounterCategory("Processor Information").GetInstanceNames();
				foreach (string text in instanceNames)
				{
					if (!text.Contains("_Total"))
					{
						PerformanceCounter performanceCounter = new PerformanceCounter("Processor Information", "% Processor Performance", text);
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

	public static double Max()
	{
		if (!ready)
		{
			return -1.0;
		}
		lock (lk)
		{
			if (Environment.TickCount - lastT < 700 && last > 0.0)
			{
				return last;
			}
			double num = 0.0;
			try
			{
				PerformanceCounter[] array = cores;
				foreach (PerformanceCounter performanceCounter in array)
				{
					num = Math.Max(num, performanceCounter.NextValue());
				}
			}
			catch
			{
				return -1.0;
			}
			lastT = Environment.TickCount;
			last = BaseMhz * num / 100.0;
			return last;
		}
	}

	private static void Unused()
	{
	}
}
