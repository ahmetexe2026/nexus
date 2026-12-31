using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Nexus;

internal static class NvDrs
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int CreateD(out IntPtr s);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int SessD(IntPtr s);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int ProfD(IntPtr s, out IntPtr p);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int GetD(IntPtr s, IntPtr p, uint id, IntPtr setting);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int SetD(IntPtr s, IntPtr p, IntPtr setting);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int RestoreD(IntPtr s, IntPtr p, uint id);

	private const int SZ = 12320;

	private const int VER = 77856;

	private const int OFF_ID = 4100;

	private const int OFF_TYPE = 4104;

	private const int OFF_CUR = 8220;

	public static readonly uint[] Ids = new uint[6] { 274197361u, 8102046u, 13510289u, 11041231u, 277041154u, 11306135u };

	public static readonly uint[] Vals = new uint[6] { 1u, 1u, 20u, 138504007u, 0u, 4294967295u };

	public static readonly string[] Names = new string[6] { "Güç yönetimi: maksimum performans", "Düşük gecikme: açık", "Doku filtreleme: yüksek performans", "Dikey eşitleme: kapalı", "Kare hızı sınırı: kapalı", "Gölgelendirici önbelleği: sınırsız" };

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern IntPtr QI(uint id);

	private static T2 F<T2>(uint id) where T2 : class
	{
		IntPtr intPtr = QI(id);
		if (!(intPtr == IntPtr.Zero))
		{
			return Marshal.GetDelegateForFunctionPointer(intPtr, typeof(T2)) as T2;
		}
		return null;
	}

	private static string With(Func<IntPtr, IntPtr, string> body, bool save)
	{
		if (!NvOc.Init())
		{
			return "NVAPI yok";
		}
		CreateD createD = F<CreateD>(110417198u);
		SessD sessD = F<SessD>(3671707640u);
		SessD sessD2 = F<SessD>(928890219u);
		SessD sessD3 = F<SessD>(4240211476u);
		ProfD profD = F<ProfD>(1635516319u);
		if (createD == null || sessD == null || sessD2 == null || profD == null)
		{
			return "DRS fonksiyonları yok";
		}
		if (createD(out var s) != 0)
		{
			return "DRS oturumu açılamadı";
		}
		try
		{
			if (sessD2(s) != 0)
			{
				return "DRS ayarları yüklenemedi";
			}
			if (profD(s, out var p) != 0)
			{
				return "Genel profil bulunamadı";
			}
			string text = body(s, p);
			if (text == null && save)
			{
				int num = sessD3(s);
				if (num != 0)
				{
					return "Kaydedilemedi (" + num + ")";
				}
			}
			return text;
		}
		finally
		{
			sessD(s);
		}
	}

	public static uint[] Read(out string err)
	{
		uint[] cur = new uint[Ids.Length];
		for (int i = 0; i < cur.Length; i++)
		{
			cur[i] = 3735928559u;
		}
		GetD get = F<GetD>(1941930808u);
		err = With((IntPtr s, IntPtr p) =>
		{
			IntPtr intPtr = Marshal.AllocHGlobal(12320);
			try
			{
				for (int j = 0; j < Ids.Length; j++)
				{
					for (int k = 0; k < 12320; k += 4)
					{
						Marshal.WriteInt32(intPtr, k, 0);
					}
					Marshal.WriteInt32(intPtr, 0, 77856);
					if (get(s, p, Ids[j], intPtr) == 0)
					{
						cur[j] = (uint)Marshal.ReadInt32(intPtr, 8220);
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return (string)null;
		}, save: false);
		return cur;
	}

	public static int Matching()
	{
		uint[] array = Read(out var err);
		if (err != null)
		{
			return -1;
		}
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == Vals[i])
			{
				num++;
			}
		}
		return num;
	}

	public static string Apply()
	{
		string[] before = ReadState();
		if (before != null)
		{
			Vault.Touch("nvdrs", string.Join(",", before), "nexus");
		}
		SetD set = F<SetD>(1467863554u);
		return With((IntPtr s, IntPtr p) =>
		{
			IntPtr intPtr = Marshal.AllocHGlobal(12320);
			try
			{
				for (int i = 0; i < Ids.Length; i++)
				{
					for (int j = 0; j < 12320; j += 4)
					{
						Marshal.WriteInt32(intPtr, j, 0);
					}
					Marshal.WriteInt32(intPtr, 0, 77856);
					Marshal.WriteInt32(intPtr, 4100, (int)Ids[i]);
					Marshal.WriteInt32(intPtr, 4104, 0);
					Marshal.WriteInt32(intPtr, 8220, (int)Vals[i]);
					int num = set(s, p, intPtr);
					if (num != 0)
					{
						return Names[i] + " ayarlanamadı (" + num + ")";
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return (string)null;
		}, save: true);
	}

	public static string Restore()
	{
		RestoreD rs = F<RestoreD>(1408251934u);
		return With((IntPtr s, IntPtr p) =>
		{
			for (int i = 0; i < Ids.Length; i++)
			{
				rs(s, p, Ids[i]);
			}
			return (string)null;
		}, save: true);
	}

	private const int OFF_PREDEF = 4112;

	// Her ayar için "-" (sürücü varsayılanı) ya da profildeki değer.
	public static string[] ReadState()
	{
		string[] state = new string[Ids.Length];
		GetD get = F<GetD>(1941930808u);
		string err = (get == null) ? "yok" : With((IntPtr s, IntPtr p) =>
		{
			IntPtr intPtr = Marshal.AllocHGlobal(SZ);
			try
			{
				for (int i = 0; i < Ids.Length; i++)
				{
					for (int j = 0; j < SZ; j += 4)
					{
						Marshal.WriteInt32(intPtr, j, 0);
					}
					Marshal.WriteInt32(intPtr, 0, VER);
					bool ok = get(s, p, Ids[i], intPtr) == 0 && Marshal.ReadInt32(intPtr, OFF_PREDEF) == 0;
					state[i] = ok ? ((uint)Marshal.ReadInt32(intPtr, OFF_CUR)).ToString() : "-";
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return (string)null;
		}, save: false);
		return (err == null) ? state : null;
	}

	// null: dokunma, "-": sürücü varsayılanı, sayı: o değer.
	public static string RestoreState(string[] want)
	{
		RestoreD rs = F<RestoreD>(1408251934u);
		return With((IntPtr s, IntPtr p) =>
		{
			for (int i = 0; i < Ids.Length && i < want.Length; i++)
			{
				if (want[i] == "-")
				{
					rs(s, p, Ids[i]);
				}
				else if (want[i] != null && uint.TryParse(want[i], out var v))
				{
					string text = SetOne(s, p, i, v);
					if (text != null)
					{
						return text;
					}
				}
			}
			return (string)null;
		}, save: true);
	}

	private static string SetOne(IntPtr s, IntPtr p, int i, uint value)
	{
		SetD set = F<SetD>(1467863554u);
		IntPtr intPtr = Marshal.AllocHGlobal(SZ);
		try
		{
			for (int j = 0; j < SZ; j += 4)
			{
				Marshal.WriteInt32(intPtr, j, 0);
			}
			Marshal.WriteInt32(intPtr, 0, VER);
			Marshal.WriteInt32(intPtr, OFF_ID, (int)Ids[i]);
			Marshal.WriteInt32(intPtr, OFF_TYPE, 0);
			Marshal.WriteInt32(intPtr, OFF_CUR, (int)value);
			int num = set(s, p, intPtr);
			return (num == 0) ? null : (Names[i] + " ayarlanamadı (" + num + ")");
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static string Dump()
	{
		GetD get = F<GetD>(1941930808u);
		StringBuilder sb = new StringBuilder();
		string text = With((IntPtr s, IntPtr p) =>
		{
			IntPtr intPtr = Marshal.AllocHGlobal(12320);
			try
			{
				for (int i = 0; i < Ids.Length; i++)
				{
					for (int j = 0; j < 12320; j += 4)
					{
						Marshal.WriteInt32(intPtr, j, 0);
					}
					Marshal.WriteInt32(intPtr, 0, 77856);
					int num = get(s, p, Ids[i], intPtr);
					sb.AppendLine(string.Format("  0x{0:X8} r={1} '{2}' cur=0x{3:X}", Ids[i], num, (num == 0) ? Marshal.PtrToStringUni(new IntPtr(intPtr.ToInt64() + 4)) : "", (uint)Marshal.ReadInt32(intPtr, 8220)));
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return (string)null;
		}, save: false);
		if (text == null)
		{
			return sb.ToString();
		}
		return text;
	}
}
