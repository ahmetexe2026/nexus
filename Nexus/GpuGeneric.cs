using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Nexus;

internal static class GpuGeneric
{
	private static Dictionary<string, CounterSample> prev = new Dictionary<string, CounterSample>();

	private static GpuSample cache;

	private static DateTime last = DateTime.MinValue;

	private static bool broken;

	private static readonly object lk = new object();

	public static GpuSample Read()
	{
		if (broken)
		{
			return null;
		}
		lock (lk)
		{
			if (cache != null && (DateTime.Now - last).TotalMilliseconds < 1800.0)
			{
				return cache;
			}
			try
			{
				GpuSample gpuSample = new GpuSample();
				InstanceDataCollectionCollection instanceDataCollectionCollection = new PerformanceCounterCategory("GPU Engine").ReadCategory();
				InstanceDataCollection instanceDataCollection = instanceDataCollectionCollection["Utilization Percentage"];
				Dictionary<string, CounterSample> dictionary = new Dictionary<string, CounterSample>();
				Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
				bool flag = false;
				if (instanceDataCollection != null)
				{
					foreach (InstanceData value3 in instanceDataCollection.Values)
					{
						string instanceName = value3.InstanceName;
						dictionary[instanceName] = value3.Sample;
						if (prev.TryGetValue(instanceName, out var value))
						{
							double num = CounterSample.Calculate(value, value3.Sample);
							if (!double.IsNaN(num) && !(num < 0.0))
							{
								int num2 = instanceName.IndexOf("_luid_", StringComparison.OrdinalIgnoreCase);
								string key = ((num2 >= 0) ? instanceName.Substring(num2) : instanceName);
								dictionary2.TryGetValue(key, out var value2);
								dictionary2[key] = value2 + num;
								flag = true;
							}
						}
					}
				}
				prev = dictionary;
				if (flag)
				{
					double num3 = 0.0;
					foreach (double value4 in dictionary2.Values)
					{
						double val = value4;
						num3 = Math.Max(num3, val);
					}
					gpuSample.Load = Math.Min(100.0, num3);
				}
				try
				{
					InstanceDataCollection instanceDataCollection2 = new PerformanceCounterCategory("GPU Adapter Memory").ReadCategory()["Dedicated Usage"];
					double num4 = -1.0;
					if (instanceDataCollection2 != null)
					{
						foreach (InstanceData value5 in instanceDataCollection2.Values)
						{
							num4 = Math.Max(num4, value5.RawValue);
						}
					}
					if (num4 >= 0.0)
					{
						gpuSample.VramUsed = num4 / 1048576.0;
					}
					if (HwInfo.VramMb > 0)
					{
						gpuSample.VramTotal = HwInfo.VramMb;
					}
				}
				catch
				{
				}
				cache = gpuSample;
				last = DateTime.Now;
				return gpuSample;
			}
			catch
			{
				broken = true;
				return null;
			}
		}
	}
}
