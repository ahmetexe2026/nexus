using System;
using System.Drawing;

namespace Nexus;

internal class Mode
{
	public int Id;

	public int Level;

	public int Boost;

	public int Epp;

	public int Min;

	public int Aspm;

	public int MinCores;

	public int CpuW;

	public int CpuTctl;

	public int GpuW;

	public int GpuTctl;

	public int MaxPct = 100;

	public int MaxMhz;

	// Pilde ayrı frekans tavanı; -1 ise adaptördekiyle aynı.
	public int MaxMhzDc = -1;

	public int DcMhz => (MaxMhzDc >= 0) ? MaxMhzDc : MaxMhz;

	public byte Thermal;

	public bool Ctgp;

	public bool Ppab;

	public bool IdleOff;

	public string Name;

	public string Tag;

	public string Desc;

	public string Spec;

	public Color Accent;

	public Guid Overlay;
}
