using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MagıcMemory;

namespace BRUTAL
{
	// Token: 0x0200004B RID: 75
	public partial class Form4 : Form
	{
		// Token: 0x0600014C RID: 332
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x0600014D RID: 333
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x0600014E RID: 334 RVA: 0x00010738 File Offset: 0x0000E938
		public Form4()
		{
			this.InitializeComponent();
			base.MouseDown += this.Form_MouseDown;
			this.guna2Panel1.MouseDown += this.Form_MouseDown;
			foreach (object obj in this.guna2Panel1.Controls)
			{
				Control control = (Control)obj;
				control.MouseDown += this.Form_MouseDown;
			}
			SnowPanel1 snowPanel = new SnowPanel1();
			snowPanel.Dock = DockStyle.Fill;
			snowPanel.BackColor = Color.Transparent;
			this.guna2Panel1.Controls.Add(snowPanel);
			this.guna2Panel1.Controls.SetChildIndex(snowPanel, this.guna2Panel1.Controls.Count - 1);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00010830 File Offset: 0x0000EA30
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form4.ReleaseCapture();
				Form4.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00010858 File Offset: 0x0000EA58
		private async void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch1.Checked)
			{
				List<string> searchList = new List<string> { "E3 92 2F 6F EB 01 00 50 E3 0C 00 00 1A DC 08 00 E3 00 10 A0 E3 5C 2F 6F EB 00 50 A0 E1 00 00 55 E3 01 00 00 1A 00 00 A0 E3 34 F5 D7 EB 05 00 A0 E1 04 10 A0 E1 00 20 A0 E3 30 48 BD E8 05 54 DA EA 04 00 A0 E1 0A 00 00 EB 00 50 A0 E1 04 00 A0 E1 99 10 A0 E3 6D" };
				List<string> replaceList = new List<string> { "E3 00 2F 6F EB 01 00 50 E3 0C 00 00 1A DC 08 00 E3 00 10 A0 E3 5C 2F 6F EB 00 50 A0 E1 00 00 55 E3 01 00 00 1A 00 00 A0 E3 34 F5 D7 EB 05 00 A0 E1 04 10 A0 E1 00 20 A0 E3 30 48 BD E8 05 54 DA EA 04 00 A0 E1 0A 00 00 EB 00 50 A0 E1 04 00 A0 E1 99 10 A0 E3 00" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Fast Reload Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Fast Reload Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00010890 File Offset: 0x0000EA90
		private async void guna2ToggleSwitch2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch2.Checked)
			{
				List<string> searchList = new List<string> { "DB 0F 49 40 10 2A 00 EE 00 10 80 E5 10 3A 01 EE 14 10 80 E5 00 2A 30 EE 00 10 00 E3 41 3A 30 EE 80 1F 4B E3 01 0A 30 EE", "90 C1 00 00 70 41 01 00 00 00 00 00 C0 3F 00 00 00 3F 00 00 80 3F" };
				List<string> replaceList = new List<string> { "DB 0F 99 40 10 2A 00 EE 00 10 80 E5 10 3A", "90 C1 00 00 70 41 01 00 00 00 00 00 C0 00 00 00 00 3F 00 00 80 3F" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Camera Premium Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Camera Premium Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000108C8 File Offset: 0x0000EAC8
		private async void guna2ToggleSwitch4_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch4.Checked)
			{
				List<string> searchList = new List<string> { "01 50 00 43 05 00 A0 E1 04 8B BD EC 30 88 BD E8" };
				List<string> replaceList = new List<string> { "00 00" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Fast Switch Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Fast Switch Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00010900 File Offset: 0x0000EB00
		private async void guna2ToggleSwitch3_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch3.Checked)
			{
				List<string> searchList = new List<string> { "10 0a 18 ee 04 8b bd ec f0 88 bd e8" };
				List<string> replaceList = new List<string> { "79 0e 43 e3 04 8b bd ec f0 88 bd e8" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Remove Camera Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Remove Camera Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00010938 File Offset: 0x0000EB38
		private async void guna2ToggleSwitch5_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch5.Checked)
			{
				List<string> searchList = new List<string> { "90 C1 00 00 70 41 01 00 00 00 00 00 C0 3F 00 00 00 3F 00 00 80 3F" };
				List<string> replaceList = new List<string> { "90 C1 00 00 70 41 01 00 00 00 00 00 C0 BE 00 00 00 3F 00 00 80 3F" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Glitch Fire Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Glitch Fire Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002B93 File Offset: 0x00000D93
		private void Form4_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00010970 File Offset: 0x0000EB70
		private async void guna2ToggleSwitch6_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch6.Checked)
			{
				List<string> searchList = new List<string> { "F0 8F BD E8 A4 70 7D 3F 3A CD 13 3F 0A D7 23 3C BD 37 86 35 00 00 51 E3" };
				List<string> replaceList = new List<string> { "F0 8F BD E8 A4 70 7D 3F 3A CD 13 3F 0A D7 23 3C BD 37 86 B5 00 00 51 E3" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Black Sky Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Black Sky Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel9_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2ToggleSwitch11_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel3_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel9_Paint_1(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000109A8 File Offset: 0x0000EBA8
		private async void guna2ToggleSwitch7_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch7.Checked)
			{
				List<string> searchList = new List<string> { "30 48 2D E9 08 B0 8D E2 00 40 A0 E1 6D 08 00 E3 00 10 A0 E3 71 56 6F EB 01 00 50 E3 C8 03 94 15 30 88 BD 18 6D 08 00 E3 00 10 A0 E3 3A 56 6F EB" };
				List<string> replaceList = new List<string> { "01 00 A0 E3 1E FF 2F E1" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Double Gun Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Double Gun Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000109E0 File Offset: 0x0000EBE0
		private async void guna2ToggleSwitch8_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch8.Checked)
			{
				List<string> searchList = new List<string> { "D0 00 D0 E5 1E FF 2F E1 D0 10 C0 E5 1E FF 2F E1 D1 00 D0 E5 1E FF 2F E1 D1 10 C0 E5 1E FF 2F E1 30 48 2D" };
				List<string> replaceList = new List<string> { "01 00 A0 E3 1E FF 2F E1 D0 10 C0 E5 1E FF 2F E1 D1 00 D0 E5 1E FF 2F E1 D1 10 C0 E5 1E FF 2F E1 30 48 2D" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Unlimited Mmo Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Unlimited Mmo Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00010A18 File Offset: 0x0000EC18
		private async void guna2ToggleSwitch9_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch7.Checked)
			{
				List<string> searchList = new List<string> { "" };
				List<string> replaceList = new List<string> { "" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Bypass Fake Dame Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Bypass Fake Dame Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00010A50 File Offset: 0x0000EC50
		private async void guna2ToggleSwitch10_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch7.Checked)
			{
				List<string> searchList = new List<string> { "" };
				List<string> replaceList = new List<string> { "" };
				bool foundAny = false;
				this.Memory.SetProcess(new string[] { "HD-Player" });
				int i2 = 22000000;
				for (int j = 0; j < searchList.Count; j++)
				{
					IEnumerable<long> enumerable = await this.Memory.AoBScan(searchList[j]);
					IEnumerable<long> enumerable2 = enumerable;
					if (enumerable2.Any<long>())
					{
						foreach (long address in enumerable2)
						{
							i2++;
							this.Memory.AobReplace(address, replaceList[j]);
						}
						foundAny = true;
					}
				}
				if (foundAny)
				{
					Console.Beep(1000, 150);
					new ToastMessage("Bypass Wall Hack Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Bypass Wall Hack Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x04000256 RID: 598
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x04000257 RID: 599
		private const int HTCAPTION = 2;

		// Token: 0x04000258 RID: 600
		private MagıcMemory31 Memory = new MagıcMemory31();
	}
}
