using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Nexus;

internal static class RyzenSmu
{
	private const uint DEVTYPE = 41394u;

	public const byte SET_STAPM = 20;

	public const byte SET_FAST = 21;

	public const byte SET_SLOW = 22;

	public const byte SET_TCTL = 25;

	public const byte SET_COALL = 76;

	private const uint PMSG = 61934112u;

	private const uint PRSP = 61934208u;

	private const uint PARG = 61934216u;

	private static readonly uint LOAD = 2712805508u;

	private static readonly uint EXEC = 2712805636u;

	private static uint MSG = 61932840u;

	private static uint RSP = 61932920u;

	private static uint ARG = 61933976u;

	private static IntPtr dev = IntPtr.Zero;

	private static Mutex pci;

	private static readonly object lk = new object();

	public static bool Ready;

	public static bool Tried;

	public static string Err = "";

	public static bool CoViaPsmu;

	public static string ModulePath => Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "RyzenSMU.bin");

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateFile(string name, uint access, uint share, IntPtr sec, uint disp, uint flags, IntPtr tmpl);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DeviceIoControl(IntPtr h, uint code, byte[] inBuf, int inSize, byte[] outBuf, int outSize, out int returned, IntPtr ov);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(IntPtr h);

	public static bool Init()
	{
		if (Ready)
		{
			return true;
		}
		Tried = true;
		HwInfo.Detect();
		if (HwInfo.SmuSet == 0)
		{
			string err;
			if (HwInfo.IsIntel)
			{
				err = "Intel işlemci: AMD güç sınırı yok";
			}
			else
			{
				err = (HwInfo.IsAmd ? ("Bu Ryzen ailesi desteklenmiyor (" + HwInfo.Aile + ")") : "İşlemci tanınamadı");
			}
			Err = err;
			return false;
		}
		if (HwInfo.Sim.Count > 0)
		{
			Err = "taklit modu: sürücü açılmadı";
			return false;
		}
		RSP = ((HwInfo.SmuSet == 1) ? 61932900u : 61932920u);
		try
		{
			if (!File.Exists(ModulePath))
			{
				Err = "RyzenSMU.bin yok";
				return false;
			}
			string[] array = new string[2] { "\\\\.\\GLOBALROOT\\Device\\PawnIO", "\\\\.\\PawnIO" };
			foreach (string name in array)
			{
				dev = CreateFile(name, 3221225472u, 3u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
				if (dev != IntPtr.Zero && dev != new IntPtr(-1))
				{
					break;
				}
				dev = IntPtr.Zero;
			}
			if (dev == IntPtr.Zero)
			{
				Err = "PawnIO sürücüsü açılamadı (" + Marshal.GetLastWin32Error() + ")";
				return false;
			}
			byte[] array2 = File.ReadAllBytes(ModulePath);
			if (!DeviceIoControl(dev, LOAD, array2, array2.Length, null, 0, out var _, IntPtr.Zero))
			{
				Err = "Modül yüklenemedi (" + Marshal.GetLastWin32Error() + ")";
				return false;
			}
			try
			{
				pci = new Mutex(initiallyOwned: false, "Global\\Access_PCI");
			}
			catch
			{
				pci = null;
			}
			Ready = true;
			return true;
		}
		catch (Exception ex)
		{
			Err = ex.Message;
			return false;
		}
	}

	private static long[] Exec(string fn, long[] args, int outCount)
	{
		byte[] array = new byte[32 + (args?.Length ?? 0) * 8];
		byte[] bytes = Encoding.ASCII.GetBytes(fn);
		Array.Copy(bytes, array, Math.Min(31, bytes.Length));
		if (args != null)
		{
			for (int i = 0; i < args.Length; i++)
			{
				Array.Copy(BitConverter.GetBytes(args[i]), 0, array, 32 + i * 8, 8);
			}
		}
		byte[] array2 = new byte[Math.Max(1, outCount * 8)];
		if (!DeviceIoControl(dev, EXEC, array, array.Length, array2, array2.Length, out var returned, IntPtr.Zero))
		{
			throw new IOException(fn + " başarısız (" + Marshal.GetLastWin32Error() + ")");
		}
		long[] array3 = new long[outCount];
		for (int j = 0; j < outCount && (j + 1) * 8 <= returned; j++)
		{
			array3[j] = BitConverter.ToInt64(array2, j * 8);
		}
		return array3;
	}

	private static bool Lock()
	{
		if (pci == null)
		{
			return true;
		}
		try
		{
			return pci.WaitOne(200);
		}
		catch (AbandonedMutexException)
		{
			return true;
		}
	}

	private static void Unlock()
	{
		if (pci != null)
		{
			try
			{
				pci.ReleaseMutex();
			}
			catch
			{
			}
		}
	}

	private static uint Rd(uint a)
	{
		return (uint)Exec("ioctl_read_smu_register", new long[1] { a }, 1)[0];
	}

	private static void Wr(uint a, uint v)
	{
		Exec("ioctl_write_smu_register", new long[2] { a, v }, 0);
	}

	public static long CodeName()
	{
		lock (lk)
		{
			return Exec("ioctl_get_code_name", null, 1)[0];
		}
	}

	public static long SmuVersion()
	{
		lock (lk)
		{
			if (!Lock())
			{
				return -1L;
			}
			try
			{
				return Exec("ioctl_get_smu_version", null, 1)[0];
			}
			finally
			{
				Unlock();
			}
		}
	}

	public static int Send(byte msg, uint arg0)
	{
		if (!Ready)
		{
			return -1;
		}
		lock (lk)
		{
			if (!Lock())
			{
				return -2;
			}
			try
			{
				uint num = 0u;
				for (int i = 0; i < 8192; i++)
				{
					if ((num = Rd(RSP)) != 0)
					{
						break;
					}
				}
				if (num == 0)
				{
					return -3;
				}
				Wr(RSP, 0u);
				for (uint num2 = 0u; num2 < 6; num2++)
				{
					Wr(ARG + num2 * 4, (num2 == 0) ? arg0 : 0u);
				}
				Wr(MSG, msg);
				num = 0u;
				for (int j = 0; j < 8192; j++)
				{
					if ((num = Rd(RSP)) != 0)
					{
						break;
					}
				}
				return (int)num;
			}
			catch
			{
				return -4;
			}
			finally
			{
				Unlock();
			}
		}
	}

	public static float[] PmTable(out long version)
	{
		version = -1L;
		if (!Ready)
		{
			return null;
		}
		lock (lk)
		{
			if (!Lock())
			{
				return null;
			}
			try
			{
				long[] array = Exec("ioctl_resolve_pm_table", null, 2);
				version = array[0];
				Exec("ioctl_update_pm_table", null, 0);
				long[] array2 = Exec("ioctl_read_pm_table", null, 352);
				float[] array3 = new float[704];
				for (int i = 0; i < 352; i++)
				{
					byte[] bytes = BitConverter.GetBytes(array2[i]);
					array3[i * 2] = BitConverter.ToSingle(bytes, 0);
					array3[i * 2 + 1] = BitConverter.ToSingle(bytes, 4);
				}
				if (!(array3[17] > 15f) || !(array3[17] < 115f))
				{
					array3[17] = -1f;
				}
				if (!(array3[3] >= 0f) || !(array3[3] < 250f))
				{
					array3[3] = -1f;
				}
				return array3;
			}
			catch
			{
				return null;
			}
			finally
			{
				Unlock();
			}
		}
	}

	public static int SetLimits(int stapmW, int fastW, int slowW, int tctl)
	{
		int num = Send(20, (uint)(stapmW * 1000));
		int num2 = Send(21, (uint)(fastW * 1000));
		int num3 = Send(22, (uint)(slowW * 1000));
		int num4 = ((tctl <= 0) ? 1 : Send(25, (uint)tctl));
		if (num != 1 || num2 != 1 || num3 != 1 || num4 != 1)
		{
			return Math.Min(Math.Min(num, num2), Math.Min(num3, num4));
		}
		return 1;
	}

	public static int Ensure(int stapmW, int fastW, int slowW, int tctl, float[] pm)
	{
		if (!Ready)
		{
			return -1;
		}
		if (pm == null)
		{
			pm = PmTable(out var _);
		}
		if (pm != null && (Math.Abs(pm[0] - (float)stapmW) < 1f || Math.Abs(pm[0] - (float)fastW) < 1f) && Math.Abs(pm[2] - (float)fastW) < 1f && Math.Abs(pm[4] - (float)slowW) < 1f && (tctl <= 0 || (double)Math.Abs(pm[16] - (float)tctl) < 1.5))
		{
			return 0;
		}
		return SetLimits(stapmW, fastW, slowW, tctl);
	}

	public static int SetCoAll(int offset)
	{
		if (!HwInfo.SmuVerified)
		{
			return -9;
		}
		uint arg = (uint)((offset < 0) ? (1048576 + offset) : offset);
		return Send(76, arg);
	}

	public static int SendPsmu(byte msg, uint arg0)
	{
		if (!Ready)
		{
			return -1;
		}
		lock (lk)
		{
			if (!Lock())
			{
				return -2;
			}
			try
			{
				Exec("ioctl_send_smu_command", new long[7] { msg, arg0, 0L, 0L, 0L, 0L, 0L }, 6);
				return 1;
			}
			catch (Exception ex)
			{
				Err = ex.Message;
				return -5;
			}
			finally
			{
				Unlock();
			}
		}
	}

	public static int SendRsmu(byte msg, uint arg0)
	{
		if (!Ready || !HwInfo.SmuVerified)
		{
			return -1;
		}
		lock (lk)
		{
			if (!Lock())
			{
				return -2;
			}
			try
			{
				uint num = 0u;
				for (int i = 0; i < 8192; i++)
				{
					if ((num = Rd(61934208u)) != 0)
					{
						break;
					}
				}
				if (num == 0)
				{
					return -3;
				}
				Wr(61934208u, 0u);
				for (uint num2 = 0u; num2 < 6; num2++)
				{
					Wr(61934216 + num2 * 4, (num2 == 0) ? arg0 : 0u);
				}
				Wr(61934112u, msg);
				num = 0u;
				for (int j = 0; j < 8192; j++)
				{
					if ((num = Rd(61934208u)) != 0)
					{
						break;
					}
				}
				return (int)num;
			}
			catch
			{
				return -4;
			}
			finally
			{
				Unlock();
			}
		}
	}

	public static long[] SendPsmuRaw(byte msg, uint arg0)
	{
		if (!Ready)
		{
			return null;
		}
		lock (lk)
		{
			if (!Lock())
			{
				return null;
			}
			try
			{
				return Exec("ioctl_send_smu_command", new long[7] { msg, arg0, 0L, 0L, 0L, 0L, 0L }, 6);
			}
			catch (Exception ex)
			{
				Err = ex.Message;
				return null;
			}
			finally
			{
				Unlock();
			}
		}
	}

	public static int ApplyCo(int offset)
	{
		CoViaPsmu = false;
		return SetCoAll(offset);
	}

	public static int SetCoAllPsmu(int offset)
	{
		if (!HwInfo.SmuVerified)
		{
			return -9;
		}
		uint arg = (uint)((offset < 0) ? (1048576 + offset) : offset);
		return SendPsmu(93, arg);
	}
}
