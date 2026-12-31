using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Nexus;

internal static class ScreenColor
{
	[DllImport("user32.dll")]
	private static extern IntPtr GetDC(IntPtr h);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(IntPtr h, IntPtr dc);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleDC(IntPtr dc);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleBitmap(IntPtr dc, int w, int h);

	[DllImport("gdi32.dll")]
	private static extern IntPtr SelectObject(IntPtr dc, IntPtr o);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr o);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(IntPtr dc);

	[DllImport("gdi32.dll")]
	private static extern int SetStretchBltMode(IntPtr dc, int mode);

	[DllImport("gdi32.dll")]
	private static extern bool StretchBlt(IntPtr d, int dx, int dy, int dw, int dh, IntPtr s, int sx, int sy, int sw, int sh, uint rop);

	[DllImport("gdi32.dll")]
	private static extern uint GetPixel(IntPtr dc, int x, int y);

	public static Color Get()
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr intPtr3 = IntPtr.Zero;
		IntPtr intPtr4 = IntPtr.Zero;
		try
		{
			Rectangle bounds = Screen.PrimaryScreen.Bounds;
			intPtr = GetDC(IntPtr.Zero);
			intPtr2 = CreateCompatibleDC(intPtr);
			intPtr3 = CreateCompatibleBitmap(intPtr, 16, 9);
			intPtr4 = SelectObject(intPtr2, intPtr3);
			SetStretchBltMode(intPtr2, 4);
			StretchBlt(intPtr2, 0, 0, 16, 9, intPtr, bounds.X, bounds.Y, bounds.Width, bounds.Height, 13369376u);
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			for (int i = 0; i < 9; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					uint pixel = GetPixel(intPtr2, j, i);
					int num5 = (int)(pixel & 0xFF);
					int num6 = (int)((pixel >> 8) & 0xFF);
					int num7 = (int)((pixel >> 16) & 0xFF);
					int num8 = Math.Max(num5, Math.Max(num6, num7));
					int num9 = Math.Min(num5, Math.Min(num6, num7));
					double num10 = 0.15 + (double)(num8 - num9) / 255.0 * 2.0;
					num += (double)num5 * num10;
					num2 += (double)num6 * num10;
					num3 += (double)num7 * num10;
					num4 += num10;
				}
			}
			if (num4 <= 0.0)
			{
				return Color.Black;
			}
			return BoostSat(Color.FromArgb((int)(num / num4), (int)(num2 / num4), (int)(num3 / num4)));
		}
		catch
		{
			return Color.Black;
		}
		finally
		{
			if (intPtr4 != IntPtr.Zero)
			{
				SelectObject(intPtr2, intPtr4);
			}
			if (intPtr3 != IntPtr.Zero)
			{
				DeleteObject(intPtr3);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				DeleteDC(intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				ReleaseDC(IntPtr.Zero, intPtr);
			}
		}
	}

	private static Color BoostSat(Color c)
	{
		float hue = c.GetHue();
		float saturation = c.GetSaturation();
		float val = (float)(int)Math.Max(c.R, Math.Max(c.G, c.B)) / 255f;
		saturation = Math.Min(1f, saturation * 1.6f + 0.1f);
		val = Math.Max(0.15f, val);
		return KbFx.Hsv(hue, saturation, val);
	}
}
