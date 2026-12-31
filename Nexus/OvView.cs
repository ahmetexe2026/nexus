using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class OvView : Smooth
{
	public string FpsText = "--";

	public string FpsSub = "";

	public string Head = "";

	public Color FpsColor = T.Text;

	public string[] K = new string[0];

	public string[] V = new string[0];

	public Color[] C = new Color[0];

	private readonly Font big = new Font("Segoe UI Semibold", 30f * T.FontScale);

	private readonly Font val = new Font("Segoe UI Semibold", 9.5f * T.FontScale);

	public OvView()
	{
		BackColor = T.Card;
	}

	protected override void Dispose(bool d)
	{
		if (d)
		{
			big.Dispose();
			val.Dispose();
		}
		base.Dispose(d);
	}

	private static void Raw(Graphics g, string s, Font f, Color c, RectangleF r, StringAlignment h)
	{
		using SolidBrush brush = new SolidBrush(c);
		using StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = h;
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Trimming = StringTrimming.EllipsisCharacter;
		stringFormat.FormatFlags = StringFormatFlags.NoWrap;
		g.DrawString(I18n.Pct(s ?? ""), f, brush, r, stringFormat);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		int num = U.S(16f);
		U.Txt(graphics, "NEXUS · OYUN İÇİ", T.Tiny, T.Red, num, U.S(12f));
		U.TxtBox(graphics, "Shift+F2 / Esc", T.Tiny, T.Dim, new RectangleF(Width / 2, U.S(10f), Width / 2 - num, U.S(16f)), StringAlignment.Far, StringAlignment.Near);
		Raw(graphics, FpsText, big, FpsColor, new RectangleF(num - U.S(4f), U.S(28f), U.S(150f), U.S(56f)), StringAlignment.Near);
		Raw(graphics, "FPS", T.Bold, T.Sub, new RectangleF(U.S(150f), U.S(36f), U.S(60f), U.S(20f)), StringAlignment.Near);
		Raw(graphics, Head, T.Bold, T.Text, new RectangleF(U.S(190f), U.S(36f), Width - U.S(190f) - num, U.S(20f)), StringAlignment.Far);
		Raw(graphics, FpsSub, T.Small, T.Dim, new RectangleF(U.S(150f), U.S(58f), Width - U.S(150f) - num, U.S(20f)), StringAlignment.Far);
		using (Pen pen = new Pen(T.Line))
		{
			graphics.DrawLine(pen, num, U.S(90f), Width - num, U.S(90f));
		}
		int num2 = (K.Length + 1) / 2;
		int num3 = U.S(19f);
		int num4 = U.S(98f);
		int num5 = U.S(20f);
		float num6 = (float)(Width - 2 * num - num5) / 2f;
		for (int i = 0; i < K.Length; i++)
		{
			int num7 = i / num2;
			int num8 = i % num2;
			RectangleF r = new RectangleF((float)num + (float)num7 * (num6 + (float)num5), num4 + num8 * num3, num6, num3);
			U.TxtBox(graphics, K[i], T.Small, T.Sub, r, StringAlignment.Near, StringAlignment.Center);
			Raw(graphics, (i < V.Length) ? V[i] : "", val, (i < C.Length) ? C[i] : T.Text, r, StringAlignment.Far);
		}
		using (Pen pen2 = new Pen(T.Line))
		{
			graphics.DrawLine(pen2, num, num4 + num2 * num3 + U.S(6f), Width - num, num4 + num2 * num3 + U.S(6f));
		}
		U.Txt(graphics, "FAN", T.Tiny, T.Sub, num, num4 + num2 * num3 + U.S(12f));
	}
}
