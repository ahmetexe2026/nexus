using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Nexus;

internal static class FpsEtw
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate void EventCb(IntPtr rec);

	private const string SessionName = "NEXUS_FPS";

	private static readonly Guid DXGI = new Guid("CA11C036-0102-4A2D-A6AD-F03CFED5D3C9");

	private static readonly Guid D3D9 = new Guid("783ACA0A-790E-4D7F-8451-AA850511C6B9");

	// Tek ve kalıcı delege: oturum yeniden açılırken eski izleme iş parçacığı hâlâ bunu çağırabilir.
	private static readonly EventCb cb = OnEvent;

	private static volatile bool started;

	private static ulong session;

	private static readonly Dictionary<int, int> counts = new Dictionary<int, int>();

	private static Dictionary<int, int> last = new Dictionary<int, int>();

	private static readonly object lk = new object();

	private static Timer tick;

	public static volatile bool Ok;

	// O4: ETW oturumu her uygulamanın her karesini işler (~bir çekirdeğin %7'si).
	// 20 sn kimse FPS sormazsa kendiliğinden kapanır; Start ile yeniden açılır.
	private static long lastUse = DateTime.Now.Ticks;

	private static void Touch()
	{
		Interlocked.Exchange(ref lastUse, DateTime.Now.Ticks);
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern uint StartTrace(out ulong handle, string name, IntPtr props);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern uint ControlTrace(ulong handle, string name, IntPtr props, uint code);

	[DllImport("advapi32.dll")]
	private static extern uint EnableTraceEx2(ulong handle, ref Guid provider, uint control, byte level, ulong any, ulong all, uint timeout, IntPtr param);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern ulong OpenTrace(IntPtr logfile);

	[DllImport("advapi32.dll")]
	private static extern uint ProcessTrace(ulong[] handles, uint count, IntPtr start, IntPtr end);

	[DllImport("advapi32.dll")]
	private static extern uint CloseTrace(ulong handle);

	private static IntPtr Props()
	{
		int num = 2168;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		for (int i = 0; i < num; i++)
		{
			Marshal.WriteByte(intPtr, i, 0);
		}
		Marshal.WriteInt32(intPtr, 0, num);
		Marshal.WriteInt32(intPtr, 40, 1);
		Marshal.WriteInt32(intPtr, 44, 131072);
		Marshal.WriteInt32(intPtr, 48, 64);
		Marshal.WriteInt32(intPtr, 52, 4);
		Marshal.WriteInt32(intPtr, 56, 16);
		Marshal.WriteInt32(intPtr, 64, 256);
		Marshal.WriteInt32(intPtr, 68, 1);
		Marshal.WriteInt32(intPtr, 116, 120);
		return intPtr;
	}

	public static void Start()
	{
		Touch();
		lock (startLk)
		{
			StartCore();
		}
	}

	private static void StartCore()
	{
		if (started)
		{
			return;
		}
		started = true;
		Thread thread = new Thread(Run);
		thread.IsBackground = true;
		thread.Name = "fps-etw";
		thread.Priority = ThreadPriority.BelowNormal;
		Thread thread2 = thread;
		thread2.Start();
		tick = new Timer((object param0) =>
		{
			lock (lk)
			{
				last = new Dictionary<int, int>(counts);
				counts.Clear();
			}
			if ((DateTime.Now - new DateTime(Interlocked.Read(ref lastUse))).TotalSeconds > 20.0)
			{
				IdleStop();
			}
		}, null, 1000, 1000);
	}

	private static readonly object startLk = new object();

	private static void IdleStop()
	{
		lock (startLk)
		{
			// Bu arada biri ölçümü istediyse kapatma.
			if (!started || (DateTime.Now - new DateTime(Interlocked.Read(ref lastUse))).TotalSeconds <= 20.0)
			{
				return;
			}
			Stop();
			try
			{
				tick?.Dispose();
			}
			catch
			{
			}
			tick = null;
			lock (lk)
			{
				counts.Clear();
				last = new Dictionary<int, int>();
			}
			started = false;
		}
	}

	public static void Stop()
	{
		try
		{
			IntPtr intPtr = Props();
			ControlTrace(0uL, "NEXUS_FPS", intPtr, 1u);
			Marshal.FreeHGlobal(intPtr);
		}
		catch
		{
		}
	}

	private static void Run()
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr intPtr3 = IntPtr.Zero;
		try
		{
			intPtr = Props();
			ControlTrace(0uL, "NEXUS_FPS", intPtr, 1u);
			Marshal.FreeHGlobal(intPtr);
			intPtr = Props();
			if (StartTrace(out session, "NEXUS_FPS", intPtr) == 0)
			{
				Guid provider = DXGI;
				Guid provider2 = D3D9;
				EnableTraceEx2(session, ref provider, 1u, 4, 0uL, 0uL, 0u, IntPtr.Zero);
				EnableTraceEx2(session, ref provider2, 1u, 4, 0uL, 0uL, 0u, IntPtr.Zero);
				intPtr2 = Marshal.AllocHGlobal(448);
				for (int i = 0; i < 448; i++)
				{
					Marshal.WriteByte(intPtr2, i, 0);
				}
				intPtr3 = Marshal.StringToHGlobalUni("NEXUS_FPS");
				Marshal.WriteIntPtr(intPtr2, 8, intPtr3);
				Marshal.WriteInt32(intPtr2, 28, 268435712);
				Marshal.WriteIntPtr(intPtr2, 424, Marshal.GetFunctionPointerForDelegate(cb));
				ulong num = OpenTrace(intPtr2);
				if (num != ulong.MaxValue)
				{
					Ok = true;
					ProcessTrace(new ulong[1] { num }, 1u, IntPtr.Zero, IntPtr.Zero);
					CloseTrace(num);
				}
			}
		}
		catch
		{
		}
		finally
		{
			Ok = false;
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr2);
			}
			if (intPtr3 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr3);
			}
		}
	}

	private static void OnEvent(IntPtr rec)
	{
		try
		{
			ushort num = (ushort)Marshal.ReadInt16(rec, 40);
			if (num != 42 && num != 55 && num != 1)
			{
				return;
			}
			uint num2 = (uint)Marshal.ReadInt32(rec, 24);
			if ((num2 != 3390160950u || (num != 42 && num != 55)) && (num2 != 2017118730 || num != 1))
			{
				return;
			}
			int key = Marshal.ReadInt32(rec, 12);
			if (key == FrameTimes.Pid && key != 0)
			{
				FrameTimes.Add(key, Marshal.ReadInt64(rec, 16));
			}
			lock (lk)
			{
				counts.TryGetValue(key, out var value);
				counts[key] = value + 1;
			}
		}
		catch
		{
		}
	}

	public static int ForPid(int pid)
	{
		Touch();
		lock (lk)
		{
			int value;
			return (last.TryGetValue(pid, out value) && value > 0) ? value : (-1);
		}
	}

	// Kare üreten süreçler, çoktan aza (NEXUS'un kendisi hariç).
	public static List<KeyValuePair<int, int>> Top()
	{
		Touch();
		int id = Process.GetCurrentProcess().Id;
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		lock (lk)
		{
			foreach (KeyValuePair<int, int> item in last)
			{
				if (item.Key != id && item.Value >= 10)
				{
					list.Add(item);
				}
			}
		}
		list.Sort((KeyValuePair<int, int> x, KeyValuePair<int, int> y) => y.Value.CompareTo(x.Value));
		return list;
	}
}
