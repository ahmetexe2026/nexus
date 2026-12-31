namespace Nexus;

internal static class GpuTel
{
	public static bool Full => Nvml.Init();

	public static GpuSample Read()
	{
		GpuSample gpuSample = Nvml.Read();
		if (gpuSample != null)
		{
			return gpuSample;
		}
		return GpuGeneric.Read();
	}
}
