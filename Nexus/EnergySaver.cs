using System;
using System.Runtime.InteropServices;

namespace Nexus;

// Windows Enerji Tasarrufu durumu. Açıkken Windows, NEXUS'un planı ne derse desin "en iyi güç verimliliği"
// kaplamasını ve 2500 MHz işlemci tavanını uygular (30.12.2026: Maksimum'da 4,7 yerine 2,5 GHz ölçüldü).
// Durum değişince Windows haber verir; sürekli sorgu yapılmaz.
internal static class EnergySaver
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint Callback(IntPtr context, uint type, IntPtr setting);

	[StructLayout(LayoutKind.Sequential)]
	private struct Subscribe
	{
		public Callback Fn;

		public IntPtr Context;
	}

	[DllImport("powrprof.dll")]
	private static extern uint PowerSettingRegisterNotification(ref Guid setting, uint flags, ref Subscribe recipient, out IntPtr handle);

	// Geri çağırma süreç boyunca yaşamalı: çöp toplayıcı almasın.
	private static Callback keep;

	private static bool started;

	// Eski Windows sürümlerinde bu bildirim yok; o zaman hep false kalır.
	public static volatile bool On;

	public static void Start()
	{
		if (started)
		{
			return;
		}
		started = true;
		try
		{
			Guid status = new Guid("550e8400-e29b-41d4-a716-446655440000");
			keep = OnChange;
			Subscribe s = new Subscribe { Fn = keep };
			PowerSettingRegisterNotification(ref status, 2u, ref s, out var _);
		}
		catch
		{
		}
	}

	// POWERBROADCAST_SETTING: 16 bayt GUID, 4 bayt uzunluk, sonra veri (0 kapalı, 1 standart, 2 yüksek tasarruf).
	private static uint OnChange(IntPtr context, uint type, IntPtr setting)
	{
		try
		{
			if (setting != IntPtr.Zero && Marshal.ReadInt32(setting, 16) >= 4)
			{
				On = Marshal.ReadInt32(setting, 20) != 0;
			}
		}
		catch
		{
		}
		return 0u;
	}
}
