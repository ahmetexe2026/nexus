using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Nexus;

internal static class PowerCtl
{
	public static readonly Guid BAL = new Guid("381b4222-f694-41f0-9685-ff5bb260df2e");

	public static readonly Guid OV_EFF = new Guid("961cc777-2547-4f9d-8174-7d86181b8a7a");

	public static readonly Guid OV_BAL = Guid.Empty;

	public static readonly Guid OV_PERF = new Guid("ded574b5-45a0-4f42-8737-46345c09c238");

	private static readonly Guid SUB_PROC = new Guid("54533251-82be-4824-96c1-47b60b740d00");

	private static readonly Guid SUB_PCIE = new Guid("501a4d13-42af-4429-9fd1-a8218c268e20");

	private static readonly Guid ASPM = new Guid("ee12f906-d277-404b-b6da-e5fa1a576df5");

	private static readonly Guid BOOST = new Guid("be337238-0d82-4146-a960-4f3749d470c7");

	private static readonly Guid MINST = new Guid("893dee8e-2bef-41e0-89c6-b55d0929964c");

	private static readonly Guid MAXST = new Guid("bc5038f7-23e0-4960-96da-33abaf5935ec");

	private static readonly Guid FREQ = new Guid("75b0ae3f-bce0-45a7-8c89-c9611c25e100");

	private static readonly Guid FREQ1 = new Guid("75b0ae3f-bce0-45a7-8c89-c9611c25e101");

	private static readonly Guid EPP = new Guid("36687f9e-e3a5-4dbf-b1dc-15eb381c6863");

	private static readonly Guid EPP1 = new Guid("36687f9e-e3a5-4dbf-b1dc-15eb381c6864");

	private static readonly Guid MINCORES = new Guid("0cc5b647-c1df-4637-891a-dec35c318583");

	private static readonly Guid MINCORES1 = new Guid("0cc5b647-c1df-4637-891a-dec35c318584");

	private static readonly Guid BOOSTPOL = new Guid("45bcc044-d885-43e2-8605-ee0ec6e96b59");

	private static readonly Guid INCTHR = new Guid("06cadf0e-64ed-448a-8927-ce7bf90eb35d");

	private static readonly Guid INCTIME = new Guid("984cf492-3bed-4488-a8f9-4286c97bf5aa");

	private static readonly Guid LATHINT = new Guid("619b7505-003b-4e82-b7a6-4dd29c300971");

	private static readonly Guid IDLEDIS = new Guid("5d76a2ca-e8c0-402f-a133-2158492d58ad");

