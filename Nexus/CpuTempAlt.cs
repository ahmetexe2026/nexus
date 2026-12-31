using System;
using System.Management;

namespace Nexus;

internal static class CpuTempAlt
{
	private static bool acpiBroken;

	private static DateTime last = DateTime.MinValue;

	private static float cache = -1f;

	public static float Read()
	{
		if ((DateTime.Now - last).TotalSeconds < 2.5)
		{
			return cache;
		}
		last = DateTime.Now;
		float num = -1f;
		try
		{
			if (HpBios.Available)
			{
				double num2 = HpBios.Temp();
				if (num2 > 15.0 && num2 < 115.0)
				{
					num = (float)num2;
				}
			}
		}
		catch
		{
		}
		if (num < 0f && !acpiBroken)
		{
			try
			{
				using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\wmi", "SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature");
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					double num3 = Convert.ToDouble(item["CurrentTemperature"]) / 10.0 - 273.15;
					if (num3 > 15.0 && num3 < 115.0)
					{
						num = Math.Max(num, (float)num3);
					}
				}
			}
			catch
			{
				acpiBroken = true;
			}
		}
		cache = num;
		return num;
	}
}
