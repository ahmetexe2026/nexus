using System;
using System.Drawing;

namespace Nexus;

internal class TweakView
{
	public string Status;

	public string Button;

	public Color Color;

	public Action Click;

	public TweakView(string status, Color c, string button, Action click)
	{
		Status = status;
		Color = c;
		Button = button;
		Click = click;
	}
}
