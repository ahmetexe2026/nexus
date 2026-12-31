using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Nexus;

internal class SettingRow : Smooth
{
	public string Title;

	public string Desc;

	public string Hint;

	public string LockText = "AI kapalı · NEXUS × AI menüsünden AI'yi açın.";

	public string LockPill = "AI KAPALI";

	public Toggle Tg;

	private bool locked;

	private bool link;

	private bool hover;

	public string LinkState;

	public bool LinkOn;

	public bool Locked
	{
		get
		{
			return locked;
		}
		set
		{
			locked = value;
			Tg.Locked = value;
			Cursor = (value ? Cursors.No : Cursors.Default);
			Invalidate();
		}
	}

	public bool Link
	{
		get
		{
			return link;
		}
		set
		{
			link = value;
			Tg.Visible = !value;
			Cursor = (value ? Cursors.Hand : Cursors.Default);
			Invalidate();
		}
	}

	public SettingRow(string title, string desc)
	{
		Title = title;
		Desc = desc;
		BackColor = T.Card;
		Tg = new Toggle();
		Controls.Add(Tg);
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		hover = true;
		if (link)
		{
			Invalidate();
		}
		base.OnMouseEnter(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		hover = false;
		if (link)
		{
			Invalidate();
		}
		base.OnMouseLeave(e);
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (Tg != null)
		{
			Tg.Location = new Point(Width - Tg.Width - U.S(18f), (Height - Tg.Height) / 2);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		U.Txt(graphics, Title, T.Bold, locked ? T.Dim : T.Text, U.S(16f), U.S(9f));
		if (locked)
		{
			float num = U.S(13f);
			float num2 = U.S(16f);
			float num3 = U.S(31f);
			using (Pen pen = new Pen(T.Amber, Math.Max(1.4f, U.S(1.6f))))
			{
				graphics.DrawEllipse(pen, num2, num3, num, num);
				graphics.DrawLine(pen, num2 + num * 0.2f, num3 + num * 0.8f, num2 + num * 0.8f, num3 + num * 0.2f);
			}
			U.TxtBox(graphics, LockText, T.Small, T.Amber, new RectangleF(U.S(36f), U.S(29f), Width - U.S(220f), U.S(18f)), StringAlignment.Near, StringAlignment.Near);
			U.Pill(graphics, LockPill, T.Tiny, T.Dim, Tg.Left - U.S(14f), (float)(Height - U.S(18f)) / 2f);
		}
		else
		{
			U.TxtBox(graphics, Desc, T.Small, T.Sub, new RectangleF(U.S(16f), U.S(28f), Width - U.S(200f), Height - U.S(30f)), StringAlignment.Near, StringAlignment.Near);
		}
		if (link)
		{
			float num4 = U.S(34f);
			float num5 = (float)(Width - U.S(18f)) - num4 / 2f;
			float num6 = (float)Height / 2f;
			using (SolidBrush brush = new SolidBrush(U.A(T.Red, hover ? 70 : 38)))
			{
				graphics.FillEllipse(brush, num5 - num4 / 2f, num6 - num4 / 2f, num4, num4);
			}
			using (Pen pen2 = new Pen(T.Red, U.S(2.2f)))
			{
				LineCap startCap = (pen2.EndCap = LineCap.Round);
				pen2.StartCap = startCap;
				pen2.LineJoin = LineJoin.Round;
				float num7 = U.S(5f) + (hover ? U.S(1.5f) : 0);
				graphics.DrawLines(pen2, new PointF[3]
				{
					new PointF(num5 - (float)U.S(3f) + (float)(hover ? U.S(1.5f) : 0), num6 - (float)U.S(6f)),
					new PointF(num5 + num7 - (float)U.S(2f), num6),
					new PointF(num5 - (float)U.S(3f) + (float)(hover ? U.S(1.5f) : 0), num6 + (float)U.S(6f))
				});
			}
			if (!string.IsNullOrEmpty(LinkState))
			{
				U.Pill(graphics, LinkState, T.Tiny, LinkOn ? T.Green : T.Dim, num5 - num4 / 2f - (float)U.S(10f), num6 - (float)U.S(9f));
			}
		}
		else if (!locked && !string.IsNullOrEmpty(Hint))
		{
			U.Pill(graphics, Hint.ToUpper(new CultureInfo("tr-TR")), T.Tiny, (Hint == "gerekli" || Hint == "önerilen") ? T.Green : T.Amber, Tg.Left - U.S(14f), (float)(Height - U.S(18f)) / 2f);
		}
	}
}
