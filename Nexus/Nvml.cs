using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class Nvml
{
	private struct Util
	{
		public uint gpu;

		public uint mem;
	}

	private struct Mem
	{
		public ulong total;

		public ulong free;

		public ulong used;
	}

	private static IntPtr dev;

	private static int state = 0;

	private static double lastPw = -1.0;

	[DllImport("nvml.dll")]
	private static extern int nvmlInit_v2();

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetHandleByIndex_v2(uint i, out IntPtr dev);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetTemperature(IntPtr d, int sensor, out uint t);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetPowerUsage(IntPtr d, out uint mw);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetClockInfo(IntPtr d, int type, out uint mhz);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetUtilizationRates(IntPtr d, out Util u);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetMemoryInfo(IntPtr d, out Mem m);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetEnforcedPowerLimit(IntPtr d, out uint mw);

	[DllImport("nvml.dll")]
	private static extern int nvmlDeviceGetPowerManagementLimitConstraints(IntPtr d, out uint minMw, out uint maxMw);

	public static double PowerLimit()
	{
		if (!Init())
		{
			return -1.0;
		}
		try
		{
			if (nvmlDeviceGetEnforcedPowerLimit(dev, out var mw) == 0)
			{
				return (double)mw / 1000.0;
			}
		}
		catch
		{
		}
		return -1.0;
	}

	// Oturum açılışında sürücü hazır değilse "yok" sonucu kalıcı olmasın.
	public static void Retry()
	{
		if (state == -1)
		{
			state = 0;
		}
	}

	public static bool Init()
	{
		if (state != 0)
		{
			return state == 1;
		}
		if (HwInfo.SimHas("nonv"))
		{
			state = -1;
			return false;
		}
		try
		{
			state = ((nvmlInit_v2() == 0 && nvmlDeviceGetHandleByIndex_v2(0u, out dev) == 0) ? 1 : (-1));
		}
		catch
		{
			state = -1;
		}
		return state == 1;
	}

	public static double Temp()
	{
		if (!Init())
		{
			return -1.0;
		}
		try
		{
			if (nvmlDeviceGetTemperature(dev, 0, out var t) == 0)
			{
				return t;
			}
		}
		catch
		{
		}
		return -1.0;
	}

	public static bool Quick(out double temp, out double power, out double clock, out double load)
	{
		temp = (power = (clock = (load = -1.0)));
		if (!Init())
		{
			return false;
		}
		try
		{
			if (nvmlDeviceGetTemperature(dev, 0, out var t) == 0)
			{
				temp = t;
			}
			if (nvmlDeviceGetPowerUsage(dev, out t) == 0)
			{
				double num = (double)t / 1000.0;
				power = ((num >= 0.0 && num <= 250.0) ? num : lastPw);
			}
			if (nvmlDeviceGetClockInfo(dev, 0, out t) == 0)
			{
				clock = t;
			}
			if (nvmlDeviceGetUtilizationRates(dev, out var u) == 0)
			{
				load = u.gpu;
			}
		}
		catch
		{
		}
		return temp > 0.0;
	}

	public static GpuSample Read()
	{
		if (!Init())
		{
			return null;
		}
		GpuSample gpuSample = new GpuSample();
		try
		{
			if (nvmlDeviceGetTemperature(dev, 0, out var t) == 0)
			{
				gpuSample.Temp = t;
			}
			if (nvmlDeviceGetPowerUsage(dev, out t) == 0)
			{
				double num = (double)t / 1000.0;
				if (num >= 0.0 && num <= 250.0)
				{
					gpuSample.Power = num;
					lastPw = num;
				}
				else
				{
					gpuSample.Power = lastPw;
				}
			}
			if (nvmlDeviceGetClockInfo(dev, 0, out t) == 0)
			{
				gpuSample.Clock = t;
			}
			if (nvmlDeviceGetClockInfo(dev, 2, out t) == 0)
			{
				gpuSample.MemClock = t;
			}
			if (nvmlDeviceGetUtilizationRates(dev, out var u) == 0)
			{
				gpuSample.Load = u.gpu;
			}
			if (nvmlDeviceGetMemoryInfo(dev, out var m) == 0)
			{
				gpuSample.VramUsed = (double)m.used / 1048576.0;
				gpuSample.VramTotal = (double)m.total / 1048576.0;
			}
			if (nvmlDeviceGetEnforcedPowerLimit(dev, out t) == 0)
			{
				gpuSample.Limit = (double)t / 1000.0;
			}
			try
			{
				if (nvmlDeviceGetPowerManagementLimitConstraints(dev, out var _, out var maxMw) == 0 && maxMw != 0)
				{
					gpuSample.MaxLimit = (double)maxMw / 1000.0;
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
		return gpuSample;
	}
}
