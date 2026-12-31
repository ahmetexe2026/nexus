using System;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class Slider : Smooth
{
	public string Caption = "";

	public int Min;

	public int Max = 100;

	public int Value = 50;

	public int Step = 1;

	public Color Accent = T.Red;

	public Func<int, string> Fmt;

	private bool drag;

	private RectangleF Track => new RectangleF(U.S(8f), Height - U.S(16f), Width - U.S(16f), U.S(6f));

	public event EventHandler Changed;

	public Slider()
	{
		Cursor = Cursors.Hand;
	}

	protected override void OnEnabledChanged(EventArgs e)
	{
		Invalidate();
		base.OnEnabledChanged(e);
	}

	private void SetFromX(int x)
	{
		RectangleF track = Track;
		double num = Math.Max(0f, Math.Min(1f, ((float)x - track.X) / track.Width));
		int val = Min + (int)Math.Round(num * (double)(Max - Min) / (double)Step) * Step;
		val = Math.Max(Min, Math.Min(Max, val));
		if (val != Value)
		{
			Value = val;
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
		U.Txt(graphics, Caption, T.Bold, Enabled ? T.Text : T.Dim, U.S(4f), 0f);
		string s = ((Fmt != null) ? Fmt(Value) : Value.ToString());
		U.TxtBox(graphics, s, T.Bold, Enabled ? Accent : T.Dim, new RectangleF(0f, 0f, Width - U.S(4f), U.S(20f)), StringAlignment.Far, StringAlignment.Near);
		RectangleF track = Track;
		U.FillRR(graphics, track, track.Height / 2f, T.Line);
		double num = (double)(Value - Min) / (double)Math.Max(1, Max - Min);
		if (Min < 0)
		{
			double num2 = (double)(-Min) / (double)(Max - Min);
			float num3 = track.X + (float)(Math.Min(num2, num) * (double)track.Width);
			float num4 = track.X + (float)(Math.Max(num2, num) * (double)track.Width);
			if (num4 - num3 > 1f)
			{
				U.FillRR(graphics, new RectangleF(num3, track.Y, num4 - num3, track.Height), track.Height / 2f, Enabled ? Accent : T.Dim);
			}
			using Pen pen = new Pen(T.Sub);
			graphics.DrawLine(pen, track.X + (float)(num2 * (double)track.Width), track.Y - (float)U.S(3f), track.X + (float)(num2 * (double)track.Width), track.Bottom + (float)U.S(3f));
		}
		else if (num > 0.0)
		{
			U.FillRR(graphics, new RectangleF(track.X, track.Y, (float)(num * (double)track.Width), track.Height), track.Height / 2f, Enabled ? Accent : T.Dim);
		}
		float num5 = track.X + (float)(num * (double)track.Width);
		float num6 = U.S(16f);
		using SolidBrush brush = new SolidBrush(Enabled ? Color.White : T.Sub);
		graphics.FillEllipse(brush, num5 - num6 / 2f, track.Y + track.Height / 2f - num6 / 2f, num6, num6);
	}
}
