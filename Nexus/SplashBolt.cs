using System;
using System.Collections.Generic;
using System.Drawing;

namespace Nexus;

internal static class SplashBolt
{
	public static PointF[] Make(PointF a, PointF b, int seed)
	{
		Random random = new Random(seed);
		List<PointF> list = new List<PointF>();
		list.Add(a);
		list.Add(b);
		List<PointF> list2 = list;
		float num = Math.Abs(b.Y - a.Y) * 0.22f + 10f;
		for (int i = 0; i < 6; i++)
		{
			List<PointF> list3 = new List<PointF>();
			for (int j = 0; j < list2.Count - 1; j++)
			{
				list3.Add(list2[j]);
				list3.Add(new PointF((list2[j].X + list2[j + 1].X) / 2f + (float)(random.NextDouble() - 0.5) * num, (list2[j].Y + list2[j + 1].Y) / 2f));
			}
			list3.Add(list2[list2.Count - 1]);
			list2 = list3;
			num *= 0.55f;
		}
		return list2.ToArray();
	}
}
