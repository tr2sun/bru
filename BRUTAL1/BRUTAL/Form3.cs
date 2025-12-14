using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MagıcMemory;

namespace BRUTAL
{
	// Token: 0x02000042 RID: 66
	public partial class Form3 : Form
	{
		// Token: 0x06000115 RID: 277
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x06000116 RID: 278
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x06000117 RID: 279 RVA: 0x0000B76C File Offset: 0x0000996C
		public Form3()
		{
			this.InitializeComponent();
			this.keyboardHook.OnKeyPressed += this.KeyboardHook_OnKeyPressed;
			Timer timer = new Timer();
			timer.Interval = 50;
			timer.Tick += delegate(object s, EventArgs e)
			{
				this.keyboardHook.CheckKeys();
			};
			timer.Start();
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

		// Token: 0x06000118 RID: 280 RVA: 0x0000B9B4 File Offset: 0x00009BB4
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form3.ReleaseCapture();
				Form3.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel4_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000B9DC File Offset: 0x00009BDC
		private async void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch1.Checked)
			{
				this.Memory.SetProcess(new string[] { "HD-Player" });
				this.wallSearch = "E5 38 00 9D E5 AF AA 4E F4 10 6A 07 EE 90 5A 01 EE 30 E0 9D E5 90 0A 02 EE 34 40 9D E5 0C 10 8A E5 10 20 8A E5 90 EA 05 EE 14 70 8A E5 90 4A 06 EE 18 60 8A E5 1C 50 8A E5 20 00 8A E5 24 E0 8A E5 28 40 8A E5 38 00 9D E5 3C 10 9D E5 2C 00 8A E5 10 0A 0A EE 30 10 8A E5 17 00 00 EA 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 AE 47 81 3F AE 47 81 3F AE 47 81 3F AE 47 81 3F 00 1A B7 EE DC 3A 9F ED 30 00 4F E2 43 2A B0 EE EF 0A 60 F4 43 6A F0 EE 1C 00 8A E2 43 5A F0 EE 8F 0A 48 F4 43 2A F0 EE 43 7A B0 EE 8F 0A 40 F4 41 AA B0 EE FE 05 A0 E3 41 1A F0 EE 2C 00 8A E5 10 10 9C E5 0A 00 A0 E1 30 10 A0 E5 14 70 9C E5 04 70 80 E5 18 20 9C E5 08 20 80 E5 00 60 99 E5 04 00 56 E3 06 02 00 8A 10 3A 00 EE 06";
				this.wallReplace = "E5 38 00 9D E5 AF AA 4E F4 10 6A 07 EE 90 5A 01 EE 30 E0 9D E5 90 0A 02 EE 34 40 9D E5 0C 10 8A E5 10 20 8A E5 90 EA 05 EE 14 70 8A E5 90 4A 06 EE 18 60 8A E5 1C 50 8A E5 20 00 8A E5 24 E0 8A E5 28 40 8A E5 38 00 9D E5 3C 10 9D E5 2C 00 8A E5 10 0A 0A EE 30 10 8A E5 17 00 00 EA 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 AE 47 81 3F AE 47 81 3F AE 47 81 3F AE 47 81 3F 00 1A B7 EE DC 3A 9F ED 30 00 4F E2 43 2A B0 EE EF 0A 60 F4 43 6A F0 EE 1C 00 8A E2 43 5A F0 EE 8F 0A 48 F4 43 2A F0 EE 43 7A B0 EE 8F 0A 40 F4 41 AA B0 EE FE 05 A0 E3 41 1A F0 EE 2C 00 8A E5 10 10 9C E5 0A 00 A0 E1 30 10 A0 E5 14 70 9C E5 04 70 80 E5 18 20 9C E5 08 20 80 E5 00 60 99 E5 04 00 56 E3 06 02 00 8A 10 3A 00 EE 06";
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.wallSearch);
				IEnumerable<long> source = enumerable;
				this.wallAddresses = source.ToList<long>();
				if (this.wallAddresses.Any<long>())
				{
					new ToastMessage("Wall Hack Done").Show();
					Console.Beep(900, 150);
					await Task.Delay(500);
				}
				else
				{
					new ToastMessage("Wall Hack Failed").Show();
					Console.Beep(240, 300);
				}
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000BA14 File Offset: 0x00009C14
		private async void guna2ToggleSwitch3_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch3.Checked)
			{
				this.fireSearch = "02 2B 07 3D 02 2B 07 3D 02 2B 07 3D";
				this.fireReplace = "08 39 60 3B 08 39 60 3B 08 39 60 3B";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.fireSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Speed Fire Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.fireAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Speed Fire Done").Show();
					Console.Beep(1000, 150);
					await Task.Delay(500);
				}
			}
			else
			{
				if (this.fireAddresses.Count > 0)
				{
					foreach (long address in this.fireAddresses)
					{
						this.Memory.AobReplace(address, this.fireSearch);
					}
				}
				this.isFireOn = false;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000BA4C File Offset: 0x00009C4C
		private async void guna2ToggleSwitch4_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch4.Checked)
			{
				this.downSearch = "00 00 80 40 33 33 93 40 3D 0A F7 3F";
				this.downReplace = "00 00 80 40 00 00 80 40 CB D2 4D 3E";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.downSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Speed Down Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.downAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Speed Down Done").Show();
					Console.Beep(1000, 150);
					await Task.Delay(500);
				}
			}
			else
			{
				if (this.downAddresses.Count > 0)
				{
					foreach (long address in this.downAddresses)
					{
						this.Memory.AobReplace(address, this.downSearch);
					}
				}
				this.isDownOn = false;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000BA83 File Offset: 0x00009C83
		private void guna2Button1_Click(object sender, EventArgs e)
		{
			this.HOT.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetWallHotkey;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000BAB0 File Offset: 0x00009CB0
		private void SetWallHotkey(object sender, KeyEventArgs e)
		{
			this.wallHotkey = e.KeyCode;
			this.HOT.Text = string.Format("{0}", this.wallHotkey);
			base.KeyDown -= this.SetWallHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000BB04 File Offset: 0x00009D04
		private void KeyboardHook_OnKeyPressed(Keys key)
		{
			if (key == this.wallHotkey && this.wallAddresses.Count > 0)
			{
				this.isWallOn = !this.isWallOn;
				foreach (long address in this.wallAddresses)
				{
					this.Memory.AobReplace(address, this.isWallOn ? this.wallReplace : this.wallSearch);
				}
				string line2Text = (this.isWallOn ? "Wall Hack ON" : "Wall Hack OFF");
				new ToastMessage(line2Text).Show();
				Console.Beep(this.isWallOn ? 1200 : 800, 120);
			}
			if (key == this.speedHotkey && this.speedAddresses.Count > 0)
			{
				this.isSpeedOn = !this.isSpeedOn;
				foreach (long address2 in this.speedAddresses)
				{
					this.Memory.AobReplace(address2, this.isSpeedOn ? this.speedReplace : this.speedSearch);
				}
				string line2Text2 = (this.isSpeedOn ? "Speed Hack ON" : "Speed Hack OFF");
				new ToastMessage(line2Text2).Show();
				Console.Beep(this.isSpeedOn ? 1200 : 800, 120);
			}
			if (key == this.fireHotkey && this.fireAddresses.Count > 0)
			{
				this.isFireOn = !this.isFireOn;
				foreach (long address3 in this.fireAddresses)
				{
					this.Memory.AobReplace(address3, this.isFireOn ? this.fireReplace : this.fireSearch);
				}
				string line2Text3 = (this.isFireOn ? "Speed Fire ON" : "Speed Fire OFF");
				new ToastMessage(line2Text3).Show();
				Console.Beep(this.isFireOn ? 1300 : 800, 120);
			}
			if (key == this.downHotkey && this.downAddresses.Count > 0)
			{
				this.isDownOn = !this.isDownOn;
				foreach (long address4 in this.downAddresses)
				{
					this.Memory.AobReplace(address4, this.isDownOn ? this.downReplace : this.downSearch);
				}
				string line2Text4 = (this.isDownOn ? "Speed Down ON" : "Speed Down OFF");
				new ToastMessage(line2Text4).Show();
				Console.Beep(this.isDownOn ? 1000 : 700, 120);
			}
			if (key == this.rightHotkey && this.rightAddresses.Count > 0)
			{
				this.isRightOn = !this.isRightOn;
				foreach (long address5 in this.rightAddresses)
				{
					this.Memory.AobReplace(address5, this.isRightOn ? this.rightReplace : this.rightSearch);
				}
				string line2Text5 = (this.isRightOn ? "Camera Right ON" : "Camera Right OFF");
				new ToastMessage(line2Text5).Show();
				Console.Beep(this.isRightOn ? 1000 : 700, 120);
			}
			if (key == this.leftHotkey && this.leftAddresses.Count > 0)
			{
				this.isLeftOn = !this.isLeftOn;
				foreach (long address6 in this.leftAddresses)
				{
					this.Memory.AobReplace(address6, this.isLeftOn ? this.leftReplace : this.leftSearch);
				}
				string line2Text6 = (this.isLeftOn ? "Camera Left ON" : "Camera Left OFF");
				new ToastMessage(line2Text6).Show();
				Console.Beep(this.isLeftOn ? 1000 : 700, 120);
			}
			if (key == this.dowHotkey && this.dowAddresses.Count > 0)
			{
				this.isDowOn = !this.isDowOn;
				foreach (long address7 in this.dowAddresses)
				{
					this.Memory.AobReplace(address7, this.isDowOn ? this.dowReplace : this.dowSearch);
				}
				string line2Text7 = (this.isDowOn ? "Camera Down ON" : "Camera Down OFF");
				new ToastMessage(line2Text7).Show();
				Console.Beep(this.isDowOn ? 1000 : 700, 120);
			}
			if (key == this.ghostHotkey && this.ghostAddresses.Count > 0)
			{
				this.isGhostOn = !this.isGhostOn;
				foreach (long address8 in this.ghostAddresses)
				{
					this.Memory.AobReplace(address8, this.isGhostOn ? this.ghostReplace : this.ghostSearch);
				}
				string line2Text8 = (this.isGhostOn ? "Ghost Hack ON" : "Ghost Hack OFF");
				new ToastMessage(line2Text8).Show();
				Console.Beep(this.isGhostOn ? 1000 : 700, 120);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002B93 File Offset: 0x00000D93
		private void Form3_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000C160 File Offset: 0x0000A360
		private void guna2Button2_Click(object sender, EventArgs e)
		{
			this.HOTT.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetSpeedHotkey;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000C18C File Offset: 0x0000A38C
		private void SetSpeedHotkey(object sender, KeyEventArgs e)
		{
			this.speedHotkey = e.KeyCode;
			this.HOTT.Text = string.Format("{0}", this.speedHotkey);
			base.KeyDown -= this.SetSpeedHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000C1DE File Offset: 0x0000A3DE
		private void guna2Button3_Click(object sender, EventArgs e)
		{
			this.HOTTT.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetFireHotkey;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000C20C File Offset: 0x0000A40C
		private void SetFireHotkey(object sender, KeyEventArgs e)
		{
			this.fireHotkey = e.KeyCode;
			this.HOTTT.Text = string.Format("{0}", this.fireHotkey);
			base.KeyDown -= this.SetFireHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000C25E File Offset: 0x0000A45E
		private void guna2Button4_Click(object sender, EventArgs e)
		{
			this.HOTTTT.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetDownHotkey;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000C28C File Offset: 0x0000A48C
		private void SetDownHotkey(object sender, KeyEventArgs e)
		{
			this.downHotkey = e.KeyCode;
			this.HOTTTT.Text = string.Format("{0}", this.downHotkey);
			base.KeyDown -= this.SetDownHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
		private async void guna2ToggleSwitch2_CheckedChanged_1(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch2.Checked)
			{
				this.speedSearch = "02 2B 07 3D 02 2B 07 3D 02 2B 07 3D 00 00 00 00 9B 6C";
				this.speedReplace = "E3 A5 9B 3C E3 A5 9B 3C 02 2B 07 3D 00 00 00 00 9B 6C";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.speedSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Speed Hack Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.speedAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Speed Hack Done").Show();
					Console.Beep(1000, 120);
				}
			}
			else
			{
				if (this.speedAddresses.Count > 0)
				{
					foreach (long address in this.speedAddresses)
					{
						this.Memory.AobReplace(address, this.speedSearch);
					}
				}
				this.isSpeedOn = false;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000C317 File Offset: 0x0000A517
		private void ME_Click(object sender, EventArgs e)
		{
			this.ME.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetRightHotkey;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000C344 File Offset: 0x0000A544
		private void SetRightHotkey(object sender, KeyEventArgs e)
		{
			this.rightHotkey = e.KeyCode;
			this.ME.Text = string.Format("{0}", this.rightHotkey);
			base.KeyDown -= this.SetRightHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000C398 File Offset: 0x0000A598
		private async void guna2ToggleSwitch5_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch5.Checked)
			{
				this.rightSearch = "00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 80 7f 00 00 80 7f 00 00 80 7f 00 00 80 ff";
				this.rightReplace = "00 00 00 00 22 9e 93 40 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 80 7f 00 00 80 7f 00 00 80 7f 00 00 80 ff";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.rightSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Camera Right Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.rightAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Camera Right Done").Show();
					Console.Beep(1000, 150);
					await Task.Delay(500);
				}
			}
			else
			{
				if (this.rightAddresses.Count > 0)
				{
					foreach (long address in this.rightAddresses)
					{
						this.Memory.AobReplace(address, this.rightSearch);
					}
				}
				this.isRightOn = false;
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000C3CF File Offset: 0x0000A5CF
		private void guna2Button1_Click_1(object sender, EventArgs e)
		{
			this.MEE.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetLeftHotkey;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000C3FC File Offset: 0x0000A5FC
		private void SetLeftHotkey(object sender, KeyEventArgs e)
		{
			this.leftHotkey = e.KeyCode;
			this.MEE.Text = string.Format("{0}", this.leftHotkey);
			base.KeyDown -= this.SetLeftHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000C450 File Offset: 0x0000A650
		private async void guna2ToggleSwitch6_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch6.Checked)
			{
				this.leftSearch = "00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF";
				this.leftReplace = "00 00 00 00 22 9E 93 40 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.leftSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Camera Left Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.leftAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Camera Left Done").Show();
					Console.Beep(1000, 150);
					await Task.Delay(500);
				}
			}
			else
			{
				if (this.leftAddresses.Count > 0)
				{
					foreach (long address in this.leftAddresses)
					{
						this.Memory.AobReplace(address, this.leftSearch);
					}
				}
				this.isLeftOn = false;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel3_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel7_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000C488 File Offset: 0x0000A688
		private async void guna2ToggleSwitch7_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch7.Checked)
			{
				this.dowSearch = "00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 80 7f 00 00 80 7f 00 00 80 7f 00 00 80 ff";
				this.dowReplace = "00 00 00 00 00 00 00 43 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 80 bf 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3f 00 00 00 00 00 00 00 00 00 00 80 bf 00 00 80 7f 00 00 80 7f 00 00 80 7f 00 00 80 ff";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.dowSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Camera Down Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.dowAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Camera Down Done").Show();
					Console.Beep(1000, 150);
					await Task.Delay(500);
				}
			}
			else
			{
				if (this.dowAddresses.Count > 0)
				{
					foreach (long address in this.dowAddresses)
					{
						this.Memory.AobReplace(address, this.dowSearch);
					}
				}
				this.isDowOn = false;
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000C4BF File Offset: 0x0000A6BF
		private void guna2Button1_Click_2(object sender, EventArgs e)
		{
			this.Dow.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetDowHotkey;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000C4EC File Offset: 0x0000A6EC
		private void SetDowHotkey(object sender, KeyEventArgs e)
		{
			this.dowHotkey = e.KeyCode;
			this.Dow.Text = string.Format("{0}", this.dowHotkey);
			base.KeyDown -= this.SetDowHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000C540 File Offset: 0x0000A740
		private async void guna2ToggleSwitch8_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch8.Checked)
			{
				this.ghostSearch = "00 00 7A 44 ?? ?? ?? ?? F0 4F 2D E9 1C B0 8D E2";
				this.ghostReplace = "00 00 74 00";
				this.Memory.SetProcess(new string[] { "HD-Player" });
				IEnumerable<long> enumerable = await this.Memory.AoBScan(this.ghostSearch);
				IEnumerable<long> enumerable2 = enumerable;
				if (enumerable2 == null || !enumerable2.Any<long>())
				{
					new ToastMessage("Ghost Hack Failed").Show();
					Console.Beep(240, 300);
				}
				else
				{
					this.ghostAddresses = enumerable2.Distinct<long>().ToList<long>();
					new ToastMessage("Ghost Hack Done").Show();
					Console.Beep(1000, 150);
					await Task.Delay(500);
				}
			}
			else
			{
				if (this.ghostAddresses.Count > 0)
				{
					foreach (long address in this.ghostAddresses)
					{
						this.Memory.AobReplace(address, this.ghostSearch);
					}
				}
				this.isGhostOn = false;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000C577 File Offset: 0x0000A777
		private void ghost_Click(object sender, EventArgs e)
		{
			this.ghost.Text = "...";
			base.KeyPreview = true;
			base.KeyDown += this.SetGhostHotkey;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		private void SetGhostHotkey(object sender, KeyEventArgs e)
		{
			this.ghostHotkey = e.KeyCode;
			this.ghost.Text = string.Format("{0}", this.ghostHotkey);
			base.KeyDown -= this.SetGhostHotkey;
			base.KeyPreview = true;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000043BB File Offset: 0x000025BB
		private void guna2ToggleSwitch2_CheckedChanged(object sender, EventArgs e)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040001D4 RID: 468
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x040001D5 RID: 469
		private const int HTCAPTION = 2;

		// Token: 0x040001D6 RID: 470
		private List<long> wallAddresses = new List<long>();

		// Token: 0x040001D7 RID: 471
		private string wallSearch = "";

		// Token: 0x040001D8 RID: 472
		private string wallReplace = "";

		// Token: 0x040001D9 RID: 473
		private bool isWallOn;

		// Token: 0x040001DA RID: 474
		private Keys wallHotkey;

		// Token: 0x040001DB RID: 475
		private GlobalKeyboardHook keyboardHook = new GlobalKeyboardHook();

		// Token: 0x040001DC RID: 476
		private List<long> speedAddresses = new List<long>();

		// Token: 0x040001DD RID: 477
		private string speedSearch = "";

		// Token: 0x040001DE RID: 478
		private string speedReplace = "";

		// Token: 0x040001DF RID: 479
		private bool isSpeedOn;

		// Token: 0x040001E0 RID: 480
		private Keys speedHotkey;

		// Token: 0x040001E1 RID: 481
		private List<long> fireAddresses = new List<long>();

		// Token: 0x040001E2 RID: 482
		private string fireSearch = "";

		// Token: 0x040001E3 RID: 483
		private string fireReplace = "";

		// Token: 0x040001E4 RID: 484
		private bool isFireOn;

		// Token: 0x040001E5 RID: 485
		private Keys fireHotkey;

		// Token: 0x040001E6 RID: 486
		private List<long> downAddresses = new List<long>();

		// Token: 0x040001E7 RID: 487
		private string downSearch = "";

		// Token: 0x040001E8 RID: 488
		private string downReplace = "";

		// Token: 0x040001E9 RID: 489
		private bool isDownOn;

		// Token: 0x040001EA RID: 490
		private Keys downHotkey;

		// Token: 0x040001EB RID: 491
		private List<long> rightAddresses = new List<long>();

		// Token: 0x040001EC RID: 492
		private string rightSearch = "";

		// Token: 0x040001ED RID: 493
		private string rightReplace = "";

		// Token: 0x040001EE RID: 494
		private bool isRightOn;

		// Token: 0x040001EF RID: 495
		private Keys rightHotkey;

		// Token: 0x040001F0 RID: 496
		private List<long> leftAddresses = new List<long>();

		// Token: 0x040001F1 RID: 497
		private string leftSearch = "";

		// Token: 0x040001F2 RID: 498
		private string leftReplace = "";

		// Token: 0x040001F3 RID: 499
		private bool isLeftOn;

		// Token: 0x040001F4 RID: 500
		private Keys leftHotkey;

		// Token: 0x040001F5 RID: 501
		private List<long> dowAddresses = new List<long>();

		// Token: 0x040001F6 RID: 502
		private string dowSearch = "";

		// Token: 0x040001F7 RID: 503
		private string dowReplace = "";

		// Token: 0x040001F8 RID: 504
		private bool isDowOn;

		// Token: 0x040001F9 RID: 505
		private Keys dowHotkey;

		// Token: 0x040001FA RID: 506
		private List<long> ghostAddresses = new List<long>();

		// Token: 0x040001FB RID: 507
		private string ghostSearch = "";

		// Token: 0x040001FC RID: 508
		private string ghostReplace = "";

		// Token: 0x040001FD RID: 509
		private bool isGhostOn;

		// Token: 0x040001FE RID: 510
		private Keys ghostHotkey;

		// Token: 0x040001FF RID: 511
		private MagıcMemory31 Memory = new MagıcMemory31();
	}
}
