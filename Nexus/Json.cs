using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus;

internal static class Json
{
	public static object Parse(string s)
	{
		int i = 0;
		return Val(s, ref i);
	}

	private static void Ws(string s, ref int i)
	{
		while (i < s.Length && char.IsWhiteSpace(s[i]))
		{
			i++;
		}
	}

	private static object Val(string s, ref int i)
	{
		Ws(s, ref i);
		if (i >= s.Length)
		{
			return null;
		}
		switch (s[i])
		{
		case '[':
		{
			List<object> list = new List<object>();
			i++;
			Ws(s, ref i);
			if (i < s.Length && s[i] == ']')
			{
				i++;
				return list;
			}
			while (i < s.Length)
			{
				list.Add(Val(s, ref i));
				Ws(s, ref i);
				if (i < s.Length && s[i] == ',')
				{
					i++;
				}
				else if (i < s.Length && s[i] == ']')
				{
					i++;
					break;
				}
			}
			return list;
		}
		case '{':
		{
			int num2 = 0;
			while (i < s.Length)
			{
				if (s[i] == '"')
				{
					Str(s, ref i);
					i--;
				}
				else if (s[i] == '{')
				{
					num2++;
				}
				else if (s[i] == '}')
				{
					num2--;
					if (num2 == 0)
					{
						i++;
						break;
					}
				}
				i++;
			}
			return null;
		}
		case '"':
			return Str(s, ref i);
		default:
		{
			int num = i;
			while (i < s.Length && ",]} \r\n\t".IndexOf(s[i]) < 0)
			{
				i++;
			}
			string text = s.Substring(num, i - num);
			if (!(text == "null"))
			{
				return text;
			}
			return null;
		}
		}
	}

	private static string Str(string s, ref int i)
	{
		StringBuilder stringBuilder = new StringBuilder();
		i++;
		while (i < s.Length && s[i] != '"')
		{
			if (s[i] == '\\' && i + 1 < s.Length)
			{
				char c = s[++i];
				if (c == 'n')
				{
					stringBuilder.Append('\n');
				}
				else if (c == 't')
				{
					stringBuilder.Append('\t');
				}
				else if (c != 'r')
				{
					if (c == 'u' && i + 4 < s.Length)
					{
						stringBuilder.Append((char)Convert.ToInt32(s.Substring(i + 1, 4), 16));
						i += 4;
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
			}
			else
			{
				stringBuilder.Append(s[i]);
			}
			i++;
		}
		i++;
		return stringBuilder.ToString();
	}
}
