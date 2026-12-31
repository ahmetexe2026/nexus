using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Nexus;

internal class AiCore : Smooth
{
	public AiFeat[] Feats;

	public Func<string, bool> IsOn;

	public Func<bool> Master;

	public Action<string> Toggle;

	public Action ToggleMaster;

	public string Status = "";

	public string Stats = "";

	private static Font glyphF;

	private static Font titleF;

	private RectangleF core;

	private RectangleF[] nodes;

	private PointF[] nodeAnchor;

	private int hover = -2;

	private float phase;

	private float masterGlow;

	private readonly Timer anim = new Timer();

	private Bitmap bg;

	private int bgTheme = -1;

	private Size bgSize;

	private readonly Stopwatch clock = Stopwatch.StartNew();

	private double lastT;

	private bool hiRes;

	private float[][] cum;

	private int bgArt;

	private Bitmap layerA;

	private Bitmap layerB;

	private string layerKey;

	private PointF[][] paths;

	private Bitmap haloBmp;

	private Bitmap bodyBmp;

	private string haloKey;

	private string bodyKey;

	private float OrbR => core.Width * 0.4f;

	public AiCore()
	{
		Cursor = Cursors.Default;
		anim.Interval = 33;
		Timer timer = anim;
		EventHandler value = (object param0, EventArgs param1) =>
		{
			float ph = phase;
			double totalSeconds = clock.Elapsed.TotalSeconds;
			double num = Math.Min(0.1, Math.Max(0.0, totalSeconds - lastT));
			lastT = totalSeconds;
			phase += (float)num;
			float num2 = ((Master != null && Master()) ? 1 : 0);
			masterGlow += (num2 - masterGlow) * (float)Math.Min(1.0, num * 3.6);
			if (paths == null || nodes == null)
			{
				Invalidate();
				return;
			}
			using Region region = new Region(Rectangle.Ceiling(RectangleF.Inflate(core, core.Width * 0.5f, core.Height * 0.5f)));
			if (num2 > 0f)
			{
				for (int i = 0; i < paths.Length && i < Feats.Length; i++)
				{
					if (IsOn(Feats[i].Key))
					{
						PointF p = Along(i, Flow(i, 0, ph, 2));
						PointF p2 = Along(i, Flow(i, 0, phase, 0));
						float r = U.S(8f);
						if (Math.Abs(p.X - p2.X) + Math.Abs(p.Y - p2.Y) > core.Width)
						{
							region.Union(Box(p, r));
							region.Union(Box(p2, r));
						}
						else
						{
							region.Union(Rectangle.Union(Box(p, r), Box(p2, r)));
						}
					}
				}
			}
			Invalidate(region);
		};
		timer.Tick += value;
	}

	[DllImport("winmm.dll")]
	private static extern uint timeBeginPeriod(uint ms);

	[DllImport("winmm.dll")]
	private static extern uint timeEndPeriod(uint ms);

