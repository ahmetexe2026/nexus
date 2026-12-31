using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Nexus;

internal static class Backup
{
	public static string Create()
	{
		string text = Path.Combine(U.AppDir, "yedek_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
		Directory.CreateDirectory(text);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("# OMEN Performans - yedekten geri yukleme (yonetici PowerShell ile calistir)");
		stringBuilder.AppendLine("$d = Split-Path -Parent $MyInvocation.MyCommand.Path");
		string value = Regex.Match(U.Run("powercfg.exe", "/getactivescheme"), "[0-9a-f]{8}-[0-9a-f-]{27}").Value;
		foreach (Match item in Regex.Matches(U.Run("powercfg.exe", "/list"), "[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}"))
		{
			string value2 = item.Value;
			string text2 = Path.Combine(text, "plan_" + value2 + ".pow");
			U.Run("powercfg.exe", "/export \"" + text2 + "\" " + value2);
			stringBuilder.AppendLine("powercfg /delete " + value2 + " 2>$null; powercfg /import \"$d\\plan_" + value2 + ".pow\" " + value2);
		}
		if (value.Length > 0)
		{
			stringBuilder.AppendLine("powercfg /setactive " + value);
		}
		string[,] array = new string[5, 2]
		{
			{ "ifeo_cs2", "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\cs2.exe" },
			{ "gpu_pref", "HKCU\\Software\\Microsoft\\DirectX\\UserGpuPreferences" },
			{ "power", "HKLM\\SYSTEM\\CurrentControlSet\\Control\\Power" },
			{ "priority", "HKLM\\SYSTEM\\CurrentControlSet\\Control\\PriorityControl" },
			{ "multimedia", "HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile" }
		};
		for (int i = 0; i < array.GetLength(0); i++)
		{
			string text3 = Path.Combine(text, array[i, 0] + ".reg");
			U.Run("reg.exe", "export \"" + array[i, 1] + "\" \"" + text3 + "\" /y", 15000, out var exit);
			if (exit == 0)
			{
				stringBuilder.AppendLine("reg import \"$d\\" + array[i, 0] + ".reg\"");
			}
			else
			{
				stringBuilder.AppendLine("# " + array[i, 1] + " yedek aninda yoktu -> geri yuklerken silinir");
			}
			if (exit != 0 && array[i, 0] == "ifeo_cs2")
			{
				stringBuilder.AppendLine("reg delete \"" + array[i, 1] + "\" /f 2>$null");
			}
		}
		stringBuilder.AppendLine("Write-Host 'Geri yukleme tamam. Bilgisayari yeniden baslat.' -ForegroundColor Green");
		File.WriteAllText(Path.Combine(text, "GERI_YUKLE.ps1"), stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		return text;
	}
}
