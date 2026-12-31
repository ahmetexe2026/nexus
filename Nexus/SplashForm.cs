using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Nexus;

internal class SplashForm : Form
{
	private const float DUR = 7f;

	private readonly Stopwatch sw = new Stopwatch();

	private readonly Timer tm = new Timer();

	private readonly Random rnd = new Random();

	private readonly Color acc = T.Red;

	private readonly List<float[]> parts = new List<float[]>();

	private Font big;

	private Font sub;

	private float skipAt = -1f;

	private float lastT;

	private PointF[] bolt;

	private List<PointF[]> boltBranches = new List<PointF[]>();

	private int boltSeed = -1;

	private static readonly Color bgC = Color.FromArgb(Math.Min(40, 6 + T.Red.R / 26), Math.Min(40, 6 + T.Red.G / 26), Math.Min(44, 10 + T.Red.B / 26));

	private readonly bool[] landed = new bool[5];

	public bool Sound = true;

	public static float DebugT = -1f;

	public SplashForm()
	{
		FormBorderStyle = FormBorderStyle.None;
		StartPosition = FormStartPosition.CenterScreen;
		ShowInTaskbar = true;
		Text = "NEXUS";
		BackColor = Color.Black;
		DoubleBuffered = true;
		KeyPreview = true;
		Opacity = 0.0;
		TopMost = true;
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		ClientSize = new Size(U.S(1000f), U.S(560f));
		try
		{
			big = new Font("Impact", 124f, FontStyle.Regular, GraphicsUnit.Pixel);
			if (big.Name != "Impact")
			{
				big = null;
			}
		}
		catch
		{
			big = null;
		}
		if (big == null)
		{
			big = new Font("Segoe UI Black", 112f, FontStyle.Regular, GraphicsUnit.Pixel);
		}
		big = new Font(big.FontFamily, U.S(big.Size), big.Style, GraphicsUnit.Pixel);
		sub = new Font("Segoe UI Semibold", U.S(15f), FontStyle.Regular, GraphicsUnit.Pixel);
		tm.Interval = 12;
		tm.Tick += (object param0, EventArgs param1) =>
		{
			Step();
		};
		KeyDown += (object param0, KeyEventArgs param1) =>
		{
			Skip();
		};
		MouseDown += (object param0, MouseEventArgs param1) =>
		{
			Skip();
		};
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
		if (Sound)
		{
			SplashSound.Play();
		}
		sw.Start();
		tm.Start();
		Activate();
	}

	private void Skip()
	{
		float num = (float)sw.Elapsed.TotalSeconds;
		if (skipAt < 0f && num < 6.1f)
		{
			skipAt = num;
			SplashSound.Stop();
		}
	}

	public void FilmStep()
	{
		Step();
	}

	public static void Shots(string dir)
	{
		using SplashForm splashForm = new SplashForm();
		splashForm.Opacity = 1.0;
		splashForm.StartPosition = FormStartPosition.Manual;
		splashForm.Location = new Point(-4000, 0);
		splashForm.Show();
		float[] array = new float[7] { 1f, 1.9f, 2.55f, 2.8f, 3.6f, 5f, 6.5f };
		for (int i = 0; i < array.Length; i++)
		{
			float num = array[i];
			for (float num2 = Math.Max(0f, num - 0.8f); num2 <= num; num2 += 0.02f)
			{
				DebugT = num2;
				splashForm.Step();
			}
			DebugT = num;
			using Bitmap bitmap = new Bitmap(splashForm.Width, splashForm.Height);
			splashForm.DrawToBitmap(bitmap, new Rectangle(0, 0, splashForm.Width, splashForm.Height));
			bitmap.Save(Path.Combine(dir, "splash_" + num.ToString("0.00", CultureInfo.InvariantCulture) + ".png"));
		}
	}

	private float Now()
	{
		if (DebugT >= 0f)
		{
			return DebugT;
		}
		float num = (float)sw.Elapsed.TotalSeconds;
		if (skipAt >= 0f)
		{
			num = 6.1f + (num - skipAt) * 1.6f;
		}
		return num;
	}

