using System;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class NvOc
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int InitD();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int EnumD([Out] IntPtr[] h, out int n);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int PsD(IntPtr h, IntPtr buf);

	private const uint VER3 = 204024u;

	private const int SIZE = 7416;

	private const int PSTATE = 456;

	private const int CLOCK = 44;

	private const int HDR = 20;

	public const int CoreMin = -200;

	public const int CoreMax = 250;

	public const int MemMin = -500;

	public const int MemMax = 1500;

	private static PsD getPs;

	private static PsD setPs;

	private static IntPtr gpu;

	private static int state = 0;

	private static readonly object lk = new object();

	// NEXUS'un yazdığı, sıfırdan farklı bir OC şu an ekran kartında mı? (Afterburner'ın OC'sine dokunmamak için)
	private static bool applied;

	private static bool released;

	// Beklenmedik kapanmadan sonra true: kullanıcı GPU sayfasından yeniden uygulayana kadar hiçbir otomatik OC yazılmaz.
	public static volatile bool Hold;

	public static volatile string Last = "0/0";

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern IntPtr QI(uint id);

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
			InitD initD = (InitD)Marshal.GetDelegateForFunctionPointer(QI(22079528u), typeof(InitD));
			EnumD enumD = (EnumD)Marshal.GetDelegateForFunctionPointer(QI(3853292063u), typeof(EnumD));
			getPs = (PsD)Marshal.GetDelegateForFunctionPointer(QI(1878528531u), typeof(PsD));
			setPs = (PsD)Marshal.GetDelegateForFunctionPointer(QI(256749163u), typeof(PsD));
			IntPtr[] array = new IntPtr[64];
			state = ((initD() == 0 && enumD(array, out var n) == 0 && n > 0) ? 1 : (-1));
			if (state == 1)
			{
				gpu = array[0];
			}
		}
		catch
		{
			state = -1;
		}
		return state == 1;
	}

	public static bool Get(out int coreMhz, out int memMhz)
	{
		coreMhz = 0;
		memMhz = 0;
		if (!Init())
		{
			return false;
		}
		lock (lk)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(7416);
			try
			{
				Zero(intPtr);
				Marshal.WriteInt32(intPtr, 0, 204024);
				if (getPs(gpu, intPtr) != 0)
				{
					return false;
				}
				int num = Marshal.ReadInt32(intPtr, 8);
				int num2 = Marshal.ReadInt32(intPtr, 12);
				for (int i = 0; i < num; i++)
				{
					int num3 = 20 + i * 456;
					if (Marshal.ReadInt32(intPtr, num3) != 0)
					{
						continue;
					}
					for (int j = 0; j < num2; j++)
					{
						int num4 = num3 + 8 + j * 44;
						switch (Marshal.ReadInt32(intPtr, num4))
						{
						case 0:
							coreMhz = Marshal.ReadInt32(intPtr, num4 + 12) / 1000;
							break;
						case 4:
							memMhz = Marshal.ReadInt32(intPtr, num4 + 12) / 1000;
							break;
						}
					}
				}
				return true;
			}
			catch
			{
				return false;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
	}

	public static string Set(int coreMhz, int memMhz)
	{
		if (!Init())
		{
			return "NVAPI kullanılamıyor";
		}
		coreMhz = Math.Max(-200, Math.Min(250, coreMhz));
		memMhz = Math.Max(-500, Math.Min(1500, memMhz));
		lock (lk)
		{
			if (released)
			{
				return "NEXUS kapanıyor";
			}
			if (Hold && (coreMhz > 0 || memMhz > 0))
			{
				return "kapanma koruması açık";
			}
			IntPtr intPtr = Marshal.AllocHGlobal(7416);
			IntPtr intPtr2 = Marshal.AllocHGlobal(7416);
			try
			{
				Zero(intPtr);
				Zero(intPtr2);
				Marshal.WriteInt32(intPtr, 0, 204024);
				int num = getPs(gpu, intPtr);
				if (num != 0)
				{
					return "P-state okunamadı (" + num + ")";
				}
				int num2 = Marshal.ReadInt32(intPtr, 8);
				int num3 = Marshal.ReadInt32(intPtr, 12);
				int num4 = -1;
				for (int i = 0; i < num2; i++)
				{
					if (Marshal.ReadInt32(intPtr, 20 + i * 456) == 0)
					{
						num4 = 20 + i * 456;
						break;
					}
				}
				if (num4 < 0)
				{
					return "P0 bulunamadı";
				}
				Marshal.WriteInt32(intPtr2, 0, 204024);
				Marshal.WriteInt32(intPtr2, 8, 1);
				Marshal.WriteInt32(intPtr2, 16, 0);
				Marshal.WriteInt32(intPtr2, 20, 0);
				int num5 = 0;
				for (int j = 0; j < num3; j++)
				{
					int num6 = num4 + 8 + j * 44;
					int num7 = Marshal.ReadInt32(intPtr, num6);
					if ((Marshal.ReadInt32(intPtr, num6 + 8) & 1) == 1 && (num7 == 0 || num7 == 4))
					{
						int num8 = 28 + num5 * 44;
						for (int k = 0; k < 44; k++)
						{
							Marshal.WriteByte(intPtr2, num8 + k, Marshal.ReadByte(intPtr, num6 + k));
						}
						int val = Marshal.ReadInt32(intPtr, num6 + 16);
						int val2 = Marshal.ReadInt32(intPtr, num6 + 20);
						int val3 = ((num7 == 0) ? coreMhz : memMhz) * 1000;
						val3 = Math.Max(val, Math.Min(val2, val3));
						Marshal.WriteInt32(intPtr2, num8 + 12, val3);
						num5++;
					}
				}
				if (num5 == 0)
				{
					return "Düzenlenebilir saat yok";
				}
				Marshal.WriteInt32(intPtr2, 12, num5);
				num = setPs(gpu, intPtr2);
				if (num == 0)
				{
					applied = coreMhz != 0 || memMhz != 0;
					Last = coreMhz + "/" + memMhz;
				}
				return (num == 0) ? null : ("NVAPI hata kodu " + num);
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				Marshal.FreeHGlobal(intPtr2);
			}
		}
	}

	// Çıkış: NEXUS'un OC'si varsa verilen değere (kalıcı OC ya da 0/0) döndür, sonra yeni yazmaları reddet.
	public static void Release(int coreMhz, int memMhz)
	{
		lock (lk)
		{
			if (applied)
			{
				Set(coreMhz, memMhz);
			}
			released = true;
		}
	}

	private static void Zero(IntPtr p)
	{
		for (int i = 0; i < 7416; i += 4)
		{
			Marshal.WriteInt32(p, i, 0);
		}
	}
}
