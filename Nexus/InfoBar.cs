using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class InfoBar : Smooth
{
	public string Msg = "Hazır";

	public string RightText = "";

	public Color Dot = T.Green;

	public System.Action<string, Color> Notify;

	public void Set(string msg, Color dot)
	{
		Quiet(msg, dot);
		Notify?.Invoke(msg, dot);
	}

	// Kendiliğinden değişen durumlar (AI watt'ı gibi): yalnızca bu satırda görünür.
	public void Quiet(string msg, Color dot)
	{
		Msg = msg;
		Dot = dot;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		float num = U.S(9f);
		using (SolidBrush brush = new SolidBrush(Dot))
		{
			graphics.FillEllipse(brush, U.S(16f), ((float)Height - num) / 2f, num, num);
		}
		U.Txt(graphics, "DURUM", T.Tiny, T.Sub, U.S(34f), U.S(10f));
		// Uzun ileti yarıda kesilmesin: sığmıyorsa sağdaki ipucu gizlenir, yine sığmıyorsa yazı küçülür.
		string text = I18n.L(Msg);
		float full = Width - U.S(48f);
		float need = graphics.MeasureString(text, T.Bold).Width + 2f;
		bool wide = need > (float)Width * 0.6f;
		U.TxtBox(graphics, "\u200b" + text, (need > full) ? T.Small : T.Bold, T.Text, new RectangleF(U.S(34f), U.S(24f), wide ? full : ((float)Width * 0.6f), U.S(22f)), StringAlignment.Near, StringAlignment.Near);
		if (!wide)
		{
			U.TxtBox(graphics, RightText, T.Small, T.Dim, new RectangleF((float)Width * 0.6f, 0f, (float)Width * 0.4f - (float)U.S(16f), Height), StringAlignment.Far, StringAlignment.Center);
		}
	}
}
