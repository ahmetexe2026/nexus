using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Nexus;

// Sekme kontrolü antrenmanı: yalnızca bu pencerenin içinde çalışan bir mini hedef alanı.
// Sol tık basılıyken sabit bir sekme deseni nişan noktasını yukarı / yana iter; oyuncu fareyi
// kendi eliyle aşağı çekerek hedefte kalmayı öğrenir. Hiçbir oyuna ya da fare girişine dokunmaz.
internal class RecoilTrainer : Form
{
	// Antrenman desenleri. Oyunlardaki silahların genel şeklini andırır (önce dik yukarı,
	// sonra yana salınım); birebir kopya değildir. Değerler "Orta" zorlukta piksel cinsinden.
	private sealed class Weapon
	{
		public string Name;

		public int Mag;

		public int ShotMs;

		public PointF[] Base;

		// (mermi sayısı, yukarı, yana) parçalarından desen kurar.
		public Weapon(string name, int mag, int ms, params float[] seg)
		{
			Name = name;
			Mag = mag;
			ShotMs = ms;
			List<PointF> list = new List<PointF>();
			for (int i = 0; i + 2 < seg.Length; i += 3)
			{
				for (int k = 0; k < (int)seg[i] && list.Count < mag; k++)
				{
					list.Add(new PointF(seg[i + 2], 0f - seg[i + 1]));
				}
			}
			while (list.Count < mag)
			{
				list.Add(new PointF(0f, -1f));
			}
			Base = list.ToArray();
		}
	}

	private static readonly Weapon[] Weapons = new Weapon[5]
	{
		new Weapon("Klasik", 30, 100, 10f, 13f, 0f, 10f, 5f, 5f, 10f, 5f, -6f),
		new Weapon("AK tarzı (CS2)", 30, 100, 1f, 4f, 0f, 8f, 16f, 1f, 6f, 3f, -9f, 7f, 2f, 10f, 8f, 1f, -8f),
		new Weapon("M4 tarzı (CS2)", 30, 90, 1f, 3f, 0f, 10f, 12f, -1f, 7f, 3f, 7f, 7f, 2f, -7f, 5f, 1f, 5f),
		new Weapon("Vandal tarzı (Valorant)", 25, 110, 4f, 5f, 0f, 8f, 14f, 0f, 3f, 1f, 8f, 3f, 1f, -8f, 4f, 1f, 7f, 3f, 1f, -7f),
		new Weapon("Phantom tarzı (Valorant)", 30, 90, 3f, 4f, 0f, 8f, 12f, 0f, 9f, 2f, 6f, 10f, 2f, -6f)
	};

	private int weaponIdx;

	private Weapon W => Weapons[weaponIdx];

	private int Mag => W.Mag;

	private int ShotMs => W.ShotMs;

	// Kılavuz çizgi: 0 tam, 1 yarı, 2 silik, 3 kapalı. İyi serilerden sonra kendiliğinden silikleşir.
	private int guideLvl;

	private static readonly string[] GuideNames = new string[4] { "tam", "yarı", "silik", "kapalı" };

	private static readonly int[] GuideAlpha = new int[4] { 210, 120, 50, 0 };

	private string note = "";

	// Seri karnesi: her merminin hedefe göre sapması
	private readonly List<PointF> shotErr = new List<PointF>();

	private readonly List<bool> shotHit = new List<bool>();

	private readonly double[] bestByWeapon = new double[5] { -1.0, -1.0, -1.0, -1.0, -1.0 };

	private readonly Timer tm = new Timer();

	private readonly Random rnd = new Random();

	private readonly List<PointF> holes = new List<PointF>();

	private PointF target;

	private float targetR = 46f;

	private PointF offset;

	private bool firing;

	private int shot;

	private int hits;

	private DateTime lastShot;

	private double lastPct = -1.0;

	private double bestPct = -1.0;

	private double lastDev;

