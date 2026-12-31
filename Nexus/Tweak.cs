using System;

namespace Nexus;

internal class Tweak
{
	public string Title;

	public string Desc;

	public string Confirm;

	public bool Restart;

	// Kendi penceresini ve sonucunu kendisi gösterir.
	public bool Quiet;

	public Func<TweakView> Eval;
}
