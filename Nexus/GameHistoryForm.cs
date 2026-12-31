using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Nexus;

internal class GameHistoryForm : Form
{
	private readonly int count;

	public GameHistoryForm(List<GameSession> all)
	{
		count = all.Count;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.CenterParent;
		BackColor = T.Card;
		DoubleBuffered = true;
		KeyPreview = true;
		Font = T.Body;
		ClientSize = new Size(U.S(780f), U.S(600f));
		Panel list = new Panel();
		list.AutoScroll = true;
		list.BackColor = T.Card;
		list.SetBounds(U.S(18f), U.S(84f), ClientSize.Width - U.S(30f), ClientSize.Height - U.S(150f));
		Controls.Add(list);
		int y = 0;
		for (int i = 0; i < all.Count && i < 60; i++)
		{
			GameSessionRow row = new GameSessionRow(all[i], GameHistory.Previous(all, i));
			row.SetBounds(0, y, list.Width - U.S(24f), U.S(52f));
			list.Controls.Add(row);
			y += U.S(56f);
		}
		FlatBtn close = new FlatBtn("Kapat");
		close.Primary = true;
		close.SetBounds(ClientSize.Width - U.S(138f), ClientSize.Height - U.S(50f), U.S(120f), U.S(34f));
		close.Click += (object s, EventArgs e) =>
		{
			DialogResult = DialogResult.OK;
		};
		Controls.Add(close);
		KeyDown += (object s, KeyEventArgs e) =>
		{
			if (e.KeyCode == Keys.Escape)
			{
				DialogResult = DialogResult.OK;
			}
		};
		MouseDown += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				Native.DragWindow(this);
			}
		};
		MainForm.DarkScroll(this);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		using Pen pen = new Pen(U.A(T.Red, 90));
		g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
		using SolidBrush text = new SolidBrush(T.Text);
		using SolidBrush sub = new SolidBrush(T.Sub);
		g.DrawString(I18n.L("Oyun karnesi"), T.H2, text, U.S(18f), U.S(18f));
		g.DrawString(I18n.L((count == 0) ? "Henüz oturum yok. Bir oyunu birkaç dakika oynayıp kapatınca burada görünür." : "FPS iki dakikada bir kısa örneklerle ölçülür. Ok, aynı oyunun önceki oturumuna göre farktır."), T.Small, sub, U.S(20f), U.S(54f));
	}
}

internal class GameSessionRow : Smooth
{
	private readonly GameSession s;

	private readonly GameSession prev;

	public GameSessionRow(GameSession session, GameSession previous)
	{
		s = session;
		prev = previous;
		BackColor = T.Card;
	}

	private static void Txt(Graphics g, string t, Font f, Color c, RectangleF r, bool right)
	{
		using SolidBrush b = new SolidBrush(c);
		using StringFormat sf = new StringFormat(StringFormatFlags.NoWrap);
		sf.Trimming = StringTrimming.EllipsisCharacter;
		sf.Alignment = right ? StringAlignment.Far : StringAlignment.Near;
		sf.LineAlignment = StringAlignment.Center;
		g.DrawString(t, f, b, r, sf);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Bg, T.Line, U.S(8f));
		float x = U.S(14f);
		float w = Width - x - U.S(190f);
		Txt(g, s.Game + "  ·  " + s.Start.ToString("dd.MM HH:mm") + "  ·  " + s.Minutes + " " + I18n.L("dk") + "  ·  " + I18n.L(s.Mode), T.Bold, T.Text, new RectangleF(x, U.S(6f), w, U.S(20f)), right: false);
		string sub = "GPU %" + s.Gpu + ((s.GpuMax > 0) ? (" / " + s.GpuMax + "°C") : "") + ((s.CpuAvg > 0) ? ("  ·  CPU " + s.CpuAvg + "°C (max " + s.CpuMax + ")") : "") + ((s.Oc != "0/0") ? ("  ·  OC " + s.Oc) : "") + "  ·  " + I18n.L(s.Limit);
		Txt(g, I18n.Pct(sub), T.Small, (s.CpuMax >= 95 || s.GpuMax >= 86) ? T.Amber : T.Dim, new RectangleF(x, U.S(28f), w, U.S(18f)), right: false);
		RectangleF r = new RectangleF(Width - U.S(182f), U.S(6f), U.S(168f), U.S(20f));
		Txt(g, (s.Fps > 0) ? (s.Fps + " FPS") : I18n.L("FPS ölçülemedi"), T.Bold, (s.Fps > 0) ? T.Text : T.Dim, r, right: true);
		if (s.Fps > 0)
		{
			string d = I18n.L("en düşük") + " " + s.FpsLow;
			Color c = T.Dim;
			if (prev != null)
			{
				int diff = s.Fps - prev.Fps;
				d += "   " + ((diff > 0) ? "▲ +" : ((diff < 0) ? "▼ " : "= ")) + diff;
				c = (diff > 0) ? T.Green : ((diff < 0) ? T.Amber : T.Dim);
			}
			r.Y = U.S(28f);
			Txt(g, d, T.Small, c, r, right: true);
		}
	}
}
