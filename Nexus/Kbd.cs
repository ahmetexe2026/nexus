using System.Drawing;

namespace Nexus;

internal static class Kbd
{
	private const uint KB = 131081u;

	private static byte[] template;

	public static bool Available;

	// Renk tablosu düzeni. Normalde BIOS'tan okunan tablo kullanılır (renkler 25'ten başlar; 8BD4'te doğrulandı).
	// Bazı BIOS'lar tek bölgede rengi sayacın hemen ardında (1-3) bekliyor: ilk renkte yazıp geri okuyarak seçilir.
	private static bool afterCount;

	private static bool probed;

	public static bool Init()
	{
		int type = HpModel.Tested ? (-2) : HpBios.KbdType();
		if (type == 0 || type == -1 || type == 3)
		{
			return false;
		}
		afterCount = false;
		probed = HpModel.Tested;
		if (HpBios.Call(131081u, 2u, null, 128, out var outData) != 0 || outData == null || outData.Length < 37)
		{
			return false;
		}
		template = outData;
		Available = true;
		return true;
	}

	public static Color[] Read()
	{
		if (HpBios.Call(131081u, 2u, null, 128, out var outData) != 0 || outData == null || outData.Length < 37)
		{
			return null;
		}
		Color[] array = new Color[4];
		for (int i = 0; i < 4; i++)
		{
			ref Color reference = ref array[i];
			reference = Color.FromArgb(outData[25 + i * 3], outData[26 + i * 3], outData[27 + i * 3]);
		}
		return array;
	}

	public static int Set(Color[] c)
	{
		int rc = Send(c);
		// Düzen denemesi parlak bir renkle bir kez yapılır (siyah renk geri okumada ayırt edilemez).
		if (!probed && rc == 0 && c[0].R + c[0].G + c[0].B >= 200)
		{
			probed = true;
			if (!Matches(c[0]))
			{
				afterCount = true;
				rc = Send(c);
				if (!Matches(c[0]))
				{
					afterCount = false;
					rc = Send(c);
				}
			}
		}
		return rc;
	}

	private static bool Matches(Color c)
	{
		Color[] array = Read();
		if (array == null)
		{
			return true;
		}
		return System.Math.Abs(array[0].R - c.R) <= 8 && System.Math.Abs(array[0].G - c.G) <= 8 && System.Math.Abs(array[0].B - c.B) <= 8;
	}

	private static int Send(Color[] c)
	{
		if (template == null)
		{
			return -1;
		}
		if (!noted)
		{
			// İlk renk yazılmadan önceki tablo (yedekten önce kullanılmış NEXUS'ta ilk renk bilinmiyor).
			noted = true;
			if (!Vault.Legacy)
			{
				Vault.Touch("kbd", System.Convert.ToBase64String(template), "nexus");
			}
		}
		byte[] array = (byte[])template.Clone();
		for (int i = 0; i < 4; i++)
		{
			array[25 + i * 3] = c[i].R;
			array[26 + i * 3] = c[i].G;
			array[27 + i * 3] = c[i].B;
		}
		if (afterCount)
		{
			array[0] = 1;
			array[1] = c[0].R;
			array[2] = c[0].G;
			array[3] = c[0].B;
		}
		byte[] outData;
		return HpBios.Call(131081u, 3u, array, 0, out outData);
	}

	private static bool noted;

	public static int RestoreRaw(byte[] table)
	{
		if (!HpBios.Available)
		{
			return -1;
		}
		int rc = HpBios.Call(131081u, 3u, table, 0, out var _);
		Backlight(on: true);
		return rc;
	}

	public static int Backlight(bool on)
	{
		byte[] outData;
		return HpBios.Call(131081u, 5u, new byte[4]
		{
			(byte)(on ? 228u : 100u),
			0,
			0,
			0
		}, 0, out outData);
	}
}
