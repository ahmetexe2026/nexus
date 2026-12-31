using System;

namespace Nexus;

// Temizlik ayrıntısında tek satır: bir klasör ya da köke dağılmış dosyalar.
internal class CleanItem
{
	public string Path;

	public string Name;

	public string What;

	public long Size;

	public int Files;

	public DateTime Newest = DateTime.MinValue;
}