	private float level = 1f;

	private readonly string[] levels = new string[3] { "Kolay", "Orta", "Zor" };

	private int levelIdx = 1;

	private bool moving;

	private float moveT;

	public RecoilTrainer()
	{
		Text = "NEXUS · Sekme antrenmanı";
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
		NewTarget();
		tm.Interval = 16;
		tm.Tick += (object s, EventArgs e) => Step();
		tm.Start();
	}

	private RectangleF Arena => new RectangleF(20f, 70f, ClientSize.Width - 40, ClientSize.Height - 90);

	private void NewTarget()
	{
		dirty = true;
		RectangleF a = Arena;
		target = new PointF(a.X + a.Width * (0.3f + (float)rnd.NextDouble() * 0.4f), a.Y + a.Height * (0.45f + (float)rnd.NextDouble() * 0.3f));
		holes.Clear();
	}

	// Ateş ederken fare göreli okunur (imleç merkezde tutulur), böylece pencere kenarı telafiyi kesmez.
	private bool rel;

	private PointF vMouse;

	private Point anchor;

	private double sumDev;

	private PointF Mouse2 => rel ? vMouse : (PointF)PointToClient(Cursor.Position);

	private void PumpMouse()
	{
		if (!rel)
		{
			return;
		}
		Point c = Cursor.Position;
		if (c != anchor)
		{
			vMouse = new PointF(Math.Max(-3000f, Math.Min(3000f, vMouse.X + (c.X - anchor.X))), Math.Max(-3000f, Math.Min(3000f, vMouse.Y + (c.Y - anchor.Y))));
			Cursor.Position = anchor;
		}
	}

	private void EndRel()
	{
		if (!rel)
		{
			return;
		}
		rel = false;
		Rectangle r = ClientRectangle;
		Cursor.Position = PointToScreen(new Point((int)Math.Max(r.Left, Math.Min(r.Right - 1, vMouse.X)), (int)Math.Max(r.Top, Math.Min(r.Bottom - 1, vMouse.Y))));
	}

	private PointF Aim
	{
		get
		{
			PointF m = Mouse2;
			return new PointF(m.X + offset.X, m.Y + offset.Y);
		}
	}

	// Seçili desenin i. mermisi: sabit kısım + küçük rastgele titreme (öğrenilebilir kalsın diye az).
	private PointF Kick(int i)
	{
		PointF b = W.Base[Math.Min(i, W.Base.Length - 1)];
		float j = (float)(rnd.NextDouble() - 0.5) * 2.4f;
		return new PointF((b.X + j) * level, b.Y * level);
	}