	private void Step()
	{
		float num = Now();
		float num2 = Math.Max(0.001f, Math.Min(0.05f, num - lastT));
		lastT = num;
		try
		{
			Opacity = Math.Min(1f, num / 0.35f);
		}
		catch
		{
		}
		if (num < 6.4f && rnd.NextDouble() < 0.5)
		{
			parts.Add(new float[7]
			{
				(float)rnd.NextDouble() * (float)Width,
				Height + 5,
				(float)(rnd.NextDouble() - 0.5) * 20f,
				-U.S(30 + rnd.Next(60)),
				1f,
				U.S(1 + rnd.Next(3)),
				0f
			});
		}
		for (int num3 = parts.Count - 1; num3 >= 0; num3--)
		{
			float[] array = parts[num3];
			array[0] += array[2] * num2;
			array[1] += array[3] * num2;
			if (array[6] == 1f)
			{
				array[3] += (float)U.S(380f) * num2;
				array[4] -= num2 * 1.6f;
			}
			else
			{
				array[4] -= num2 * 0.22f;
			}
			if (array[4] <= 0f || array[1] < -10f)
			{
				parts.RemoveAt(num3);
			}
		}
		if (num >= 7f)
		{
			tm.Stop();
			SplashSound.Stop();
			Close();
		}
		else
		{
			Invalidate();
		}
	}

	private static float Ease(float k)
	{
		k = Math.Max(0f, Math.Min(1f, k));
		return 1f - (float)Math.Pow(1f - k, 3.0);
	}

	private static float Back(float k)
	{
		k = Math.Max(0f, Math.Min(1f, k));
		float num = 1.9f;
		return 1f + (num + 1f) * (float)Math.Pow(k - 1f, 3.0) + num * (float)Math.Pow(k - 1f, 2.0);
	}

	private PointF[] MakeBolt(PointF a, PointF b, int seed)
	{
		Random random = new Random(seed);
		List<PointF> list = new List<PointF>();
		list.Add(a);
		list.Add(b);
		List<PointF> list2 = list;
		float num = Math.Abs(b.Y - a.Y) * 0.22f;
		for (int i = 0; i < 6; i++)
		{
			List<PointF> list3 = new List<PointF>();
			for (int j = 0; j < list2.Count - 1; j++)
			{
				list3.Add(list2[j]);
				list3.Add(new PointF((list2[j].X + list2[j + 1].X) / 2f + (float)(random.NextDouble() - 0.5) * num, (list2[j].Y + list2[j + 1].Y) / 2f));
			}
			list3.Add(list2[list2.Count - 1]);
			list2 = list3;
			num *= 0.55f;
		}
		return list2.ToArray();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		try
		{
			Paint2(e);
		}
		catch
		{
			try
			{
				e.Graphics.Clear(Color.Black);
			}
			catch
			{
			}
		}
	}

