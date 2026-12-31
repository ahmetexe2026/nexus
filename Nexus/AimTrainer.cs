using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Nexus;

// FALCON antrenman merkezi: yalnızca bu pencerenin içinde çalışan nişan alıştırmaları.
// Hiçbir oyuna, oyun belleğine ya da fare girişine dokunmaz; fareyi oyuncu kendi eliyle oynatır.
//   0 Flick     : beliren hedeflere hızlıca git ve tıkla (30 sn)
//   1 Takip     : hareket eden hedefin üstünde kal (30 sn)
//   2 Reaksiyon : ekran yeşile dönünce tıkla (5 deneme)
internal class AimTrainer : Form
{
	public static readonly string[] Modes = new string[3] { "Flick", "Takip", "Reaksiyon" };

	private static readonly string[] BestKeys = new string[3] { "aim_best_flick", "aim_best_track", "aim_best_react" };

	private static readonly string[] Levels = new string[3] { "Kolay", "Orta", "Zor" };

	private const double RoundSec = 30.0;

	private const int ReactTries = 5;

	private readonly int mode;

	private readonly Func<string, string> getCfg;

	private readonly Action<string, string> setCfg;

	private readonly Timer tm = new Timer();

	private readonly Random rnd = new Random();

	private readonly Stopwatch clock = new Stopwatch();

	private int level = 1;

	// 0 hazır, 1 sürüyor, 2 bitti
	private int state;

	private double lastT;

	// Flick / Takip hedefi
	private PointF target;

	private PointF vel;

	private float spawnAnim;

	private double targetBorn;

	private int hits;

	private int misses;

	private readonly List<double> hitMs = new List<double>();

	private double onSec;

	private double totSec;

	// Reaksiyon
	private int rPhase;

	private double rGoAt;

	private readonly List<double> rTimes = new List<double>();

	private string rMsg = "";

	private double best;

	private bool newBest;

