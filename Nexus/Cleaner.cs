using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Nexus;

internal static class Cleaner
{
	// Kullanıcının "silinmesin" dediği yollar (ayarlar.ini: cleankeep).
	private static readonly HashSet<string> keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	// Blender otomatik kayıtlarını Temp'e yazar; diğer proje dosyaları da kurtarma kopyası olabilir.
	private static readonly HashSet<string> workExt = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		".blend", ".blend1", ".aep", ".aepx", ".prproj", ".psd", ".psb", ".ai", ".indd", ".ma", ".mb", ".max", ".c4d", ".dwg", ".dxf", ".sldprt", ".sldasm", ".slddrw",
		".docx", ".xlsx", ".pptx"
	};

	private static readonly string[,] known = new string[24, 2]
	{
		{ "claude", "Claude Code çalışma dosyaları" }, { "Rar$", "WinRAR'ın açtığı arşivler" }, { "7z", "7-Zip'in açtığı arşivler" }, { "blender_", "Blender oturum dosyaları" },
		{ "comgr", "AMD ekran kartı derleyicisi" }, { "HeadlessEdg", "Edge arka plan oturumu" }, { "UECrashContext", "Unreal Engine çökme bilgisi" }, { "dd_", "Microsoft kurulum kayıtları" },
		{ "Microsoft.NET", ".NET kurulum kayıtları" }, { "pip-", "Python paket kurulumu" }, { "MayaCLM", "Maya lisans kaydı" }, { "Adobe", "Adobe programları" },
		{ "AfterFX", "After Effects" }, { "~nsu", "Program kaldırıcı artığı" }, { "ns", "Kurulum programı artığı" }, { "is-", "Kurulum programı artığı" },
		{ "_MEI", "Python programı artığı" }, { "NVIDIA", "NVIDIA kurulumu" }, { "WinGet", "WinGet indirmeleri" }, { "chrome_", "Chrome geçici dosyaları" },
		{ "msedge", "Edge geçici dosyaları" }, { "Autodesk", "Autodesk programları" }, { "npm-", "npm geçici dosyaları" }, { "Diagnostics", "Windows / Office tanılama" }
	};

	public static bool IsKept(string path)
	{
		lock (keep)
		{
			return keep.Contains(path);
		}
	}

	public static void SetKept(string path, bool on)
	{
		lock (keep)
		{
			if (on)
			{
				keep.Add(path);
			}
			else
			{
				keep.Remove(path);
			}
		}
	}

	// '|' Windows yollarında geçemez, bu yüzden ayırıcı olarak güvenlidir.
	public static void LoadKept(string s)
	{
		lock (keep)
		{
			keep.Clear();
			foreach (string p in s.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries))
			{
				keep.Add(p);
			}
		}
	}

	public static string SaveKept()
	{
		lock (keep)
		{
			return string.Join("|", keep);
		}
	}

	private static string What(string name)
	{
		for (int i = 0; i < known.GetLength(0); i++)
		{
			if (name.StartsWith(known[i, 0], StringComparison.OrdinalIgnoreCase) && (known[i, 0] != "ns" || name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)))
			{
				return known[i, 1];
			}
		}
		return null;
	}

	// Dosyanın ayrıntı listesindeki öğesi: kökün altındaki ilk klasör, kökteki dağınık dosyalar için kökün kendisi.
	public static string KeyOf(CleanCat c, string root, string file)
	{
		root = root.TrimEnd('\\');
		if (c.ByRoot || c.Kind == 3)
		{
			return root;
		}
		string rel = file.Substring(root.Length).TrimStart('\\');
		int i = rel.IndexOf('\\');
		return (i < 0) ? root : (root + "\\" + rel.Substring(0, i));
	}

	private static bool IsWork(CleanCat c, FileInfo fi)
	{
		return c.GuardWork && workExt.Contains(fi.Extension);
	}

	private static string L(string p)
	{
		return Environment.ExpandEnvironmentVariables(p);
	}

	private static List<string> Browsers(List<string> busy)
	{
		List<string> list = new List<string>();
		string[,] array = new string[4, 2]
		{
			{ "%LOCALAPPDATA%\\Google\\Chrome\\User Data", "chrome" },
			{ "%LOCALAPPDATA%\\Microsoft\\Edge\\User Data", "msedge" },
			{ "%LOCALAPPDATA%\\BraveSoftware\\Brave-Browser\\User Data", "brave" },
			{ "%LOCALAPPDATA%\\Opera Software\\Opera GX Stable", "opera" }
		};
		for (int i = 0; i < array.GetLength(0); i++)
		{
			string text = L(array[i, 0]);
			if (!Directory.Exists(text))
			{
				continue;
			}
			bool flag = false;
			try
			{
				Process[] processesByName = Process.GetProcessesByName(array[i, 1]);
				flag = processesByName.Length > 0;
				Process[] array2 = processesByName;
				foreach (Process process in array2)
				{
					process.Dispose();
				}
			}
			catch
			{
			}
			if (flag)
			{
				busy.Add(array[i, 1]);
				continue;
			}
			List<string> list2 = new List<string>();
			list2.Add(text);
			List<string> list3 = list2;
			try
			{
				string[] directories = Directory.GetDirectories(text);
				foreach (string text2 in directories)
				{
					string fileName = Path.GetFileName(text2);
					if (fileName == "Default" || fileName.StartsWith("Profile "))
					{
						list3.Add(text2);
					}
				}
			}
			catch
			{
			}
			foreach (string item in list3)
			{
				string[] array3 = new string[4] { "Cache", "Code Cache", "GPUCache", "Service Worker\\CacheStorage" };
				foreach (string path in array3)
				{
					string text3 = Path.Combine(item, path);
					if (Directory.Exists(text3))
					{
						list.Add(text3);
					}
				}
			}
		}
		return list;
	}

	public static List<CleanCat> Cats()
	{
		List<CleanCat> list = new List<CleanCat>();
		list.Add(new CleanCat
		{
			Name = "Geçici dosyalar",
			GuardWork = true,
			Explain = "Programların çalışırken bıraktığı geçici dosyalar. Silmek güvenlidir; açık olanlar atlanır.",
			Desc = "Kullanıcı ve Windows Temp klasörleri",
			On = true,
			MinAgeHours = 24,
			Paths = () => new List<string>
			{
				Path.GetTempPath(),
				L("%WINDIR%\\Temp")
			}
		});
		list.Add(new CleanCat
		{
			Name = "Windows Update önbelleği",
			Explain = "Kurulmuş güncellemelerin indirme dosyaları. Gerekirse Windows yeniden indirir.",
			Desc = "Kurulmuş güncellemelerin indirilen dosyaları",
			On = true,
			MinAgeHours = 72,
			Paths = () => new List<string> { L("%WINDIR%\\SoftwareDistribution\\Download") }
		});
		list.Add(new CleanCat
		{
			Name = "Teslim İyileştirme önbelleği",
			ByRoot = true,
			Explain = "Windows'un diğer bilgisayarlarla paylaşmak için sakladığı güncelleme parçaları.",
			Desc = "Windows'un diğer PC'lerle paylaştığı güncelleme parçaları",
			On = true,
			Paths = () => new List<string> { L("%WINDIR%\\ServiceProfiles\\NetworkService\\AppData\\Local\\Microsoft\\Windows\\DeliveryOptimization\\Cache") }
		});
		list.Add(new CleanCat
		{
			Name = "Geri Dönüşüm Kutusu",
			Explain = "Senin sildiğin dosyalar. Boşaltınca geri getirilemez; önce kutuya bir göz at.",
			Desc = "Tüm sürücülerdeki silinmiş dosyalar",
			On = true,
			Kind = 1,
			Paths = () => new List<string>()
		});
		list.Add(new CleanCat
		{
			Name = "Hata raporları ve döküm dosyaları",
			Explain = "Çökme kayıtları. Bir çökmenin nedeni araştırılıyorsa silme, yoksa güvenlidir.",
			Desc = "WER raporları, mavi ekran dökümleri, LiveKernelReports",
			On = true,
			Paths = () => new List<string>
			{
				L("%PROGRAMDATA%\\Microsoft\\Windows\\WER\\ReportArchive"),
				L("%PROGRAMDATA%\\Microsoft\\Windows\\WER\\ReportQueue"),
				L("%LOCALAPPDATA%\\CrashDumps"),
				L("%WINDIR%\\Minidump"),
				L("%WINDIR%\\LiveKernelReports")
			}
		});
		list.Add(new CleanCat
		{
			Name = "Tarayıcı önbellekleri",
			ByRoot = true,
			Explain = "Sitelerin kayıtlı resim ve dosyaları. Geçmiş, şifre ve oturumlar silinmez; siteler ilk açılışta yavaş olabilir.",
			Desc = "Chrome, Edge, Brave, Opera GX (geçmiş / şifreler silinmez)",
			On = true,
			Paths = null
		});
		list.Add(new CleanCat
		{
			Name = "Küçük resim önbelleği",
			ByRoot = true,
			Explain = "Gezgin'in küçük resimleri. Windows yeniden oluşturur.",
			Desc = "Gezgin küçük resimleri (yeniden oluşturulur)",
			On = false,
			Kind = 2,
			Pattern = "thumbcache_*.db",
			Paths = () => new List<string> { L("%LOCALAPPDATA%\\Microsoft\\Windows\\Explorer") }
		});
		list.Add(new CleanCat
		{
			Name = "Gölgelendirici önbelleği",
			ByRoot = true,
			Explain = "Oyunların hazır gölgelendiricileri. Silinirse oyunlar ilk açılışta takılabilir, sonra düzelir.",
			Desc = "NVIDIA / DirectX shader önbelleği · oyunlar ilk açılışta biraz takılabilir",
			On = false,
			Warn = true,
			Paths = () => new List<string>
			{
				L("%LOCALAPPDATA%\\NVIDIA\\DXCache"),
				L("%LOCALAPPDATA%\\NVIDIA\\GLCache"),
				L("%LOCALAPPDATA%\\D3DSCache"),
				L("%LOCALAPPDATA%\\AMD\\DxCache"),
				L("%LOCALAPPDATA%\\AMD\\DxcCache")
			}
		});
		list.Add(new CleanCat
		{
			Name = "Eski NEXUS yedekleri",
			Explain = "NEXUS'un eski ayar yedekleri. En yeni ikisi her zaman kalır.",
			Desc = "En yeni 2 yedek kalır",
			On = true,
			Kind = 3,
			Paths = () => new List<string> { U.AppDir }
		});
		return list;
	}

	private static bool TooNew(CleanCat c, FileInfo fi)
	{
		if (c.MinAgeHours <= 0)
		{
			return false;
		}
		try
		{
			DateTime last = (fi.LastWriteTime > fi.CreationTime) ? fi.LastWriteTime : fi.CreationTime;
			return (DateTime.Now - last).TotalHours < (double)c.MinAgeHours;
		}
		catch
		{
			return true;
		}
	}

	private static void Walk(string dir, string pattern, bool recurse, List<string> files)
	{
		try
		{
			string[] files2 = Directory.GetFiles(dir, pattern);
			foreach (string item in files2)
			{
				files.Add(item);
			}
		}
		catch
		{
		}
		if (!recurse)
		{
			return;
		}
		try
		{
			string[] directories = Directory.GetDirectories(dir);
			foreach (string text in directories)
			{
				try
				{
					if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != 0)
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				Walk(text, pattern, recurse: true, files);
			}
		}
		catch
		{
		}
	}

	private static List<string> OldBackups(string appDir)
	{
		List<string> list = new List<string>();
		try
		{
			list.AddRange(Directory.GetDirectories(appDir, "yedek_*"));
		}
		catch
		{
		}
		list.Sort(StringComparer.Ordinal);
		if (list.Count <= 2)
		{
			return new List<string>();
		}
		return list.GetRange(0, list.Count - 2);
	}

	public static List<string> Resolve(CleanCat c, out string note)
	{
		note = "";
		if (c.Paths == null)
		{
			List<string> list = new List<string>();
			List<string> result = Browsers(list);
			if (list.Count > 0)
			{
				note = string.Join(", ", list.ToArray()) + " açık: kapatınca temizlenir";
			}
			return result;
		}
		return c.Paths();
	}

	public static void Scan(CleanCat c)
	{
		long num = 0L;
		int num2 = 0;
		if (c.Kind == 1)
		{
			XNative.RBINFO info = new XNative.RBINFO
			{
				cbSize = Marshal.SizeOf(typeof(XNative.RBINFO))
			};
			if (XNative.SHQueryRecycleBin(null, ref info) == 0)
			{
				num = info.Size;
				num2 = (int)info.Items;
			}
			c.Items = new List<CleanItem>();
			c.Size = num;
			c.Files = num2;
			c.Note = "";
			return;
		}
		List<string> list = Resolve(c, out var note);
		if (c.Kind == 3)
		{
			List<string> list2 = OldBackups(U.AppDir);
			list = list2;
		}
		long newSize = 0L;
		long workSize = 0L;
		int workFiles = 0;
		Dictionary<string, CleanItem> map = new Dictionary<string, CleanItem>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in list)
		{
			if (!Directory.Exists(item))
			{
				continue;
			}
			List<string> list3 = new List<string>();
			Walk(item, (c.Kind == 2) ? c.Pattern : "*", c.Kind != 2, list3);
			foreach (string item2 in list3)
			{
				try
				{
					FileInfo fi = new FileInfo(item2);
					long length = fi.Length;
					if (TooNew(c, fi))
					{
						newSize += length;
						continue;
					}
					if (IsWork(c, fi))
					{
						workSize += length;
						workFiles++;
						continue;
					}
					string key = KeyOf(c, item, item2);
					if (!map.TryGetValue(key, out var ci))
					{
						bool loose = !c.ByRoot && c.Kind != 3 && key.Equals(item.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
						string name = Path.GetFileName(key);
						ci = new CleanItem
						{
							Path = key,
							Name = name,
							What = loose ? "Klasörsüz tek dosyalar" : What(name)
						};
						map[key] = ci;
					}
					ci.Size += length;
					ci.Files++;
					if (fi.LastWriteTime > ci.Newest)
					{
						ci.Newest = fi.LastWriteTime;
					}
				}
				catch
				{
				}
			}
		}
		List<CleanItem> items = new List<CleanItem>(map.Values);
		items.Sort((CleanItem x, CleanItem y) => y.Size.CompareTo(x.Size));
		c.Items = items;
		c.NewSize = newSize;
		c.WorkSize = workSize;
		c.WorkFiles = workFiles;
		c.Note = note;
		Recount(c);
	}

	// Korunan öğeler toplamdan düşülür (yeniden taramadan).
	public static void Recount(CleanCat c)
	{
		if (c.Kind == 1)
		{
			return;
		}
		long size = 0L;
		int files = 0;
		foreach (CleanItem it in c.Items)
		{
			if (!IsKept(it.Path))
			{
				size += it.Size;
				files += it.Files;
			}
		}
		c.Files = files;
		c.Size = size;
	}

	public static long Clean(CleanCat c)
	{
		if (c.Kind == 1)
		{
			long result = ((c.Size < 0) ? 0 : c.Size);
			XNative.SHEmptyRecycleBin(IntPtr.Zero, null, 7u);
			return result;
		}
		List<string> list = Resolve(c, out var _);
		if (c.Kind == 3)
		{
			list = OldBackups(U.AppDir);
		}
		long num = 0L;
		foreach (string item in list)
		{
			if (!Directory.Exists(item))
			{
				continue;
			}
			List<string> list2 = new List<string>();
			Walk(item, (c.Kind == 2) ? c.Pattern : "*", c.Kind != 2, list2);
			foreach (string item2 in list2)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(item2);
					if (TooNew(c, fileInfo) || IsWork(c, fileInfo) || IsKept(KeyOf(c, item, item2)))
					{
						continue;
					}
					long length = fileInfo.Length;
					if ((fileInfo.Attributes & FileAttributes.ReadOnly) != 0)
					{
						fileInfo.Attributes = FileAttributes.Normal;
					}
					fileInfo.Delete();
					num += length;
				}
				catch
				{
				}
			}
			if (c.Kind != 2)
			{
				DeleteEmpty(item, c.Kind == 3);
			}
		}
		return num;
	}

	private static void DeleteEmpty(string dir, bool self)
	{
		try
		{
			string[] directories = Directory.GetDirectories(dir);
			foreach (string dir2 in directories)
			{
				// Bağlantı (junction) hedefinin içine girilmez, korunan klasöre dokunulmaz.
				if (IsKept(dir2) || (File.GetAttributes(dir2) & FileAttributes.ReparsePoint) != 0)
				{
					continue;
				}
				DeleteEmpty(dir2, self: true);
			}
		}
		catch
		{
		}
		if (!self)
		{
			return;
		}
		try
		{
			// Yeni oluşturulmuş boş klasörler (kurulum/güncelleme hazırlığı) silinmez.
			if (Directory.GetFileSystemEntries(dir).Length == 0 && Directory.GetCreationTime(dir) < DateTime.Now.AddHours(-2.0))
			{
				Directory.Delete(dir);
			}
		}
		catch
		{
		}
	}

	public static string Size(long b)
	{
		if (b < 0)
		{
			return "--";
		}
		if (b < 1048576)
		{
			return ((double)b / 1024.0).ToString("0") + " KB";
		}
		if (b < 1073741824)
		{
			return ((double)b / 1048576.0).ToString("0") + " MB";
		}
		return ((double)b / 1073741824.0).ToString("0.0") + " GB";
	}
}