	private void Paint2(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		float num = Now();
		float num2 = Width;
		float num3 = Height;
		graphics.Clear(bgC);
		float num4 = 0f;
		for (int i = 0; i < 5; i++)
		{
			float num5 = 0.7f + (float)i * 0.3f + 0.28f;
			if (num > num5 && num < num5 + 0.18f)
			{
				num4 = Math.Max(num4, (1f - (num - num5) / 0.18f) * (float)U.S(7f));
			}
		}
		if (num > 2.5f && num < 2.8f)
		{
			num4 = Math.Max(num4, (1f - (num - 2.5f) / 0.3f) * (float)U.S(10f));
		}
		GraphicsState gstate = graphics.Save();
		if (num4 > 0f)
		{
			graphics.TranslateTransform((float)(rnd.NextDouble() - 0.5) * num4 * 2f, (float)(rnd.NextDouble() - 0.5) * num4 * 2f);
		}
		float num6 = 0.5f + 0.5f * (float)Math.Sin((double)num * 2.2);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(num2 * 0.5f - num2 * 0.55f, num3 * 0.52f - num3 * 0.7f, num2 * 1.1f, num3 * 1.4f);
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = U.A(acc, (int)(Math.Min(1f, num / 1.2f) * (28f + 14f * num6)));
			pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, 0, 0, 0) };
			graphics.FillPath(pathGradientBrush, graphicsPath);
		}
		foreach (float[] part in parts)
		{
			int num7 = (int)(Math.Max(0f, Math.Min(1f, part[4])) * (float)((part[6] == 1f) ? 255 : 150));
			Color color = ((part[6] == 1f) ? Color.FromArgb(num7, (510 + acc.R) / 3, (480 + acc.G) / 3, (400 + acc.B) / 3) : U.A(acc, num7));
			using SolidBrush brush = new SolidBrush(color);
			graphics.FillEllipse(brush, part[0], part[1], part[5], part[5]);
		}
		string text = "NEXUS";
		float num8 = U.S(10f);
		float num9 = num3 * 0.54f;
		float[] array = new float[5];
		float num10 = 0f;
		using (StringFormat stringFormat = StringFormat.GenericTypographic)
		{
			for (int j = 0; j < 5; j++)
			{
				array[j] = graphics.MeasureString(text[j].ToString(), big, PointF.Empty, stringFormat).Width;
				num10 += array[j] + ((j < 4) ? num8 : 0f);
			}
		}
		float num11 = (num2 - num10) / 2f;
		for (int k = 0; k < 5; k++)
		{
			float num12 = 0.7f + (float)k * 0.3f;
			float num13 = (num - num12) / 0.28f;
			if (num13 > 0f)
			{
				float val = Back(num13);
				float num14 = Math.Min(1f, num13 * 2.5f);
				float dy = (1f - Math.Min(1f, val)) * (float)(-U.S(170f));
				float scale = 1f + (1f - Math.Min(1f, val)) * 0.9f;
				if (num13 >= 1f && !landed[k])
				{
					landed[k] = true;
					for (int l = 0; l < 18; l++)
					{
						parts.Add(new float[7]
						{
							num11 + array[k] / 2f + (float)(rnd.NextDouble() - 0.5) * array[k],
							num9 + big.Size * 0.42f,
							(float)(rnd.NextDouble() - 0.5) * (float)U.S(420f),
							-U.S(80 + rnd.Next(260)),
							1f,
							U.S(2 + rnd.Next(3)),
							1f
						});
					}
				}
				float num15 = ((num13 >= 1f) ? Math.Max(0f, 1f - (num - num12 - 0.28f) / 0.35f) : 0f);
				float num16 = (1f - Math.Min(1f, num13)) * (float)U.S(14f) + num15 * (float)U.S(5f);
				using GraphicsPath graphicsPath2 = ClawText.Letter(text[k], num11 + array[k] / 2f, num9, big.Size, scale, dy);
				using GraphicsPath path = ClawText.Cuts(graphicsPath2.GetBounds(), 3, 0.045f);
				using Region region = new Region(graphicsPath2);
				region.Exclude(path);
				RectangleF bounds = graphicsPath2.GetBounds();
				int num17 = (int)(num14 * 255f);
				if (num16 > 0.5f)
				{
					GraphicsState gstate2 = graphics.Save();
					graphics.TranslateTransform(0f - num16, 0f);
					using (SolidBrush brush2 = new SolidBrush(Color.FromArgb((int)((float)num17 * 0.6f), 255, 40, 80)))
					{
						graphics.FillRegion(brush2, region);
					}
					graphics.Restore(gstate2);
					gstate2 = graphics.Save();
					graphics.TranslateTransform(num16, 0f);
					using (SolidBrush brush3 = new SolidBrush(Color.FromArgb((int)((float)num17 * 0.6f), 40, 220, 255)))
					{
						graphics.FillRegion(brush3, region);
					}
					graphics.Restore(gstate2);
				}
				using (Pen pen = new Pen(Color.FromArgb(num17, 10, 8, 14), U.S(11f)))
				{
					pen.LineJoin = LineJoin.Miter;
					graphics.DrawPath(pen, graphicsPath2);
				}
				using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new RectangleF(bounds.X, bounds.Y - 1f, bounds.Width + 1f, bounds.Height + 2f), Color.FromArgb(num17, 255, 255, 255), Color.FromArgb(num17, ControlPaint.Light(acc, 0.3f)), 90f))
				{
					linearGradientBrush.SetBlendTriangularShape(0.95f, 1f);
					graphics.FillRegion(linearGradientBrush, region);
				}
				using (Pen pen2 = new Pen(Color.FromArgb((int)((float)num17 * 0.55f), acc), U.S(1.2f)))
				{
					GraphicsState gstate3 = graphics.Save();
					graphics.SetClip(graphicsPath2, CombineMode.Intersect);
					graphics.DrawPath(pen2, path);
					graphics.Restore(gstate3);
				}
				if (num15 > 0f)
				{
					using SolidBrush brush4 = new SolidBrush(Color.FromArgb((int)(num15 * 200f), 255, 255, 255));
					graphics.FillRegion(brush4, region);
				}
			}
			num11 += array[k] + num8;
		}
		float num18 = U.S(112f);
		PointF pointF = new PointF(num2 / 2f, num9 - big.Size * 0.62f - num18 * 0.55f);
		float num19;
		if (num < 2.38f)
		{
			num19 = 0f;
		}
		else if (num < 2.44f)
		{
			num19 = (num - 2.38f) / 0.06f;
		}
		else if (num < 2.49f)
		{
			num19 = 1f;
		}
		else if (num < 2.53f)
		{
			num19 = 0.18f;
		}
		else
		{
			num19 = ((num < 2.62f) ? 1f : Math.Max(0f, 1f - (num - 2.62f) / 0.45f));
		}
		PointF b = new PointF(pointF.X - num18 * 0.05f, pointF.Y - num18 * 0.46f);
		if (num19 > 0.01f)
		{
			int num20 = ((num < 2.5f) ? 41 : 43);
			if (num20 != boltSeed)
			{
				boltSeed = num20;
				bolt = SplashBolt.Make(new PointF(num2 / 2f + ((num20 == 41) ? ((0f - num2) * 0.12f) : ((0f - num2) * 0.08f)), -10f), b, num20);
				boltBranches = BoltFx.Branches(bolt, num20, b.Y + 10f);
			}
			using (GraphicsPath graphicsPath3 = new GraphicsPath())
			{
				graphicsPath3.AddEllipse(bolt[0].X - num2 * 0.35f, (0f - num3) * 0.25f, num2 * 0.7f, num3 * 0.4f);
				using PathGradientBrush pathGradientBrush2 = new PathGradientBrush(graphicsPath3);
				pathGradientBrush2.CenterColor = U.A(Color.White, (int)(70f * num19));
				pathGradientBrush2.SurroundColors = new Color[1] { U.A(acc, 0) };
				graphics.FillPath(pathGradientBrush2, graphicsPath3);
			}
			foreach (PointF[] boltBranch in boltBranches)
			{
				BoltFx.Draw(graphics, boltBranch, acc, num19 * 0.7f, U.S(1.6f));
			}
			BoltFx.Draw(graphics, bolt, acc, num19, U.S(4.2f));
			using GraphicsPath graphicsPath4 = new GraphicsPath();
			float num21 = num18 * 0.9f;
			graphicsPath4.AddEllipse(b.X - num21, b.Y - num21, num21 * 2f, num21 * 2f);
			using PathGradientBrush pathGradientBrush3 = new PathGradientBrush(graphicsPath4);
			pathGradientBrush3.CenterColor = U.A(Color.White, (int)(140f * num19));
			pathGradientBrush3.SurroundColors = new Color[1] { U.A(acc, 0) };
			graphics.FillPath(pathGradientBrush3, graphicsPath4);
		}
		if (num > 2.42f)
		{
			float num22 = (num - 2.42f) / 0.5f;
			float val2 = Back(num22);
			float num23 = Math.Min(1f, num22 * 3f);
			float num24 = num18 * Math.Max(0.05f, val2);
			using (GraphicsPath graphicsPath5 = new GraphicsPath())
			{
				float num25 = num24 * (1.1f + 0.08f * (float)Math.Sin(num * 5f));
				graphicsPath5.AddEllipse(pointF.X - num25, pointF.Y - num25, num25 * 2f, num25 * 2f);
				using PathGradientBrush pathGradientBrush4 = new PathGradientBrush(graphicsPath5);
				pathGradientBrush4.CenterColor = U.A(acc, (int)(110f * num23));
				pathGradientBrush4.SurroundColors = new Color[1] { U.A(acc, 0) };
				graphics.FillPath(pathGradientBrush4, graphicsPath5);
			}
			Logo.DrawGhost(graphics, pointF.X - num24 / 2f, pointF.Y - num24 / 2f, num24, Color.FromArgb((int)(255f * num23), acc), Color.FromArgb((int)(255f * num23), bgC));
			if (num19 > 0.3f)
			{
				Logo.DrawGhost(graphics, pointF.X - num24 / 2f, pointF.Y - num24 / 2f, num24, Color.FromArgb((int)(150f * num19), 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
			}
			if (num > 2.6f && num < 3.6f)
			{
				float num26 = 1f - (num - 2.6f) / 1f;
				Random random = new Random((int)(num * 18f));
				for (int m = 0; m < 3; m++)
				{
					double num27 = -Math.PI / 2.0 + (random.NextDouble() - 0.5) * Math.PI * 1.6;
					PointF a = new PointF(pointF.X + (float)Math.Cos(num27) * num24 * 0.42f, pointF.Y + (float)Math.Sin(num27) * num24 * 0.46f);
					BoltFx.Draw(graphics, SplashBolt.Make(b: new PointF(a.X + (float)Math.Cos(num27) * num24 * (0.18f + (float)random.NextDouble() * 0.15f), a.Y + (float)Math.Sin(num27) * num24 * (0.18f + (float)random.NextDouble() * 0.15f)), a: a, seed: random.Next()), acc, num26 * (0.5f + (float)random.NextDouble() * 0.5f), U.S(1.1f));
				}
			}
		}
		if (num19 > 0.5f)
		{
			using SolidBrush brush5 = new SolidBrush(Color.FromArgb((int)(45f * (num19 - 0.5f) * 2f), (255 + acc.R) / 2, (255 + acc.G) / 2, (255 + acc.B) / 2));
			graphics.FillRectangle(brush5, -20f, -20f, num2 + 40f, num3 + 40f);
		}
		if (num > 3.2f)
		{
			string text2 = I18n.L("PERFORMANS MERKEZİ");
			float num28 = Ease((num - 3.2f) / 0.9f);
			int val3 = (int)Math.Round((float)text2.Length * num28);
			string text3 = text2.Substring(0, Math.Min(text2.Length, val3));
			float num29 = num9 + big.Size * 0.62f;
			float num30 = 0f;
			float num31 = U.S(6f);
			string text4 = text2;
			for (int n = 0; n < text4.Length; n++)
			{
				num30 += graphics.MeasureString(text4[n].ToString(), sub, PointF.Empty, StringFormat.GenericTypographic).Width + num31;
			}
			float num32 = (num2 - num30) / 2f;
			using (SolidBrush brush6 = new SolidBrush(Color.FromArgb(220, 200, 205, 220)))
			{
				text4 = text3;
				for (int n = 0; n < text4.Length; n++)
				{
					char c = text4[n];
					graphics.DrawString(c.ToString(), sub, brush6, num32, num29, StringFormat.GenericTypographic);
					num32 += graphics.MeasureString(c.ToString(), sub, PointF.Empty, StringFormat.GenericTypographic).Width + num31;
				}
			}
			using (Pen pen3 = new Pen(U.A(acc, (int)(200f * num28)), U.S(2f)))
			{
				graphics.DrawLine(pen3, num2 / 2f - (float)U.S(140f) * num28, num29 + (float)U.S(30f), num2 / 2f + (float)U.S(140f) * num28, num29 + (float)U.S(30f));
			}
			float num33 = Math.Max(0f, Math.Min(1f, (num - 3.6f) / 2.4f));
			RectangleF rect = new RectangleF(num2 / 2f - (float)U.S(160f), num3 - (float)U.S(56f), U.S(320f), U.S(3f));
			using (SolidBrush brush7 = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
			{
				graphics.FillRectangle(brush7, rect);
			}
			if (num33 > 0f)
			{
				using (SolidBrush brush8 = new SolidBrush(acc))
				{
					graphics.FillRectangle(brush8, rect.X, rect.Y, rect.Width * Ease(num33), rect.Height);
				}
				using SolidBrush brush9 = new SolidBrush(U.A(acc, 70));
				graphics.FillRectangle(brush9, rect.X, rect.Y - (float)U.S(2f), rect.Width * Ease(num33), rect.Height + (float)U.S(4f));
			}
			string[] array2 = new string[4] { "Donanım bağlanıyor…", "HP BIOS · Ryzen SMU · NVIDIA", "Profiller yükleniyor…", "Hazır" };
			string s = I18n.L(array2[Math.Min(3, (int)(num33 * 4f))]);
			using SolidBrush brush10 = new SolidBrush(Color.FromArgb((int)(150f * Math.Max(0f, Math.Min(1f, (num - 3.6f) * 2f))), 170, 175, 190));
			StringFormat stringFormat2 = new StringFormat();
			stringFormat2.Alignment = StringAlignment.Center;
			using StringFormat format = stringFormat2;
			graphics.DrawString(s, T.Small, brush10, new RectangleF(0f, num3 - (float)U.S(46f), num2, U.S(20f)), format);
		}
		graphics.Restore(gstate);
		if (num > 6.1f)
		{
			float num34 = Math.Min(1f, (num - 6.1f) / 0.8f);
			using SolidBrush brush11 = new SolidBrush(Color.FromArgb((int)(255f * num34 * num34 * (3f - 2f * num34)), 0, 0, 0));
			graphics.FillRectangle(brush11, 0f, 0f, num2, num3);
		}
		using Pen pen4 = new Pen(U.A(acc, (int)(60f * Math.Min(1f, num))));
		graphics.DrawRectangle(pen4, 0f, 0f, num2 - 1f, num3 - 1f);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			tm.Dispose();
			if (big != null)
			{
				big.Dispose();
			}
			if (sub != null)
			{
				sub.Dispose();
			}
		}
		base.Dispose(disposing);
	}
}
