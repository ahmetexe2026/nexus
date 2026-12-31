namespace Nexus;

internal class RunStat
{
	public double Min = double.MaxValue;

	public double Max = double.MinValue;

	public double Sum;

	public int N;

	public string MinS
	{
		get
		{
			if (N <= 0)
			{
				return "--";
			}
			return Min.ToString("0");
		}
	}

	public string AvgS
	{
		get
		{
			if (N <= 0)
			{
				return "--";
			}
			return (Sum / (double)N).ToString("0");
		}
	}

	public string MaxS
	{
		get
		{
			if (N <= 0)
			{
				return "--";
			}
			return Max.ToString("0");
		}
	}

	public void Add(double v)
	{
		if (!(v <= 0.0) && !double.IsNaN(v))
		{
			N++;
			Sum += v;
			if (v < Min)
			{
				Min = v;
			}
			if (v > Max)
			{
				Max = v;
			}
		}
	}

	public void Reset()
	{
		Min = double.MaxValue;
		Max = double.MinValue;
		Sum = 0.0;
		N = 0;
	}
}
