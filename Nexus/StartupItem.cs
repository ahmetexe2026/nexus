using Microsoft.Win32;

namespace Nexus;

internal class StartupItem
{
	public string Name;

	// Görünen ad (başlangıç klasöründeki kısayollarda uzantısız); boşsa Name.
	public string Show;

	public string Command;

	public string RunPath;

	public string ApprovedPath;

	public RegistryKey Root;

	public bool Enabled;

	public string Hint;
}
