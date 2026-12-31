using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Nexus;

// Bir temizlik kategorisinin nereden ne sileceğini gösterir. Dosya yolları bilerek I18n.L'den geçirilmez:
// bilinmeyen metinler otomatik çeviriye gidebilir, yollar bilgisayardan çıkmamalı.
internal class CleanDetailForm : Form
{
	private const int MaxRows = 60;

	private readonly CleanCat cat;

	private readonly List<string> info = new List<string>();

	public bool KeepChanged;

	public CleanDetailForm(CleanCat c)
	{
		cat = c;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.CenterParent;
		BackColor = T.Card;
		DoubleBuffered = true;
		KeyPreview = true;
		Font = T.Body;
		ClientSize = new Size(U.S(780f), U.S(600f));
		info.Add(I18n.L(c.Explain));
		if (c.MinAgeHours > 0)
		{
			info.Add(I18n.L((c.MinAgeHours == 24) ? "Son 24 saatte değişen dosyalar silinmez" : "Son 72 saatte değişen dosyalar silinmez") + (c.NewSize > 0 ? " · " + Cleaner.Size(c.NewSize) : ""));
		}
		if (c.WorkFiles > 0)
		{
			info.Add(I18n.L("Proje dosyaları korunur (.blend, .aep, .psd, .ma…)") + ": " + c.WorkFiles + " · " + Cleaner.Size(c.WorkSize));
		}
		if (c.Note.Length > 0)
		{
			info.Add(I18n.L(c.Note));
		}
		int top = U.S(66f) + info.Count * U.S(20f) + U.S(10f);
		Panel list = new Panel();
		list.AutoScroll = true;
		list.BackColor = T.Card;
		list.SetBounds(U.S(18f), top, ClientSize.Width - U.S(30f), ClientSize.Height - top - U.S(66f));
		Controls.Add(list);
		int y = 0;
		int w = list.Width - U.S(24f);
		List<CleanItem> items = c.Items;
		for (int i = 0; i < items.Count && i < MaxRows; i++)
		{
			CleanItemRow row = new CleanItemRow(items[i]);
			row.SetBounds(0, y, w, U.S(46f));
			row.KeepToggled += () =>
			{
				KeepChanged = true;
			};
			list.Controls.Add(row);
			y += U.S(50f);
		}
		if (items.Count > MaxRows)
		{
			long rest = 0L;
			for (int j = MaxRows; j < items.Count; j++)
			{
				rest += items[j].Size;
			}
			list.Controls.Add(Lbl("+ " + (items.Count - MaxRows) + " " + I18n.L("küçük öğe daha") + " · " + Cleaner.Size(rest), y, w));
		}
		else if (items.Count == 0)
		{
			list.Controls.Add(Lbl(I18n.L("Burada silinecek bir şey yok."), y, w));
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

	private static Label Lbl(string t, int y, int w)
	{
		Label l = new Label();
		l.Text = t;
		l.Font = T.Small;
		l.ForeColor = T.Sub;
		l.BackColor = T.Card;
		l.SetBounds(U.S(8f), y + U.S(6f), w, U.S(24f));
		return l;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		using Pen pen = new Pen(U.A(T.Red, 90));
		g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
		using SolidBrush text = new SolidBrush(T.Text);
		using SolidBrush sub = new SolidBrush(T.Sub);
		g.DrawString(I18n.L(cat.Name) + "  ·  " + Cleaner.Size(cat.Size), T.H2, text, U.S(18f), U.S(18f));
		for (int i = 0; i < info.Count; i++)
		{
			g.DrawString(info[i], T.Small, sub, new RectangleF(U.S(20f), U.S(56f) + i * U.S(20f), Width - U.S(40f), U.S(18f)));
		}
		g.DrawString(I18n.L("Anahtarı kapatırsan o öğe silinmez. Satıra tıklayınca klasör açılır."), T.Small, sub, U.S(20f), Height - U.S(42f));
	}
}

internal class CleanItemRow : Smooth
{
	private readonly CleanItem it;

	private readonly Toggle tg;

	public event Action KeepToggled;

	public CleanItemRow(CleanItem item)
	{
		it = item;
		BackColor = T.Card;
		Cursor = Cursors.Hand;
		tg = new Toggle();
		tg.Location = new Point(U.S(10f), U.S(11f));
		tg.On = !Cleaner.IsKept(item.Path);
		tg.Changed += (object s, EventArgs e) =>
		{
			Cleaner.SetKept(it.Path, !tg.On);
			KeepToggled?.Invoke();
			Invalidate();
		};
		Controls.Add(tg);
	}

	protected override void OnClick(EventArgs e)
	{
		base.OnClick(e);
		try
		{
			// NEXUS yönetici olarak çalışıyor: dosya hiçbir zaman çalıştırılmaz, yalnızca Gezgin'de gösterilir.
			string dir = Directory.Exists(it.Path) ? it.Path : Path.GetDirectoryName(it.Path);
			if (dir != null && Directory.Exists(dir))
			{
				Process.Start("explorer.exe", "\"" + dir + "\"");
			}
		}
		catch
		{
		}
	}

	private static void Txt(Graphics g, string s, Font f, Color c, RectangleF r, bool right)
	{
		using SolidBrush b = new SolidBrush(c);
		using StringFormat sf = new StringFormat(StringFormatFlags.NoWrap);
		sf.Trimming = StringTrimming.EllipsisPath;
		sf.Alignment = right ? StringAlignment.Far : StringAlignment.Near;
		sf.LineAlignment = StringAlignment.Center;
		g.DrawString(s, f, b, r, sf);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		PaintCard(g, T.Bg, T.Line, U.S(8f));
		float x = U.S(64f);
		float w = Width - x - U.S(110f);
		Color c = tg.On ? T.Text : T.Dim;
		string title = it.Name + (it.What != null ? "  —  " + I18n.L(it.What) : "");
		Txt(g, title, T.Bold, c, new RectangleF(x, U.S(4f), w, U.S(19f)), right: false);
		string sub = it.Path + "  ·  " + it.Files + " " + I18n.L("dosya");
		if (it.Newest > DateTime.MinValue)
		{
			sub += "  ·  " + it.Newest.ToString("dd.MM.yyyy");
		}
		Txt(g, sub, T.Small, T.Dim, new RectangleF(x, U.S(24f), w, U.S(17f)), right: false);
		Txt(g, tg.On ? Cleaner.Size(it.Size) : I18n.L("korunuyor"), T.Bold, tg.On ? ((it.Size > 1073741824) ? T.Red : T.Text) : T.Green, new RectangleF(Width - U.S(110f), 0f, U.S(98f), Height), right: true);
	}
}
