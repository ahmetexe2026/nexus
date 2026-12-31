using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class WattBar : Smooth
{
	public int Min = 8;

	public int Max = 65;

	public int Value = 20;

	public float Live = -1f;

	public bool Dim;

	private bool drag;

	public int[] edges = new int[2] { 25, 45 };

	public string[] Zones = new string[3] { "GÜVENLİ", "PERFORMANS", "SOĞUTUCU ŞART" };

	public int[] Snap;

	private RectangleF Track => new RectangleF(U.S(10f), U.S(34f), Width - U.S(20f), U.S(22f));

	public event EventHandler Changed;

	public WattBar()
	{
		Cursor = Cursors.Hand;
	}

	private float X(double w)
	{
		RectangleF track = Track;
		return track.X + (float)((w - (double)Min) / (double)(Max - Min)) * track.Width;
	}

	private void SetFromX(int x)
	{
		RectangleF track = Track;
		double num = Math.Max(0f, Math.Min(1f, ((float)x - track.X) / track.Width));
		int num2 = Math.Max(Min, Math.Min(Max, (int)Math.Round((double)Min + num * (double)(Max - Min))));
		if (Snap != null)
		{
			int num3 = Snap[0];
			int[] snap = Snap;
			foreach (int num4 in snap)
			{
				if (Math.Abs(num4 - num2) < Math.Abs(num3 - num2))
				{
					num3 = num4;
				}
			}
			num2 = num3;
		}
		if (num2 != Value)
		{
			Value = num2;
			Invalidate();
			if (Changed != null)
			{
				Changed(this, EventArgs.Empty);
			}
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			drag = true;
			SetFromX(e.X);
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		if (drag)
		{
			SetFromX(e.X);
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		drag = false;
		base.OnMouseUp(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		RectangleF track = Track;
		Color[] array = new Color[3]
		{
			T.Green,
			T.Amber,
			T.Red
		};
		string[] zones = Zones;
		float[] array2 = new float[4]
		{
			track.X,
			X(edges[0]),
			X(edges[1]),
			track.Right
		};
		int a = (Dim ? 60 : 150);
		for (int i = 0; i < 3; i++)
		{
			RectangleF rect = new RectangleF(array2[i], track.Y, array2[i + 1] - array2[i], track.Height);
			using (SolidBrush brush = new SolidBrush(U.A(array[i], a)))
			{
				graphics.FillRectangle(brush, rect);
			}
			U.TxtBox(graphics, I18n.L(zones[i]), T.Tiny, Dim ? T.Dim : array[i], new RectangleF(array2[i], U.S(10f), array2[i + 1] - array2[i], U.S(18f)), StringAlignment.Center, StringAlignment.Near);
		}
		U.DrawRR(graphics, track, U.S(4f), T.Line, 1f);
		for (int j = (Min + 4) / 5 * 5; j <= Max; j += 5)
		{
			float num = X(j);
			bool flag = ((Snap != null) ? (Array.IndexOf(Snap, j) >= 0) : (j % 10 == 0 || j == Max));
			using (Pen pen = new Pen(U.A(T.Text, 60)))
			{
				graphics.DrawLine(pen, num, track.Bottom, num, track.Bottom + (float)U.S(flag ? 6 : 3));
			}
			if (flag)
			{
				U.TxtBox(graphics, j.ToString(), T.Tiny, T.Dim, new RectangleF(num - (float)U.S(15f), track.Bottom + (float)U.S(7f), U.S(30f), U.S(14f)), StringAlignment.Center, StringAlignment.Near);
			}
		}
		if (Live > 0f)
		{
			float num2 = X(Math.Max(Min, Math.Min(Max, Live)));
			using Pen pen2 = new Pen(Color.White, U.S(2f));
			pen2.DashStyle = DashStyle.Dot;
			graphics.DrawLine(pen2, num2, track.Y - (float)U.S(2f), num2, track.Bottom + (float)U.S(2f));
		}
		float num3 = X(Value);
		float num4 = U.S(20f);
		using (SolidBrush brush2 = new SolidBrush(Dim ? T.Sub : Color.White))
		{
			graphics.FillEllipse(brush2, num3 - num4 / 2f, track.Y + track.Height / 2f - num4 / 2f, num4, num4);
		}
		using Pen pen3 = new Pen(T.Bg, U.S(2f));
		graphics.DrawEllipse(pen3, num3 - num4 / 2f, track.Y + track.Height / 2f - num4 / 2f, num4, num4);
	}
}
