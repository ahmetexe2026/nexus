using System;
using System.Runtime.InteropServices;

namespace Nexus;

// En yoğun mantıksal çekirdeğin yükü (%). Toplam CPU yüzdesi tek çekirdekli işlerde
// düşük görünür (16 iş parçacığında %6); AI watt kararı bunu "boşta" sanıyordu.
internal static class CoreLoad
{
	[StructLayout(LayoutKind.Sequential)]
	private struct SPPI
	{
		public long Idle;
		public long Kernel;
		public long User;
		public long Dpc;
		public long Interrupt;
		public uint InterruptCount;
	}

	[DllImport("ntdll.dll")]
	private static extern int NtQuerySystemInformation(int cls, [Out] SPPI[] info, int len, out int ret);

	private static readonly object lk = new object();

	private static SPPI[] prev;

	public static double Busiest()
	{
		lock (lk)
		{
			try
			{
				int n = Environment.ProcessorCount;
				SPPI[] cur = new SPPI[n];
				if (NtQuerySystemInformation(8, cur, n * Marshal.SizeOf(typeof(SPPI)), out var _) != 0)
				{
					return -1.0;
				}
				double max = -1.0;
				if (prev != null && prev.Length == n)
				{
					for (int i = 0; i < n; i++)
					{
						// Kernel süresi idle'ı da içerir.
						long total = cur[i].Kernel - prev[i].Kernel + (cur[i].User - prev[i].User);
						long idle = cur[i].Idle - prev[i].Idle;
						if (total > 0)
						{
							max = Math.Max(max, 100.0 * (double)(total - idle) / (double)total);
						}
					}
				}
				prev = cur;
				return (max < 0.0) ? (-1.0) : Math.Max(0.0, Math.Min(100.0, max));
			}
			catch
			{
				return -1.0;
			}
		}
	}
}
