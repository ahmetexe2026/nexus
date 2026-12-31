using System;
using System.Diagnostics;

namespace Nexus;

// Seçilen sürecin kare süreleri (ETW Present olaylarının zaman damgalarından).
// FpsEtw.OnEvent her Present'te Add çağırır; sadece okuma, oyuna dokunmaz.
internal static class FrameTimes
{
	public static volatile int Pid;

	private const int N = 4096;

	private static readonly float[] ring = new float[N];

	private static int head;

	private static int count;

	private static long lastTs;

	private static int lastPid;

	private static readonly object lk = new object();

	public static void Add(int pid, long qpc)
	{
		lock (lk)
		{
			if (pid != lastPid)
			{
				lastPid = pid;
				lastTs = 0L;
				count = 0;
			}
			if (lastTs != 0L && qpc > lastTs)
			{
				float ms = (float)((double)(qpc - lastTs) / 10000.0); // ETW zaman damgası 100 ns biriminde
				if (ms < 2000f)
				{
					ring[head] = ms;
					head = (head + 1) % N;
					if (count < N)
					{
						count++;
					}
				}
			}
			lastTs = qpc;
		}
	}

	public static void Reset()
	{
		lock (lk)
		{
			count = 0;
			lastTs = 0L;
		}
	}

	public struct Stats
	{
		public int Frames;
		public double AvgFps;
		public double Low1;
		public double AvgMs;
		public double MaxMs;
		public int Stutters;
		public float[] Recent;
	}

	// Son 'seconds' saniyedeki kareler. Takılma: kare süresi ortanca değerin 2 katından ve 25 ms'den uzun.
	public static Stats Get(double seconds, int recentCount)
	{
		Stats s = default(Stats);
		float[] buf;
		lock (lk)
		{
			int n = 0;
			double sum = 0.0;
			int i = head;
			while (n < count && sum < seconds * 1000.0)
			{
				i = (i - 1 + N) % N;
				sum += ring[i];
				n++;
			}
			buf = new float[n];
			for (int k = 0; k < n; k++)
			{
				buf[k] = ring[(i + k) % N];
			}
		}
		s.Frames = buf.Length;
		int r = Math.Min(recentCount, buf.Length);
		s.Recent = new float[r];
		Array.Copy(buf, buf.Length - r, s.Recent, 0, r);
		if (buf.Length < 10)
		{
			return s;
		}
		double total = 0.0;
		double max = 0.0;
		foreach (float f in buf)
		{
			total += f;
			if (f > max)
			{
				max = f;
			}
		}
		float[] sorted = (float[])buf.Clone();
		Array.Sort(sorted);
		double median = sorted[sorted.Length / 2];
		// 1% low: en yavaş %1 karelerin ortalama FPS'i
		int worst = Math.Max(1, sorted.Length / 100);
		double wsum = 0.0;
		for (int k = sorted.Length - worst; k < sorted.Length; k++)
		{
			wsum += sorted[k];
		}
		s.AvgMs = total / buf.Length;
		s.AvgFps = 1000.0 / s.AvgMs;
		s.Low1 = 1000.0 / (wsum / worst);
		s.MaxMs = max;
		double lim = Math.Max(25.0, median * 2.0);
		foreach (float f in buf)
		{
			if (f > lim)
			{
				s.Stutters++;
			}
		}
		return s;
	}
}