	public static Mode[] Modes = new Mode[4]
	{
		new Mode
		{
			Id = 0,
			Level = 1,
			Name = "Sessiz",
			Tag = "PİL · SERİN · SESSİZ",
			Accent = T.Blue,
			Desc = "Turbo kapalı, en fazla 3,4 GHz. CPU 20 W (pilde 2,5 GHz, 12 W), GPU temel güç, 60 W/72°C.",
			Spec = "3,4 GHz · 20 W · GPU 60 W/72°C",
			Boost = 0,
			Epp = 70,
			Min = 5,
			Aspm = 2,
			MinCores = -1,
			Overlay = OV_EFF,
			// 8BD4'te tavanı verimlilik kaplaması belirler (adaptörde 3,5, pilde 2,5 GHz; 30.12.2026: 3,45 ölçüldü).
			// Kaplaması bu değeri taşımayan bilgisayarda plan geçerli olur: yüzde sınırı taban hıza göre işlediğinden
			// eski %66, tabanı 2,6 GHz olan bir Intel'i 1,7 GHz'e indirirdi. Bu yüzden tavan doğrudan MHz ile verilir.
			MaxMhz = 3400,
			MaxMhzDc = 2500,
			CpuW = 20,
			CpuTctl = 80,
			GpuW = 60,
			GpuTctl = 72,
			Thermal = 0,
			Ctgp = false,
			Ppab = false
		},
		new Mode
		{
			Id = 1,
			Level = 2,
			Name = "Dengeli",
			Tag = "GÜNLÜK KULLANIM",
			Accent = T.Green,
			Desc = "Turbo kapalı, 3,0–3,8 GHz. CPU HP gücünde (pilde 15 W), 80°C. GPU 80 W/75°C.",
			Spec = "3,8 GHz · 80°C · GPU 80 W/75°C",
			Boost = 0,
			Epp = 50,
			Min = 79,
			Aspm = 1,
			MinCores = -1,
			Overlay = OV_BAL,
			MaxMhz = 3800,
			CpuW = 25,
			CpuTctl = 80,
			GpuW = 80,
			GpuTctl = 75,
			Thermal = 0,
			Ctgp = false,
			Ppab = true
		},
		new Mode
		{
			Id = 2,
			Level = 3,
			Name = "Performans",
			Tag = "OYUN · İÇERİK",
			Accent = T.Cyan,
			Desc = "Turbo açık, BIOS performans. CPU 45 W/80°C, GPU tam güç (cTGP + Dynamic Boost).",
			Spec = "Turbo · 45 W/80°C · GPU tam/83°C",
			Boost = 2,
			Epp = 15,
			Min = 72,
			Aspm = 0,
			MinCores = -1,
			Overlay = OV_PERF,
			CpuW = 45,
			CpuTctl = 80,
			GpuW = 0,
			GpuTctl = 83,
			Thermal = 1,
			Ctgp = true,
			Ppab = true
		},
		new Mode
		{
			Id = 3,
			Level = 4,
			Name = "Maksimum",
			Tag = "ADAPTÖR TAKILI OLMALI",
			Accent = T.Red,
			Desc = "Tüm çekirdekler tam hıza kilitli, CPU watt sınırı yok (100°C), GPU en yüksek saatte, fanlar MAX.",
			Spec = "Tam hız · 100°C · watt sınırı yok",
			Boost = 2,
			Epp = 0,
			Min = 100,
			Aspm = 0,
			MinCores = 100,
			Overlay = OV_PERF,
			CpuW = 0,
			CpuTctl = 100,
			GpuW = 0,
			GpuTctl = 100,
			Thermal = 1,
			Ctgp = true,
			Ppab = true,
			IdleOff = false
		}
	};

	public static Mode Aegis = new Mode
	{
		Id = 8,
		Level = 1,
		Name = "AEGIS",
		Tag = "PİL KALKANI",
		Accent = T.Amber,
		Desc = "",
		Spec = "",
		Boost = 0,
		Epp = 90,
		Min = 5,
		Aspm = 2,
		MinCores = -1,
		Overlay = OV_EFF,
		MaxMhz = 2500,
		CpuW = 10,
		CpuTctl = 55,
		GpuW = 40,
		GpuTctl = 65,
		Thermal = 0,
		Ctgp = false,
		Ppab = false
	};

	// Maksimum'un "watt sınırı yok" tanımı yalnızca ölçülen modelde doğru; başka bilgisayarda gerçek sınır yazılır.
	public static void Adapt()
	{
		HwInfo.Detect();
		HpModel.Detect(HwInfo.Board, HwInfo.Model, null);
		if (HpModel.Tested)
		{
			return;
		}
		if (HwInfo.LowPower)
		{
			Modes[2].CpuW = 25;
			Modes[2].Desc = "Turbo açık, BIOS performans. CPU 25 W/80°C, GPU tam güç.";
			Modes[2].Spec = "Turbo · 25 W/80°C · GPU tam";
			Modes[3].Desc = "Tüm çekirdekler uyanık, CPU en fazla 35 W (95°C), GPU en yüksek saatte, fanlar MAX.";
			Modes[3].Spec = "Turbo · 35 W/95°C · GPU tam";
			return;
		}
		Modes[3].Desc = "Tüm çekirdekler uyanık, CPU en fazla 65 W (95°C), GPU en yüksek saatte, fanlar MAX.";
		Modes[3].Spec = "Turbo · 65 W/95°C · GPU tam";
	}

	private static readonly Guid SUB_WIFI = new Guid("19cbb8fa-5279-450e-9fac-8a3d5fedd0c1");

