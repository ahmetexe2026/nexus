using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Nexus;

internal class StatTable : Smooth
{
	public string[] Head;

	public float[] Cols;

	public List<string[]> Rows = new List<string[]>();

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = Prep(e);
		float num = 0f;
		float num2 = U.S(21f);
		if (Head != null)
		{
			for (int i = 0; i < Head.Length && i < Cols.Length; i++)
			{
				U.TxtBox(g, Head[i], T.Tiny, T.Dim, new RectangleF(Cols[i] * (float)Width, num, ((i + 1 < Cols.Length) ? Cols[i + 1] : 1f) * (float)Width - Cols[i] * (float)Width, num2), (i != 0) ? StringAlignment.Far : StringAlignment.Near, StringAlignment.Center);
			}
			num += num2;
		}
		foreach (string[] row in Rows)
		{
			for (int j = 0; j < row.Length && j < Cols.Length; j++)
			{
				U.TxtBox(g, row[j], (j == 0) ? T.Body : T.Bold, (j == 0) ? T.Sub : T.Text, new RectangleF(Cols[j] * (float)Width, num, ((j + 1 < Cols.Length) ? Cols[j + 1] : 1f) * (float)Width - Cols[j] * (float)Width, num2), (j != 0) ? StringAlignment.Far : StringAlignment.Near, StringAlignment.Center);
			}
			num += num2;
		}
	}
}
