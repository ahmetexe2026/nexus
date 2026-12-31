using System;
using System.Collections.Generic;
using System.Management;
using System.Threading;

namespace Nexus;

internal static class HpBios
{
	public const uint GM = 131080u;

	private static readonly object lk = new object();

	private static ManagementObject inst;

	private static ManagementClass dataCls;

	public static bool Available;

	public static string InitError = "";

	public static byte[] SysData;

	public static int MaxCpu = 55;

	public static int MaxGpu = 57;

	public static int MinCpu = 18;

	public static int MinGpu = 21;

	public static string FanTableHex = "";

	public static string LastErr = "";

	public static int DataMode = 0;

	public static bool MuxSupported
	{
		get
		{
			if (SysData != null && SysData.Length > 7)
			{
				return SysData[7] != 0;
			}
			return false;
		}
	}

	public static int ThermalPolicy
	{
		get
		{
			if (SysData == null || SysData.Length <= 3)
			{
				return -1;
			}
			return SysData[3];
		}
	}

	public static bool Init()
	{
		if (HwInfo.SimHas("nohp"))
		{
			InitError = "HP BIOS yok (sim)";
			return false;
		}
		try
		{
			Connect();
			if (inst == null)
			{
				InitError = "hpqBIntM örneği yok";
				return false;
			}
			HwInfo.Detect();
			// Okuma yolu modele bağlı: önce anakarta göre tanı, sonra BIOS'un bildirdiği yeteneklerle kesinleştir.
			HpModel.Detect(HwInfo.Board, HwInfo.Model, null);
			int num = Read(40u, 128, out var outData);
			if (num != 0)
			{
				outData = null;
			}
			HpModel.Detect(HwInfo.Board, HwInfo.Model, outData);
			bool ok = outData != null;
			if (!ok && (HpModel.IsVictus || HpModel.IsOmen))
			{
				// Eski BIOS'larda 0x28 yanıt vermeyebilir; fan hızı ya da tablosu okunuyorsa arayüz çalışıyor demektir.
				ok = (Read(45u, 128, out var lvl) == 0 && lvl != null) || (Read(47u, 128, out var tbl) == 0 && tbl != null);
			}
			if (!ok)
			{
				InitError = "Sistem verisi okunamadı (rc=" + num + ")";
				return false;
			}
			SysData = outData;
			ReadFanTable();
			InitError = "";
			Available = true;
			return true;
		}
		catch (Exception ex)
		{
			InitError = ex.Message;
			Available = false;
			return false;
		}
	}

	private static DateTime connectAt = DateTime.MinValue;

	private static int callErrors;

	// Metot giriş şablonları (çıkış boyutuna göre): her çağrıda WMI'dan yeniden istemek yerine kopyalanır.
	private static readonly Dictionary<int, ManagementBaseObject> inTemplates = new Dictionary<int, ManagementBaseObject>();