	public void Run(bool on)
	{
		if (on)
		{
			lastT = clock.Elapsed.TotalSeconds;
			if (!hiRes)
			{
				try
				{
					timeBeginPeriod(1u);
					hiRes = true;
				}
				catch
				{
				}
			}
			anim.Start();
			return;
		}
		anim.Stop();
		if (hiRes)
		{
			try
			{
				timeEndPeriod(1u);
			}
			catch
			{
			}
			hiRes = false;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			anim.Stop();
			if (hiRes)
			{
				try
				{
					timeEndPeriod(1u);
				}
				catch
				{
				}
				hiRes = false;
			}
			anim.Dispose();
			if (bg != null)
			{
				bg.Dispose();
			}
			if (layerA != null)
			{
				layerA.Dispose();
			}
			if (layerB != null)
			{
				layerB.Dispose();
			}
			if (haloBmp != null)
			{
				haloBmp.Dispose();
			}
			if (bodyBmp != null)
			{
				bodyBmp.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	private void Layout2()
	{
		int num = Feats.Length;
		int num2 = (num + 1) / 2;
		float num3 = (float)Width / 2f;
		float num4 = (float)Height * 0.5f;
		float num5 = U.S(170f);
		core = new RectangleF(num3 - num5 / 2f, num4 - num5 / 2f, num5, num5);
		float num6 = U.S(212f);
		float num7 = U.S(42f);
		float num8 = U.S(84f);
		float num9 = Height - U.S(66f);
		float num10 = (num9 - num8 - (float)num2 * num7) / (float)Math.Max(1, num2 - 1);
		nodes = new RectangleF[num];
		nodeAnchor = new PointF[num];
		for (int i = 0; i < num; i++)
		{
			if (i < num2 * 2)
			{
				bool flag = i < num2;
				int num11 = (flag ? i : (i - num2));
				float num12 = num8 + (float)num11 * (num7 + num10);
				ref RectangleF reference = ref nodes[i];
				reference = new RectangleF(flag ? ((float)U.S(14f)) : ((float)(Width - U.S(14f)) - num6), num12, num6, num7);
				double num13 = 110.0;
				double deg = (flag ? (180.0 + num13 / 2.0 - (double)num11 * num13 / (double)Math.Max(1, num2 - 1)) : ((0.0 - num13) / 2.0 + (double)num11 * num13 / (double)Math.Max(1, num2 - 1)));
				ref PointF reference2 = ref nodeAnchor[i];
				reference2 = OrbPoint(deg);
			}
			else
			{
				int num14 = num - num2 * 2;
				int num15 = i - num2 * 2;
				float num16 = U.S(16f);
				float num17 = (float)(Width - U.S(14f)) - num6 - ((float)U.S(14f) + num6) - num16 * 2f;
				float num18 = Math.Min(num6, (num17 - num16 * (float)(num14 - 1)) / (float)num14);
				float num19 = ((float)num15 - (float)(num14 - 1) / 2f) * (num18 + num16);
				ref RectangleF reference3 = ref nodes[i];
				reference3 = new RectangleF(num3 - num18 / 2f + num19, num9 - num7 + (float)U.S(4f), num18, num7);
				ref PointF reference4 = ref nodeAnchor[i];
				reference4 = OrbPoint(90f + ((num14 == 1) ? 0f : (((float)num15 - (float)(num14 - 1) / 2f) * 36f)));
			}
		}
	}

	private PointF OrbPoint(double deg)
	{
		double num = deg * Math.PI / 180.0;
		return new PointF(core.X + core.Width / 2f + (float)Math.Cos(num) * OrbR, core.Y + core.Height / 2f + (float)Math.Sin(num) * OrbR);
	}

	private static float Flow(int i, int k, float ph, int j)
	{
		float num = (ph * 0.42f + (float)i * 0.137f + (float)k * 0.5f) % 1f - (float)j * 0.03f;
		if (!(num < 0f))
		{
			return num;
		}
		return num + 1f;
	}

	private static Rectangle Box(PointF p, float r)
	{
		return new Rectangle((int)(p.X - r), (int)(p.Y - r), (int)(r * 2f) + 2, (int)(r * 2f) + 2);
	}

	private PointF Along(int i, float f)
	{
		PointF[] array = paths[i];
		if (cum == null || cum.Length != paths.Length || cum[i] == null || cum[i].Length != array.Length)
		{
			if (cum == null || cum.Length != paths.Length)
			{
				cum = new float[paths.Length][];
			}
			float[] array2 = new float[array.Length];
			float num = 0f;
			for (int j = 1; j < array.Length; j++)
			{
				num = (array2[j] = num + (float)Math.Sqrt((array[j].X - array[j - 1].X) * (array[j].X - array[j - 1].X) + (array[j].Y - array[j - 1].Y) * (array[j].Y - array[j - 1].Y)));
			}
			cum[i] = array2;
		}
		float[] array3 = cum[i];
		float num2 = f * array3[array3.Length - 1];
		int k;
		for (k = 1; k < array3.Length - 1 && array3[k] < num2; k++)
		{
		}
		float num3 = array3[k] - array3[k - 1];
		float num4 = ((num3 > 0f) ? ((num2 - array3[k - 1]) / num3) : 0f);
		return new PointF(array[k - 1].X + (array[k].X - array[k - 1].X) * num4, array[k - 1].Y + (array[k].Y - array[k - 1].Y) * num4);
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (Feats != null)
		{
			Layout2();
		}
	}

	private int Hit(Point p)
	{
		if (nodes == null)
		{
			return -2;
		}
		if (core.Contains(p))
		{
			return -1;
		}
		for (int i = 0; i < nodes.Length; i++)
		{
			if (nodes[i].Contains(p))
			{
				return i;
			}
		}
		return -2;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		int num = Hit(e.Location);
		if (num != hover)
		{
			hover = num;
			Cursor cursor;
			if (num == -2)
			{
				cursor = Cursors.Default;
			}
			else
			{
				cursor = ((num >= 0 && !Master()) ? Cursors.No : Cursors.Hand);
			}
			Cursor = cursor;
			Invalidate();
		}
		base.OnMouseMove(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		hover = -2;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnMouseClick(MouseEventArgs e)
	{
		int num = Hit(e.Location);
		if (num == -1 && ToggleMaster != null)
		{
			ToggleMaster();
		}
		else if (num >= 0 && Toggle != null && Master())
		{
			Toggle(Feats[num].Key);
		}
		Invalidate();
		base.OnMouseClick(e);
	}

	private Bitmap Background()
	{
		int num = ArtState();
		if (bg != null && bgTheme == T.Theme && bgSize == Size && bgArt == num)
		{
			return bg;
		}
		if (bg != null)
		{
			bg.Dispose();
		}
		bg = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
		bgTheme = T.Theme;
		bgSize = Size;
		bgArt = num;
		using (Graphics graphics = Graphics.FromImage(bg))
		{
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			ArtPanel artPanel = Parent as ArtPanel;
			if (num == 2)
			{
				artPanel.PaintUnder(graphics, this);
			}
			else
			{
				graphics.Clear((Parent != null) ? Parent.BackColor : T.Bg);
			}
			float num2 = U.S(22f);
			using (SolidBrush brush = new SolidBrush(U.A(T.Line, 150)))
			{
				for (float num3 = num2 / 2f; num3 < (float)Height; num3 += num2)
				{
					for (float num4 = num2 / 2f; num4 < (float)Width; num4 += num2)
					{
						graphics.FillEllipse(brush, num4 - 1f, num3 - 1f, 2f, 2f);
					}
				}
			}
			using GraphicsPath graphicsPath = new GraphicsPath();
			float num5 = (float)Math.Min(Width, Height) * 0.55f;
			graphicsPath.AddEllipse((float)Width / 2f - num5, (float)Height / 2f - num5, num5 * 2f, num5 * 2f);
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = U.A(T.Red, 22);
			pathGradientBrush.SurroundColors = new Color[1] { U.A(T.Red, 0) };
			graphics.FillPath(pathGradientBrush, graphicsPath);
		}
		return bg;
	}

	private int ArtState()
	{
		if (Parent is ArtPanel { HasArt: not false } artPanel)
		{
			if (!artPanel.ArtReady)
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	private static Bitmap NewLayer(int w, int h)
	{
		return new Bitmap(Math.Max(1, w), Math.Max(1, h), PixelFormat.Format32bppPArgb);
	}

	private void EnsureLayers(bool on, Color acc)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(T.Theme).Append('|').Append(ArtState())
			.Append('|')
			.Append(Width)
			.Append('x')
			.Append(Height)
			.Append('|')
			.Append(on)
			.Append('|')
			.Append(hover)
			.Append('|')
			.Append(I18n.Lang)
			.Append('|')
			.Append(Status)
			.Append('|')
			.Append(Stats)
			.Append('|');
		for (int i = 0; i < Feats.Length; i++)
		{
			stringBuilder.Append(IsOn(Feats[i].Key) ? '1' : '0');
		}
		string text = stringBuilder.ToString();
		if (text == layerKey && layerA != null && layerB != null)
		{
			return;
		}
		layerKey = text;
		if (layerA == null || layerA.Width != Width || layerA.Height != Height)
		{
			if (layerA != null)
			{
				layerA.Dispose();
			}
			if (layerB != null)
			{
				layerB.Dispose();
			}
			layerA = NewLayer(Width, Height);
			layerB = NewLayer(Width, Height);
		}
		paths = new PointF[nodes.Length][];
		PointF pointF = new PointF(core.X + core.Width / 2f, core.Y + core.Height / 2f);
		for (int j = 0; j < nodes.Length; j++)
		{
			PointF pointF2 = nodeAnchor[j];
			bool flag = j >= (nodes.Length + 1) / 2 * 2;
			PointF pointF3 = (flag ? new PointF(nodes[j].X + nodes[j].Width / 2f, nodes[j].Y) : new PointF((pointF2.X < pointF.X) ? nodes[j].Right : nodes[j].X, nodes[j].Y + nodes[j].Height / 2f));
			float num = (float)Math.Sqrt((pointF2.X - pointF3.X) * (pointF2.X - pointF3.X) + (pointF2.Y - pointF3.Y) * (pointF2.Y - pointF3.Y));
			float num2 = (pointF2.X - pointF.X) / OrbR;
			float num3 = (pointF2.Y - pointF.Y) / OrbR;
			PointF pointF4 = (flag ? new PointF(pointF3.X, pointF3.Y - num * 0.45f) : new PointF(pointF3.X + (float)Math.Sign(pointF.X - pointF3.X) * num * 0.5f, pointF3.Y));
			PointF pointF5 = new PointF(pointF2.X + num2 * num * 0.3f, pointF2.Y + num3 * num * 0.3f);
			PointF[] array = new PointF[33];
			for (int k = 0; k <= 32; k++)
			{
				float num4 = (float)k / 32f;
				float num5 = 1f - num4;
				ref PointF reference = ref array[k];
				reference = new PointF(num5 * num5 * num5 * pointF3.X + 3f * num5 * num5 * num4 * pointF4.X + 3f * num5 * num4 * num4 * pointF5.X + num4 * num4 * num4 * pointF2.X, num5 * num5 * num5 * pointF3.Y + 3f * num5 * num5 * num4 * pointF4.Y + 3f * num5 * num4 * num4 * pointF5.Y + num4 * num4 * num4 * pointF2.Y);
			}
			paths[j] = array;
		}
		cum = null;
		using (Graphics graphics = Graphics.FromImage(layerA))
		{
			graphics.DrawImageUnscaled(Background(), 0, 0);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
			float num6 = (float)Width / 2f;
			float num7 = Logo.DrawWord(graphics, "NEXUS", -10000f, 0f, U.S(32f), U.S(6f), T.Text, Color.Empty, -1) + (float)U.S(8f);
			SizeF sizeF = graphics.MeasureString("×", titleF);
			SizeF sizeF2 = graphics.MeasureString("AI", titleF);
			float num8 = num7 + sizeF.Width + sizeF2.Width;
			float num9 = num6 - num8 / 2f;
			float num10 = U.S(6f);
			Logo.DrawWord(graphics, "NEXUS", num9, num10 + (float)U.S(2f), U.S(32f), U.S(6f), T.Text, acc, 2);
			using (SolidBrush brush = new SolidBrush(U.A(acc, 200)))
			{
				graphics.DrawString("×", titleF, brush, num9 + num7, num10 - (float)U.S(6f));
			}
			RectangleF rectangleF = new RectangleF(num9 + num7 + sizeF.Width, num10 - (float)U.S(6f), sizeF2.Width, sizeF2.Height);
			using (LinearGradientBrush brush2 = new LinearGradientBrush(new RectangleF(rectangleF.X, rectangleF.Y - 1f, rectangleF.Width + 1f, rectangleF.Height + 2f), ControlPaint.Light(acc, 0.4f), acc, 90f))
			{
				graphics.DrawString("AI", titleF, brush2, rectangleF.X, rectangleF.Y);
			}
			using SolidBrush brush3 = new SolidBrush(T.Sub);
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			using StringFormat format = stringFormat;
			graphics.DrawString(I18n.L(on ? "Yapay zekâ çekirdeği sistemi yönetiyor" : "Yapay zekâ çekirdeği uykuda · başlatmak için çekirdeğe tıkla"), T.Small, brush3, new RectangleF(0f, num10 + (float)U.S(44f), Width, U.S(20f)), format);
		}
		using Graphics graphics2 = Graphics.FromImage(layerB);
		graphics2.Clear(Color.Transparent);
		graphics2.SmoothingMode = SmoothingMode.AntiAlias;
		graphics2.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		for (int l = 0; l < nodes.Length; l++)
		{
			bool flag2 = on && IsOn(Feats[l].Key);
			PointF[] array2 = paths[l];
			if (flag2)
			{
				using (Pen pen = new Pen(U.A(acc, 28), U.S(7f)))
				{
					pen.LineJoin = LineJoin.Round;
					pen.EndCap = LineCap.Round;
					pen.StartCap = LineCap.Round;
					graphics2.DrawLines(pen, array2);
				}
				RectangleF.FromLTRB(Math.Min(array2[0].X, array2[32].X) - 1f, Math.Min(array2[0].Y, array2[32].Y) - 1f, Math.Max(array2[0].X, array2[32].X) + 1f, Math.Max(array2[0].Y, array2[32].Y) + 1f);
				using LinearGradientBrush brush4 = new LinearGradientBrush(array2[0], array2[32], U.A(acc, 90), U.A(acc, 235));
				using Pen pen2 = new Pen(brush4, Math.Max(1.5f, U.S(2f)));
				pen2.LineJoin = LineJoin.Round;
				pen2.EndCap = LineCap.Round;
				pen2.StartCap = LineCap.Round;
				graphics2.DrawLines(pen2, array2);
			}
			else
			{
				Pen pen3 = new Pen(U.A(T.Line, 255), Math.Max(1.2f, U.S(1.3f)));
				pen3.DashPattern = new float[2] { 3f, 3f };
				using Pen pen4 = pen3;
				graphics2.DrawLines(pen4, array2);
			}
			float num11 = U.S(flag2 ? 7 : 5);
			using SolidBrush brush5 = new SolidBrush(flag2 ? acc : T.Line);
			graphics2.FillEllipse(brush5, array2[32].X - num11 / 2f, array2[32].Y - num11 / 2f, num11, num11);
		}
		for (int m = 0; m < nodes.Length; m++)
		{
			RectangleF rectangleF2 = nodes[m];
			bool flag3 = IsOn(Feats[m].Key);
			bool flag4 = on && flag3;
			bool flag5 = hover == m;
			float rad = U.S(12f);
			U.FillRR(graphics2, rectangleF2, rad, flag5 ? T.CardHi : T.Card);
			using (GraphicsPath path = U.RR(rectangleF2, rad))
			{
				if (flag4)
				{
					using LinearGradientBrush brush6 = new LinearGradientBrush(new RectangleF(rectangleF2.X - 1f, rectangleF2.Y, rectangleF2.Width + 2f, rectangleF2.Height), U.A(acc, 60), U.A(acc, 0), 0f);
					graphics2.FillPath(brush6, path);
				}
				Region clip = graphics2.Clip;
				graphics2.SetClip(path, CombineMode.Intersect);
				using (SolidBrush brush7 = new SolidBrush(flag4 ? acc : U.A(T.Line, 255)))
				{
					graphics2.FillRectangle(brush7, rectangleF2.X, rectangleF2.Y, U.S(4f), rectangleF2.Height);
				}
				graphics2.Clip = clip;
			}
			RectangleF r = rectangleF2;
			Color c;
			if (flag4)
			{
				c = U.A(acc, 220);
			}
			else
			{
				c = (flag5 ? U.A(acc, 140) : T.Line);
			}
			U.DrawRR(graphics2, r, rad, c, flag4 ? ((float)U.S(1.6f)) : 1f);
			float num12 = U.S(28f);
			float num13 = rectangleF2.X + (float)U.S(12f);
			float num14 = rectangleF2.Y + (rectangleF2.Height - num12) / 2f;
			using (SolidBrush brush8 = new SolidBrush(flag4 ? U.A(acc, 46) : U.A(T.Line, 200)))
			{
				graphics2.FillEllipse(brush8, num13, num14, num12, num12);
			}
			U.TxtBox(graphics2, Feats[m].Glyph, glyphF, flag4 ? acc : T.Dim, new RectangleF(num13, num14, num12, num12), StringAlignment.Center, StringAlignment.Center);
			string title = Feats[m].Title;
			Font bold = T.Bold;
			Color c2;
			if (flag4)
			{
				c2 = T.Text;
			}
			else
			{
				c2 = (on ? T.Sub : T.Dim);
			}
			U.TxtBox(graphics2, title, bold, c2, new RectangleF(num13 + num12 + (float)U.S(9f), rectangleF2.Y, rectangleF2.Right - (float)U.S(28f) - (num13 + num12 + (float)U.S(9f)), rectangleF2.Height), StringAlignment.Near, StringAlignment.Center);
			float num15 = U.S(8f);
			float num16 = rectangleF2.Right - num15 - (float)U.S(12f);
			float num17 = rectangleF2.Y + (rectangleF2.Height - num15) / 2f;
			Color color;
			if (flag4)
			{
				color = Color.FromArgb(255, 80, 230, 140);
			}
			else
			{
				color = (flag3 ? U.A(T.Amber, 200) : U.A(T.Dim, 160));
			}
			if (flag4)
			{
				using SolidBrush brush9 = new SolidBrush(U.A(color, 60));
				graphics2.FillEllipse(brush9, num16 - (float)U.S(4f), num17 - (float)U.S(4f), num15 + (float)U.S(8f), num15 + (float)U.S(8f));
			}
			using SolidBrush brush10 = new SolidBrush(color);
			graphics2.FillEllipse(brush10, num16, num17, num15, num15);
		}
		string s;
		if (hover >= 0)
		{
			s = I18n.L(Feats[hover].Title) + " — " + I18n.L(Feats[hover].Desc) + (on ? "" : "  (önce çekirdeği aç)");
		}
		else
		{
			s = ((hover == -1) ? I18n.L(on ? "Çekirdeğe tıkla: AI'yi kapat. Kapanınca tüm AI özellikleri devre dışı kalır, sistem planına döner." : "Çekirdeğe tıkla: AI'yi başlat.") : Status);
		}
		using (SolidBrush brush11 = new SolidBrush((hover >= -1) ? T.Text : T.Sub))
		{
			StringFormat stringFormat2 = new StringFormat();
			stringFormat2.Alignment = StringAlignment.Center;
			stringFormat2.Trimming = StringTrimming.EllipsisCharacter;
			using StringFormat format2 = stringFormat2;
			graphics2.DrawString(I18n.L(s), T.Body, brush11, new RectangleF(U.S(20f), Height - U.S(46f), Width - U.S(40f), U.S(22f)), format2);
		}
		if (Stats.Length <= 0)
		{
			return;
		}
		using SolidBrush brush12 = new SolidBrush(T.Dim);
		StringFormat stringFormat3 = new StringFormat();
		stringFormat3.Alignment = StringAlignment.Center;
		using StringFormat format3 = stringFormat3;
		graphics2.DrawString(Stats, T.Small, brush12, new RectangleF(0f, Height - U.S(24f), Width, U.S(20f)), format3);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		if (Feats == null)
		{
			return;
		}
		if (nodes == null)
		{
			Layout2();
		}
		Graphics graphics = e.Graphics;
		if (glyphF == null || Math.Abs(glyphF.Size - 13f * T.FontScale) > 0.01f)
		{
			glyphF = new Font("Segoe MDL2 Assets", 13f * T.FontScale);
		}
		if (titleF == null || Math.Abs(titleF.Size - 26f * T.FontScale) > 0.01f)
		{
			titleF = new Font("Segoe UI Black", 26f * T.FontScale);
		}
		bool flag = Master != null && Master();
		Color red = T.Red;
		EnsureLayers(flag, red);
		PointF pointF = new PointF(core.X + core.Width / 2f, core.Y + core.Height / 2f);
		float pulse = 0.5f + 0.5f * (float)Math.Sin((double)phase * 2.4);
		graphics.CompositingQuality = CompositingQuality.HighSpeed;
		graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
		graphics.DrawImageUnscaled(layerA, 0, 0);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		Bitmap bitmap = Halo(red, flag);
		graphics.DrawImageUnscaled(bitmap, (int)(pointF.X - (float)(bitmap.Width / 2)), (int)(pointF.Y - (float)(bitmap.Height / 2)));
		graphics.DrawImageUnscaled(layerB, 0, 0);
		if (flag)
		{
			using SolidBrush brush = new SolidBrush(U.A(red, 70));
			using SolidBrush brush2 = new SolidBrush(Color.FromArgb(240, 255, 255, 255));
			using SolidBrush brush3 = new SolidBrush(U.A(red, 170));
			using SolidBrush brush4 = new SolidBrush(U.A(red, 90));
			for (int i = 0; i < nodes.Length; i++)
			{
				if (IsOn(Feats[i].Key))
				{
					PointF pointF2 = Along(i, Flow(i, 0, phase, 2));
					PointF pointF3 = Along(i, Flow(i, 0, phase, 1));
					PointF pointF4 = Along(i, Flow(i, 0, phase, 0));
					float num = U.S(2.5f);
					float num2 = U.S(3.5f);
					float num3 = U.S(5.5f);
					float num4 = U.S(7f);
					graphics.FillEllipse(brush4, pointF2.X - num / 2f, pointF2.Y - num / 2f, num, num);
					graphics.FillEllipse(brush3, pointF3.X - num2 / 2f, pointF3.Y - num2 / 2f, num2, num2);
					graphics.FillEllipse(brush, pointF4.X - num4, pointF4.Y - num4, num4 * 2f, num4 * 2f);
					graphics.FillEllipse(brush2, pointF4.X - num3 / 2f, pointF4.Y - num3 / 2f, num3, num3);
				}
			}
		}
		DrawOrb(graphics, flag, red, pulse);
	}

	private static PointF Along(PointF[] p, float f)
	{
		float num = 0f;
		float[] array = new float[p.Length - 1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (float)Math.Sqrt(Math.Pow(p[i + 1].X - p[i].X, 2.0) + Math.Pow(p[i + 1].Y - p[i].Y, 2.0));
			num += array[i];
		}
		float num2 = f * num;
		for (int j = 0; j < array.Length; j++)
		{
			if (num2 <= array[j] || j == array.Length - 1)
			{
				float num3 = ((array[j] > 0f) ? Math.Min(1f, num2 / array[j]) : 0f);
				return new PointF(p[j].X + (p[j + 1].X - p[j].X) * num3, p[j].Y + (p[j + 1].Y - p[j].Y) * num3);
			}
			num2 -= array[j];
		}
		return p[p.Length - 1];
	}

	private Bitmap Halo(Color acc, bool on)
	{
		string text = acc.ToArgb() + "|" + on + "|" + core.Width;
		if (haloBmp != null && haloKey == text)
		{
			return haloBmp;
		}
		if (haloBmp != null)
		{
			haloBmp.Dispose();
		}
		float num = core.Width * 1f;
		int num2 = (int)(num * 2f) + 2;
		haloBmp = new Bitmap(num2, num2, PixelFormat.Format32bppPArgb);
		using (Graphics graphics = Graphics.FromImage(haloBmp))
		{
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphicsPath.AddEllipse(1f, 1f, num * 2f, num * 2f);
			using (PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath))
			{
				pathGradientBrush.CenterColor = U.A(acc, on ? 80 : 25);
				pathGradientBrush.SurroundColors = new Color[1] { U.A(acc, 0) };
				graphics.FillPath(pathGradientBrush, graphicsPath);
			}
			float num3 = OrbR * 1.34f;
			float num4 = (float)num2 / 2f;
			Pen pen = new Pen(on ? U.A(acc, 120) : U.A(T.Sub, 60), Math.Max(1f, U.S(1.3f)));
			pen.DashPattern = new float[2] { 1.5f, 3.5f };
			using Pen pen2 = pen;
			graphics.DrawEllipse(pen2, num4 - num3, num4 - num3, num3 * 2f, num3 * 2f);
		}
		haloKey = text;
		return haloBmp;
	}

	private Bitmap OrbBody(Color acc, bool on, Color hi, Color lo)
	{
		float orbR = OrbR;
		string text = acc.ToArgb() + "|" + on + "|" + orbR + "|" + (hover == -1) + "|" + T.Theme;
		if (bodyBmp != null && bodyKey == text)
		{
			return bodyBmp;
		}
		if (bodyBmp != null)
		{
			bodyBmp.Dispose();
		}
		int num = (int)(orbR * 2f) + 6;
		float num2 = (float)num / 2f;
		bodyBmp = new Bitmap(num, num, PixelFormat.Format32bppPArgb);
		using (Graphics graphics = Graphics.FromImage(bodyBmp))
		{
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphicsPath.AddEllipse(num2 - orbR, num2 - orbR, orbR * 2f, orbR * 2f);
			using (PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath))
			{
				pathGradientBrush.CenterPoint = new PointF(num2 - orbR * 0.28f, num2 - orbR * 0.32f);
				pathGradientBrush.CenterColor = (on ? hi : T.CardHi);
				pathGradientBrush.SurroundColors = new Color[1] { on ? lo : T.Card };
				graphics.FillPath(pathGradientBrush, graphicsPath);
			}
			graphics.SetClip(graphicsPath);
			using (SolidBrush brush = new SolidBrush(Color.FromArgb(on ? 55 : 30, 255, 255, 255)))
			{
				graphics.FillEllipse(brush, num2 - orbR * 0.62f, num2 - orbR * 0.86f, orbR * 0.9f, orbR * 0.5f);
			}
			graphics.ResetClip();
			Color color;
			if (on)
			{
				color = U.A(hi, 230);
			}
			else
			{
				color = ((hover == -1) ? U.A(acc, 150) : T.Line);
			}
			using Pen pen = new Pen(color, on ? U.S(1.6f) : U.S(1.3f));
			graphics.DrawPath(pen, graphicsPath);
		}
		bodyKey = text;
		return bodyBmp;
	}

	private void DrawOrb(Graphics g, bool on, Color acc, float pulse)
	{
		float num = core.X + core.Width / 2f;
		float num2 = core.Y + core.Height / 2f;
		float orbR = OrbR;
		float num3 = masterGlow;
		Color color = ControlPaint.Light(acc, 0.55f);
		Color lo = ControlPaint.Dark(acc, 0.35f);
		if (num3 > 0.02f)
		{
			for (int i = 0; i < 2; i++)
			{
				float num4 = (phase * 0.42f + (float)i * 0.5f) % 1f;
				float num5 = orbR * (1.02f + 0.85f * num4);
				using Pen pen = new Pen(U.A(acc, (int)(120f * (1f - num4) * (1f - num4) * num3)), (float)U.S(2.2f) * (1f - num4) + 0.8f);
				g.DrawEllipse(pen, num - num5, num2 - num5, num5 * 2f, num5 * 2f);
			}
		}
		float num6 = phase * (float)(on ? 46 : 7);
		float num7 = orbR * 1.34f;
		float num8 = orbR * 1.16f;
		for (int j = 0; j < 3; j++)
		{
			Pen pen2 = new Pen(on ? U.A(acc, 210) : U.A(T.Sub, 90), U.S(2.6f));
			pen2.StartCap = LineCap.Round;
			pen2.EndCap = LineCap.Round;
			using Pen pen3 = pen2;
			g.DrawArc(pen3, num - num8, num2 - num8, num8 * 2f, num8 * 2f, num6 + (float)(j * 120), 64f);
		}
		if (on)
		{
			for (int k = 0; k < 3; k++)
			{
				double num9 = ((double)(0f - num6) * 1.5 + (double)(k * 120)) * Math.PI / 180.0;
				float num10 = num + (float)Math.Cos(num9) * num7;
				float num11 = num2 + (float)Math.Sin(num9) * num7;
				float num12 = U.S(6f);
				using (SolidBrush brush = new SolidBrush(U.A(acc, 70)))
				{
					g.FillEllipse(brush, num10 - num12 * 1.4f, num11 - num12 * 1.4f, num12 * 2.8f, num12 * 2.8f);
				}
				using SolidBrush brush2 = new SolidBrush(color);
				g.FillEllipse(brush2, num10 - num12 / 2f, num11 - num12 / 2f, num12, num12);
			}
		}
		Bitmap bitmap = OrbBody(acc, on, color, lo);
		g.DrawImageUnscaled(bitmap, (int)(num - (float)bitmap.Width / 2f), (int)(num2 - (float)bitmap.Height / 2f));
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(num - orbR, num2 - orbR, orbR * 2f, orbR * 2f);
			Region clip = g.Clip;
			g.SetClip(graphicsPath, CombineMode.Intersect);
			for (int l = 0; l < 2; l++)
			{
				float num13 = orbR * (0.72f - (float)l * 0.2f);
				Pen pen4 = new Pen(on ? Color.FromArgb(110 - l * 30, 255, 255, 255) : U.A(T.Sub, 50), U.S(1.8f));
				pen4.StartCap = LineCap.Round;
				pen4.EndCap = LineCap.Round;
				using Pen pen5 = pen4;
				float num14 = ((l == 0) ? ((0f - num6) * 1.8f) : (num6 * 2.4f)) + (float)(l * 60);
				g.DrawArc(pen5, num - num13, num2 - num13, num13 * 2f, num13 * 2f, num14, 130f);
				g.DrawArc(pen5, num - num13, num2 - num13, num13 * 2f, num13 * 2f, num14 + 180f, 70f);
			}
			float num15 = orbR * (on ? (0.34f + 0.05f * pulse) : 0.3f);
			using (GraphicsPath graphicsPath2 = new GraphicsPath())
			{
				graphicsPath2.AddEllipse(num - num15 * 1.8f, num2 - num15 * 1.8f, num15 * 3.6f, num15 * 3.6f);
				using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath2);
				pathGradientBrush.CenterColor = (on ? Color.FromArgb(200, 255, 255, 255) : U.A(T.Sub, 60));
				pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, on ? color : T.Sub) };
				g.FillPath(pathGradientBrush, graphicsPath2);
			}
			g.Clip = clip;
		}
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Center;
		stringFormat.LineAlignment = StringAlignment.Center;
		using StringFormat format = stringFormat;
		using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(on ? 70 : 0, 0, 0, 0)))
		{
			g.DrawString("AI", titleF, brush3, new RectangleF(num - orbR + (float)U.S(1f), num2 - orbR - (float)U.S(6f) + (float)U.S(2f), orbR * 2f, orbR * 2f), format);
		}
		using (SolidBrush brush4 = new SolidBrush(on ? Color.White : T.Sub))
		{
			g.DrawString("AI", titleF, brush4, new RectangleF(num - orbR, num2 - orbR - (float)U.S(6f), orbR * 2f, orbR * 2f), format);
		}
		using SolidBrush brush5 = new SolidBrush(on ? Color.FromArgb(235, 255, 255, 255) : T.Dim);
		g.DrawString(I18n.L(on ? "AÇIK" : "KAPALI"), T.Tiny, brush5, new RectangleF(num - orbR, num2 + orbR * 0.32f, orbR * 2f, U.S(18f)), format);
	}
}
