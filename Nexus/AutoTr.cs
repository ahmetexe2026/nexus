using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Nexus;

internal static class AutoTr
{
	private class Job
	{
		public string Lang;

		public string Tr;

		public string Src;

		public string Sl;
	}

	public static volatile string Status = "";

	private static readonly object lk = new object();

	private static readonly Dictionary<string, Dictionary<string, string>> cache = new Dictionary<string, Dictionary<string, string>>();

	private static readonly Dictionary<string, string[]> fragKeys = new Dictionary<string, string[]>();

	private static readonly HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);

	private static readonly Queue<Job> queue = new Queue<Job>();

	private static readonly HashSet<string> queued = new HashSet<string>(StringComparer.Ordinal);

	private static Thread worker;

	private static int failStreak;

	private static readonly string UserName = SafeUser();

	public static int Pending
	{
		get
		{
			lock (lk)
			{
				return queue.Count + ((worker != null) ? 1 : 0);
			}
		}
	}

	public static event Action Updated;

	private static string GCode(string lang)
	{
		return lang switch
		{
			"ptbr" => "pt", 
			"ptpt" => "pt-PT", 
			"zh" => "zh-CN", 
			"zhtw" => "zh-TW", 
			_ => lang, 
		};
	}

	private static string FilePath(string lang)
	{
		return Path.Combine(U.AppDir, "dil_" + lang + ".txt");
	}

	private static Dictionary<string, string> Table(string lang)
	{
		if (cache.TryGetValue(lang, out var value))
		{
			return value;
		}
		value = new Dictionary<string, string>(StringComparer.Ordinal);
		string[] array = new string[2]
		{
			Path.Combine(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "diller"), "dil_" + lang + ".txt"),
			FilePath(lang)
		};
		foreach (string path in array)
		{
			try
			{
				if (!File.Exists(path))
				{
					continue;
				}
				string[] array2 = File.ReadAllLines(path, Encoding.UTF8);
				foreach (string text in array2)
				{
					int num = text.IndexOf('\t');
					if (num > 0)
					{
						value[Un(text.Substring(0, num))] = Un(text.Substring(num + 1));
					}
				}
			}
			catch
			{
			}
		}
		cache[lang] = value;
		return value;
	}

	private static string Esc(string s)
	{
		return s.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\r", "")
			.Replace("\n", "\\n");
	}

	private static string Un(string s)
	{
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '\\' && i + 1 < s.Length)
			{
				char c = s[++i];
				stringBuilder.Append(c switch
				{
					't' => '\t', 
					'n' => '\n', 
					_ => c, 
				});
			}
			else
			{
				stringBuilder.Append(s[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public static int Count(string lang)
	{
		lock (lk)
		{
			return Table(lang).Count;
		}
	}

	public static bool HasDigit(string s)
	{
		foreach (char c in s)
		{
			if (char.IsDigit(c))
			{
				return true;
			}
		}
		return false;
	}

	private static string SafeUser()
	{
		try
		{
			return Environment.UserName ?? "";
		}
		catch
		{
			return "";
		}
	}

	private static bool Private(string s)
	{
		if (s.IndexOf('\\') >= 0 || s.IndexOf('/') >= 0 || s.IndexOf(':') >= 0 || s.IndexOf('@') >= 0)
		{
			return true;
		}
		string userName = UserName;
		if (userName.Length > 2)
		{
			return s.IndexOf(userName, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static void Seen(string s)
	{
		if (s.Length < 2 || s.Length > 400)
		{
			return;
		}
		lock (lk)
		{
			if (seen.Contains(s))
			{
				return;
			}
		}
		if (HasDigit(s) || Private(s))
		{
			return;
		}
		lock (lk)
		{
			if (seen.Count < 4000)
			{
				seen.Add(s);
			}
		}
	}

	public static bool TryGet(string lang, string s, out string r)
	{
		lock (lk)
		{
			return Table(lang).TryGetValue(s, out r);
		}
	}

	public static string Fragments(string lang, string s)
	{
		lock (lk)
		{
			Dictionary<string, string> dictionary = Table(lang);
			if (!fragKeys.TryGetValue(lang, out var value) || value.Length != dictionary.Count)
			{
				value = new List<string>(dictionary.Keys).ToArray();
				Array.Sort(value, (string a, string b) => b.Length.CompareTo(a.Length));
				fragKeys[lang] = value;
			}
			return I18n.Parts(s, value, dictionary, 4);
		}
	}

	public static void Need(string lang, string s)
	{
		if (s.Length < 2 || s.Length > 400 || HasDigit(s) || Private(s))
		{
			return;
		}
		lock (lk)
		{
			if (Table(lang).ContainsKey(s) || queued.Contains(lang + "\u0001" + s))
			{
				return;
			}
		}
		string text = I18n.EnglishOf(s);
		lock (lk)
		{
			if (queued.Add(lang + "\u0001" + s))
			{
				queue.Enqueue(new Job
				{
					Lang = lang,
					Tr = s,
					Src = (text ?? s),
					Sl = ((text != null) ? "en" : "tr")
				});
				StartWorker();
			}
		}
	}

	public static void Prefetch(string lang, IEnumerable<string> extra)
	{
		List<string> list = new List<string>();
		lock (lk)
		{
			list.AddRange(seen);
		}
		if (extra != null)
		{
			list.AddRange(extra);
		}
		foreach (string item in list)
		{
			Need(lang, item);
		}
	}

	private static void StartWorker()
	{
		if (worker == null || !worker.IsAlive)
		{
			failStreak = 0;
			worker = new Thread(Work);
			worker.IsBackground = true;
			worker.Priority = ThreadPriority.BelowNormal;
			worker.Start();
		}
	}

	private static void Work()
	{
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		int num = 0;
		while (true)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			List<Job> list2 = new List<Job>();
			string text = null;
			string text2 = null;
			int num2 = 0;
			lock (lk)
			{
				if (queue.Count == 0)
				{
					Status = ((num > 0) ? "" : Status);
					worker = null;
					break;
				}
				while (queue.Count > 0)
				{
					Job job = queue.Peek();
					string src = job.Src;
					string sl = job.Sl;
					if (src.IndexOf('\n') >= 0 && list.Count > 0)
					{
						break;
					}
					if (text == null)
					{
						text = job.Lang;
						text2 = sl;
					}
					if (job.Lang != text || sl != text2 || num2 + src.Length > 1200)
					{
						break;
					}
					queue.Dequeue();
					list2.Add(job);
					list.Add(new KeyValuePair<string, string>(job.Tr, src));
					num2 += src.Length + 1;
					if (src.IndexOf('\n') >= 0)
					{
						break;
					}
				}
				Status = "Çeviri: " + queue.Count + " metin kaldı";
			}
			Dictionary<string, string> dictionary = Translate(list, text2, GCode(text));
			if (dictionary == null)
			{
				failStreak++;
				if (failStreak >= 6)
				{
					lock (lk)
					{
						foreach (Job item in list2)
						{
							queue.Enqueue(item);
						}
						Status = "Çeviri sunucusu meşgul · 10 dk sonra kaldığı yerden devam edecek";
					}
					Thread.Sleep(600000);
					failStreak = 0;
					continue;
				}
				lock (lk)
				{
					foreach (Job item2 in list2)
					{
						queue.Enqueue(item2);
					}
				}
				Thread.Sleep(Math.Min(30000, 2500 * failStreak));
				continue;
			}
			failStreak = 0;
			lock (lk)
			{
				Dictionary<string, string> dictionary2 = Table(text);
				foreach (KeyValuePair<string, string> item3 in dictionary)
				{
					dictionary2[item3.Key] = item3.Value;
				}
				try
				{
					Directory.CreateDirectory(U.AppDir);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (KeyValuePair<string, string> item4 in dictionary2)
					{
						stringBuilder.Append(Esc(item4.Key)).Append('\t').Append(Esc(item4.Value))
							.Append("\r\n");
					}
					File.WriteAllText(FilePath(text), stringBuilder.ToString(), Encoding.UTF8);
				}
				catch
				{
				}
			}
			num += dictionary.Count;
			Action updated = Updated;
			if (updated != null)
			{
				try
				{
					updated();
				}
				catch
				{
				}
			}
			Thread.Sleep(350);
		}
	}

	private static Dictionary<string, string> Translate(List<KeyValuePair<string, string>> batch, string sl, string tl)
	{
		if (batch.Count == 0)
		{
			return new Dictionary<string, string>();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < batch.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append(batch[i].Value.Replace("\r", ""));
		}
		string s;
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://translate.googleapis.com/translate_a/single?client=gtx&dt=t&sl=" + sl + "&tl=" + tl);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded;charset=UTF-8";
			httpWebRequest.UserAgent = "Mozilla/5.0";
			httpWebRequest.Timeout = 15000;
			byte[] bytes = Encoding.UTF8.GetBytes("q=" + Uri.EscapeDataString(stringBuilder.ToString()));
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			using WebResponse webResponse = httpWebRequest.GetResponse();
			using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8);
			s = streamReader.ReadToEnd();
		}
		catch
		{
			return null;
		}
		string text;
		try
		{
			object obj2 = Json.Parse(s);
			List<object> list = ((obj2 is List<object> { Count: >0 } list2) ? (list2[0] as List<object>) : null);
			if (list == null)
			{
				return null;
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (object item in list)
			{
				if (item is List<object> { Count: >0 } list3 && list3[0] is string)
				{
					stringBuilder2.Append((string)list3[0]);
				}
			}
			text = stringBuilder2.ToString();
		}
		catch
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (batch.Count == 1)
		{
			dictionary[batch[0].Key] = text.Trim();
			return dictionary;
		}
		string[] array = text.Replace("\r", "").Split('\n');
		if (array.Length != batch.Count)
		{
			foreach (KeyValuePair<string, string> item2 in batch)
			{
				List<KeyValuePair<string, string>> list4 = new List<KeyValuePair<string, string>>();
				list4.Add(item2);
				Dictionary<string, string> dictionary2 = Translate(list4, sl, tl);
				if (dictionary2 == null)
				{
					return (dictionary.Count > 0) ? dictionary : null;
				}
				foreach (KeyValuePair<string, string> item3 in dictionary2)
				{
					dictionary[item3.Key] = item3.Value;
				}
				Thread.Sleep(80);
			}
			return dictionary;
		}
		for (int j = 0; j < batch.Count; j++)
		{
			dictionary[batch[j].Key] = array[j].Trim();
		}
		return dictionary;
	}
}
