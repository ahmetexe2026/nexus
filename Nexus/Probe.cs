using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace Nexus;

internal static class Probe
{
	private static StringBuilder sb = new StringBuilder();

	private static byte[] P(string name, uint cmd, uint type, byte[] data, int outSize)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int num = HpBios.Call(cmd, type, data, outSize, out var outData);
		sb.AppendLine(string.Format("{0,-22} cmd=0x{1:X} type=0x{2:X2} in={3} out={4} -> rc={5} {6}ms data=[{7}] {8}", name, cmd, type, (data == null) ? "null" : data.Length.ToString(), outSize, num, stopwatch.ElapsedMilliseconds, U.Hex(outData, 16), HpBios.LastErr));
		if (num != 0)
		{
			return null;
		}
		return outData;
	}

	public static void Run(string path)
	{
		sb.AppendLine("PROBE NEXUS " + DateTime.Now);
		Process[] processesByName = Process.GetProcessesByName("NEXUS");
		foreach (Process process in processesByName)
		{
			if (process.Id != Process.GetCurrentProcess().Id)
			{
				try
				{
					process.Kill();
					process.WaitForExit(3000);
					sb.AppendLine("calisan uygulama kapatildi");
				}
				catch
				{
				}
			}
			process.Dispose();
		}
		sb.AppendLine("init=" + HpBios.Init() + " " + HpBios.InitError);
		try
		{
			ManagementClass managementClass = new ManagementClass(new ManagementScope("\\\\.\\root\\wmi"), new ManagementPath("hpqBIntM"), null);
			foreach (ManagementObject instance in managementClass.GetInstances())
			{
				sb.AppendLine("instance=" + instance["InstanceName"]);
			}
			foreach (MethodData method in managementClass.Methods)
			{
				sb.AppendLine("  method " + method.Name);
			}
			ManagementClass managementClass2 = new ManagementClass(new ManagementScope("\\\\.\\root\\wmi"), new ManagementPath("hpqBDataIn"), null);
			foreach (PropertyData property in managementClass2.Properties)
			{
				sb.AppendLine(string.Concat("  in.", property.Name, " : ", property.Type, property.IsArray ? "[]" : ""));
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine("meta err " + ex.Message);
		}
		byte[] data = new byte[4];
		uint cmd = 131080u;
		byte[] data2;
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "fix2") > 0)
		{
			uint cmd2 = 131080u;
			sb.AppendLine("--- Fan MAX rampasi (15 sn)");
			HpBios.Trigger();
			P("fanmax ON", cmd2, 39u, new byte[4] { 1, 0, 0, 0 }, 0);
			for (int j = 0; j < 8; j++)
			{
				Thread.Sleep(2000);
				HpBios.GetFanRpm(out var cpu, out var gpu);
				sb.AppendLine("  " + (j + 1) * 2 + " sn: CPU " + cpu + " / GPU " + gpu);
			}
			data2 = new byte[4];
			P("fanmax OFF", cmd2, 39u, data2, 0);
			HpBios.FanLevel(0, 0);
			sb.AppendLine("--- Pil bakim 0x24");
			P("get", cmd2, 36u, new byte[4], 4);
			P("set 1", cmd2, 36u, new byte[4] { 1, 0, 0, 0 }, 0);
			Thread.Sleep(500);
			P("get", cmd2, 36u, new byte[4], 4);
			P("get null", cmd2, 36u, null, 4);
			P("get 128", cmd2, 36u, null, 128);
			P("set 1 (out4)", cmd2, 36u, new byte[4] { 1, 0, 0, 0 }, 4);
			P("get", cmd2, 36u, new byte[4], 4);
			P("set 0x50 (80)", cmd2, 36u, new byte[4] { 80, 0, 0, 0 }, 0);
			P("get", cmd2, 36u, new byte[4], 4);
			data2 = new byte[4];
			P("set 0", cmd2, 36u, data2, 0);
			P("get", cmd2, 36u, new byte[4], 4);
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("root\\HP\\InstrumentedBIOS", "SELECT * FROM HP_BIOSSettingInterface").Get())
				{
					sb.AppendLine("HP_BIOSSettingInterface var: " + item["InstanceName"]);
				}
			}
			catch (Exception ex2)
			{
				sb.AppendLine("SettingInterface: " + ex2.Message);
			}
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "selftest") > 0)
		{
			int pass = 0;
			int fail = 0;
			Action<string, bool, string> action = (string name, bool ok, string detail) =>
			{
				if (ok)
				{
					pass++;
				}
				else
				{
					fail++;
				}
				sb.AppendLine((ok ? "[OK]   " : "[HATA] ") + name + ((detail != null && detail.Length > 0) ? ("  —  " + detail) : ""));
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
			};
			sb.AppendLine(string.Concat("=== NEXUS TAM TEST ", DateTime.Now, " ==="));
			sb.AppendLine("yedek: " + Backup.Create());
			action("HP BIOS WMI", HpBios.Available, HpBios.InitError);
			CoreFreq.BaseMhz = 3801.0;
			CoreFreq.Prepare();
			bool fanRpm = HpBios.GetFanRpm(out var cpu2, out var gpu2);
			action("Fan RPM okuma", fanRpm, "CPU " + cpu2 + " / GPU " + gpu2 + " rpm · tablo maks " + HpBios.MaxCpu * 100 + "/" + HpBios.MaxGpu * 100);
			FanCtl.Reset();
			FanCtl.Tick(1, 50, 50, new int[5] { 45, 55, 65, 75, 85 }, new int[5] { 25, 35, 55, 75, 100 }, -1.0);
			int cpu3 = 0;
			int gpu3 = 0;
			for (int num = 0; num < 9; num++)
			{
				if (cpu3 >= 4500 && gpu3 >= 4500)
				{
					break;
				}
				Thread.Sleep(2000);
				HpBios.GetFanRpm(out cpu3, out gpu3);
			}
			action("Fan MAX" + (U.OnAc() ? "" : " (pilde)"), cpu3 >= 4500 && gpu3 >= 4500, "CPU " + cpu3 + " / GPU " + gpu3 + " rpm");
			FanCtl.Reset();
			HpBios.FanMax(on: false);
			HpBios.Trigger();
			HpBios.FanLevel(30, 30);
			Thread.Sleep(8000);
			HpBios.GetFanRpm(out var cpu4, out var gpu4);
			action("Fan manuel 3000 rpm", Math.Abs(cpu4 - 3000) <= 500 && Math.Abs(gpu4 - 3000) <= 500, "CPU " + cpu4 + " / GPU " + gpu4 + " rpm");
			HpBios.FanLevel(0, 0);
			action("Fan otomatiğe dönüş", HpBios.FanMax(on: false) == 0, "");
			for (int num2 = 0; num2 < 4; num2++)
			{
				Mode mode = PowerCtl.Modes[num2];
				string text = PowerCtl.Apply(mode);
				HpBios.SetThermal(mode.Thermal);
				HpBios.SetGpuPower(mode.Ctgp, mode.Ppab);
				Thread.Sleep(1500);
				bool gpuPower = HpBios.GetGpuPower(out var ctgp, out var ppab, out var _, out var _);
				string text2 = U.Run("powercfg.exe", "/getactivescheme");
				string input = U.Run("powercfg.exe", "/query SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 be337238-0d82-4146-a960-4f3749d470c7");
				Match match = Regex.Match(input, "Current AC Power Setting Index: 0x([0-9a-f]+)", RegexOptions.IgnoreCase);
				action("Mod " + mode.Name, text == null && gpuPower && ctgp == mode.Ctgp && ppab == mode.Ppab && text2.ToLowerInvariant().Contains(PowerCtl.PlanGuid(num2).ToString()), "cTGP " + ctgp + " DB " + ppab + " · NVIDIA limit " + Nvml.PowerLimit().ToString("0") + " W · boost " + (match.Success ? match.Groups[1].Value.TrimStart('0') : "?") + ((text != null) ? (" · " + text) : ""));
			}
			string text3 = NvOc.Set(50, 100);
			NvOc.Get(out var coreMhz, out var memMhz);
			action("GPU OC yaz/oku", text3 == null && coreMhz == 50 && memMhz == 100, "çekirdek +" + coreMhz + " bellek +" + memMhz);
			NvOc.Set(0, 0);
			NvOc.Get(out coreMhz, out memMhz);
			action("GPU OC sıfırla", coreMhz == 0 && memMhz == 0, "");
			int num3 = NvDrs.Matching();
			action("NVIDIA genel 3D ayarları", num3 >= 0, num3 + "/" + NvDrs.Ids.Length + " optimum");
			float[] array = (RyzenSmu.Init() ? RyzenSmu.PmTable(out var _) : null);
			action("CPU SMU / PM tablosu", array != null && array[17] > 20f && array[17] < 110f, (array != null) ? ("sıcaklık " + array[17].ToString("0") + "°C · " + array[3].ToString("0.0") + " W · limit " + array[0].ToString("0") + "/" + array[2].ToString("0") + "/" + array[4].ToString("0") + " W") : RyzenSmu.Err);
			Thread.Sleep(2000);
			bool stop = false;
			Thread thread = new Thread(() =>
			{
				double num52 = 1.0;
				while (!stop)
				{
					num52 = Math.Sqrt(num52 + 1.5);
				}
			});
			thread.IsBackground = true;
			thread.Start();
			Thread.Sleep(1500);
			CoreFreq.Max();
			Thread.Sleep(1500);
			double num4 = CoreFreq.Max();
			stop = true;
			action("En hızlı çekirdek frekansı (tek çekirdek yük)", num4 > 4000.0, (num4 / 1000.0).ToString("0.00") + " GHz");
			bool flag = Kbd.Init();
			Color[] array2 = (flag ? Kbd.Read() : null);
			action("Klavye okuma", flag && array2 != null, (array2 != null) ? ("#" + array2[0].R.ToString("X2") + array2[0].G.ToString("X2") + array2[0].B.ToString("X2")) : "");
			if (flag)
			{
				int num5 = Kbd.Set(new Color[4]
				{
					Color.Red,
					Color.Red,
					Color.Red,
					Color.Red
				});
				Color[] array3 = Kbd.Read();
				action("Klavye renk yaz (kırmızı)", num5 == 0 && array3 != null && array3[0].R == byte.MaxValue && array3[0].G == 0, "");
				ref Color reference = ref KbFx.Base[0];
				reference = Color.FromArgb(255, 0, 85);
				ref Color reference2 = ref KbFx.Base[1];
				reference2 = Color.FromArgb(0, 180, 255);
				KbFx.Bright = 100;
				KbFx.Speed = 60;
				string[] array4 = new string[13]
				{
					"Sabit", "Nefes", "Döngü", "İki Renk", "", "Kalp", "Flaş", "Ateş", "Polis", "Okyanus",
					"Mum", "CPU Sıcaklık", "GPU Sıcaklık"
				};
				int[] array5 = new int[12]
				{
					0, 1, 5, 6, 3, 2, 7, 10, 9, 8,
					11, 12
				};
				foreach (int num6 in array5)
				{
					int num7 = 0;
					int num8 = 0;
					Color color = Color.Empty;
					Stopwatch stopwatch = Stopwatch.StartNew();
					bool flag2 = false;
					try
					{
						while (stopwatch.ElapsedMilliseconds < 2500)
						{
							Color color2 = KbFx.Frame(num6, stopwatch.Elapsed.TotalSeconds, out var sleep);
							if (color2.ToArgb() != color.ToArgb())
							{
								Kbd.Set(new Color[4] { color2, color2, color2, color2 });
								num7++;
								num8++;
								color = color2;
							}
							Thread.Sleep(sleep);
						}
					}
					catch
					{
						flag2 = true;
					}
					bool flag3 = num6 != 0 && num6 != 11 && num6 != 12;
					action("Efekt " + array4[num6], !flag2 && (flag3 ? (num8 >= 5) : (num8 >= 1)), num8 + " farklı renk yazıldı");
				}
				action("Klavye eski renge dönüş", array2 != null && Kbd.Set(array2) == 0, "");
			}
			string biosSetting = HpBios.GetBiosSetting("Adaptive Battery Extender");
			string biosSetting2 = HpBios.GetBiosSetting("Adaptive Battery Extender Status");
			action("Pil: HP Adaptive Battery Extender okuma", biosSetting != null, biosSetting + " / " + biosSetting2 + " · sağlık %" + HpBios.BatteryHealth());
			action("AI: adaptör + oyun → Maksimum", MainForm.AiDecide(ac: true, 100, 2, 0, 0, selfFg: false, "cs2", full: true, -1, 40.0, 80.0, out var why) == 3, why);
			action("AI: pilde oyun → Performans", MainForm.AiDecide(ac: false, 70, 3, 0, 0, selfFg: false, "cs2", full: true, -1, 40.0, 80.0, out why) == 2, why);
			action("AI: pil %15 → Sessiz", MainForm.AiDecide(ac: false, 15, 3, 9, 0, selfFg: false, "cs2", full: true, -1, 90.0, 90.0, out why) == 0, why);
			action("AI: yoğun iş → Performans", MainForm.AiDecide(ac: true, 100, 0, 6, 0, selfFg: false, "blender", full: false, -1, 80.0, 20.0, out why) == 2, why);
			action("AI: boşta → Dengeli", MainForm.AiDecide(ac: true, 100, 0, 0, 25, selfFg: false, "chrome", full: false, -1, 5.0, 2.0, out why) == 1, why);
			action("AI: öğrenilen uygulama", MainForm.AiDecide(ac: true, 100, 0, 0, 0, selfFg: false, "chrome", full: false, 2, 10.0, 5.0, out why) == 2, why);
			action("AI: panel açıkken dokunmaz", MainForm.AiDecide(ac: true, 100, 0, 9, 0, selfFg: true, "OmenPerformans", full: false, -1, 90.0, 90.0, out why) == -1, why);
			action("AI: kararsızlıkta bekler", MainForm.AiDecide(ac: true, 100, 1, 2, 3, selfFg: false, "chrome", full: false, -1, 30.0, 10.0, out why) == -1, why);
			HpBios.FanMax(on: false);
			HpBios.FanLevel(0, 0);
			PowerCtl.Apply(PowerCtl.Modes[1]);
			HpBios.SetThermal(0);
			HpBios.SetGpuPower(ctgp: false, ppab: true);
			sb.AppendLine("=== SONUÇ: " + pass + " başarılı, " + fail + " hatalı ===");
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "bat") > 0)
		{
			sb.AppendLine("--- pil (salt okuma)");
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\HP\\InstrumentedBIOS", "SELECT Name,CurrentValue,PossibleValues FROM HP_BIOSEnumeration");
				int num9 = 0;
				foreach (ManagementObject item2 in managementObjectSearcher.Get())
				{
					num9++;
					string text4 = Convert.ToString(item2["Name"]);
					if (Regex.IsMatch(text4, "Batt|Charg|Health|Power|Fan|Boost", RegexOptions.IgnoreCase))
					{
						sb.AppendLine(string.Concat("  BIOS: ", text4, " = ", item2["CurrentValue"], "  [", string.Join("|", ((string[])item2["PossibleValues"]) ?? new string[0]), "]"));
					}
				}
				sb.AppendLine("InstrumentedBIOS ayar sayisi: " + num9);
			}
			catch (Exception ex3)
			{
				sb.AppendLine("InstrumentedBIOS: " + ex3.Message);
			}
			P("batcare get null/4", 131080u, 36u, null, 4);
			P("batcare get 4/4", 131080u, 36u, new byte[4], 4);
			P("batcare get null/128", 131080u, 36u, null, 128);
			P("charge mode 0x2B r", 1u, 43u, null, 4);
			P("charge mode 0x2B r128", 1u, 43u, null, 128);
			P("battery query 0x07", 1u, 7u, null, 128);
			try
			{
				foreach (ManagementObject item3 in new ManagementObjectSearcher("root\\wmi", "SELECT * FROM BatteryFullChargedCapacity").Get())
				{
					sb.AppendLine("full=" + item3["FullChargedCapacity"]);
				}
				foreach (ManagementObject item4 in new ManagementObjectSearcher("root\\wmi", "SELECT * FROM BatteryStaticData").Get())
				{
					sb.AppendLine("design=" + item4["DesignedCapacity"]);
				}
				foreach (ManagementObject item5 in new ManagementObjectSearcher("root\\wmi", "SELECT * FROM BatteryStatus").Get())
				{
					sb.AppendLine(string.Concat("status remaining=", item5["RemainingCapacity"], " charging=", item5["Charging"], " rate=", item5["ChargeRate"]));
				}
			}
			catch (Exception ex4)
			{
				sb.AppendLine("pil wmi: " + ex4.Message);
			}
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "co") > 0)
		{
			sb.AppendLine("--- Curve Optimizer testi");
			sb.AppendLine("RyzenSMU init=" + RyzenSmu.Init() + " " + RyzenSmu.Err);
			if (!RyzenSmu.Ready)
			{
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
					return;
				}
				catch
				{
					return;
				}
			}
			string value = Regex.Match(U.Run("powercfg.exe", "/getactivescheme"), "[0-9a-f]{8}-[0-9a-f-]{27}").Value;
			Guid scheme = PowerCtl.PlanGuid(3);
			Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme);
			HpBios.SetThermal(1);
			HpBios.FanMax(on: true);
			PerformanceCounter performanceCounter = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
			performanceCounter.NextValue();
			Func<ulong> work = () =>
			{
				ulong num52 = 1469598103934665603uL;
				double num53 = 1.0;
				for (int k = 0; k < 400000; k++)
				{
					num52 = (num52 ^ (ulong)k) * 1099511628211L;
					num53 = Math.Sqrt(num53 * 1.0000001 + (double)k) * 0.5 + 1.0;
				}
				return num52 ^ (ulong)BitConverter.DoubleToInt64Bits(num53);
			};
			ulong refv = work();
			bool flag4 = Array.IndexOf(Environment.GetCommandLineArgs(), "psmu") > 0;
			int[] array6 = (flag4 ? new int[3] { 0, -15, 0 } : new int[3] { 0, -10, -20 });
			if (flag4)
			{
				sb.AppendLine("MP1 0x4C(0) rc=" + RyzenSmu.SetCoAll(0));
				int num10 = RyzenSmu.SetCoAllPsmu(0);
				sb.AppendLine("PSMU 0x5D(0) rc=" + num10 + " " + ((num10 == 1) ? "" : RyzenSmu.Err));
				if (num10 != 1)
				{
					HpBios.FanMax(on: false);
					HpBios.FanLevel(0, 0);
					if (value.Length > 0)
					{
						U.Run("powercfg.exe", "/setactive " + value);
					}
					try
					{
						File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
						return;
					}
					catch
					{
						return;
					}
				}
			}
			int[] array5 = array6;
			foreach (int num11 in array5)
			{
				int num12 = (flag4 ? RyzenSmu.SetCoAllPsmu(num11) : RyzenSmu.SetCoAll(num11));
				sb.AppendLine("CO " + num11 + " uygulandi rc=" + num12);
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
				Thread.Sleep(1500);
				bool stop2 = false;
				int errors = 0;
				long iters = 0L;
				List<Thread> list = new List<Thread>();
				for (int num13 = 0; num13 < Environment.ProcessorCount; num13++)
				{
					Thread thread2 = new Thread(() =>
					{
						while (!stop2)
						{
							if (work() != refv)
							{
								Interlocked.Increment(ref errors);
							}
							Interlocked.Increment(ref iters);
						}
					});
					thread2.IsBackground = true;
					thread2.Priority = ThreadPriority.BelowNormal;
					thread2.Start();
					list.Add(thread2);
				}
				performanceCounter.NextValue();
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 0.0;
				int num17 = 0;
				for (int num18 = 1; num18 <= 30; num18++)
				{
					Thread.Sleep(1000);
					double num19 = (double)(3801f * performanceCounter.NextValue()) / 100.0;
					if (num18 > 10)
					{
						float[] array7 = RyzenSmu.PmTable(out var _);
						if (array7 != null)
						{
							num14 += num19;
							num15 += (double)array7[1];
							num16 += (double)array7[17];
							num17++;
						}
					}
				}
				stop2 = true;
				foreach (Thread item6 in list)
				{
					item6.Join(3000);
				}
				sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "SONUC CO {0,3}: {1:0} MHz, {2:0.0} W, {3:0.0} C, hesap {4}, HATA {5}", num11, num14 / (double)Math.Max(1, num17), num15 / (double)Math.Max(1, num17), num16 / (double)Math.Max(1, num17), iters, errors));
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
				if (errors > 0)
				{
					sb.AppendLine("Hata bulundu: daha derin CO denenmiyor.");
					break;
				}
				Thread.Sleep(12000);
			}
			sb.AppendLine("CO 0 (stok) geri yuklendi rc=" + (flag4 ? RyzenSmu.SetCoAllPsmu(0) : RyzenSmu.SetCoAll(0)));
			HpBios.FanMax(on: false);
			HpBios.FanLevel(0, 0);
			if (value.Length > 0)
			{
				U.Run("powercfg.exe", "/setactive " + value);
			}
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "smu") > 0)
		{
			sb.AppendLine("yedek: " + Backup.Create());
			sb.AppendLine("RyzenSMU init=" + RyzenSmu.Init() + " " + RyzenSmu.Err);
			if (!RyzenSmu.Ready)
			{
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
					return;
				}
				catch
				{
					return;
				}
			}
			sb.AppendLine("codename=" + RyzenSmu.CodeName() + " smuver=0x" + RyzenSmu.SmuVersion().ToString("X"));
			float[] array8 = RyzenSmu.PmTable(out var version3);
			sb.AppendLine("pm version=0x" + version3.ToString("X") + ((array8 == null) ? " OKUNAMADI" : ""));
			if (array8 == null)
			{
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
					return;
				}
				catch
				{
					return;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int num20 = 0; num20 < 24; num20++)
			{
				stringBuilder.Append(num20 + "=" + array8[num20].ToString("0.##", CultureInfo.InvariantCulture) + " ");
			}
			sb.AppendLine("pm[0..23]: " + stringBuilder);
			float num21 = array8[0];
			float num22 = array8[2];
			float num23 = array8[4];
			float num24 = array8[16];
			sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "ORIJINAL: STAPM {0:0.0} W, Fast {1:0.0} W, Slow {2:0.0} W, Tctl(idx16) {3:0.0}", num21, num22, num23, num24));
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
			string value2 = Regex.Match(U.Run("powercfg.exe", "/getactivescheme"), "[0-9a-f]{8}-[0-9a-f-]{27}").Value;
			Guid scheme2 = PowerCtl.PlanGuid(3);
			Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme2);
			HpBios.SetThermal(1);
			HpBios.FanMax(on: true);
			PerformanceCounter performanceCounter2 = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
			performanceCounter2.NextValue();
			double num25 = 3801.0;
			for (int num26 = 0; num26 < 2; num26++)
			{
				string text5 = ((num26 == 0) ? "VARSAYILAN" : "54/65/54 W, Tctl 95");
				if (num26 == 1)
				{
					int num27 = RyzenSmu.SetLimits(54, 65, 54, 95);
					Thread.Sleep(1000);
					float[] array9 = RyzenSmu.PmTable(out version3);
					sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "SET rc={0} -> STAPM {1:0.0} Fast {2:0.0} Slow {3:0.0} Tctl {4:0.0}", num27, array9[0], array9[2], array9[4], array9[16]));
				}
				bool stop3 = false;
				List<Thread> list2 = new List<Thread>();
				for (int num28 = 0; num28 < Environment.ProcessorCount; num28++)
				{
					Thread thread3 = new Thread(() =>
					{
						double num52 = 1.0001;
						while (!stop3)
						{
							for (int k = 0; k < 100000; k++)
							{
								num52 = num52 * 1.0000001 + 1E-07;
							}
						}
					});
					thread3.IsBackground = true;
					thread3.Priority = ThreadPriority.BelowNormal;
					thread3.Start();
					list2.Add(thread3);
				}
				performanceCounter2.NextValue();
				double num29 = 0.0;
				int num30 = 0;
				for (int num31 = 1; num31 <= 30; num31++)
				{
					Thread.Sleep(1000);
					double num32 = num25 * (double)performanceCounter2.NextValue() / 100.0;
					if (num31 > 8)
					{
						num29 += num32;
						num30++;
					}
					if (num31 % 5 == 0)
					{
						float[] array10 = RyzenSmu.PmTable(out version3);
						if (array10 != null)
						{
							sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "  [{0}] {1,2}sn {2:0} MHz | STAPM {3:0.0}/{4:0.0} W  Fast {5:0.0}/{6:0.0} W  Slow {7:0.0}/{8:0.0} W  idx16 {9:0.0} idx17 {10:0.0}", text5, num31, num32, array10[1], array10[0], array10[3], array10[2], array10[5], array10[4], array10[16], array10[17]));
						}
					}
				}
				stop3 = true;
				foreach (Thread item7 in list2)
				{
					item7.Join(2000);
				}
				sb.AppendLine($"SONUC {text5}: ortalama {num29 / (double)Math.Max(1, num30):0} MHz");
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
				if (num26 == 0)
				{
					Thread.Sleep(15000);
				}
			}
			int num33 = RyzenSmu.SetLimits((int)Math.Round(num21), (int)Math.Round(num22), (int)Math.Round(num23), (num24 > 60f && num24 < 106f) ? ((int)Math.Round(num24)) : 0);
			float[] array11 = RyzenSmu.PmTable(out version3);
			sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "GERI ALINDI rc={0} -> STAPM {1:0.0} Fast {2:0.0} Slow {3:0.0} Tctl {4:0.0}", num33, array11[0], array11[2], array11[4], array11[16]));
			HpBios.FanMax(on: false);
			HpBios.FanLevel(0, 0);
			if (value2.Length > 0)
			{
				U.Run("powercfg.exe", "/setactive " + value2);
			}
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "cpu") > 0)
		{
			string text6 = Backup.Create();
			sb.AppendLine("yedek: " + text6);
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
			string value3 = Regex.Match(U.Run("powercfg.exe", "/getactivescheme"), "[0-9a-f]{8}-[0-9a-f-]{27}").Value;
			Guid scheme3 = PowerCtl.PlanGuid(3);
			Native.PowerSetActiveScheme(IntPtr.Zero, ref scheme3);
			HpBios.SetThermal(1);
			HpBios.FanMax(on: true);
			PerformanceCounter performanceCounter3 = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
			performanceCounter3.NextValue();
			double num34 = 3801.0;
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
				num34 = Convert.ToDouble(registryKey.GetValue("~MHz", 3801));
			}
			catch
			{
			}
			bool flag5 = Array.IndexOf(Environment.GetCommandLineArgs(), "ov") > 0;
			byte[][] array12 = new byte[2][]
			{
				new byte[4] { 0, 0, 255, 255 },
				new byte[4] { 54, 65, 255, 45 }
			};
			string[] array13 = (flag5 ? new string[2] { "kaydirici DENGELI", "kaydirici EN IYI PERF" } : new string[2] { "BIOS varsayilan", "54/65 W" });
			sb.AppendLine("AMD PMF: " + U.Run("sc.exe", "query amdpmf").Contains("RUNNING") + " / pmf2: " + U.Run("sc.exe", "query amdpmf2").Contains("RUNNING"));
			for (int num35 = 0; num35 < array12.Length; num35++)
			{
				int num36;
				byte[] outData;
				if (flag5)
				{
					Guid overlay = ((num35 == 0) ? PowerCtl.OV_BAL : PowerCtl.OV_PERF);
					num36 = (int)Native.PowerSetActiveOverlayScheme(ref overlay);
					HpBios.Call(131080u, 41u, new byte[4] { 0, 0, 255, 255 }, 0, out outData);
				}
				else
				{
					num36 = HpBios.Call(131080u, 41u, array12[num35], 0, out outData);
				}
				Thread.Sleep(2000);
				double num37 = 0.0;
				int num38 = 0;
				int num39 = 0;
				double num40 = 99999.0;
				double num41 = 0.0;
				bool stop4 = false;
				List<Thread> list3 = new List<Thread>();
				for (int num42 = 0; num42 < Environment.ProcessorCount; num42++)
				{
					Thread thread4 = new Thread(() =>
					{
						double num52 = 1.0001;
						while (!stop4)
						{
							for (int k = 0; k < 100000; k++)
							{
								num52 = num52 * 1.0000001 + 1E-07;
							}
						}
					});
					thread4.IsBackground = true;
					thread4.Priority = ThreadPriority.BelowNormal;
					thread4.Start();
					list3.Add(thread4);
				}
				performanceCounter3.NextValue();
				for (int num43 = 0; num43 < 30; num43++)
				{
					Thread.Sleep(1000);
					double num44 = num34 * (double)performanceCounter3.NextValue() / 100.0;
					int num45 = HpBios.Temp();
					if (num43 >= 10)
					{
						num37 += num44;
						num38++;
						num40 = Math.Min(num40, num44);
						num41 = Math.Max(num41, num44);
					}
					num39 = Math.Max(num39, num45);
					if (num43 % 5 == 4)
					{
						sb.AppendLine($"  [{array13[num35]}] {num43 + 1,2}sn  {num44:0} MHz  {num45} C");
					}
				}
				stop4 = true;
				foreach (Thread item8 in list3)
				{
					item8.Join(2000);
				}
				sb.AppendLine($"SONUC {array13[num35]} (rc={num36}): ort {num37 / (double)Math.Max(1, num38):0} MHz (min {num40:0}, maks {num41:0}), maks sicaklik {num39} C");
				try
				{
					File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
				if (num35 < array12.Length - 1)
				{
					Thread.Sleep(20000);
				}
			}
			HpBios.Call(131080u, 41u, new byte[4] { 0, 0, 255, 255 }, 0, out var _);
			HpBios.FanMax(on: false);
			HpBios.FanLevel(0, 0);
			if (value3.Length > 0)
			{
				U.Run("powercfg.exe", "/setactive " + value3);
			}
			sb.AppendLine("geri alindi, plan=" + value3);
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "kb") > 0)
		{
			sb.AppendLine("--- klavye testi");
			sb.AppendLine("LightStudio durduruldu: " + Sys.PauseLightStudio());
			Thread.Sleep(1500);
			P("kbtype", 131081u, 1u, null, 4);
			P("hasBacklight", 131081u, 6u, null, 4);
			P("brightness get", 131081u, 4u, null, 4);
			byte[] array14 = P("color get 128", 131081u, 2u, null, 128);
			sb.AppendLine("renk tablosu: " + U.Hex(array14, 64));
			P("platform info", 131080u, 43u, null, 128);
			if (array14 != null && array14.Length >= 128)
			{
				byte[][] array15 = new byte[3][]
				{
					new byte[3] { 255, 0, 0 },
					new byte[3] { 0, 255, 0 },
					new byte[3] { 0, 0, 255 }
				};
				string[] array16 = new string[3] { "KIRMIZI", "YESIL", "MAVI" };
				for (int num46 = 0; num46 < 3; num46++)
				{
					byte[] array17 = (byte[])array14.Clone();
					for (int num47 = 0; num47 < 4; num47++)
					{
						array17[25 + num47 * 3] = array15[num46][0];
						array17[26 + num47 * 3] = array15[num46][1];
						array17[27 + num47 * 3] = array15[num46][2];
					}
					array17[1] = array15[num46][0];
					array17[2] = array15[num46][1];
					array17[3] = array15[num46][2];
					P("color set " + array16[num46], 131081u, 3u, array17, 0);
					Thread.Sleep(3000);
					sb.AppendLine("  geri okuma: " + U.Hex(P("color get", 131081u, 2u, null, 128), 40));
				}
				for (int num48 = 0; num48 < 4; num48++)
				{
					byte[] array18 = (byte[])array14.Clone();
					for (int num49 = 0; num49 < 12; num49++)
					{
						array18[25 + num49] = 0;
					}
					array18[25 + num48 * 3] = byte.MaxValue;
					array18[26 + num48 * 3] = byte.MaxValue;
					array18[27 + num48 * 3] = byte.MaxValue;
					P("bolge " + (num48 + 1) + " beyaz", 131081u, 3u, array18, 0);
					Thread.Sleep(1500);
				}
				P("color set ESKI", 131081u, 3u, array14, 0);
			}
			P("backlight ON", 131081u, 5u, new byte[4] { 228, 0, 0, 0 }, 0);
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			}
			catch
			{
			}
			Sys.ResumeLightStudio();
			try
			{
				File.WriteAllText(path, sb.ToString() + "LightStudio geri baslatildi\r\n", Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "oc") > 0)
		{
			sb.AppendLine("--- NVAPI OC yazma testi");
			sb.AppendLine("once: get=" + NvOc.Get(out var coreMhz2, out var memMhz2) + " core=" + coreMhz2 + " mem=" + memMhz2);
			sb.AppendLine("set(+50,+100) -> " + (NvOc.Set(50, 100) ?? "OK"));
			sb.AppendLine("sonra: get=" + NvOc.Get(out coreMhz2, out memMhz2) + " core=" + coreMhz2 + " mem=" + memMhz2);
			sb.AppendLine("set(0,0) -> " + (NvOc.Set(0, 0) ?? "OK"));
			sb.AppendLine("son: get=" + NvOc.Get(out coreMhz2, out memMhz2) + " core=" + coreMhz2 + " mem=" + memMhz2);
			sb.AppendLine("--- NVIDIA genel ayarlar (DRS)");
			sb.AppendLine("once:\r\n" + NvDrs.Dump());
			sb.AppendLine("apply -> " + (NvDrs.Apply() ?? "OK"));
			sb.AppendLine("sonra:\r\n" + NvDrs.Dump());
			sb.AppendLine("eslesen=" + NvDrs.Matching() + "/" + NvDrs.Ids.Length);
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "pl") > 0)
		{
			sb.AppendLine("--- CPU guc limiti testi (0x29)");
			P("thermal perf", cmd, 26u, new byte[4] { 255, 1, 0, 0 }, 0);
			Thread.Sleep(800);
			byte[] array19 = P("sysdata", cmd, 40u, null, 128);
			byte b = (byte)((array19 != null) ? array19[8] : 0);
			sb.AppendLine("orijinal byte5(PL4)=" + ((array19 != null) ? array19[5] : (-1)) + " byte8(CPU+GPU)=" + b);
			P("PL ff,ff,ff,45", cmd, 41u, new byte[4] { 255, 255, 255, 45 }, 0);
			Thread.Sleep(800);
			P("sysdata", cmd, 40u, null, 128);
			P("PL 0,0,ff,45", cmd, 41u, new byte[4] { 0, 0, 255, 45 }, 0);
			Thread.Sleep(800);
			P("sysdata", cmd, 40u, null, 128);
			P("PL 54,65,ff,ff", cmd, 41u, new byte[4] { 54, 65, 255, 255 }, 0);
			Thread.Sleep(800);
			P("sysdata", cmd, 40u, null, 128);
			P("PL varsayilan 0,0,ff,ff", cmd, 41u, new byte[4] { 0, 0, 255, 255 }, 0);
			if (b > 0)
			{
				P("PL concurrent geri " + b, cmd, 41u, new byte[4] { 255, 255, 255, b }, 0);
			}
			Thread.Sleep(800);
			P("sysdata son", cmd, 40u, null, 128);
			P("temp", cmd, 35u, data, 4);
			try
			{
				File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
				return;
			}
			catch
			{
				return;
			}
		}
		sb.AppendLine("--- veri modu testi");
		HpBios.DataMode = 0;
		P("fanmaxget exact4", cmd, 38u, data, 4);
		HpBios.DataMode = 1;
		P("fanmaxget pad128", cmd, 38u, data, 4);
		HpBios.DataMode = 0;
		byte[] array20 = P("probe exact ok?", cmd, 38u, data, 4);
		if (array20 == null)
		{
			HpBios.DataMode = 1;
			sb.AppendLine("exact basarisiz -> pad128 kullaniliyor");
		}
		sb.AppendLine("--- fan MAX");
		P("trigger", cmd, 16u, null, 4);
		P("fanmax ON", cmd, 39u, new byte[4] { 1, 0, 0, 0 }, 0);
		for (int num50 = 0; num50 < 4; num50++)
		{
			Thread.Sleep(2000);
			P("  rpm", cmd, 45u, null, 128);
			P("  fanmaxget", cmd, 38u, null, 4);
		}
		data2 = new byte[4];
		P("fanmax OFF", cmd, 39u, data2, 0);
		sb.AppendLine("--- fan seviyesi 30/30");
		P("trigger", cmd, 16u, null, 4);
		P("fanlevel 30/30", cmd, 46u, new byte[2] { 30, 30 }, 0);
		for (int num51 = 0; num51 < 4; num51++)
		{
			Thread.Sleep(2000);
			P("  rpm", cmd, 45u, null, 128);
		}
		P("fanlevel 30/30 (4B)", cmd, 46u, new byte[4] { 30, 30, 0, 0 }, 0);
		Thread.Sleep(2500);
		P("  rpm", cmd, 45u, null, 128);
		data2 = new byte[4];
		P("fanlevel 0/0 oto", cmd, 46u, data2, 0);
		sb.AppendLine("--- GPU gucu");
		byte[] array21 = P("gpupow get", cmd, 33u, null, 4);
		byte b2 = (byte)((array21 != null) ? array21[3] : 87);
		P("gpupow SET 1,1,1", cmd, 34u, new byte[4] { 1, 1, 1, b2 }, 0);
		Thread.Sleep(500);
		P("gpupow get", cmd, 33u, null, 4);
		sb.AppendLine("smi: " + U.Run(U.Smi() ?? "nvidia-smi.exe", "--query-gpu=power.limit,enforced.power.limit,power.default_limit,power.max_limit --format=csv,noheader").Trim());
		sb.AppendLine("--- termal mod");
		P("thermal perf 0x01", cmd, 26u, new byte[4] { 255, 1, 0, 0 }, 0);
		Thread.Sleep(1500);
		sb.AppendLine("smi: " + U.Run(U.Smi() ?? "nvidia-smi.exe", "--query-gpu=power.limit,enforced.power.limit --format=csv,noheader").Trim());
		P("gpupow get", cmd, 33u, null, 4);
		P("mux read", 1u, 82u, null, 4);
		sb.AppendLine("--- eski testler");
		P("sysdata null/128", cmd, 40u, null, 128);
		P("sysdata 4/128", cmd, 40u, data, 128);
		P("fancount null/4", cmd, 16u, null, 4);
		P("fancount 4/4", cmd, 16u, data, 4);
		P("fancount null/128", cmd, 16u, null, 128);
		P("vS fanget null/128", cmd, 45u, null, 128);
		P("vS fanget 4/128", cmd, 45u, data, 128);
		P("vS fanget 1/128", cmd, 45u, new byte[1], 128);
		P("vS fanget null/4", cmd, 45u, null, 4);
		data2 = new byte[1];
		P("fanspd0 1/4", cmd, 17u, data2, 4);
		P("fanspd1 1/4", cmd, 17u, new byte[1] { 1 }, 4);
		data2 = new byte[4];
		P("fanspd0 4/128", cmd, 17u, data2, 128);
		P("fanlvlV2 null/128", cmd, 55u, null, 128);
		P("fanrpm38 null/128", cmd, 56u, null, 128);
		P("fantable null/128", cmd, 47u, null, 128);
		P("fantable 4/128", cmd, 47u, data, 128);
		P("fanmaxget null/4", cmd, 38u, null, 4);
		P("fanmaxget 4/4", cmd, 38u, data, 4);
		P("gpupow null/4", cmd, 33u, null, 4);
		P("gpupow 4/4", cmd, 33u, data, 4);
		P("gpupow null/128", cmd, 33u, null, 128);
		P("temp null/4", cmd, 35u, null, 4);
		P("temp 4/4", cmd, 35u, data, 4);
		P("mux read null/4", 1u, 82u, null, 4);
		P("mux read 4/4", 1u, 82u, data, 4);
		P("mux read null/128", 1u, 82u, null, 128);
		P("adapter null/4", 1u, 15u, null, 4);
		P("kbtype null/4", 131081u, 1u, null, 4);
		P("fantable", cmd, 47u, null, 128);
		sb.AppendLine("fantable full: " + U.Hex(P("fantable", cmd, 47u, null, 128), 128));
		data2 = new byte[4];
		P("fanmax OFF son", cmd, 39u, data2, 0);
		data2 = new byte[4];
		P("fanlevel 0/0 son", cmd, 46u, data2, 0);
		sb.AppendLine("--- nvapi get=" + NvOc.Get(out var coreMhz3, out var memMhz3) + " core=" + coreMhz3 + " mem=" + memMhz3);
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
		}
		catch
		{
		}
	}
}
