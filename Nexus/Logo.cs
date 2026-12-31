using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Nexus;

internal class Logo : Smooth
{
	private static Font wordFont;

	private static float wordPx;

	private static Font WordFont(float px)
	{
		if (wordFont == null || wordPx != px)
		{
			if (wordFont != null)
			{
				wordFont.Dispose();
			}
			wordFont = null;
			wordPx = px;
			try
			{
				wordFont = new Font("Bahnschrift SemiBold", px, FontStyle.Regular, GraphicsUnit.Pixel);
				if (wordFont.Name != "Bahnschrift SemiBold")
				{
					wordFont.Dispose();
					wordFont = null;
				}
			}
			catch
			{
				wordFont = null;
			}
			if (wordFont == null)
			{
				wordFont = new Font("Segoe UI Semibold", px, FontStyle.Regular, GraphicsUnit.Pixel);
			}
		}
		return wordFont;
	}

	public static float DrawWord(Graphics g, string word, float x, float y, float px, float track, Color c, Color accent, int accentIdx)
	{
		Font font = WordFont(px);
		using StringFormat stringFormat = (StringFormat)StringFormat.GenericTypographic.Clone();
		stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		TextRenderingHint textRenderingHint = g.TextRenderingHint;
		g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		float num = x;
		for (int i = 0; i < word.Length; i++)
		{
			string s = word[i].ToString();
			using (SolidBrush brush = new SolidBrush((i == accentIdx && accent != Color.Empty) ? accent : c))
			{
				g.DrawString(s, font, brush, num, y, stringFormat);
			}
			num += g.MeasureString(s, font, PointF.Empty, stringFormat).Width + ((i < word.Length - 1) ? track : 0f);
		}
		g.TextRenderingHint = textRenderingHint;
		return num - x;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		Amblem.DrawFancy(graphics, U.S(36f), U.S(38f), U.S(56f), T.Red);
		DrawWord(graphics, "NEXUS", U.S(70f), U.S(15f), U.S(31f), U.S(6f), T.Text, T.Red, 2);
		using (SolidBrush brush = new SolidBrush(T.Red))
		{
			graphics.FillPolygon(brush, new PointF[4]
			{
				new PointF(U.S(72f), U.S(55f)),
				new PointF(U.S(86f), U.S(55f)),
				new PointF(U.S(83f), U.S(58f)),
				new PointF(U.S(69f), U.S(58f))
			});
		}
		U.Txt(graphics, "PERFORMANS MERKEZİ", T.Tiny, T.Sub, U.S(89f), U.S(50f));
	}

	public static void DrawGhost(Graphics g, float x, float y, float s, Color body, Color eyes)
	{
		Amblem.Draw(g, x + s / 2f, y + s / 2f, s, body);
	}
}
