using System;
using System.Text;
using System.Threading;

namespace Nexus;

// Fan testi: üç kademe yazıp devri okur, hangi komutun gerçekten işe yaradığını söyler. Başka modellerde uzaktan
// teşhis için yapıldı; yaklaşık 35 sn sürer. Sıcaklık yükselirse test kesilir, sonunda fan denetimi geri verilir.
internal static class FanTest
{
	public static volatile bool Running;

	private const int StepSec = 11;

	public static string Run(Action<int> progress, out string verdict)
	{
		StringBuilder log = new StringBuilder("--- Fan testi " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "\r\n");
		verdict = "Test yapılamadı";
		if (!HpBios.Available || HpModel.NoFan)
		{
			log.AppendLine("HP BIOS fan arayuzu yok");
			return log.ToString();
		}
		Running = true;
		FanCtl.TestHold = true;
		try
		{
			// Döngünün o anda yazmakta olduğu komut bitsin.
			Thread.Sleep(400);
			Line(log, "baslangic", 0);
			int[] pct = new int[3] { 35, 75, 100 };
			int[] rpm = new int[3];
			int[] rc = new int[3];
			for (int i = 0; i < 3; i++)
			{
				HpBios.Trigger();
				if (i < 2)
				{
					HpBios.FanMax(on: false);
					rc[i] = HpBios.FanLevel((byte)FanCtl.Lvl(pct[i], gpu: false), (byte)FanCtl.Lvl(pct[i], gpu: true));
				}
				else
				{
					rc[i] = HpBios.FanMax(on: true);
				}
				for (int s = 0; s < StepSec; s++)
				{
					Thread.Sleep(1000);
					progress((i * StepSec + s + 1) * 100 / (3 * StepSec));
					if (Math.Max(HpBios.Temp(), FanCtl.LastTemp) >= 92.0)
					{
						log.AppendLine("sicaklik 92 C: test kesildi");
						verdict = "İşlemci çok ısındı, test kesildi. Bilgisayar boştayken yeniden dene";
						return log.ToString();
					}
				}
				rpm[i] = Line(log, (i < 2) ? ("%" + pct[i]) : "tam hiz", rc[i]);
			}
			bool level = rc[0] == 0 && rc[1] == 0 && rpm[1] - rpm[0] >= 500;
			bool max = rc[2] == 0 && rpm[2] - rpm[0] >= 800;
			if (level && max)
			{
				verdict = "Hız ayarı ve tam hız çalışıyor görünüyor";
			}
			else if (max)
			{
				verdict = "Yalnız tam hız çalışıyor, hız ayarı çalışmıyor";
			}
			else if (level)
			{
				verdict = "Hız ayarı çalışıyor, tam hız komutu çalışmıyor";
			}
			else if (rpm[0] < 0)
			{
				verdict = "Fan devri okunamadı, yalnız sesten anlaşılır";
			}
			else
			{
				verdict = "Fanlar komutlara tepki vermedi";
			}
			log.AppendLine("sonuc: " + verdict);
			return log.ToString();
		}
		finally
		{
			HpBios.FanMax(on: false);
			FanCtl.TestHold = false;
			FanCtl.Reset();
			Running = false;
		}
	}

	private static int Line(StringBuilder log, string name, int rc)
	{
		bool ok = HpBios.GetFanRpm(out var cpu, out var gpu);
		bool t0 = HpBios.Tacho(0, out var a);
		bool t1 = HpBios.Tacho(1, out var b);
		log.AppendLine(name + ": kod=" + rc + " · devir " + (ok ? (cpu + " / " + gpu) : "okunamadi") + " · sayac " + (t0 ? a.ToString() : "-") + " / " + (t1 ? b.ToString() : "-")
			+ " · kademe " + HpBios.LevelHex() + " · CPU " + Math.Max(HpBios.Temp(), FanCtl.LastTemp).ToString("0") + " C");
		return ok ? Math.Max(cpu, gpu) : (-1);
	}
}