	public AimTrainer(int mode, Func<string, string> get, Action<string, string> set)
	{
		this.mode = Math.Max(0, Math.Min(2, mode));
		getCfg = get;
		setCfg = set;
		Text = "NEXUS · FALCON antrenman · " + Modes[this.mode];
		ClientSize = new Size(1000, 680);
		StartPosition = FormStartPosition.CenterScreen;
		BackColor = Color.FromArgb(14, 16, 22);
		DoubleBuffered = true;
		KeyPreview = true;
		FormBorderStyle = FormBorderStyle.FixedSingle;
		MaximizeBox = false;
		try
		{
			Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch
		{
		}
		best = ReadBest();
		tm.Interval = 10;
		tm.Tick += (object s, EventArgs e) => Step();
	}

	private RectangleF Arena => new RectangleF(20f, 70f, ClientSize.Width - 40, ClientSize.Height - 90);

	private float Radius => (mode == 0) ? new float[3] { 34f, 26f, 18f }[level] : new float[3] { 34f, 26f, 20f }[level];

	private double Now => clock.Elapsed.TotalSeconds;

	private double ReadBest()
	{
		double v;
		string s = getCfg?.Invoke(BestKeys[mode] + "_" + level) ?? "";
		return double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : -1.0;
	}

	private void SaveBest(double v)
	{
		best = v;
		newBest = true;
		setCfg?.Invoke(BestKeys[mode] + "_" + level, v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
	}

	private void Begin()
	{
		hits = 0;
		misses = 0;
		hitMs.Clear();
		onSec = 0.0;
		totSec = 0.0;
		rTimes.Clear();
		rMsg = "";
		newBest = false;
		clock.Restart();
		lastT = 0.0;
		state = 1;
		if (mode == 2)
		{
			ReactArm();
		}
		else
		{
			Spawn();
			if (mode == 1)
			{
				target = new PointF(Arena.X + Arena.Width / 2f, Arena.Y + Arena.Height / 2f);
				double a = rnd.NextDouble() * Math.PI * 2.0;
				vel = new PointF((float)Math.Cos(a), (float)Math.Sin(a));
			}
		}
		tm.Start();
		Invalidate();
	}

	private void Finish()
	{
		state = 2;
		tm.Stop();
		double score = Score();
		if (score >= 0.0)
		{
			bool better = (mode == 2) ? (best < 0.0 || score < best) : (score > best);
			if (better)
			{
				SaveBest(score);
			}
		}
		Invalidate();
	}

	// Flick: isabet sayısı · Takip: hedefte kalma yüzdesi · Reaksiyon: ortalama ms (düşük iyi)
	private double Score()
	{
		switch (mode)
		{
		case 0:
			return hits;
		case 1:
			return (totSec > 0.5) ? (100.0 * onSec / totSec) : -1.0;
		default:
			if (rTimes.Count == 0)
			{
				return -1.0;
			}
			double s = 0.0;
			foreach (double t in rTimes)
			{
				s += t;
			}
			return s / rTimes.Count;
		}
	}

	private void Spawn()
	{
		RectangleF a = Arena;
		float r = Radius + 6f;
		PointF p;
		int guard = 0;
		do
		{
			p = new PointF(a.X + r + (float)rnd.NextDouble() * (a.Width - r * 2f), a.Y + r + (float)rnd.NextDouble() * (a.Height - r * 2f));
		}
		// Bir önceki hedefin dibinde çıkmasın: her seferinde gerçek bir "flick" olsun.
		while (mode == 0 && Dist(p, target) < 160f && ++guard < 20);
		target = p;
		spawnAnim = 0f;
		targetBorn = Now;
	}

	private void ReactArm()
	{
		rPhase = 0;
		rGoAt = Now + 1.2 + rnd.NextDouble() * 2.3;
	}

	private static float Dist(PointF a, PointF b)
	{
		float dx = a.X - b.X;
		float dy = a.Y - b.Y;
		return (float)Math.Sqrt(dx * dx + dy * dy);
	}

	private void Step()
	{
		if (state != 1)
		{
			return;
		}
		double t = Now;
		double dt = Math.Min(0.05, t - lastT);
		lastT = t;
		if (mode == 2)
		{
			if (rPhase == 0 && t >= rGoAt)
			{
				rPhase = 1;
				Invalidate();
				Update();
				// Yeşil kare ekrana çizildikten hemen sonra saymaya başla.
				rGoAt = Now;
			}
			return;
		}
		if (t >= RoundSec)
		{
			Finish();
			return;
		}
		if (spawnAnim < 1f)
		{
			spawnAnim = Math.Min(1f, spawnAnim + (float)dt * 9f);
		}
		if (mode == 1)
		{
			// Yumuşak, tahmin edilmesi zor bir yol: yön yavaşça döner, kenarda seker.
			float speed = new float[3] { 170f, 260f, 360f }[level];
			double turn = (rnd.NextDouble() - 0.5) * 6.0 * dt;
			double ang = Math.Atan2(vel.Y, vel.X) + turn;
			if (rnd.NextDouble() < dt * 0.6)
			{
				ang += (rnd.NextDouble() - 0.5) * 2.4;
			}
			vel = new PointF((float)Math.Cos(ang), (float)Math.Sin(ang));
			float nx = target.X + vel.X * speed * (float)dt;
			float ny = target.Y + vel.Y * speed * (float)dt;
			RectangleF a = Arena;
			float r = Radius;
			if (nx < a.Left + r || nx > a.Right - r)
			{
				vel = new PointF(0f - vel.X, vel.Y);
				nx = Math.Max(a.Left + r, Math.Min(a.Right - r, nx));
			}
			if (ny < a.Top + r || ny > a.Bottom - r)
			{
				vel = new PointF(vel.X, 0f - vel.Y);
				ny = Math.Max(a.Top + r, Math.Min(a.Bottom - r, ny));
			}
			target = new PointF(nx, ny);
			totSec += dt;
			if (Dist(PointToClient(Cursor.Position), target) <= r)
			{
				onSec += dt;
			}
		}
		Invalidate();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		if (state != 1)
		{
			Begin();
			return;
		}
		if (mode == 0)
		{
			if (Dist(e.Location, target) <= Radius)
			{
				hits++;
				hitMs.Add((Now - targetBorn) * 1000.0);
				Spawn();
			}
			else
			{
				misses++;
			}
			Invalidate();
		}
		else if (mode == 2)
		{
			if (rPhase == 0)
			{
				rMsg = "Çok erken! Yeşili bekle.";
				ReactArm();
			}
			else
			{
				double ms = (Now - rGoAt) * 1000.0;
				rTimes.Add(ms);
				rMsg = ms.ToString("0") + " ms";
				if (rTimes.Count >= ReactTries)
				{
					Finish();
					return;
				}
				ReactArm();
			}
			Invalidate();
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		switch (e.KeyCode)
		{
		case Keys.Space:
		case Keys.R:
			Begin();
			break;
		case Keys.D1:
		case Keys.D2:
		case Keys.D3:
			level = e.KeyCode - Keys.D1;
			best = ReadBest();
			state = 0;
			tm.Stop();
			Invalidate();
			break;
		case Keys.Escape:
			Close();
			break;
		}
		base.OnKeyDown(e);
	}

	protected override void OnDeactivate(EventArgs e)
	{
		// Pencereden çıkınca tur geçersiz: yarım tur skoru kaydedilmez.
		if (state == 1)
		{
			state = 0;
			tm.Stop();
			Invalidate();
		}
		base.OnDeactivate(e);
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		tm.Stop();
		tm.Dispose();
		base.OnFormClosed(e);
	}

	private string Fmt(double v)
	{
		switch (mode)
		{
		case 0:
			return v.ToString("0") + " isabet";
		case 1:
			return "%" + v.ToString("0");
		default:
			return v.ToString("0") + " ms";
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using Font f = new Font("Segoe UI", 10f);
		using Font fb = new Font("Segoe UI Semibold", 13f);
		using Font fh = new Font("Segoe UI Semibold", 30f);
		using SolidBrush sub = new SolidBrush(Color.FromArgb(150, 158, 176));
		using SolidBrush txt = new SolidBrush(Color.FromArgb(236, 239, 246));
		string help = (mode == 0) ? "Beliren hedefe git ve tıkla; ıskalar isabet oranını düşürür" : ((mode == 1) ? "İmleci hareketli hedefin üstünde tut" : "Kırmızıda bekle, yeşil olunca hemen tıkla (" + ReactTries + " deneme)");
		g.DrawString(help + "   |   Tık / Boşluk başlat · 1-2-3 zorluk · Esc çık", f, sub, 20f, 12f);
		string s = Modes[mode] + " · " + Levels[level];
		if (state == 1)
		{
			if (mode == 0)
			{
				s += "   Süre: " + Math.Max(0.0, RoundSec - Now).ToString("0.0") + " sn   İsabet: " + hits + "   Iska: " + misses;
			}
			else if (mode == 1)
			{
				s += "   Süre: " + Math.Max(0.0, RoundSec - Now).ToString("0.0") + " sn   Hedefte: %" + ((totSec > 0.0) ? (100.0 * onSec / totSec) : 0.0).ToString("0");
			}
			else
			{
				s += "   Deneme: " + (rTimes.Count + 1) + "/" + ReactTries;
			}
		}
		if (best >= 0.0)
		{
			s += "   En iyi: " + Fmt(best);
		}
		g.DrawString(s, fb, txt, 20f, 36f);
		RectangleF a = Arena;
		if (mode == 2 && state == 1)
		{
			Color c = (rPhase == 1) ? Color.FromArgb(0, 200, 110) : Color.FromArgb(170, 30, 50);
			using (SolidBrush rb = new SolidBrush(c))
			{
				g.FillRectangle(rb, a);
			}
			string big = (rPhase == 1) ? "TIKLA!" : "Bekle...";
			Center(g, big, fh, txt, a, 0f);
			if (rMsg.Length > 0)
			{
				Center(g, rMsg, fb, txt, a, 52f);
			}
			return;
		}
		using (Pen pen = new Pen(Color.FromArgb(38, 43, 58)))
		{
			g.DrawRectangle(pen, a.X, a.Y, a.Width, a.Height);
		}
		if (state == 1)
		{
			float r = Radius * ((mode == 0) ? (0.4f + 0.6f * spawnAnim) : 1f);
			bool on = mode == 1 && Dist(PointToClient(Cursor.Position), target) <= Radius;
			Color[] rings = on ? new Color[3]
			{
				Color.FromArgb(70, 0, 255, 140),
				Color.FromArgb(130, 0, 255, 140),
				Color.FromArgb(230, 0, 255, 140)
			} : new Color[3]
			{
				Color.FromArgb(70, 255, 0, 85),
				Color.FromArgb(130, 255, 0, 85),
				Color.FromArgb(230, 255, 0, 85)
			};
			for (int i = 0; i < 3; i++)
			{
				float rr = r * (1f - (float)i * 0.33f);
				using SolidBrush b = new SolidBrush(rings[i]);
				g.FillEllipse(b, target.X - rr, target.Y - rr, rr * 2f, rr * 2f);
			}
			return;
		}
		if (state == 0)
		{
			Center(g, "Başlamak için tıkla", fh, txt, a, 0f);
			Center(g, "Zorluk: " + Levels[level] + " (1-2-3 ile değiştir)", fb, sub, a, 52f);
			return;
		}
		// Sonuç ekranı
		double sc = Score();
		Center(g, (sc >= 0.0) ? Fmt(sc) : "Sonuç yok", fh, txt, a, -40f);
		string det = "";
		if (mode == 0)
		{
			int shots = hits + misses;
			double avg = 0.0;
			foreach (double m in hitMs)
			{
				avg += m;
			}
			avg = (hitMs.Count > 0) ? (avg / hitMs.Count) : 0.0;
			det = "İsabet oranı %" + ((shots > 0) ? (100.0 * hits / shots) : 0.0).ToString("0") + " · hedef başına " + avg.ToString("0") + " ms";
		}
		else if (mode == 2)
		{
			double mn = double.MaxValue;
			foreach (double t in rTimes)
			{
				mn = Math.Min(mn, t);
			}
			det = "En hızlı " + mn.ToString("0") + " ms · ekran gecikmesi dahil (150–250 ms tipik)";
		}
		if (det.Length > 0)
		{
			Center(g, det, fb, sub, a, 14f);
		}
		Center(g, newBest ? "Yeni rekor!" : "Tekrar için tıkla", fb, newBest ? txt : sub, a, 52f);
	}

	private static void Center(Graphics g, string s, Font f, Brush b, RectangleF a, float dy)
	{
		SizeF z = g.MeasureString(s, f);
		g.DrawString(s, f, b, a.X + (a.Width - z.Width) / 2f, a.Y + a.Height / 2f - z.Height / 2f + dy);
	}
}

// Fare tarama hızı (polling rate) testi: bu pencere odaktayken fareden gelen ham giriş
// raporlarını sayar. Yalnızca okur; fareye ya da ayarlarına dokunmaz.
internal class MouseRateTest : Form
{
	[StructLayout(LayoutKind.Sequential)]
	private struct RAWINPUTDEVICE
	{
		public ushort UsagePage;

		public ushort Usage;

		public int Flags;

		public IntPtr Target;
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] devs, int count, int size);

	private const int WM_INPUT = 0xFF;

	private static readonly int[] Std = new int[7] { 125, 250, 500, 1000, 2000, 4000, 8000 };

	private readonly Timer tm = new Timer();

	private readonly Stopwatch sw = new Stopwatch();

	private int count;

	private readonly List<double> hist = new List<double>();

	private double cur;

	private double peak;

	public MouseRateTest()
	{
		Text = "NEXUS · Fare tarama hızı testi";
		ClientSize = new Size(620, 380);
		StartPosition = FormStartPosition.CenterScreen;
		BackColor = Color.FromArgb(14, 16, 22);
		DoubleBuffered = true;
		KeyPreview = true;
		FormBorderStyle = FormBorderStyle.FixedSingle;
		MaximizeBox = false;
		try
		{
			Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch
		{
		}
		tm.Interval = 250;
		tm.Tick += (object s, EventArgs e) => Sample();
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		RAWINPUTDEVICE[] d = new RAWINPUTDEVICE[1]
		{
			new RAWINPUTDEVICE
			{
				UsagePage = 1,
				Usage = 2,
				Flags = 0,
				Target = Handle
			}
		};
		RegisterRawInputDevices(d, 1, Marshal.SizeOf(typeof(RAWINPUTDEVICE)));
		sw.Start();
		tm.Start();
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == WM_INPUT)
		{
			count++;
		}
		base.WndProc(ref m);
	}

	private void Sample()
	{
		double sec = sw.Elapsed.TotalSeconds;
		sw.Restart();
		cur = (sec > 0.0) ? (count / sec) : 0.0;
		count = 0;
		// Fare dururken ya da yavaş giderken gelen az rapor ölçümü bozmasın.
		if (cur >= 60.0)
		{
			hist.Add(cur);
			if (hist.Count > 48)
			{
				hist.RemoveAt(0);
			}
			peak = Math.Max(peak, cur);
		}
		Invalidate();
	}

	// Kararlı tahmin: son örneklerin üst %30'unun ortalaması, standart değere yakınsa ona yuvarlanır.
	private int Estimate()
	{
		if (hist.Count < 4)
		{
			return 0;
		}
		List<double> s = new List<double>(hist);
		s.Sort();
		int from = (int)(s.Count * 0.7);
		double sum = 0.0;
		for (int i = from; i < s.Count; i++)
		{
			sum += s[i];
		}
		double v = sum / (s.Count - from);
		foreach (int st in Std)
		{
			if (Math.Abs(v - st) <= st * 0.15)
			{
				return st;
			}
		}
		return (int)Math.Round(v);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
		else if (e.KeyCode == Keys.R)
		{
			hist.Clear();
			peak = 0.0;
			Invalidate();
		}
		base.OnKeyDown(e);
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		tm.Stop();
		tm.Dispose();
		base.OnFormClosed(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using Font f = new Font("Segoe UI", 10f);
		using Font fb = new Font("Segoe UI Semibold", 13f);
		using Font fh = new Font("Segoe UI Semibold", 40f);
		using SolidBrush sub = new SolidBrush(Color.FromArgb(150, 158, 176));
		using SolidBrush txt = new SolidBrush(Color.FromArgb(236, 239, 246));
		using SolidBrush acc = new SolidBrush(Color.FromArgb(0, 230, 170));
		g.DrawString("Fareyi bu pencerenin üstünde hızlıca daireler çizerek oynat.   R sıfırla · Esc çık", f, sub, 20f, 14f);
		int est = Estimate();
		g.DrawString((est > 0) ? (est + " Hz") : "—", fh, acc, 20f, 44f);
		g.DrawString("Şu an " + cur.ToString("0") + " Hz · en yüksek " + peak.ToString("0") + " Hz", fb, txt, 24f, 118f);
		string note = (est == 0) ? "Ölçmek için fareyi sürekli hareket ettir." : ((est < 900) ? "1000 Hz destekliyorsa fare yazılımından (ör. OMEN Gaming Hub / üretici aracı) tarama hızını 1000 Hz yap." : "İyi: oyunlar için yeterli tarama hızı.");
		g.DrawString(note, f, sub, 24f, 150f);
		// Son örneklerin çubuk grafiği
		RectangleF a = new RectangleF(20f, 190f, ClientSize.Width - 40, ClientSize.Height - 210);
		using (Pen pen = new Pen(Color.FromArgb(38, 43, 58)))
		{
			g.DrawRectangle(pen, a.X, a.Y, a.Width, a.Height);
		}
		double top = Math.Max(1100.0, peak * 1.1);
		float bw = a.Width / 48f;
		for (int i = 0; i < hist.Count; i++)
		{
			float h = (float)(hist[i] / top) * (a.Height - 4f);
			g.FillRectangle(acc, a.X + 2f + i * bw, a.Bottom - 2f - h, Math.Max(1f, bw - 2f), h);
		}
	}
}
