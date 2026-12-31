using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class TweakRow : Smooth
{
	public Tweak Tw;

	public TweakView View;

	public FlatBtn Btn;

	public bool Working;

	public TweakRow(Tweak t)
	{
		Tw = t;
		BackColor = T.Card;
		Btn = new FlatBtn("...");
		Btn.Visible = false;
		Controls.Add(Btn);
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (Btn != null)
		{
			Btn.Location = new Point(Width - Btn.Width - U.S(14f), (Height - Btn.Height) / 2);
		}
	}

	public void SetView(TweakView v)
	{
		View = v;
		Btn.Visible = v != null && v.Button != null;
		if (Btn.Visible)
		{
			Btn.Text = v.Button;
		}
		Btn.Enabled = !Working;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		U.Txt(graphics, Tw.Title, T.Bold, T.Text, U.S(16f), U.S(9f));
		U.TxtBox(graphics, Tw.Desc, T.Small, T.Sub, new RectangleF(U.S(16f), U.S(28f), Width - U.S(340f), Height - U.S(30f)), StringAlignment.Near, StringAlignment.Near);
		string s;
		if (Working)
		{
			s = "ÇALIŞIYOR";
		}
		else
		{
			s = ((View == null) ? "KONTROL…" : View.Status);
		}
		Color c = ((Working || View == null) ? T.Sub : View.Color);
		float right = (Btn.Visible ? (Btn.Left - U.S(12f)) : (Width - U.S(16f)));
		SizeF sizeF = graphics.MeasureString(s, T.Tiny);
		U.Pill(graphics, s, T.Tiny, c, right, ((float)Height - sizeF.Height - (float)U.S(4f)) / 2f);
	}
}