	private static readonly Guid WIFIPS = new Guid("12bbebe6-58d6-4636-95bb-3217ef867c1a");

	private static bool ready;

	private const string PlanPrefix = "6f4a1c00-0d1e-4b7a-9c3a-";

	// NEXUS devreye girmeden önce etkin olan plan (çıkışta buna dönülür); bilinmiyorsa Empty.
	public static Guid PrevPlan = Guid.Empty;

	private static readonly Guid SUB_VIDEO = new Guid("7516b95f-f776-4464-8c53-06167f40cc99");

	private static readonly Guid BRIGHT = new Guid("aded5e82-b909-4619-9949-f5d71dac0bcb");

	public static Guid PlanGuid(int i)
	{
		return new Guid("6f4a1c00-0d1e-4b7a-9c3a-00000000000" + (i + 1));
	}

	private static void EnsurePlans()
	{
		if (ready)
		{
			return;
		}
		string text = U.Run("powercfg.exe", "/list").ToLowerInvariant();
		for (int i = 0; i < Modes.Length; i++)
		{
			string text2 = PlanGuid(i).ToString();
			if (!text.Contains(text2))
			{
				U.Run("powercfg.exe", string.Concat("/duplicatescheme ", BAL, " ", text2));
			}
			if (!text.Contains(text2) || text.Contains("ghost"))
			{
				U.Run("powercfg.exe", "/changename " + text2 + " \"NEXUS " + Modes[i].Name + "\" \"NEXUS Performans Merkezi\"");
			}
		}
		string text3 = PlanGuid(Aegis.Id).ToString();
		if (!text.Contains(text3))
		{
			U.Run("powercfg.exe", string.Concat("/duplicatescheme ", BAL, " ", text3));
			U.Run("powercfg.exe", "/changename " + text3 + " \"NEXUS AEGIS\" \"NEXUS pil kalkani\"");
		}
		Guid[] array = new Guid[7] { BOOST, EPP, EPP1, BOOSTPOL, FREQ, FREQ1, MINCORES };
		foreach (Guid guid in array)
		{
			int hidden = Sys.ReadDword(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\Power\\PowerSettings\\" + SUB_PROC + "\\" + guid, "Attributes", 0);
			if ((hidden & 1) == 0)
			{
				continue;
			}
			Vault.Touch("attr|" + guid, "D:" + hidden, "D:0");
			U.Run("powercfg.exe", string.Concat("-attributes ", SUB_PROC, " ", guid, " -ATTRIB_HIDE"));
		}
		ready = true;
	}

	private static void W(Guid plan, Guid sub, Guid setting, int v)
	{
		if (v >= 0)
		{
			Native.PowerWriteACValueIndex(IntPtr.Zero, ref plan, ref sub, ref setting, (uint)v);
			Native.PowerWriteDCValueIndex(IntPtr.Zero, ref plan, ref sub, ref setting, (uint)v);
		}
	}

	private static void WMhz(Guid plan, Mode m)
	{
		Guid sub = SUB_PROC;
		foreach (Guid g in new Guid[2] { FREQ, FREQ1 })
		{
			Guid setting = g;
			Native.PowerWriteACValueIndex(IntPtr.Zero, ref plan, ref sub, ref setting, (uint)m.MaxMhz);
			Native.PowerWriteDCValueIndex(IntPtr.Zero, ref plan, ref sub, ref setting, (uint)m.DcMhz);
		}
	}

	private static void CopyFromBalanced(Guid plan, Guid sub, Guid setting)
	{
		try
		{
			Guid bal = BAL;
			if (PowerReadACValueIndex(IntPtr.Zero, ref bal, ref sub, ref setting, out var ac) == 0)
			{
				Native.PowerWriteACValueIndex(IntPtr.Zero, ref plan, ref sub, ref setting, ac);
			}
			if (PowerReadDCValueIndex(IntPtr.Zero, ref bal, ref sub, ref setting, out var dc) == 0)
			{
				Native.PowerWriteDCValueIndex(IntPtr.Zero, ref plan, ref sub, ref setting, dc);
			}
		}
		catch
		{
		}
	}

	private static void KeepBrightness(Guid target)
	{
		try
		{
			if (PowerGetActiveScheme(IntPtr.Zero, out var guid) != 0 || guid == IntPtr.Zero)
			{
				return;
			}
			Guid scheme = (Guid)Marshal.PtrToStructure(guid, typeof(Guid));
			LocalFree(guid);
			if (!(scheme == target))
			{
				Guid sub = SUB_VIDEO;
				Guid setting = BRIGHT;
				if (PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting, out var v) == 0)
				{
					Native.PowerWriteACValueIndex(IntPtr.Zero, ref target, ref sub, ref setting, v);
				}
				if (PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting, out var v2) == 0)
				{
					Native.PowerWriteDCValueIndex(IntPtr.Zero, ref target, ref sub, ref setting, v2);
				}
			}
		}
		catch
		{
		}
	}

	private const string OverlayKey = "SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes";

	// Windows güç modu kaplaması (overlay) adaptör ve pil için ayrı tutulur.
	// PowerSetActiveOverlayScheme yalnızca o anki güç kaynağının değerini değiştirir;
	// diğer kaynağın değeri eski haliyle kalır. Bu yüzden önce API ile o anki kaynak
	// yazılır, sonra Windows'un iki kaynak için sakladığı değerler (AC ve DC) aynı
	// kaplamaya ayarlanır; adaptör takılıp çıkarıldığında da doğru kaplama gelir.
	private static void SetOverlay(Guid overlay)
	{
		try
		{
			Native.PowerSetActiveOverlayScheme(ref overlay);
		}
		catch
		{
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(OverlayKey, writable: true);
			if (registryKey == null)
			{
				return;
			}
			string value = overlay.ToString("D");
			string[] array = new string[2] { "ActiveOverlayAcPowerScheme", "ActiveOverlayDcPowerScheme" };
			foreach (string name in array)
			{
				// Yalnızca Windows'un zaten tuttuğu değerler güncellenir; eski sürümlerde yeni değer oluşturulmaz.
				object current = registryKey.GetValue(name);
				if (current != null && !string.Equals(current.ToString(), value, StringComparison.OrdinalIgnoreCase))
				{
					registryKey.SetValue(name, value, RegistryValueKind.String);
				}
			}
		}
		catch
		{
		}
	}

	public static string Apply(Mode m)
	{
		try
		{
			EnsurePlans();
			Guid scheme = PlanGuid(m.Id);
			W(scheme, SUB_PROC, BOOST, m.Boost);
			W(scheme, SUB_PROC, MINST, m.Min);
			W(scheme, SUB_PROC, MAXST, m.MaxPct);
			WMhz(scheme, m);
			W(scheme, SUB_PROC, EPP, m.Epp);
			W(scheme, SUB_PROC, EPP1, m.Epp);
			W(scheme, SUB_PROC, MINCORES, m.MinCores);
			W(scheme, SUB_PROC, MINCORES1, m.MinCores);
			W(scheme, SUB_PCIE, ASPM, m.Aspm);
			W(scheme, SUB_PROC, IDLEDIS, m.IdleOff ? 1 : 0);
			W(scheme, SUB_WIFI, WIFIPS, 0);
			if (m.Id == 2 || m.Id == 3)
			{
				W(scheme, SUB_PROC, BOOSTPOL, 100);
				W(scheme, SUB_PROC, INCTHR, 10);
				W(scheme, SUB_PROC, INCTIME, 1);
				W(scheme, SUB_PROC, LATHINT, 100);
			}
			else
			{
				// Sessiz / Dengeli / AEGIS: agresif turbo ayarları yazılmaz; daha önce
				// yanlışlıkla yazılmış değerler Windows "Dengeli" planının değerlerine döndürülür.
				CopyFromBalanced(scheme, SUB_PROC, BOOSTPOL);
				CopyFromBalanced(scheme, SUB_PROC, INCTHR);
				CopyFromBalanced(scheme, SUB_PROC, INCTIME);
				CopyFromBalanced(scheme, SUB_PROC, LATHINT);
			}
			Guid active = ActivePlan();
			if (active != Guid.Empty && !IsOurs(active))
			{
				PrevPlan = active;
				Vault.NotePlan(active);
			}
			KeepBrightness(scheme);
			uint num = Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme);
			if (num != 0)
			{
				ready = false;
				return "Güç planı etkinleştirilemedi (kod " + num + ")";
			}
			SetOverlay(m.Overlay);
			return null;
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	[DllImport("powrprof.dll")]
	private static extern uint PowerGetActiveScheme(IntPtr root, out IntPtr guid);

	[DllImport("powrprof.dll")]
	private static extern uint PowerReadACValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, out uint v);

	[DllImport("powrprof.dll")]
	private static extern uint PowerReadDCValueIndex(IntPtr root, ref Guid scheme, ref Guid sub, ref Guid setting, out uint v);

	[DllImport("kernel32.dll")]
	private static extern IntPtr LocalFree(IntPtr p);

	private static bool IsOurs(Guid g)
	{
		return g.ToString().StartsWith(PlanPrefix, StringComparison.OrdinalIgnoreCase);
	}

	private static Guid ActivePlan()
	{
		if (PowerGetActiveScheme(IntPtr.Zero, out var p) != 0 || p == IntPtr.Zero)
		{
			return Guid.Empty;
		}
		Guid g = (Guid)Marshal.PtrToStructure(p, typeof(Guid));
		LocalFree(p);
		return g;
	}

	// Çıkış: etkin plan NEXUS'unsa önceki plana (yoksa Windows Dengeli) dön. Kullanıcının seçtiği başka plana dokunma.
	public static void Release()
	{
		try
		{
			if (!IsOurs(ActivePlan()))
			{
				return;
			}
			Guid scheme = (PrevPlan != Guid.Empty) ? PrevPlan : BAL;
			KeepBrightness(scheme);
			if (Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme) != 0)
			{
				scheme = BAL;
				Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme);
			}
			SetOverlay(OV_BAL);
		}
		catch
		{
		}
	}

	public static string Verify(Mode m)
	{
		try
		{
			Guid scheme = PlanGuid(m.Id);
			Guid guid = Guid.Empty;
			if (PowerGetActiveScheme(IntPtr.Zero, out var guid2) == 0 && guid2 != IntPtr.Zero)
			{
				guid = (Guid)Marshal.PtrToStructure(guid2, typeof(Guid));
				LocalFree(guid2);
			}
			string text = null;
			Guid sub = SUB_PROC;
			Guid setting = MAXST;
			Guid setting2 = MINST;
			Guid setting3 = FREQ;
			PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting, out var v);
			PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting, out var v2);
			PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting2, out var v3);
			PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting2, out var v4);
			PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting3, out var v5);
			PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting3, out var v6);
			Guid setting4 = BOOST;
			uint num = PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting4, out var v7);
			PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting4, out var v8);
			if (num != 0)
			{
				ready = false;
				string text2 = Apply(m);
				return "plan bulunamadı, yeniden oluşturuldu" + ((text2 != null) ? (" (" + text2 + ")") : "");
			}
			if (v != m.MaxPct || v2 != m.MaxPct || v5 != m.MaxMhz || v6 != m.DcMhz || v3 != m.Min || v4 != m.Min || v7 != m.Boost || v8 != m.Boost)
			{
				W(scheme, SUB_PROC, MAXST, m.MaxPct);
				WMhz(scheme, m);
				W(scheme, SUB_PROC, MINST, m.Min);
				W(scheme, SUB_PROC, BOOST, m.Boost);
				text = "plan ayarları değişmişti";
			}
			if (m.Id == 3)
			{
				uint num2 = (m.IdleOff ? 1u : 0u);
				Guid setting5 = EPP;
				Guid setting6 = IDLEDIS;
				PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting5, out var v9);
				PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting5, out var v10);
				PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting6, out var v11);
				PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref sub, ref setting6, out var v12);
				if (v9 != m.Epp || v10 != m.Epp || v11 != num2 || v12 != num2)
				{
					W(scheme, SUB_PROC, EPP, m.Epp);
					W(scheme, SUB_PROC, EPP1, m.Epp);
					W(scheme, SUB_PROC, IDLEDIS, (int)num2);
					text = "plan ayarları değişmişti";
				}
			}
			if (guid != scheme || text != null)
			{
				KeepBrightness(scheme);
				if (Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme) != 0)
				{
					ready = false;
					string text3 = Apply(m);
					return "plan etkinleştirilemedi, yeniden oluşturuldu" + ((text3 != null) ? (" (" + text3 + ")") : "");
				}
				if (guid != scheme)
				{
					text = ((text == null) ? "" : (text + ", ")) + "etkin plan başka bir plana geçmişti";
				}
			}
			return text;
		}
		catch
		{
			return null;
		}
	}

	public static void Force(Mode m, bool on)
	{
		try
		{
			EnsurePlans();
			Guid scheme = PlanGuid(m.Id);
			W(scheme, SUB_PROC, MINST, on ? 100 : m.Min);
			W(scheme, SUB_PROC, MAXST, on ? 100 : m.MaxPct);
			W(scheme, SUB_PROC, EPP, (!on) ? m.Epp : 0);
			W(scheme, SUB_PROC, EPP1, (!on) ? m.Epp : 0);
			W(scheme, SUB_PROC, BOOST, on ? 2 : m.Boost);
			if (m.Id == 3)
			{
				W(scheme, SUB_PROC, MINCORES, on ? 100 : m.MinCores);
				W(scheme, SUB_PROC, MINCORES1, on ? 100 : m.MinCores);
			}
			W(scheme, SUB_PROC, IDLEDIS, m.IdleOff ? 1 : 0);
			KeepBrightness(scheme);
			Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme);
		}
		catch
		{
		}
	}

	public static void RepairBalanced()
	{
		Guid bAL = BAL;
		foreach (KeyValuePair<Guid, uint> kv in new KeyValuePair<Guid, uint>[4] { new KeyValuePair<Guid, uint>(MINST, 5u), new KeyValuePair<Guid, uint>(MAXST, 100u), new KeyValuePair<Guid, uint>(FREQ, 0u), new KeyValuePair<Guid, uint>(FREQ1, 0u) })
		{
			Guid sub = SUB_PROC;
			Guid setting = kv.Key;
			if (PowerReadACValueIndex(IntPtr.Zero, ref bAL, ref sub, ref setting, out var ac) == 0 && PowerReadDCValueIndex(IntPtr.Zero, ref bAL, ref sub, ref setting, out var dc) == 0)
			{
				Vault.Touch("bal|" + kv.Key, ac + "," + dc, kv.Value + "," + kv.Value);
			}
		}
		W(bAL, SUB_PROC, MINST, 5);
		W(bAL, SUB_PROC, MAXST, 100);
		W(bAL, SUB_PROC, FREQ, 0);
		W(bAL, SUB_PROC, FREQ1, 0);
	}

	// Geri alma: adaptör ve pil için kullanıcının ayrı ayrı seçtiği güç modları yazılır.
	// Kayıt defterindeki yere yalnızca SYSTEM yazabildiği için Windows 11'in kendi işlevleri kullanılır;
	// onlar yoksa (Windows 10) yalnızca o anki kaynağın değeri geri alınabilir.
	public static void SetOverlayRaw(Guid ac, Guid dc)
	{
		try
		{
			Guid now = U.OnAc() ? ac : dc;
			Native.PowerSetActiveOverlayScheme(ref now);
			Native.PowerSetUserConfiguredACPowerMode(ref ac);
			Native.PowerSetUserConfiguredDCPowerMode(ref dc);
		}
		catch (EntryPointNotFoundException)
		{
		}
		catch (Exception ex)
		{
			Program.LogError("Windows güç modu geri alınamadı", ex);
		}
	}

	// Planlar silindi: bir sonraki mod seçiminde yeniden oluşturulsun.
	public static void Forget()
	{
		ready = false;
	}
}
