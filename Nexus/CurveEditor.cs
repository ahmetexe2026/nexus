using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

internal class CurveEditor : Smooth
{
	private const int TMIN = 30;

	private const int TMAX = 95;

	public int[] Ts = new int[5] { 45, 55, 65, 75, 85 };

	public int[] Ps = new int[5] { 25, 35, 55, 75, 100 };

	public double CurTemp = -1.0;

	private int dragIdx = -1;

	private RectangleF Plot => new RectangleF(U.S(46f), U.S(16f), Width - U.S(66f), Height - U.S(44f));

	public event EventHandler Changed;

	public CurveEditor()
	{
		BackColor = T.Card;
		Cursor = Cursors.Hand;
	}

	private PointF Pt(int i)
	{
		RectangleF plot = Plot;
		return new PointF(plot.X + (float)(Ts[i] - 30) / 65f * plot.Width, plot.Bottom - (float)Ps[i] / 100f * plot.Height);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		for (int i = 0; i < Ts.Length; i++)
		{
			PointF pointF = Pt(i);
			if (Math.Abs(pointF.X - (float)e.X) < (float)U.S(14f) && Math.Abs(pointF.Y - (float)e.Y) < (float)U.S(18f))
			{
				dragIdx = i;
				break;
			}
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		if (dragIdx >= 0)
		{
			RectangleF plot = Plot;
			int val = (int)Math.Round((plot.Bottom - (float)e.Y) / plot.Height * 100f / 5f) * 5;
			val = Math.Max(20, Math.Min(100, val));
			if (dragIdx > 0)
			{
				val = Math.Max(val, Ps[dragIdx - 1]);
			}
			if (dragIdx < Ps.Length - 1)
			{
				val = Math.Min(val, Ps[dragIdx + 1]);
			}
			if (val != Ps[dragIdx])
			{
				Ps[dragIdx] = val;
				Invalidate();
			}
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		if (dragIdx >= 0)
		{
			dragIdx = -1;
			if (Changed != null)
			{
				Changed(this, EventArgs.Empty);
			}
		}
		base.OnMouseUp(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = Prep(e);
		PaintCard(graphics, T.Card, T.Line, U.S(10f));
		RectangleF plot = Plot;
		using (Pen pen = new Pen(U.A(T.Line, 200)))
		{
			for (int i = 0; i <= 100; i += 25)
			{
				float num = plot.Bottom - (float)i / 100f * plot.Height;
				graphics.DrawLine(pen, plot.X, num, plot.Right, num);
				U.TxtBox(graphics, "%" + i, T.Tiny, T.Dim, new RectangleF(0f, num - (float)U.S(8f), plot.X - (float)U.S(6f), U.S(16f)), StringAlignment.Far, StringAlignment.Center);
			}
			for (int j = 30; j <= 90; j += 10)
			{
				float num2 = plot.X + (float)(j - 30) / 65f * plot.Width;
				graphics.DrawLine(pen, num2, plot.Y, num2, plot.Bottom);
				U.TxtBox(graphics, j + "°", T.Tiny, T.Dim, new RectangleF(num2 - (float)U.S(20f), plot.Bottom + (float)U.S(4f), U.S(40f), U.S(16f)), StringAlignment.Center, StringAlignment.Near);
			}
		}
		if (CurTemp > 0.0)
		{
			float num3 = plot.X + (float)((Math.Min(95.0, Math.Max(30.0, CurTemp)) - 30.0) / 65.0) * plot.Width;
			using (Pen pen2 = new Pen(T.Amber, 1.5f))
			{
				pen2.DashStyle = DashStyle.Dash;
				graphics.DrawLine(pen2, num3, plot.Y, num3, plot.Bottom);
			}
			U.Txt(graphics, CurTemp.ToString("0") + "°C", T.Tiny, T.Amber, num3 + (float)U.S(4f), plot.Y);
		}
		PointF[] array = new PointF[Ts.Length + 2];
		ref PointF reference = ref array[0];
		reference = new PointF(plot.X, Pt(0).Y);
		for (int k = 0; k < Ts.Length; k++)
		{
			ref PointF reference2 = ref array[k + 1];
			reference2 = Pt(k);
		}
		ref PointF reference3 = ref array[array.Length - 1];
		reference3 = new PointF(plot.Right, Pt(Ts.Length - 1).Y);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddLines(array);
			graphicsPath.AddLine(plot.Right, array[array.Length - 1].Y, plot.Right, plot.Bottom);
			graphicsPath.AddLine(plot.Right, plot.Bottom, plot.X, plot.Bottom);
			graphicsPath.CloseFigure();
			using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(plot.X, plot.Y - 1f, plot.Width, plot.Height + 2f), U.A(T.Cyan, 70), U.A(T.Cyan, 0), 90f);
			graphics.FillPath(brush, graphicsPath);
		}
		using (Pen pen3 = new Pen(T.Cyan, U.S(2f)))
		{
			pen3.LineJoin = LineJoin.Round;
			graphics.DrawLines(pen3, array);
		}
		for (int l = 0; l < Ts.Length; l++)
		{
			PointF pointF = Pt(l);
			float num4 = U.S(12f);
			using (SolidBrush brush2 = new SolidBrush((l == dragIdx) ? T.Red : Color.White))
			{
				graphics.FillEllipse(brush2, pointF.X - num4 / 2f, pointF.Y - num4 / 2f, num4, num4);
			}
			U.TxtBox(graphics, "%" + Ps[l], T.Tiny, T.Text, new RectangleF(pointF.X - (float)U.S(24f), pointF.Y - (float)U.S(24f), U.S(48f), U.S(14f)), StringAlignment.Center, StringAlignment.Near);
		}
	}
}