	// Hedefte kalmak için elin (fare) i. mermiden önce olması gereken yer: hedef eksi birikmiş sekme.
	private PointF GuidePoint(int i)
	{
		float x = 0f;
		float y = 0f;
		for (int k = 0; k < i && k < W.Base.Length; k++)
		{
			x += W.Base[k].X * level;
			y += W.Base[k].Y * level;
		}
		return new PointF(target.X - x, target.Y - y);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && Arena.Contains(e.Location))
		{
			if (shot >= Mag)
			{
				Reload();
			}
			firing = true;
			Cursor.Hide();
			Cursor.Clip = RectangleToScreen(ClientRectangle);
			vMouse = PointToClient(Cursor.Position);
			anchor = PointToScreen(new Point(ClientSize.Width / 2, ClientSize.Height / 2));
			Cursor.Position = anchor;
			rel = true;
			Fire();
		}
		else if (e.Button == MouseButtons.Right)
		{
			NewTarget();
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && firing)
		{
			StopFire();
		}
		base.OnMouseUp(e);
	}

	private void StopFire()
	{
		firing = false;
		EndRel();
		Cursor.Clip = Rectangle.Empty;
		Cursor.Show();
		if (shot > 0)
		{
			Score();
		}
	}

	private void Fire()
	{
		lastShot = DateTime.Now;
		PointF aim = Aim;
		holes.Add(aim);
		double d = Math.Sqrt(Math.Pow(aim.X - target.X, 2.0) + Math.Pow(aim.Y - target.Y, 2.0));
		sumDev += d;
		shotErr.Add(new PointF(aim.X - target.X, aim.Y - target.Y));
		shotHit.Add(d <= targetR);
		if (d <= targetR)
		{
			hits++;
		}
		PointF k = Kick(shot);
		offset = new PointF(offset.X + k.X, offset.Y + k.Y);
		shot++;
		if (shot >= Mag)
		{
			StopFire();
		}
	}

	private void Score()
	{
		lastPct = 100.0 * hits / shot;
		lastDev = sumDev / shot;
		if (shot >= 10 && lastPct > bestByWeapon[weaponIdx])
		{
			bestByWeapon[weaponIdx] = lastPct;
		}
		bestPct = bestByWeapon[weaponIdx];
		note = Advice();
		// Tam şarjörü %75+ isabetle bitirdiysen kılavuz bir kademe silikleşir: kas hafızasına geç.
		if (shot >= Mag && lastPct >= 75.0 && guideLvl < 3)
		{
			guideLvl++;
			note = "Harika seri! Kılavuz artık " + GuideNames[guideLvl] + ". " + note;
		}
	}

	// Serinin en çok kaçan üçte birini bulur ve hangi yöne düzeltmen gerektiğini söyler.
	private string Advice()
	{
		int n = shotErr.Count;
		if (n < 6)
		{
			return "";
		}
		string[] part = new string[3] { "ilk", "orta", "son" };
		int worst = -1;
		double worstErr = 0.0;
		float wx = 0f;
		float wy = 0f;
		for (int p = 0; p < 3; p++)
		{
			int a = n * p / 3;
			int b = n * (p + 1) / 3;
			if (b <= a)
			{
				continue;
			}
			float sx = 0f;
			float sy = 0f;
			for (int i = a; i < b; i++)
			{
				sx += shotErr[i].X;
				sy += shotErr[i].Y;
			}
			sx /= (b - a);
			sy /= (b - a);
			double e = Math.Sqrt(sx * sx + sy * sy);
			if (e > worstErr)
			{
				worstErr = e;
				worst = p;
				wx = sx;
				wy = sy;
			}
		}
		if (worst < 0 || worstErr < targetR * 0.5)
		{
			return "Düzgün seri: sapma hedef içinde kaldı.";
		}
		string dir = (Math.Abs(wy) >= Math.Abs(wx)) ? ((wy < 0f) ? "nişan yukarı kaçtı → daha güçlü aşağı çek" : "nişan aşağı kaçtı → daha az aşağı çek") : ((wx > 0f) ? "nişan sağa kaçtı → sola düzelt" : "nişan sola kaçtı → sağa düzelt");
		return "En çok " + part[worst] + " mermilerde kaçtı (" + worstErr.ToString("0") + " px): " + dir + ".";
	}

	private void Reload()
	{
		dirty = true;
		shot = 0;
		hits = 0;
		lastDev = 0.0;
		sumDev = 0.0;
		holes.Clear();
		shotErr.Clear();
		shotHit.Clear();
	}

	private void Step()
	{
		PumpMouse();
		if (firing && (DateTime.Now - lastShot).TotalMilliseconds >= ShotMs)
		{
			Fire();
		}
		if (!firing)
		{
			// Bırakınca nişan yavaşça merkeze döner (oyunlardaki toparlanma gibi).
			offset = new PointF(offset.X * 0.79f, offset.Y * 0.79f);
		}
		if (moving)
		{
			moveT += 0.019f;
			RectangleF a = Arena;
			target = new PointF(a.X + a.Width / 2f + (float)Math.Sin(moveT) * a.Width * 0.3f, target.Y);
		}
		// Yalnızca bir şey değiştiyse yeniden çiz (boşta işlemci harcamasın).
		Point m = Cursor.Position;
		bool still = !firing && !moving && Math.Abs(offset.X) < 0.3f && Math.Abs(offset.Y) < 0.3f && m == lastCursor;
		lastCursor = m;
		if (!still || dirty)
		{
			dirty = false;
			Invalidate();
		}
	}

	private Point lastCursor;

	private bool dirty = true;

	protected override void OnKeyUp(KeyEventArgs e)
	{
		dirty = true;
		base.OnKeyUp(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		switch (e.KeyCode)
		{
		case Keys.R:
			Reload();
			break;
		case Keys.Space:
			NewTarget();
			Reload();
			break;
		case Keys.D1:
		case Keys.D2:
		case Keys.D3:
			levelIdx = e.KeyCode - Keys.D1;
			level = new float[3] { 0.6f, 1f, 1.5f }[levelIdx];
			Reload();
			break;
		case Keys.H:
			targetR = (targetR > 30f) ? 26f : 46f;
			break;
		case Keys.M:
			moving = !moving;
			break;
		case Keys.W:
			weaponIdx = (weaponIdx + 1) % Weapons.Length;
			bestPct = bestByWeapon[weaponIdx];
			lastPct = -1.0;
			note = "";
			Reload();
			break;
		case Keys.G:
			guideLvl = (guideLvl + 1) % 4;
			dirty = true;
			break;
		case Keys.Escape:
			Close();
			break;
		}
		base.OnKeyDown(e);
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		tm.Stop();
		if (firing)
		{
			EndRel();
			Cursor.Clip = Rectangle.Empty;
			Cursor.Show();
		}
		base.OnFormClosed(e);
	}

	protected override void OnDeactivate(EventArgs e)
	{
		if (firing)
		{
			StopFire();
		}
		base.OnDeactivate(e);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using Font f = new Font("Segoe UI", 10f);
		using Font fb = new Font("Segoe UI Semibold", 13f);
		using SolidBrush sub = new SolidBrush(Color.FromArgb(150, 158, 176));
		using SolidBrush txt = new SolidBrush(Color.FromArgb(236, 239, 246));
		g.DrawString("Sol tık basılı: ateş · halkayı (elin) çizgide gezdir   |   W desen · G kılavuz · R şarjör · Boşluk yeni hedef · 1-2-3 zorluk · H küçük · M hareketli · Esc", f, sub, 20f, 12f);
		string s = W.Name + " · " + levels[levelIdx] + " · kılavuz " + GuideNames[guideLvl] + "   Mermi: " + (Mag - shot) + "/" + Mag + "   İsabet: " + hits + "/" + shot;
		if (lastPct >= 0.0)
		{
			s = s + "   Son seri: %" + lastPct.ToString("0") + " (ort. sapma " + lastDev.ToString("0") + " px)";
		}
		if (bestPct >= 0.0)
		{
			s = s + "   En iyi: %" + bestPct.ToString("0");
		}
		g.DrawString(s, fb, txt, 20f, 36f);
		RectangleF a = Arena;
		using (Pen pen = new Pen(Color.FromArgb(38, 43, 58)))
		{
			g.DrawRectangle(pen, a.X, a.Y, a.Width, a.Height);
		}
		Color[] rings = new Color[3]
		{
			Color.FromArgb(70, 255, 0, 85),
			Color.FromArgb(120, 255, 0, 85),
			Color.FromArgb(220, 255, 0, 85)
		};
		for (int i = 0; i < 3; i++)
		{
			float r = targetR * (1f - (float)i * 0.33f);
			using SolidBrush b = new SolidBrush(rings[i]);
			g.FillEllipse(b, target.X - r, target.Y - r, r * 2f, r * 2f);
		}
		// Kılavuz: elin izlemesi gereken yol (aşağı ve yana telafi). Sıradaki mermi büyük nokta.
		int ga = GuideAlpha[guideLvl];
		if (ga > 0)
		{
			PointF[] path = new PointF[Mag];
			for (int i = 0; i < Mag; i++)
			{
				path[i] = GuidePoint(i);
			}
			using (Pen gp = new Pen(Color.FromArgb(ga, 120, 200, 255), 2f))
			{
				gp.DashStyle = DashStyle.Dash;
				g.DrawLines(gp, path);
			}
			using SolidBrush gb = new SolidBrush(Color.FromArgb(ga, 120, 200, 255));
			for (int i = 0; i < Mag; i++)
			{
				float r2 = (firing && i == shot) ? 6f : 2.5f;
				g.FillEllipse(gb, path[i].X - r2, path[i].Y - r2, r2 * 2f, r2 * 2f);
			}
		}
		using (SolidBrush hb = new SolidBrush(Color.FromArgb(255, 184, 0)))
		{
			foreach (PointF h in holes)
			{
				g.FillEllipse(hb, h.X - 3f, h.Y - 3f, 6f, 6f);
			}
		}
		// Ateş ederken imleç gizli: elinin (farenin) yerini halka olarak göster.
		if (firing)
		{
			PointF hm = Mouse2;
			using Pen hp = new Pen(Color.FromArgb(230, 255, 255, 255), 1.5f);
			g.DrawEllipse(hp, hm.X - 7f, hm.Y - 7f, 14f, 14f);
		}
		// Seri karnesi: mermi başına sapma çubukları + öneri
		if (!firing && shotErr.Count > 0)
		{
			RectangleF kb = new RectangleF(a.Right - 330f, a.Bottom - 118f, 316f, 104f);
			using (SolidBrush bg = new SolidBrush(Color.FromArgb(215, 20, 23, 32)))
			{
				g.FillRectangle(bg, kb);
			}
			float bw = (kb.Width - 16f) / Math.Max(Mag, shotErr.Count);
			float maxE = targetR * 3f;
			for (int i = 0; i < shotErr.Count; i++)
			{
				float e2 = (float)Math.Sqrt(shotErr[i].X * shotErr[i].X + shotErr[i].Y * shotErr[i].Y);
				float h2 = Math.Min(1f, e2 / maxE) * 58f + 2f;
				using SolidBrush bb = new SolidBrush(shotHit[i] ? Color.FromArgb(0, 220, 130) : Color.FromArgb(255, 70, 90));
				g.FillRectangle(bb, kb.X + 8f + i * bw, kb.Y + 70f - h2, Math.Max(1f, bw - 1.5f), h2);
			}
			using (Pen lp = new Pen(Color.FromArgb(90, 255, 255, 255)))
			{
				float ly = kb.Y + 70f - Math.Min(1f, targetR / maxE) * 58f - 2f;
				g.DrawLine(lp, kb.X + 8f, ly, kb.Right - 8f, ly);
			}
			g.DrawString("Mermi başına sapma (yeşil isabet · çizgi hedef sınırı)", f, sub, kb.X + 6f, kb.Y + 74f);
		}
		if (!firing && note.Length > 0)
		{
			g.DrawString(note, f, txt, a.X + 10f, a.Bottom - 26f);
		}
		if (firing || ClientRectangle.Contains(Point.Round(Mouse2)))
		{
			PointF p = Aim;
			using Pen cp = new Pen(Color.FromArgb(0, 255, 120), 2f);
			g.DrawLine(cp, p.X - 10f, p.Y, p.X - 3f, p.Y);
			g.DrawLine(cp, p.X + 3f, p.Y, p.X + 10f, p.Y);
			g.DrawLine(cp, p.X, p.Y - 10f, p.X, p.Y - 3f);
			g.DrawLine(cp, p.X, p.Y + 3f, p.X, p.Y + 10f);
		}
	}
}