	private static void Connect()
	{
		connectAt = DateTime.UtcNow;
		ManagementScope managementScope = new ManagementScope("\\\\.\\root\\wmi");
		managementScope.Connect();
		ManagementObject found = null;
		using (ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("hpqBIntM"), null))
		{
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementClass.GetInstances().GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				found = (ManagementObject)managementObjectEnumerator.Current;
			}
		}
		ManagementClass managementClass2 = new ManagementClass(managementScope, new ManagementPath("hpqBDataIn"), null);
		lock (lk)
		{
			inst = found;
			dataCls = managementClass2;
			inTemplates.Clear();
			callErrors = 0;
		}
	}

	public static int Call(uint cmd, uint type, byte[] data, int outSize, out byte[] outData)
	{
		outData = null;
		if (inst == null || dataCls == null)
		{
			return -1;
		}
		lock (lk)
		{
			LastErr = "";
			// WMI hizmeti yeniden başladıysa eski nesneler bir daha çalışmaz: üst üste hatada bağlantı yenilenir.
			if (callErrors >= 3 && (DateTime.UtcNow - connectAt).TotalSeconds >= 30.0)
			{
				try
				{
					Connect();
				}
				catch
				{
				}
				if (inst == null || dataCls == null)
				{
					return -1;
				}
			}
			try
			{
				using ManagementObject managementObject = dataCls.CreateInstance();
				managementObject["Sign"] = new byte[4] { 83, 69, 67, 85 };
				managementObject["Command"] = cmd;
				managementObject["CommandType"] = type;
				byte[] array;
				if (data == null)
				{
					array = new byte[128];
					managementObject["Size"] = 0u;
				}
				else if (DataMode == 0)
				{
					array = (byte[])data.Clone();
					managementObject["Size"] = (uint)data.Length;
				}
				else
				{
					array = new byte[128];
					Array.Copy(data, array, Math.Min(128, data.Length));
					managementObject["Size"] = 128u;
				}
				managementObject["hpqBData"] = array;
				string methodName = "hpqBIOSInt" + outSize;
				if (!inTemplates.TryGetValue(outSize, out var template))
				{
					template = inst.GetMethodParameters(methodName);
					inTemplates[outSize] = template;
				}
				using ManagementBaseObject methodParameters = (ManagementBaseObject)template.Clone();
				methodParameters["InData"] = managementObject;
				using ManagementBaseObject managementBaseObject = inst.InvokeMethod(methodName, methodParameters, null);
				if (!(managementBaseObject["OutData"] is ManagementBaseObject managementBaseObject2))
				{
					return -2;
				}
				using (managementBaseObject2)
				{
					int result = Convert.ToInt32(managementBaseObject2["rwReturnCode"]);
					if (outSize > 0)
					{
						outData = managementBaseObject2["Data"] as byte[];
					}
					callErrors = 0;
					return result;
				}
			}
			catch (Exception ex)
			{
				LastErr = ex.GetType().Name + ": " + ex.Message;
				callErrors++;
				return -1;
			}
		}
	}

	// Salt okuma. Bazı BIOS'lar boş veriyi reddedip 4 sıfır baytla yanıt veriyor.
	private static int Read(uint type, int outSize, out byte[] outData)
	{
		int num = Call(131080u, type, null, outSize, out outData);
		if ((num != 0 || outData == null) && !HpModel.Tested)
		{
			num = Call(131080u, type, new byte[4], outSize, out outData);
		}
		return num;
	}

	private static int W(uint type, byte[] data)
	{
		byte[] outData;
		return Call(131080u, type, data, 0, out outData);
	}

	private static void ReadFanTable()
	{
		if (HpModel.MaxLevel > 0)
		{
			MaxCpu = MaxGpu = HpModel.MaxLevel;
		}
		if (HpModel.Percent)
		{
			// Yüzde kademeli modellerde tablo devir verir, kademe değil.
			MinCpu = MinGpu = 20;
			return;
		}
		if (Read(47u, 128, out var outData) != 0 || outData == null || outData.Length < 5)
		{
			return;
		}
		FanTableHex = U.Hex(outData, 48);
		int num = Math.Min(outData[1], (outData.Length - 2) / 3);
		int num2 = 0;
		int num3 = 0;
		int num4 = 255;
		int num5 = 255;
		for (int i = 0; i < num; i++)
		{
			int num6 = outData[2 + i * 3];
			int num7 = outData[3 + i * 3];
			num2 = Math.Max(num2, num6);
			num3 = Math.Max(num3, num7);
			if (num6 > 0)
			{
				num4 = Math.Min(num4, num6);
			}
			if (num7 > 0)
			{
				num5 = Math.Min(num5, num7);
			}
		}
		if (num2 >= 30 && num2 <= 80 && HpModel.MaxLevel == 0)
		{
			MaxCpu = num2;
		}
		if (num3 >= 30 && num3 <= 80 && HpModel.MaxLevel == 0)
		{
			MaxGpu = num3;
		}
		if (num4 >= 10 && num4 <= 35)
		{
			MinCpu = num4;
		}
		if (num5 >= 10 && num5 <= 35)
		{
			MinGpu = num5;
		}
	}

	public static void Trigger()
	{
		if (HpModel.TriggerByTable)
		{
			Read(47u, 128, out var _);
			return;
		}
		Read(16u, 4, out var _);
	}

	// 0x23: [0] kasa / kızılötesi sensör, [1] işlemci. Kasa sensörü CPU'dan 10-20°C düşük okur (8BD4: 36 / 44, SMU 51);
	// yalnızca [0] kullanılınca SMU'su okunamayan (Intel) modellerde fan eğrisi ve ısı koruması geç kalıyordu.
	public static int Temp()
	{
		return Math.Max(TempAt(0), TempAt(1));
	}

	public static int TempAt(byte sensor)
	{
		if (Call(131080u, 35u, new byte[4] { sensor, 0, 0, 0 }, 4, out var outData) != 0 || outData == null)
		{
			return -1;
		}
		if (outData[0] <= 5 || outData[0] >= 110)
		{
			return -1;
		}
		return outData[0];
	}

	// Takılı adaptör için BIOS'un hükmü: 1 yeterli, 2 yetersiz, 3 pil, 4 çalışmıyor, 5 USB-C, 0 / -1 bilinmiyor.
	public static int Adapter()
	{
		if (Call(1u, 15u, null, 4, out var outData) != 0 || outData == null || outData.Length < 1)
		{
			return -1;
		}
		return (sbyte)outData[0];
	}

	public static int SetCpuPower(byte pl1, byte pl2, byte concurrent)
	{
		if (!HpModel.Tested)
		{
			if (!HpModel.CpuPower)
			{
				return -3;
			}
			// 54/65/45 yalnızca 8BD4'te ölçüldü; diğer modellerde BIOS'un kendi değeri kullanılır.
			return W(41u, new byte[4] { 0, 0, 255, 255 });
		}
		return W(41u, new byte[4] { pl1, pl2, 255, concurrent });
	}

	public static byte ProfileConcurrent()
	{
		if (Read(40u, 128, out var outData) != 0 || outData == null || outData.Length < 9)
		{
			return byte.MaxValue;
		}
		if (outData[8] <= 0)
		{
			return byte.MaxValue;
		}
		return outData[8];
	}

	public static int SetThermal(byte mode)
	{
		Trigger();
		byte b = (mode == 1) ? HpModel.ThermalPerf : HpModel.ThermalDefault;
		return W(26u, new byte[4] { 255, b, 0, 0 });
	}

	public static bool GetGpuPower(out bool ctgp, out bool ppab, out byte dstate, out byte slow)
	{
		ctgp = (ppab = false);
		dstate = 1;
		slow = 0;
		if (Read(33u, 4, out var outData) != 0 || outData == null || outData.Length < 4)
		{
			return false;
		}
		ctgp = outData[0] != 0;
		ppab = outData[1] != 0;
		dstate = outData[2];
		slow = outData[3];
		return true;
	}

	private static readonly object wantLk = new object();

	private static bool wantSet;

	private static bool wantCtgp;

	private static bool wantPpab;

	private static DateTime wantAt;

	// NEXUS'un en son istediği GPU güç durumu (geri alınırsa yeniden yazmak için).
	public static bool GetGpuWant(out bool ctgp, out bool ppab, out DateTime at)
	{
		lock (wantLk)
		{
			ctgp = wantCtgp;
			ppab = wantPpab;
			at = wantAt;
			return wantSet;
		}
	}

	public static int SetGpuPower(bool ctgp, bool ppab)
	{
		lock (wantLk)
		{
			wantSet = true;
			wantCtgp = ctgp;
			wantPpab = ppab;
			wantAt = DateTime.Now;
		}
		if (!GetGpuPower(out var ctgp2, out var ppab2, out var dstate, out var slow) && !HpModel.Tested)
		{
			// Okunamıyorsa GPU'nun yavaşlama sıcaklığı bilinmiyor: 0 yazmak yerine hiç yazma.
			return -3;
		}
		int result = W(34u, new byte[4]
		{
			(byte)(ctgp ? 1u : 0u),
			(byte)(ppab ? 1u : 0u),
			1,
			slow
		});
		Thread.Sleep(200);
		if (GetGpuPower(out ctgp2, out ppab2, out dstate, out slow) && (ctgp2 != ctgp || ppab2 != ppab))
		{
			result = W(34u, new byte[4]
			{
				(byte)(ctgp ? 1u : 0u),
				(byte)(ppab ? 1u : 0u),
				1,
				slow
			});
		}
		return result;
	}

	public static bool GetFanRpm(out int cpu, out int gpu)
	{
		cpu = (gpu = -1);
		if (HpModel.Percent && Read(56u, 128, out var raw) == 0 && raw != null && raw.Length >= 4)
		{
			int a = raw[0] | (raw[1] << 8);
			int b = raw[2] | (raw[3] << 8);
			if (a > 8000 || b > 8000)
			{
				a = (raw[0] << 8) | raw[1];
				b = (raw[2] << 8) | raw[3];
			}
			if (a <= 8000 && b <= 8000)
			{
				cpu = a;
				gpu = b;
				return true;
			}
		}
		if (HpModel.Tacho && Tacho(0, out cpu) && Tacho(1, out gpu) && cpu + gpu > 0)
		{
			return true;
		}
		cpu = (gpu = -1);
		if (Read(45u, 128, out var outData) != 0 || outData == null || outData.Length < 2)
		{
			return !HpModel.Tested && Tacho(0, out cpu) && Tacho(1, out gpu);
		}
		cpu = LevelRpm(outData[0]);
		gpu = LevelRpm(outData[1]);
		return true;
	}

	// Yüzde kademeli modellerde devir bilinmez; tam hız ~6000 rpm sayılarak yaklaşık gösterilir.
	public static int LevelRpm(int level)
	{
		return level * (HpModel.Percent ? 60 : 100);
	}

	// 0x2D yanıtının ilk baytları (rapor için ham değer).
	public static string LevelHex()
	{
		return (Read(45u, 128, out var outData) == 0) ? U.Hex(outData, 4) : "-";
	}

	public static string LevelText(int level)
	{
		return HpModel.Percent ? ("%" + level) : (level * 100 + " rpm");
	}

	// Gerçek devir sayacı: yanıtın 2. ve 3. baytı devri verir.
	public static bool Tacho(byte fan, out int rpm)
	{
		rpm = -1;
		if (Call(131080u, 17u, new byte[1] { fan }, 4, out var outData) != 0 || outData == null || outData.Length < 4)
		{
			return false;
		}
		int num = (outData[2] << 8) | outData[3];
		if (num > 8000)
		{
			return false;
		}
		rpm = num;
		return true;
	}

	// Klavye aydınlatma türü: 0 renksiz, 1-2 dört bölge, 3 tuş başına, 4-5 tek bölge, -1 yok, -2 bilinmiyor.
	public static int KbdType()
	{
		if (Read(43u, 4, out var outData) != 0 || outData == null || outData.Length < 1)
		{
			return -2;
		}
		int num = (sbyte)outData[0];
		return (num >= -1 && num <= 5) ? num : (-2);
	}

	public static int FanMax(bool on)
	{
		return W(39u, new byte[4]
		{
			(byte)(on ? 1u : 0u),
			0,
			0,
			0
		});
	}

	public static int FanLevel(byte cpu, byte gpu)
	{
		return W(46u, new byte[4] { cpu, gpu, 0, 0 });
	}

	public static int GetGpuMode()
	{
		if (Call(1u, 82u, null, 4, out var outData) != 0 || outData == null)
		{
			return -1;
		}
		return outData[0];
	}

	public static int SetGpuMode(byte mode)
	{
		byte[] outData;
		return Call(2u, 82u, new byte[4] { mode, 0, 0, 0 }, 0, out outData);
	}

	public static bool? GetBatteryCare()
	{
		if (Call(131080u, 36u, new byte[4], 4, out var outData) != 0 || outData == null || outData.Length < 1)
		{
			return null;
		}
		return outData[0] == 1;
	}

	public static int SetBatteryCare(bool on)
	{
		return W(36u, new byte[4]
		{
			(byte)(on ? 1u : 0u),
			0,
			0,
			0
		});
	}

	public static string GetBiosSetting(string name)
	{
		try
		{
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("root\\HP\\InstrumentedBIOS", "SELECT CurrentValue FROM HP_BIOSEnumeration WHERE Name='" + name.Replace("'", "") + "'").Get().GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				return Convert.ToString(managementObject["CurrentValue"]);
			}
		}
		catch
		{
		}
		return null;
	}

	public static int SetBiosSetting(string name, string value)
	{
		try
		{
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("root\\HP\\InstrumentedBIOS", "SELECT * FROM HP_BIOSSettingInterface").Get().GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				ManagementBaseObject methodParameters = managementObject.GetMethodParameters("SetBIOSSetting");
				methodParameters["Name"] = name;
				methodParameters["Value"] = value;
				methodParameters["Password"] = "<utf-16/>";
				ManagementBaseObject managementBaseObject = managementObject.InvokeMethod("SetBIOSSetting", methodParameters, null);
				return Convert.ToInt32(managementBaseObject["Return"]);
			}
		}
		catch
		{
			return -1;
		}
		return -2;
	}

	public static int BatteryHealth()
	{
		try
		{
			double num = -1.0;
			double num2 = -1.0;
			foreach (ManagementObject item in new ManagementObjectSearcher("root\\wmi", "SELECT FullChargedCapacity FROM BatteryFullChargedCapacity").Get())
			{
				num = Convert.ToDouble(item["FullChargedCapacity"]);
			}
			foreach (ManagementObject item2 in new ManagementObjectSearcher("root\\wmi", "SELECT DesignedCapacity FROM BatteryStaticData").Get())
			{
				num2 = Convert.ToDouble(item2["DesignedCapacity"]);
			}
			return (num > 0.0 && num2 > 0.0) ? ((int)Math.Round(100.0 * num / num2)) : (-1);
		}
		catch
		{
			return -1;
		}
	}
}
