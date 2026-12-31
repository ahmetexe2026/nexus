using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class AiBar : Smooth
{
	public string Msg = "Kapalı — modu sen seçiyorsun";

	public string Stats = "";

	public bool On;

	public Toggle Tg;

	private bool hover;

	public AiBar()
	{
		BackColor = T.Card;
		Tg = new Toggle();
		Tg.Visible = false;
		Controls.Add(Tg);
		Cursor = Cursors.Hand;
	}

	public void Set(string msg, string stats, bool on)
	{
		Msg = msg;
		Stats = stats;
		On = on;
		Invalidate();
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		hover = true;
		Invalidate();
		base.OnMouseEnter(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		hover = false;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		Color fill = (hover ? T.CardHi : T.Card);
		Color border;
		if (On)
		{
			border = U.A(T.Red, 170);
		}
		else
		{
			border = (hover ? U.A(T.Red, 120) : T.Line);
		}
		PaintCard(graphics, fill, border, U.S(10f));
		float num = U.S(10f);
		using (SolidBrush brush = new SolidBrush(On ? Color.FromArgb(255, 80, 230, 140) : T.Dim))
		{
			graphics.FillEllipse(brush, U.S(16f), ((float)Height - num) / 2f, num, num);
		}
		U.Txt(graphics, "NEXUS × AI", T.Tiny, On ? T.Red : T.Sub, U.S(34f), U.S(8f));
		float num2 = graphics.MeasureString(I18n.L("NEXUS × AI"), T.Tiny).Width;
		U.Pill(graphics, On ? "AÇIK" : "KAPALI", T.Tiny, On ? T.Green : T.Dim, (float)U.S(34f) + num2 + (float)U.S(8f) + graphics.MeasureString(I18n.L(On ? "AÇIK" : "KAPALI"), T.Tiny).Width + (float)U.S(10f), U.S(5f));
		U.TxtBox(graphics, On ? Msg : "AI kapalı — açmak ve ayarlamak için tıkla", T.Bold, T.Text, new RectangleF(U.S(34f), U.S(23f), (float)Width * 0.6f, U.S(20f)), StringAlignment.Near, StringAlignment.Near);
		U.TxtBox(graphics, Stats, T.Small, T.Dim, new RectangleF((float)Width * 0.6f, 0f, (float)Width * 0.4f - (float)U.S(70f), Height), StringAlignment.Far, StringAlignment.Center);
		float num3 = U.S(30f);
		float num4 = (float)(Width - U.S(16f)) - num3 / 2f;
		float num5 = (float)Height / 2f;
		using (SolidBrush brush2 = new SolidBrush(hover ? T.Red : U.A(T.Red, 40)))
		{
			graphics.FillEllipse(brush2, num4 - num3 / 2f, num5 - num3 / 2f, num3, num3);
		}
		using Pen pen = new Pen(hover ? T.OnAccent : T.Red, Math.Max(1.8f, U.S(2.2f)));
		LineCap startCap = (pen.EndCap = LineCap.Round);
		pen.StartCap = startCap;
		pen.LineJoin = LineJoin.Round;
		float num6 = U.S(5f);
		float num7 = (hover ? U.S(2f) : 0);
		graphics.DrawLines(pen, new PointF[3]
		{
			new PointF(num4 - num6 * 0.5f + num7, num5 - num6),
			new PointF(num4 + num6 * 0.5f + num7, num5),
			new PointF(num4 - num6 * 0.5f + num7, num5 + num6)
		});
	}
}
