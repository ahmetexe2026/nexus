using System.Drawing;
using System.Drawing.Drawing2D;

namespace Nexus;

internal static class ClawText
{
	private static FontFamily fam;

	public static FontFamily Family
	{
		get
		{
			if (fam == null)
			{
				try
				{
					using Font font = new Font("Impact", 10f);
					fam = ((font.Name == "Impact") ? new FontFamily("Impact") : null);
				}
				catch
				{
					fam = null;
				}
				if (fam == null)
				{
					fam = new FontFamily("Segoe UI Black");
				}
			}
			return fam;
		}
	}

	public static GraphicsPath Letter(char c, float cx, float cy, float sizePx, float scale, float dy)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddString(c.ToString(), Family, 0, sizePx, new PointF(0f, 0f), StringFormat.GenericTypographic);
		RectangleF bounds = graphicsPath.GetBounds();
		using Matrix matrix = new Matrix();
		matrix.Translate(cx, cy + dy);
		matrix.Shear(-0.16f, 0f);
		matrix.Scale(scale, scale);
		matrix.Translate(0f - bounds.X - bounds.Width / 2f, 0f - bounds.Y - bounds.Height / 2f);
		graphicsPath.Transform(matrix);
		return graphicsPath;
	}

	public static GraphicsPath Cuts(RectangleF b, int count, float thick)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		for (int i = 0; i < count; i++)
		{
			float num = b.X + b.Width * (0.28f + 0.22f * (float)i);
			float num2 = b.Width * thick;
			PointF pointF = new PointF(num + b.Width * 0.2f, b.Y - b.Height * 0.08f);
			PointF pointF2 = new PointF(num - b.Width * 0.16f, b.Bottom + b.Height * 0.08f);
			PointF pointF3 = new PointF((pointF.X + pointF2.X) / 2f, (pointF.Y + pointF2.Y) / 2f);
			graphicsPath.AddPolygon(new PointF[4]
			{
				pointF,
				new PointF(pointF3.X + num2, pointF3.Y - b.Height * 0.05f),
				pointF2,
				new PointF(pointF3.X - num2, pointF3.Y + b.Height * 0.05f)
			});
		}
		return graphicsPath;
	}

	public static float DrawWord(Graphics g, string word, float x, float y, float sizePx, float spacing, Color fill, Color outline, float outlineW, int cuts)
	{
		float num = x;
		for (int i = 0; i < word.Length; i++)
		{
			char c = word[i];
			float width;
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				graphicsPath.AddString(c.ToString(), Family, 0, sizePx, new PointF(0f, 0f), StringFormat.GenericTypographic);
				width = graphicsPath.GetBounds().Width;
			}
			using (GraphicsPath graphicsPath2 = Letter(c, num + width / 2f, y + sizePx * 0.36f, sizePx, 1f, 0f))
			{
				RectangleF bounds = graphicsPath2.GetBounds();
				if (outlineW > 0f)
				{
					using Pen pen = new Pen(outline, outlineW);
					pen.LineJoin = LineJoin.Miter;
					g.DrawPath(pen, graphicsPath2);
				}
				using Region region = new Region(graphicsPath2);
				if (cuts > 0)
				{
					using GraphicsPath path = Cuts(bounds, cuts, 0.035f);
					region.Exclude(path);
				}
				using SolidBrush brush = new SolidBrush(fill);
				g.FillRegion(brush, region);
			}
			num += width + spacing;
		}
		return num - x;
	}
}
