using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MagıcMemory;
using NAZMUL;

namespace BRUTAL
{
	// Token: 0x02000039 RID: 57
	public partial class Form2 : Form
	{
		// Token: 0x060000F0 RID: 240
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x060000F1 RID: 241
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x060000F2 RID: 242 RVA: 0x00007B28 File Offset: 0x00005D28
		public Form2()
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

		// Token: 0x060000F3 RID: 243 RVA: 0x00007C6C File Offset: 0x00005E6C
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form2.ReleaseCapture();
				Form2.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007C94 File Offset: 0x00005E94
		private async void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch1.Checked)
			{
				List<string> searchList = new List<string> { "01 00 00 00 00 00 00 00 00 00 00 00 41 00 00 00 00 00 00 00 00 00 00 00 01" };
				List<string> replaceList = new List<string> { "01 00 00 00 00 00 00 00 00 00 00 00 41 00 00 00 00 00 00 00 00 00 00 00 00" };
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
					new ToastMessage("Sniper Aim Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Sniper Aim Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007CCC File Offset: 0x00005ECC
		private async void guna2ToggleSwitch2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch2.Checked)
			{
				List<string> searchList = new List<string> { "00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 8F C2 35 3F 9A 99 99 3F 00 00 80 3F" };
				List<string> replaceList = new List<string> { "1A 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 8F C2 35 3F 9A 99 99 3F 00 00 80 3F" };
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
					new ToastMessage("Sniper Switch Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Sniper Switch Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007D04 File Offset: 0x00005F04
		private async void guna2ToggleSwitch3_CheckedChanged(object sender, EventArgs e)
		{
			this.OrginalValues1.Clear();
			this.OrginalValues2.Clear();
			this.OrginalValues3.Clear();
			this.OrginalValues4.Clear();
			long readoffset = Convert.ToInt64(this.headoffset, 16);
			long writeoffset = Convert.ToInt64(this.chestoffset, 16);
			int id = Process.GetProcessesByName("HD-Player")[0].Id;
			Form2.NAZMUL.OpenProcess(id);
			IEnumerable<long> enumerable = await Form2.NAZMUL.AoBScan2(this.AimbotScan, true, true, "");
			IEnumerable<long> enumerable2 = enumerable;
			if (enumerable2.Count<long>() != 0)
			{
				foreach (long num in enumerable2)
				{
					long key = num + writeoffset;
					int value = BitConverter.ToInt32(Form2.NAZMUL.readMemory(key.ToString("X"), 4L, ""), 0);
					this.OrginalValues1[key] = value;
					long key2 = num + readoffset;
					int value2 = BitConverter.ToInt32(Form2.NAZMUL.readMemory(key2.ToString("X"), 4L, ""), 0);
					this.OrginalValues2[key2] = value2;
					long num2 = num + readoffset;
					long num3 = num + writeoffset;
					int num4 = BitConverter.ToInt32(Form2.NAZMUL.readMemory(num2.ToString("X"), 4L, ""), 0);
					int num5 = BitConverter.ToInt32(Form2.NAZMUL.readMemory(num3.ToString("X"), 4L, ""), 0);
					Form2.NAZMUL.WriteMemory(num3.ToString("X"), "int", num4.ToString(), "", null);
					Form2.NAZMUL.WriteMemory(num2.ToString("X"), "int", num5.ToString(), "", null);
					long key3 = num + writeoffset;
					int value3 = BitConverter.ToInt32(Form2.NAZMUL.readMemory(key2.ToString("X"), 4L, ""), 0);
					this.OrginalValues3[key3] = value3;
					long key4 = num + readoffset;
					int value4 = BitConverter.ToInt32(Form2.NAZMUL.readMemory(key4.ToString("X"), 4L, ""), 0);
					this.OrginalValues4[key4] = value4;
				}
				new ToastMessage("Aimbot Head Done").Show();
			}
			else
			{
				new ToastMessage("Aimbot Head Failed").Show();
				Console.Beep(2000, 400);
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007D3C File Offset: 0x00005F3C
		private async void guna2ToggleSwitch4_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch4.Checked)
			{
				List<string> searchList = new List<string> { "00 00 00 00 00 00 00 00 00 00 00 00 00 00 20 42 00 00 40 40 00 00 70 42 00 00 00 00 00 00 C0 3F 0A D7 A3 3B 0A D7 A3 3B 8F C2 75 3D AE 47 E1 3D 9A 99 19 3E CD CC 4C 3E A4 70 FD 3E AE 47 01 3F A4 70 FD 3E AE 47 01 3F AE 47 E1 3E 29 5C 0F 3F 14 AE C7 3E F6 28 1C 3F CD CC 4C BE CD CC 4C 3E 9A 99 99 BE 9A 99 99 3E 0A D7 23 3D 0A D7 23 BD C9 2F 96 3D C9 2F 96 BD 00 00 20 41 AB AA EA" };
				List<string> replaceList = new List<string> { "00 00 00 00 00 00 00 00 00 00 00 00 00 00 20 42 00 00 40 40 00 00 70 42 00 00 00 00 00 00 C0 3F 0A D7 A3 3B 0A D7 A3 3B 8F C2 75 3D AE 47 E1 3D 9A 99 19 3E CD CC 4C 3E A4 70 FD 3E AE 47 E9 FF A4 70 FD 3E AE 47 01 3F AE 47 E1 3E 29 5C 0F 3F 14 AE C7 3E F6 28 1C 3F CD CC 4C BE CD CC 4C 3E 9A 99 99 BE 9A 99 99 3E 0A D7 23 3D 0A D7 23 BD C9 2F 96 3D C9 2F 96 BD 00 00 20" };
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
					new ToastMessage("Aimbot Fov Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Aimbot Fov Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002B93 File Offset: 0x00000D93
		private void Sniper_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007D74 File Offset: 0x00005F74
		private async void guna2ToggleSwitch5_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch5.Checked)
			{
				List<string> searchList = new List<string> { "FF FF FF FF 08 00 00 00 00 00 60 40 CD CC 8C 3F 8F C2 F5 3C CD CC CC 3D 06 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 33 33 13 40 00 00 B0 3F 00 00 80 3F 01" };
				List<string> replaceList = new List<string> { "FF FF FF FF 08 00 00 00 00 00 60 40 CD CC 8C 3F 8F C2 F5 3C CD CC CC 3D 06 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00" };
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
					new ToastMessage("Sniper Scope Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Sniper Scope Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007DAC File Offset: 0x00005FAC
		private async void guna2ToggleSwitch6_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch6.Checked)
			{
				List<string> searchList = new List<string> { "AC C5 27 37 30 48 2D E9 01 40 A0 E1 20 10 9F E5 00 50 A0 E1 1C 00 94 E5" };
				List<string> replaceList = new List<string> { "AC E9 90 3F 30 48 2D E9 01 40 A0 E1 20 10 9F E5 00 50 A0 E1" };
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
					new ToastMessage("Magic Bullet Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Magic Bullet Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel10_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel11_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007DE4 File Offset: 0x00005FE4
		private async void guna2ToggleSwitch7_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch7.Checked)
			{
				List<string> searchList = new List<string> { "30 48 2D E9 08 B0 8D E2 04 8B 2D ED 00 40 A0 E1 F0 00 9F E5 00 00 8F E0 00 00 D0 E5 00 00 50 E3 06 00 00 1A E0 00" };
				List<string> replaceList = new List<string> { "00 00 A0 E3 1E FF 2F E1 04 8B 2D ED 00 40 A0 E1 F0 00 9F E5 00 00 8F E0 00 00 D0 E5 00 00 50 E3 06 00 00 1A E0 00" };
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
					new ToastMessage("Fast Gun All Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Fast Gun All Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007E1C File Offset: 0x0000601C
		private async void guna2ToggleSwitch8_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch7.Checked)
			{
				List<string> searchList = new List<string> { "00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF" };
				List<string> replaceList = new List<string> { "00 00 00 00 00 00 00 43 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF" };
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
					new ToastMessage("Fast Landing Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Fast Landing Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x0400015C RID: 348
		private static NAZMULEXE NAZMUL = new NAZMULEXE();

		// Token: 0x0400015D RID: 349
		private string AimbotScan = "FF FF ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 ?? ?? ?? ?? ?? ?? ?? ?? 00 00 A5 43";

		// Token: 0x0400015E RID: 350
		private string headoffset = "0x80";

		// Token: 0x0400015F RID: 351
		private string chestoffset = "0x7c";

		// Token: 0x04000160 RID: 352
		private Dictionary<long, int> OrginalValues1 = new Dictionary<long, int>();

		// Token: 0x04000161 RID: 353
		private Dictionary<long, int> OrginalValues2 = new Dictionary<long, int>();

		// Token: 0x04000162 RID: 354
		private Dictionary<long, int> OrginalValues3 = new Dictionary<long, int>();

		// Token: 0x04000163 RID: 355
		private Dictionary<long, int> OrginalValues4 = new Dictionary<long, int>();

		// Token: 0x04000164 RID: 356
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x04000165 RID: 357
		private const int HTCAPTION = 2;

		// Token: 0x04000166 RID: 358
		private MagıcMemory31 Memory = new MagıcMemory31();
	}
}
