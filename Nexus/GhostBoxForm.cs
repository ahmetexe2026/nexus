using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Nexus;

internal class GhostBoxForm : Form
{
	public static int NextWidth;

	private readonly string msg;

	private readonly string cap;

	private readonly MessageBoxIcon icon;

	private readonly Color acc;

	private float anim;

	private int msgH;

	public GhostBoxForm(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon ic)
		: this(text, caption, buttons, ic, null, null)
	{
	}

	public GhostBoxForm(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon ic, string yesText, string noText)
	{
		GhostBoxForm ghostBoxForm = this;
		msg = ((text?.StartsWith("\u200b") ?? false) ? text.Substring(1) : I18n.L(text ?? ""));
		cap = I18n.L(caption ?? "NEXUS");
		icon = ic;
		acc = ic switch
		{
			MessageBoxIcon.Hand => Color.FromArgb(240, 70, 90), 
			MessageBoxIcon.Exclamation => T.Amber, 
			_ => T.Red, 
		};
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.CenterParent;
		BackColor = T.Card;
		DoubleBuffered = true;
		KeyPreview = true;
		Opacity = 0.0;
		Font = T.Body;
		TopMost = true;
		int num = U.S((NextWidth > 0) ? NextWidth : 470);
		NextWidth = 0;
		using (Graphics graphics = CreateGraphics())
		{
			msgH = (int)Math.Ceiling(graphics.MeasureString(msg, T.Body, num - U.S(118f)).Height);
		}
		ClientSize = new Size(num, Math.Max(U.S(150f), U.S(76f) + msgH + U.S(70f)));
		List<FlatBtn> btns = new List<FlatBtn>();
		if (buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.YesNoCancel)
		{
			btns.Add(Btn(yesText ?? "Evet", DialogResult.Yes, primary: true));
			btns.Add(Btn(noText ?? "Hayır", DialogResult.No, primary: false));
			if (buttons == MessageBoxButtons.YesNoCancel)
			{
				btns.Add(Btn("Vazgeç", DialogResult.Cancel, primary: false));
			}
			AcceptButton = null;
		}
		else if (buttons == MessageBoxButtons.OKCancel)
		{
			btns.Add(Btn("Tamam", DialogResult.OK, primary: true));
			btns.Add(Btn("Vazgeç", DialogResult.Cancel, primary: false));
		}
		else
		{
			btns.Add(Btn("Tamam", DialogResult.OK, primary: true));
		}
		int num2 = ClientSize.Width - U.S(18f);
		for (int num3 = btns.Count - 1; num3 >= 0; num3--)
		{
			num2 -= btns[num3].Width;
			btns[num3].Location = new Point(num2, ClientSize.Height - U.S(18f) - btns[num3].Height);
			num2 -= U.S(10f);
			Controls.Add(btns[num3]);
		}
		KeyDown += (object s, KeyEventArgs e) =>
		{
			if (e.KeyCode == Keys.Escape)
			{
				ghostBoxForm.DialogResult = ((btns.Count <= 1) ? DialogResult.OK : ((buttons == MessageBoxButtons.YesNo) ? DialogResult.No : DialogResult.Cancel));
			}
			else if (e.KeyCode == Keys.Return)
			{
				ghostBoxForm.DialogResult = ((btns.Count <= 1 || buttons == MessageBoxButtons.OKCancel) ? DialogResult.OK : DialogResult.Yes);
			}
		};
		MouseDown += (object s, MouseEventArgs e) =>
		{
			if (e.Button == MouseButtons.Left)
			{
				Native.DragWindow(this);
			}
		};
	}

