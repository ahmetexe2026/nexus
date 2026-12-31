using System.Diagnostics;
using System.Drawing;

namespace Nexus;

internal class GameProfile
{
	public string Name;

	public string Tag;

	public string Desc;

	public string Glyph;

	public int Mode;

	public int Watt;

	public int Fan = -1;

	public int OcCore;

	public int OcMem;

	public int Hz;

	public ProcessPriorityClass Prio = ProcessPriorityClass.Normal;

	public bool Timer;

	public bool Net;

	public bool Ai;

	public int Acc;

	public Color Accent
	{
		get
		{
			if (Acc != 1)
			{
				if (Acc != 2)
				{
					if (Acc != 3)
					{
						if (Acc != 4)
						{
							if (Acc != 5)
							{
								return T.Red;
							}
							return T.Blue;
						}
						return T.Amber;
					}
					return T.Green;
				}
				return T.Cyan;
			}
			return T.Purple;
		}
	}
}
