using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace BRUTAL
{
	// Token: 0x02000038 RID: 56
	public partial class Form1 : Form
	{
		// Token: 0x060000E0 RID: 224
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x060000E1 RID: 225
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x060000E2 RID: 226 RVA: 0x000069AE File Offset: 0x00004BAE
		private void ShowUnderline(Panel underline, Control panelChild)
		{
			underline.Width = panelChild.Width - 10;
			underline.Left = panelChild.Left + 5;
			underline.Top = panelChild.Bottom + 3;
			underline.Visible = true;
			underline.BringToFront();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000069E8 File Offset: 0x00004BE8
		public Form1()
		{
			this.InitializeComponent();
			base.MouseDown += this.Form_MouseDown;
			this.guna2Panel1.MouseDown += this.Form_MouseDown;
			foreach (object obj in this.guna2Panel1.Controls)
			{
				Control control = (Control)obj;
				control.MouseDown += this.Form_MouseDown;
			}
			this.underline2.Height = 2;
			this.underline2.BackColor = Color.White;
			this.underline2.Visible = false;
			this.guna2Panel1.Controls.Add(this.underline2);
			this.underline2.BringToFront();
			this.underline3.Height = 2;
			this.underline3.BackColor = Color.White;
			this.underline3.Visible = false;
			this.guna2Panel1.Controls.Add(this.underline3);
			this.underline3.BringToFront();
			this.underline4.Height = 2;
			this.underline4.BackColor = Color.White;
			this.underline4.Visible = false;
			this.guna2Panel1.Controls.Add(this.underline4);
			this.underline4.BringToFront();
			this.underline5.Height = 2;
			this.underline5.BackColor = Color.White;
			this.underline5.Visible = false;
			this.guna2Panel1.Controls.Add(this.underline5);
			this.underline5.BringToFront();
			this.underline6.Height = 2;
			this.underline6.BackColor = Color.White;
			this.underline6.Visible = false;
			this.guna2Panel1.Controls.Add(this.underline6);
			this.underline6.BringToFront();
			this.underline7.Height = 2;
			this.underline7.BackColor = Color.White;
			this.underline7.Visible = false;
			this.guna2Panel1.Controls.Add(this.underline7);
			this.underline7.BringToFront();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006C80 File Offset: 0x00004E80
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form1.ReleaseCapture();
				Form1.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006CA8 File Offset: 0x00004EA8
		private void Form1_Load(object sender, EventArgs e)
		{
			SnowPanel snowPanel = new SnowPanel();
			snowPanel.Dock = DockStyle.Fill;
			snowPanel.BackColor = Color.Transparent;
			this.guna2Panel1.Controls.Add(snowPanel);
			this.guna2Panel1.Controls.SetChildIndex(snowPanel, this.guna2Panel1.Controls.Count - 1);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006D04 File Offset: 0x00004F04
		private void pictureBox2_Click(object sender, EventArgs e)
		{
			if (this.form2 == null || this.form2.IsDisposed)
			{
				this.form2 = new Form2();
			}
			if (!this.isform2Shown)
			{
				this.ShowUnderline(this.underline2, this.guna2Panel2);
				this.form2.Show();
				this.isform2Shown = true;
				return;
			}
			this.underline2.Visible = false;
			this.form2.Hide();
			this.isform2Shown = false;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006D7C File Offset: 0x00004F7C
		private void label1_Click(object sender, EventArgs e)
		{
			if (this.form3 == null || this.form3.IsDisposed)
			{
				this.form3 = new Form3();
			}
			if (!this.isform3Shown)
			{
				this.ShowUnderline(this.underline3, this.guna2Panel3);
				this.form3.Show();
				this.isform3Shown = true;
				return;
			}
			this.underline3.Visible = false;
			this.form3.Hide();
			this.isform3Shown = false;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006DF4 File Offset: 0x00004FF4
		private void pictureBox3_Click(object sender, EventArgs e)
		{
			if (this.form4 == null || this.form4.IsDisposed)
			{
				this.form4 = new Form4();
			}
			if (!this.isform4Shown)
			{
				this.ShowUnderline(this.underline4, this.guna2Panel4);
				this.form4.Show();
				this.isform4Shown = true;
				return;
			}
			this.underline4.Visible = false;
			this.form4.Hide();
			this.isform4Shown = false;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006E6C File Offset: 0x0000506C
		private void label2_Click(object sender, EventArgs e)
		{
			if (this.form5 == null || this.form5.IsDisposed)
			{
				this.form5 = new Form5();
			}
			if (!this.isform5Shown)
			{
				this.ShowUnderline(this.underline5, this.guna2Panel5);
				this.form5.Show();
				this.isform5Shown = true;
				return;
			}
			this.underline5.Visible = false;
			this.form5.Hide();
			this.isform5Shown = false;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006EE4 File Offset: 0x000050E4
		private void pictureBox1_Click(object sender, EventArgs e)
		{
			if (this.form6 == null || this.form6.IsDisposed)
			{
				this.form6 = new Form6();
			}
			if (!this.isform6Shown)
			{
				this.ShowUnderline(this.underline6, this.guna2Panel6);
				this.form6.Show();
				this.isform6Shown = true;
				return;
			}
			this.underline6.Visible = false;
			this.form6.Hide();
			this.isform6Shown = false;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel5_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006F5C File Offset: 0x0000515C
		private void pictureBox5_Click(object sender, EventArgs e)
		{
			if (this.form7 == null || this.form7.IsDisposed)
			{
				this.form7 = new Form7();
			}
			if (!this.isform7Shown)
			{
				this.ShowUnderline(this.underline7, this.guna2Panel7);
				this.form7.Show();
				this.isform7Shown = true;
				return;
			}
			this.underline7.Visible = false;
			this.form7.Hide();
			this.isform7Shown = false;
		}

		// Token: 0x04000139 RID: 313
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x0400013A RID: 314
		private const int HTCAPTION = 2;

		// Token: 0x0400013B RID: 315
		private Form2 form2;

		// Token: 0x0400013C RID: 316
		private bool isform2Shown;

		// Token: 0x0400013D RID: 317
		private Form3 form3;

		// Token: 0x0400013E RID: 318
		private bool isform3Shown;

		// Token: 0x0400013F RID: 319
		private Form4 form4;

		// Token: 0x04000140 RID: 320
		private bool isform4Shown;

		// Token: 0x04000141 RID: 321
		private Form5 form5;

		// Token: 0x04000142 RID: 322
		private bool isform5Shown;

		// Token: 0x04000143 RID: 323
		private Form6 form6;

		// Token: 0x04000144 RID: 324
		private bool isform6Shown;

		// Token: 0x04000145 RID: 325
		private Form7 form7;

		// Token: 0x04000146 RID: 326
		private bool isform7Shown;

		// Token: 0x04000147 RID: 327
		private Panel underline2 = new Panel();

		// Token: 0x04000148 RID: 328
		private Panel underline3 = new Panel();

		// Token: 0x04000149 RID: 329
		private Panel underline4 = new Panel();

		// Token: 0x0400014A RID: 330
		private Panel underline5 = new Panel();

		// Token: 0x0400014B RID: 331
		private Panel underline6 = new Panel();

		// Token: 0x0400014C RID: 332
		private Panel underline7 = new Panel();
	}
}
