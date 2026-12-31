using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Nexus;

internal static class UiWatch
{
	// Uykuda geçen süreyi saymaz; Stopwatch sayardı ve uyku "18 dakika donma" diye yazılıyordu.
	[DllImport("kernel32.dll")]
	private static extern bool QueryUnbiasedInterruptTime(out ulong t);

	private static long NowMs()
	{
		QueryUnbiasedInterruptTime(out var t);
		return (long)(t / 10000uL);
	}

	private static Thread ui;

	private static Control host;

	private static volatile bool pending;

	private static long sentAt;

	private static int logged;

	public static bool Stacks;

	public static bool FileStacks;

	public static int Count;

	public static int Worst;

	public static int Over50;

	public static readonly StringBuilder Report = new StringBuilder();

	// Biten ölçümün süresi (ms); -1 = kaydedilecek ölçüm yok. Arayüz yazar, izleyici iş parçacığı okur.
	private static long doneMs = -1L;

	private static bool stacksDue => Stacks;

	public static void Start(Control c, bool stacks)
	{
		if (ui != null)
		{
			return;
		}
		ui = Thread.CurrentThread;
		host = c;
		Stacks = stacks;
		try
		{
			if (!stacks && File.Exists(Path.Combine(U.AppDir, "takilma.flag")))
			{
				Stacks = (FileStacks = true);
			}
		}
		catch
		{
		}
		Thread thread = new Thread(Loop);
		thread.IsBackground = true;
		thread.Name = "UiWatch";
		thread.Priority = ThreadPriority.AboveNormal;
		Thread thread2 = thread;
		thread2.Start();
	}

	private static void Loop()
	{
		// Yığın izi yalnızca bu iş parçacığında tutulur: donma bitmeden hazır olmasa da doğru satıra yazılır.
		string stack = null;
		bool sampled = false;
		while (true)
		{
			Thread.Sleep(stacksDue ? 30 : 100);
			if (host == null || host.IsDisposed)
			{
				break;
			}
			if (!pending)
			{
				long done = Interlocked.Exchange(ref doneMs, -1L);
				if (done >= 0)
				{
					Log(done, stack);
				}
				stack = null;
				pending = true;
				sentAt = NowMs();
				sampled = false;
				try
				{
					host.BeginInvoke((MethodInvoker)(() =>
					{
						Done(NowMs() - sentAt);
					}));
				}
				catch
				{
					pending = false;
				}
			}
			else
			{
				long num = NowMs() - sentAt;
				// Yığın almak arayüzü kısa süre durdurur: kayıt sınırı dolunca hiç alınmaz.
				if (Stacks && !sampled && num > 90 && logged < 60)
				{
					sampled = true;
					stack = Capture();
				}
			}
		}
	}

	private static void Done(long ms)
	{
		if (ms > Worst)
		{
			Worst = (int)ms;
		}
		if (ms >= 50)
		{
			Over50++;
		}
		if (ms >= 120)
		{
			Count++;
		}
		Interlocked.Exchange(ref doneMs, ms);
		pending = false;
	}

	private static void Log(long ms, string stack)
	{
		if (ms < 120 || logged >= 60)
		{
			return;
		}
		logged++;
		string text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss.fff") + "  arayüz " + ms + " ms dondu" + (Idle(stack) ? " (arayüz boştaydı: bilgisayar genelinde yavaşlama olabilir)" : "") + "\r\n";
		if (Stacks && stack != null && !Idle(stack))
		{
			text += stack.TrimEnd() + "\r\n";
		}
		lock (Report)
		{
			Report.Append(text);
		}
		if (Stacks && !FileStacks)
		{
			return;
		}
		try
		{
			U.Log("takilma.txt", text);
		}
		catch
		{
		}
	}

	private static bool Idle(string stack)
	{
		if (stack == null)
		{
			return false;
		}
		string s = stack.TrimStart();
		return s.StartsWith("UnsafeNativeMethods.PeekMessage") || s.StartsWith("UnsafeNativeMethods.GetMessage") || s.StartsWith("UnsafeNativeMethods.WaitMessage");
	}

	private static string Capture()
	{
		try
		{
			ui.Suspend();
			StackTrace stackTrace;
			try
			{
				stackTrace = new StackTrace(ui, needFileInfo: false);
			}
			finally
			{
				ui.Resume();
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			StackFrame[] frames = stackTrace.GetFrames();
			foreach (StackFrame stackFrame in frames)
			{
				MethodBase method = stackFrame.GetMethod();
				if (!(method == null))
				{
					string text = ((method.DeclaringType != null) ? (method.DeclaringType.Name + ".") : "") + method.Name;
					stringBuilder.AppendLine("      " + text);
					if (++num >= 14)
					{
						break;
					}
				}
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			return "      (yigin alinamadi: " + ex.GetType().Name + ")";
		}
	}
}
