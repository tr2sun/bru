using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;

namespace BRUTAL
{
	// Token: 0x02000059 RID: 89
	public partial class Form6 : Form
	{
		// Token: 0x06000191 RID: 401
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x06000192 RID: 402
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x06000193 RID: 403 RVA: 0x000166B4 File Offset: 0x000148B4
		public Form6()
		{
			this.InitializeComponent();
			base.MouseDown += this.Form_MouseDown;
			this.guna2Panel1.MouseDown += this.Form_MouseDown;
			SnowPanel1 snowPanel = new SnowPanel1();
			snowPanel.Dock = DockStyle.Fill;
			snowPanel.BackColor = Color.Transparent;
			this.guna2Panel1.Controls.Add(snowPanel);
			this.guna2Panel1.Controls.SetChildIndex(snowPanel, this.guna2Panel1.Controls.Count - 1);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00016742 File Offset: 0x00014942
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form6.ReleaseCapture();
				Form6.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0001676C File Offset: 0x0001496C
		private void CloseAllForms()
		{
			string[] array = new string[] { "Form1", "Form2", "Form3", "Form4", "Form5", "Form6", "Form7", "Form8" };
			foreach (string name in array)
			{
				Form form = Application.OpenForms[name];
				if (form != null)
				{
					form.Close();
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000043BB File Offset: 0x000025BB
		public static implicit operator Form6(Form7 v)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002B93 File Offset: 0x00000D93
		private void Form6_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Button1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000167EC File Offset: 0x000149EC
		private void guna2Button1_Click_1(object sender, EventArgs e)
		{
			this.CloseAllForms();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel4_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002B93 File Offset: 0x00000D93
		private void pictureBox4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel4_Paint_1(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002B93 File Offset: 0x00000D93
		private void pictureBox5_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel5_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2CircleButton2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000310 RID: 784
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x04000311 RID: 785
		private const int HTCAPTION = 2;

		// Token: 0x04000312 RID: 786
		private Form2 form2;

		// Token: 0x04000313 RID: 787
		private Form3 form3;

		// Token: 0x04000314 RID: 788
		private Form4 form4;

		// Token: 0x04000315 RID: 789
		private Form5 form5;

		// Token: 0x04000316 RID: 790
		private Form6 form6;

		// Token: 0x04000317 RID: 791
		private bool isForm2Shown;

		// Token: 0x04000318 RID: 792
		private bool isForm3Shown;

		// Token: 0x04000319 RID: 793
		private bool isForm4Shown;

		// Token: 0x0400031A RID: 794
		private bool isForm5Shown;

		// Token: 0x0400031B RID: 795
		private bool isForm6Shown;

		// Token: 0x0400031C RID: 796
		private bool isForm7Shown;
	}
}
