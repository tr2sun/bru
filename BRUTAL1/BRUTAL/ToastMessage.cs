using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Guna.UI2.WinForms;

// Token: 0x02000005 RID: 5
public partial class ToastMessage : Form
{
	// Token: 0x06000015 RID: 21 RVA: 0x0000292C File Offset: 0x00000B2C
	public ToastMessage(string line2Text)
	{
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.Manual;
		this.BackColor = Color.FromArgb(25, 25, 25);
		base.Opacity = 0.95;
		this.DoubleBuffered = true;
		base.Size = new Size(260, 90);
		Label value = new Label
		{
			Text = "DinhNamVN - ShowText",
			ForeColor = Color.White,
			Font = new Font("Segoe UI", 14f, FontStyle.Bold),
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleCenter,
			Dock = DockStyle.Top,
			Height = 42
		};
		Label value2 = new Label
		{
			Text = line2Text,
			ForeColor = Color.LimeGreen,
			Font = new Font("Segoe UI", 13f, FontStyle.Bold),
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleCenter,
			Dock = DockStyle.Fill
		};
		base.Controls.Add(value2);
		base.Controls.Add(value);
		base.Paint += delegate(object s, PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			int num = 18;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(0, 0, num, num, 180f, 90f);
			graphicsPath.AddArc(base.Width - num, 0, num, num, 270f, 90f);
			graphicsPath.AddArc(base.Width - num, base.Height - num, num, num, 0f, 90f);
			graphicsPath.AddArc(0, base.Height - num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			base.Region = new Region(graphicsPath);
			using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(25, 25, 25)))
			{
				e.Graphics.FillPath(solidBrush, graphicsPath);
			}
			for (int i = 0; i < 5; i++)
			{
				int alpha = 120 - i * 22;
				using (Pen pen = new Pen(Color.FromArgb(alpha, 255, 255, 255), 2f))
				{
					Rectangle bounds = new Rectangle(1 + i, 1 + i, base.Width - 2 - i * 2, base.Height - 2 - i * 2);
					e.Graphics.DrawPath(pen, ToastMessage.<.ctor>g__RoundedRect|4_1(bounds, num - i));
				}
			}
		};
		base.Location = new Point(-base.Width, 10);
		this.targetX = 10;
		this.timerMove = new Timer
		{
			Interval = 10
		};
		this.timerMove.Tick += this.MoveToast;
		this.timerMove.Start();
		Timer timer = new Timer
		{
			Interval = 4000
		};
		timer.Tick += delegate(object s, EventArgs e)
		{
			base.Close();
		};
		timer.Start();
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002ABE File Offset: 0x00000CBE
	private void MoveToast(object sender, EventArgs e)
	{
		if (base.Left < this.targetX)
		{
			base.Left += 6;
			return;
		}
		this.timerMove.Stop();
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002B93 File Offset: 0x00000D93
	private void ToastMessage_Load(object sender, EventArgs e)
	{
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002D00 File Offset: 0x00000F00
	[CompilerGenerated]
	internal static GraphicsPath <.ctor>g__RoundedRect|4_1(Rectangle bounds, int radius)
	{
		int num = radius * 2;
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(bounds.X, bounds.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(bounds.Right - num, bounds.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(bounds.Right - num, bounds.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(bounds.X, bounds.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	// Token: 0x0400000E RID: 14
	private Timer timerMove;

	// Token: 0x04000011 RID: 17
	private int targetX;
}
