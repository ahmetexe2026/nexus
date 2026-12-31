using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class KbPreview : Smooth
{
	public Color[] Colors = new Color[4]
	{
		Color.Gray,
		Color.Gray,
		Color.Gray,
		Color.Gray
	};

	public int Selected = -1;

	public bool LightOff;

	public KbPreview()
	{
		BackColor = T.Card;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		U.Txt(graphics, "ÖNİZLEME  ·  Victus tek bölge RGB (tüm klavye aynı renkte yanar)", T.Tiny, T.Sub, U.S(16f), U.S(12f));
		Color c = (LightOff ? Color.FromArgb(30, 32, 40) : Colors[0]);
		string s = (LightOff ? "KAPALI" : ("#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2")));
		U.TxtBox(graphics, s, T.Tiny, LightOff ? T.Dim : T.Text, new RectangleF(Width - U.S(150f), U.S(10f), U.S(134f), U.S(16f)), StringAlignment.Far, StringAlignment.Near);
		RectangleF r = new RectangleF(U.S(24f), U.S(36f), Width - U.S(48f), Height - U.S(50f));
		if (!LightOff)
		{
			U.FillRR(graphics, new RectangleF(r.X - (float)U.S(6f), r.Y - (float)U.S(4f), r.Width + (float)U.S(12f), r.Height + (float)U.S(10f)), U.S(14f), U.A(c, 45));
		}
		U.FillRR(graphics, r, U.S(10f), Color.FromArgb(10, 11, 16));
		int num = 15;
		int num2 = 5;
		float num3 = r.Width / (float)num;
		float num4 = r.Height / (float)num2;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				float num5 = r.X + (float)j * num3 + 2f;
				float num6 = num3 - 4f;
				if (i == num2 - 1)
				{
					if (j > 4 && j < 10)
					{
						continue;
					}
					if (j == 4)
					{
						num6 = num3 * 6f - 4f;
					}
				}
				RectangleF r2 = new RectangleF(num5, r.Y + (float)i * num4 + 2f, num6, num4 - 4f);
				using (SolidBrush brush = new SolidBrush(U.A(c, 60)))
				{
					graphics.FillRectangle(brush, r2.X - 1f, r2.Y - 1f, r2.Width + 2f, r2.Height + 2f);
				}
				U.FillRR(graphics, r2, U.S(3f), Color.FromArgb(26, 28, 36));
				using (Pen pen = new Pen(U.A(c, 230), Math.Max(1.5f, U.K * 1.5f)))
				{
					graphics.DrawLine(pen, r2.X + 3f, r2.Bottom - 2f, r2.Right - 3f, r2.Bottom - 2f);
				}
				using SolidBrush brush2 = new SolidBrush(U.A(c, 90));
				graphics.FillRectangle(brush2, r2.X + 2f, r2.Y + 2f, r2.Width - 4f, r2.Height - 6f);
			}
		}
	}
}