	private FlatBtn Btn(string t, DialogResult r, bool primary)
	{
		FlatBtn flatBtn = new FlatBtn(t);
		int val;
		using (Graphics graphics = CreateGraphics())
		{
			val = (int)graphics.MeasureString(I18n.L(t), T.Bold).Width + U.S(30f);
		}
		flatBtn.Size = new Size(Math.Max(U.S(primary ? 120 : 100), val), U.S(34f));
		flatBtn.Primary = primary;
		flatBtn.Accent = acc;
		flatBtn.Click += (object param0, EventArgs param1) =>
		{
			DialogResult = r;
		};
		return flatBtn;
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			int val = 2;
			Native.DwmSetWindowAttribute(Handle, 33, ref val, 4);
		}
		catch
		{
		}
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		try
		{
			TopMost = true;
			BringToFront();
			Activate();
		}
		catch
		{
		}
		int top = Top;
		Top = top + U.S(14f);
		Stopwatch sw = Stopwatch.StartNew();
		Timer t = new Timer();
		t.Interval = 12;
		t.Tick += (object param0, EventArgs param1) =>
		{
			double num = Math.Min(1.0, (double)sw.ElapsedMilliseconds / 220.0);
			double num2 = 1.0 - Math.Pow(1.0 - num, 3.0);
			try
			{
				Opacity = num2;
				Top = top + (int)((double)U.S(14f) * (1.0 - num2));
			}
			catch
			{
			}
			anim = (float)Math.Min(1.0, (double)sw.ElapsedMilliseconds / 900.0);
			Invalidate(new Rectangle(0, 0, U.S(110f), U.S(110f)));
			if (sw.ElapsedMilliseconds > 900)
			{
				t.Stop();
				t.Dispose();
			}
		};
		t.Start();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, Width, U.S(4f)), acc, U.A(acc, 60), 0f))
		{
			graphics.FillRectangle(brush, 0, 0, Width, U.S(4f));
		}
		using (Pen pen = new Pen(U.A(acc, 90)))
		{
			graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
		}
		float num = (float)Math.Sin((double)anim * Math.PI * 2.0) * (float)U.S(3f) * (1f - anim);
		float num2 = U.S(24f);
		float num3 = (float)U.S(26f) + num;
		float num4 = U.S(52f);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(num2 - (float)U.S(10f), num3 - (float)U.S(8f), num4 + (float)U.S(20f), num4 + (float)U.S(20f));
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = U.A(acc, 70);
			pathGradientBrush.SurroundColors = new Color[1] { U.A(acc, 0) };
			graphics.FillPath(pathGradientBrush, graphicsPath);
		}
		Logo.DrawGhost(graphics, num2, num3, num4, acc, T.Card);
		string s;
		if (icon == MessageBoxIcon.Exclamation)
		{
			s = "!";
		}
		else if (icon == MessageBoxIcon.Question)
		{
			s = "?";
		}
		else
		{
			s = ((icon == MessageBoxIcon.Hand) ? "×" : "i");
		}
		float num5 = U.S(22f);
		float num6 = num2 + num4 - (float)U.S(8f);
		float num7 = num3 + num4 - (float)U.S(14f);
		using (SolidBrush brush2 = new SolidBrush(T.Card))
		{
			graphics.FillEllipse(brush2, num6 - (float)U.S(2f), num7 - (float)U.S(2f), num5 + (float)U.S(4f), num5 + (float)U.S(4f));
		}
		using (SolidBrush brush3 = new SolidBrush(acc))
		{
			graphics.FillEllipse(brush3, num6, num7, num5, num5);
		}
		using (Font f = new Font("Segoe UI", 10f, FontStyle.Bold))
		{
			U.TxtBox(graphics, s, f, T.OnAccent, new RectangleF(num6, num7 - (float)U.S(1f), num5, num5), StringAlignment.Center, StringAlignment.Center);
		}
		using (SolidBrush brush4 = new SolidBrush(T.Text))
		{
			graphics.DrawString(cap, T.H2, brush4, U.S(100f), U.S(22f));
		}
		using SolidBrush brush5 = new SolidBrush(T.Sub);
		graphics.DrawString(msg, T.Body, brush5, new RectangleF(U.S(100f), U.S(52f), Width - U.S(118f), msgH + U.S(4f)));
	}
}
