using System;
using System.Collections.Generic;

namespace Nexus;

internal class CleanCat
{
	public string Name;

	public string Desc;

	public bool On;

	public bool Warn;

	public int Kind;

	public Func<List<string>> Paths;

	public string Pattern = "*";

	public long Size = -1L;

	public int Files;

	public string Note = "";

	// Bu kadar saatten yeni dosyalar silinmez (çalışan kurulumların / inen güncellemelerin dosyaları).
	public int MinAgeHours;

	// Ayrıntı penceresinde gösterilen açıklama: ne olduğu ve silinince ne olacağı.
	public string Explain = "";

	// true: ayrıntı alt klasör alt klasör değil, konum konum gösterilir (önbellekler).
	public bool ByRoot;

	// Kullanıcının proje dosyaları (.blend, .aep…) bu kategoride silinmez.
	public bool GuardWork;

	public List<CleanItem> Items = new List<CleanItem>();

	public long NewSize;

	public long WorkSize;

	public int WorkFiles;
}
