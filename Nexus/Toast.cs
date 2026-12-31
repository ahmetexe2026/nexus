using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

// Durum satırı yalnızca Kontrol Paneli'nde var. Başka bir sayfadayken bir düğmenin sonucu burada kısa süre görünür.
internal class Toast : Smooth
{
	private string msg = "";

	private Color dot = T.Green;

	private readonly Timer hide = new Timer();

	public Toast()
	{
		Visible = false;
		Cursor = Cursors.Hand;
		hide.Tick += (object s, EventArgs e) =>
		{
			hide.Stop();
			Visible = false;
		};
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			hide.Dispose();
		}
		base.Dispose(disposing);
	}

	protected override void OnClick(EventArgs e)
	{
		hide.Stop();
		Visible = false;
		base.OnClick(e);
	}

	public void Pop(string text, Color color, Rectangle area)
	{
		msg = I18n.L(text ?? "");
		dot = color;
		int max = Math.Min(area.Width - U.S(60f), U.S(780f)) - U.S(58f);
		SizeF size;
		using (Graphics g = CreateGraphics())
		{
			size = g.MeasureString(msg, T.Bold, max);
		}
		int w = (int)Math.Ceiling(size.Width) + U.S(58f);
		int h = Math.Max(U.S(44f), (int)Math.Ceiling(size.Height) + U.S(24f));
		SetBounds(area.X + (area.Width - w) / 2, area.Bottom - h - U.S(18f), w, h);
		Region old = Region;
		using (System.Drawing.Drawing2D.GraphicsPath path = U.RR(new RectangleF(0f, 0f, w, h), U.S(10f)))
		{
			Region = new Region(path);
		}
		old?.Dispose();
		hide.Stop();
		hide.Interval = Math.Max(3000, Math.Min(8000, 2200 + msg.Length * 45));
		hide.Start();
		Visible = true;
		BringToFront();
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		g.Clear(T.CardHi);
		U.DrawRR(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), U.S(10f), U.A(dot, 150), 1.5f);
		float d = U.S(9f);
		using (SolidBrush brush = new SolidBrush(dot))
		{
			g.FillEllipse(brush, U.S(18f), (Height - d) / 2f, d, d);
		}
		U.TxtBox(g, "\u200b" + msg, T.Bold, T.Text, new RectangleF(U.S(38f), 0f, Width - U.S(50f), Height), StringAlignment.Near, StringAlignment.Center);
	}
}

// NEXUS penceresine yapılan son tıklamanın zamanı (bildirimi arka plan olaylarından ayırt etmek için).
internal class ClickWatch : IMessageFilter
{
	public static int LastAt = Environment.TickCount - 100000;

	public static bool Recent => unchecked(Environment.TickCount - LastAt) < 3000;

	public bool PreFilterMessage(ref Message m)
	{
		if (m.Msg == 0x202 || (m.Msg == 0x100 && ((int)m.WParam == 13 || (int)m.WParam == 32)))
		{
			LastAt = Environment.TickCount;
		}
		return false;
	}
}
