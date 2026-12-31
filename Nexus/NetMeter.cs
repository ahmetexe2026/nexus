using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class NetMeter : Smooth
{
	private static Font glyph;

	public bool Hover;

	public NetMeter()
	{
		Cursor = Cursors.Hand;
		if (glyph == null || Math.Abs(glyph.Size - 10f * T.FontScale) > 0.01f)
		{
			glyph = new Font("Segoe MDL2 Assets", 10f * T.FontScale);
		}
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		Hover = true;
		Invalidate();
		base.OnMouseEnter(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		Hover = false;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		RectangleF r = new RectangleF(0.5f, 0.5f, (float)Width - 1.5f, (float)Height - 1.5f);
		U.FillRR(graphics, r, r.Height / 2f, Hover ? T.CardHi : T.Card);
		U.DrawRR(graphics, r, r.Height / 2f, Hover ? U.A(T.Red, 150) : T.Line, 1f);
		bool flag = NetUtil.Kind == "Wi-Fi";
		string s;
		if (flag)
		{
			s = "\ue701";
		}
		else
		{
			s = ((NetUtil.Kind == "Ethernet") ? "\ue839" : "\uf384");
		}
		U.TxtBox(graphics, s, glyph, T.Red, new RectangleF(U.S(8f), 0f, U.S(20f), Height), StringAlignment.Center, StringAlignment.Center);
		string s2 = ((NetUtil.Kind == "Bağlantı yok") ? "Bağlantı yok" : ("↓ " + NetUtil.Rate(NetUtil.Down) + "   ↑ " + NetUtil.Rate(NetUtil.Up)));
		U.TxtBox(graphics, s2, T.Bold, T.Text, new RectangleF(U.S(32f), 0f, Width - U.S(120f), Height), StringAlignment.Near, StringAlignment.Center);
		string s3;
		if (NetUtil.PingMs >= 0.0)
		{
			s3 = NetUtil.PingMs.ToString("0") + " ms";
		}
		else
		{
			s3 = ((flag && NetUtil.Signal >= 0) ? ("%" + NetUtil.Signal) : "");
		}
		U.TxtBox(graphics, s3, T.Tiny, T.Sub, new RectangleF(Width - U.S(86f), 0f, U.S(40f), Height), StringAlignment.Far, StringAlignment.Center);
		float[] array;
		lock (NetUtil.DownHist)
		{
			array = NetUtil.DownHist.ToArray();
		}
		if (array.Length <= 1)
		{
			return;
		}
		try
		{
			float num = Width - U.S(42f);
			float num2 = Width - U.S(10f);
			float num3 = U.S(7f);
			float num4 = Height - U.S(7f);
			float num5 = 1f;
			float[] array2 = array;
			foreach (float num6 in array2)
			{
				if (!float.IsNaN(num6) && !float.IsInfinity(num6))
				{
					num5 = Math.Max(num5, num6);
				}
			}
			PointF[] array3 = new PointF[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				float num7 = ((float.IsNaN(array[j]) || float.IsInfinity(array[j])) ? 0f : Math.Max(0f, array[j]));
				ref PointF reference = ref array3[j];
				reference = new PointF(num + (num2 - num) * (float)j / (float)(array.Length - 1), num4 - (num4 - num3) * num7 / num5);
			}
			using Pen pen = new Pen(T.Red, Math.Max(1f, U.K));
			graphics.DrawLines(pen, array3);
		}
		catch
		{
		}
	}
}
