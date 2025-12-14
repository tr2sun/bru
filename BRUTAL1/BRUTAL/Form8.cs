using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace BRUTAL
{
	// Token: 0x0200005F RID: 95
	public partial class Form8 : Form
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0001AEA8 File Offset: 0x000190A8
		public Form8()
		{
			this.InitializeComponent();
			SnowPanel snowPanel = new SnowPanel();
			snowPanel.Dock = DockStyle.Fill;
			snowPanel.BackColor = Color.Transparent;
			this.guna2Panel1.Controls.Add(snowPanel);
			this.guna2Panel1.Controls.SetChildIndex(snowPanel, this.guna2Panel1.Controls.Count - 1);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001AF10 File Offset: 0x00019110
		private async void guna2Button1_Click(object sender, EventArgs e)
		{
			string text = this.User.Text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				this.Status.Text = "Vui Lòng Nhập Key";
			}
			else
			{
				this.Status.Text = "Đang Xác Thực";
				this.User.Enabled = false;
				try
				{
					AuthResponse authResponse = await AuthHandler.ValidateKeyAsync(text);
					AuthResponse authResponse2 = authResponse;
					if (authResponse2 != null && authResponse2.success)
					{
						this.Status.Text = "Key Successful";
						new Form1().Show();
						base.Hide();
					}
					else
					{
						string text2 = ((authResponse2 != null && !string.IsNullOrEmpty(authResponse2.message)) ? authResponse2.message : "Key Failed");
						this.Status.Text = text2;
					}
				}
				catch (Exception ex)
				{
					this.Status.Text = "Lỗi: " + ex.Message;
				}
				finally
				{
					if (base.Visible)
					{
						this.User.Enabled = true;
					}
				}
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002B93 File Offset: 0x00000D93
		private void User_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label1_Click(object sender, EventArgs e)
		{
		}
	}
}
