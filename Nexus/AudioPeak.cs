using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class AudioPeak
{
	[ComImport]
	[Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
	private class MMDeviceEnumeratorCo
	{
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
	private interface IMMDeviceEnumerator
	{
		[PreserveSig]
		int EnumAudioEndpoints(int flow, int mask, out IntPtr devs);

		[PreserveSig]
		int GetDefaultAudioEndpoint(int flow, int role, out IMMDevice dev);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
	private interface IMMDevice
	{
		[PreserveSig]
		int Activate(ref Guid iid, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o);
	}

	[ComImport]
	[Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IAudioMeterInformation
	{
		[PreserveSig]
		int GetPeakValue(out float peak);
	}

	private static IAudioMeterInformation meter;

	private static DateTime lastInit = DateTime.MinValue;

	public static float Get()
	{
		try
		{
			if (meter == null || (DateTime.Now - lastInit).TotalSeconds > 5.0)
			{
				lastInit = DateTime.Now;
				IMMDeviceEnumerator iMMDeviceEnumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorCo();
				if (iMMDeviceEnumerator.GetDefaultAudioEndpoint(0, 1, out var dev) == 0 && dev != null)
				{
					Guid iid = typeof(IAudioMeterInformation).GUID;
					if (dev.Activate(ref iid, 23, IntPtr.Zero, out var o) == 0)
					{
						meter = (IAudioMeterInformation)o;
					}
				}
			}
			if (meter != null && meter.GetPeakValue(out var peak) == 0)
			{
				return peak;
			}
		}
		catch
		{
			meter = null;
		}
		return 0f;
	}
}
