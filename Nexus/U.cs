using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Nexus;

internal static class U
{
	public static float K = 1f;

	// --dir ile verilen deneme klasörü: testler kullanıcının ayarlarına ve kayıtlarına dokunmaz.
	public static string TestDir;

	public static string AppDir => TestDir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NEXUS");

	public static readonly string Version = typeof(U).Assembly.GetName().Version.ToString(3);

	// Eski ad (GHOST) ile duran ayar klasörünü yeni ada taşır; ayarlar kaybolmaz.
	public static void MigrateAppDir()
	{
		try
		{
			string old = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GHOST");
			if (Directory.Exists(old) && !Directory.Exists(AppDir))
			{
				try
				{
					Directory.Move(old, AppDir);
				}
				catch
				{
					Directory.CreateDirectory(AppDir);
					foreach (string f in Directory.GetFiles(old))
					{
						File.Copy(f, Path.Combine(AppDir, Path.GetFileName(f)), overwrite: false);
					}
				}
			}
		}
		catch
		{
		}
	}

	// Arka plan işi: yakalanmayan bir hata .NET'te bütün programı kapatır; burada kayda geçer, NEXUS çalışmaya devam eder.
	public static void Bg(System.Threading.WaitCallback work)
	{
		System.Threading.ThreadPool.QueueUserWorkItem((object state) =>
		{
			try
			{
				work(state);
			}
			catch (Exception ex)
			{
				Program.LogError("Arka plan işi hatası (NEXUS çalışmaya devam etti)", ex);
			}
		});
	}

	// Sınırsız büyümeyen kayıt: dosya sınırı aşınca eski yarısı atılır.
	public static void Log(string name, string line, int maxKb = 256)
	{
		try
		{
			lock (logLock)
			{
				Directory.CreateDirectory(AppDir);
				string path = Path.Combine(AppDir, name);
				FileInfo info = new FileInfo(path);
				if (info.Exists && info.Length > maxKb * 1024L)
				{
					string old = File.ReadAllText(path, Encoding.UTF8).Replace("\0", "");
					int cut = old.IndexOf('\n', old.Length / 2);
					File.WriteAllText(path, (cut > 0) ? old.Substring(cut + 1) : "", Encoding.UTF8);
				}
				File.AppendAllText(path, line, Encoding.UTF8);
			}
		}
		catch
		{
		}
	}

	private static readonly object logLock = new object();

	public static int S(float v)
	{
		return (int)Math.Round(v * K);
	}

	public static Color A(Color c, int a)
	{
		return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c.R, c.G, c.B);
	}

	public static GraphicsPath RR(RectangleF r, float rad)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		float num = Math.Min(rad * 2f, Math.Min(r.Width, r.Height));
		if (num <= 1f)
		{
			graphicsPath.AddRectangle(r);
			return graphicsPath;
		}
		graphicsPath.AddArc(r.X, r.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	public static void FillRR(Graphics g, RectangleF r, float rad, Color c)
	{
		using GraphicsPath path = RR(r, rad);
		using SolidBrush brush = new SolidBrush(c);
		g.FillPath(brush, path);
	}

	public static void DrawRR(Graphics g, RectangleF r, float rad, Color c, float w)
	{
		using GraphicsPath path = RR(r, rad);
		using Pen pen = new Pen(c, w);
		g.DrawPath(pen, path);
	}

	public static void Txt(Graphics g, string s, Font f, Color c, float x, float y)
	{
		s = I18n.L(s);
		using SolidBrush brush = new SolidBrush(c);
		g.DrawString(s, f, brush, x, y);
	}

	public static void TxtBox(Graphics g, string s, Font f, Color c, RectangleF r, StringAlignment h, StringAlignment v)
	{
		s = I18n.L(s);
		using SolidBrush brush = new SolidBrush(c);
		using StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = h;
		stringFormat.LineAlignment = v;
		stringFormat.Trimming = StringTrimming.EllipsisCharacter;
		// Tek satırlık yere sığmayan yazı alt satıra taşıp komşu satırın üstüne binmesin.
		if (r.Height < f.GetHeight(g) * 1.7f)
		{
			stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
		}
		g.DrawString(s, f, brush, r, stringFormat);
	}

	public static SizeF Pill(Graphics g, string s, Font f, Color c, float right, float y)
	{
		s = I18n.L(s);
		SizeF sizeF = g.MeasureString(s, f);
		float num = sizeF.Width + (float)S(10f);
		float num2 = sizeF.Height + (float)S(4f);
		RectangleF r = new RectangleF(right - num, y, num, num2);
		FillRR(g, r, num2 / 2f, A(c, 40));
		TxtBox(g, s, f, c, r, StringAlignment.Center, StringAlignment.Center);
		return new SizeF(num, num2);
	}

	public static string Run(string file, string args)
	{
		int exit;
		return Run(file, args, 60000, out exit);
	}

	public static string Run(string file, string args, int timeout, out int exit)
	{
		exit = -1;
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(file, args);
			processStartInfo.CreateNoWindow = true;
			processStartInfo.UseShellExecute = false;
			processStartInfo.RedirectStandardOutput = true;
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			using Process process = Process.Start(processStartInfo);
			// Çıktı ayrı okunur: eskiden ReadToEnd süre sınırından önce bekliyordu, takılan program NEXUS'u sonsuza dek bekletirdi.
			// Disk ya da CPU doluyken basit komutlar da yavaşlıyor; en az 20 sn tanınır.
			System.Threading.Tasks.Task<string> read = process.StandardOutput.ReadToEndAsync();
			if (!process.WaitForExit(Math.Max(timeout, 20000)))
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
			}
			string text = read.Wait(3000) ? read.Result : "";
			try
			{
				exit = process.ExitCode;
			}
			catch
			{
			}
			return text ?? "";
		}
		catch
		{
			return "";
		}
	}

	public static string Ps(string script)
	{
		return Run("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + script.Replace("\"", "\\\"") + "\"", 180000, out _);
	}

	public static string Smi()
	{
		string text = "C:\\Windows\\System32\\nvidia-smi.exe";
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = "C:\\Program Files\\NVIDIA Corporation\\NVSMI\\nvidia-smi.exe";
		if (File.Exists(text2))
		{
			return text2;
		}
		return null;
	}

	public static bool OnAc()
	{
		try
		{
			return SystemInformation.PowerStatus.PowerLineStatus != PowerLineStatus.Offline;
		}
		catch
		{
			return true;
		}
	}

	public static string Hex(byte[] b, int n)
	{
		if (b == null)
		{
			return "(yok)";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Math.Min(n, b.Length); i++)
		{
			stringBuilder.Append(b[i].ToString("X2")).Append(' ');
		}
		return stringBuilder.ToString().Trim();
	}
}
