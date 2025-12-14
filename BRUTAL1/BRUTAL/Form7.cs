using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using CXMem;
using Guna.UI2.WinForms;

namespace BRUTAL
{
	// Token: 0x0200005A RID: 90
	public partial class Form7 : Form
	{
		// Token: 0x060001A6 RID: 422
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x060001A7 RID: 423
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x060001A8 RID: 424 RVA: 0x000185DC File Offset: 0x000167DC
		public Form7()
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

		// Token: 0x060001A9 RID: 425 RVA: 0x000186D4 File Offset: 0x000168D4
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form7.ReleaseCapture();
				Form7.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000186FC File Offset: 0x000168FC
		private async void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch1.Checked)
			{
				List<string> searchList = new List<string>
				{
					"B0 B5 02 AF 0D 49 00 22 0D 48 0E 4C 79 44 78 44 7C 44 C1 E9 00 22 8A 60 22 46 FF F7 EA EA 0A 4D 7D 44 28 46 D6 F2 80 FC 08 48 29 46 22 46 78 44 00 68 BD E8 B0 40 06 F3 1F B8", "00 48 2D E9 0D B0 A0 E1 08 D0 4D E2 44 00 9F E5 00 00 8F E0 E8 A7 04 EB 2C 10 9F E5 01 10 8F E0 28 20 9F E5 02 20 8F E0 24 30 9F E5 03 30 8F E0 04 00 8D E5 01 00 A0 E1 02 10 A0 E1 03 20 A0 E1 DA FA FF EB 0B D0 A0 E1 00 88 BD E8", "F0 B5 03 AF 2D E9 00 0F 8D B0 44 F2 A7 43 4B F2 15 48 4A F6 0A 16 48 F2 A8 05 4B F6 D1 04 4A F2 25 6C 45 F6 0E 79 4D F2 92 3E 49 F2 0D 7A", "F0 B5 03 AF 2D E9 00 0F 89 B0 4E F2 EA 58 4A F6 61 55 45 F6 68 3A 4C F6 7E 79 48 F6 A5 14 45 F2 09 76 41 F2 72 7B C9 F2 05 08 CC F6 C4 56 C4 F2 20 05 C5 F6 27 0A C8 F2", "04 8B F0 BD F0 B5 03 AF 4D F8 04 8D 04 46 14 48 0E 46 15 46 78 44 20 60 80 46 08 68 11 68 00 68 09 68 01 44 20 46 FF F7 53 FF 31 68 51 F8 08 2B 20 46 FF F7 C5 FF 29 68 51 F8 08 2B 20 46 FF F7 BF FF 5D F8 04 8B F0 BD 05 46 20 68 40 45 18 BF 00 28 01 D0 5D F0 D8 F8 28 46 66 F0 95 FE", "F0 B5 03 AF 2D E9 00 0F 8D B0 82 46 00 6D 00 28 73 D1 86 F2 FD FF 81 46 00 68 81 68 48 46 88 47 D9 F8 00 00 DA F8 50 40 C1 68 48 46 88 47 00 2C 63 D1 00 20 CD E9 0B 00 CD E9 09 00 CD E9 07 00 4A F6 0B 20 B6 F2 E0 FB 06 46 01 90 4A F6 32 20 B8 F2 86 FD 02 90 4A F6 16 20 B7 F2 D1 F8 03 90 4A F6 41 20", "F0 B5 03 AF 2D E9 00 0F AD F5 15 7D 4A F6 52 40 B2 F2 84 FB D5 49 79 44 CD E9 19 01 4A F6 5B 40 B2 F2 90 FF D2 4C 7C 44 CD E9 1B 04 4A F6 64 40 B3 F2 9C FB CF 4D 7D 44 CD E9 1D 05 4A F6 75 40", "B0 B5 02 AF 00 22 04 46 00 F0 24 F8 08 B3 05 46 20 68 90 B1 20 46 29 46 00 F0 36 F8 88 B1 00 20 C5 E9 00 00 A8 60 05 F1 0C 00 E8 F7 72 FE 28 46 1C 21 BD E8 B0 40 6F F2 CB BD 01 20 25 60 A8 61 06 E0 20 46", "F0 B5 03 AF 4D F8 04 8D AD F5 D5 6D 04 46 53 4E 48 F2 E7 70 41 F6 B1 53 C1 F2 2C 50 01 1D 7E 44 81 EA 00 02 C7 F6 C2 43 DD 1C 00 2C 08 BF 85 EA 03 02 56 F8 22 20 47 E9 06 01 97 46 47 F2 79 00 08 23 21 78 C2 F2 96 00 C4 F2 00 03 C2 1C 00 29", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 6C 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 04 00 8D E5 00 10 8D E5 04 00 9D E5 48 00 00 EB 00 00 90 E5 08 00 8D E5 00 00 9D E5 44 00 00 EB 00 00 90 E5 04 10 9D E5 00 00 81 E5 08 00 8D E2 3F 00 00 EB 00 00 90 E5 00 10 9D E5 00 00 81 E5 20 00 9F E5 00 00 9F E7 00 00 90 E5 04 10 1B E5 01 00 50 E1 01 00 00 1A 0B D0 A0 E1 00 88 BD E8 6B 10 F9 EB",
					"00 00 A0 E1 0D C0 A0 E1 F0 00 2D E9 00 70 A0 E1 01 00 A0 E1 01 00 A0 E1 02 10 A0 E1 03 20 A0 E1 03 20 A0 E1 78 00 9C E8 00 F0 20 E3 00 00 00 EF F0 00 BD E8 01 0A 70 E3 1E FF 2F 91 00 00 60 E2", "5D F8 04 BB F0 BD 00 BF 84 1A 32 00 F0 B5 03 AF 2D E9 00 07 C2 B0 02 AD 8A 46 81 46 FF 21 28 46 90 46 D8 F7 E4 EB 20 4A 28 46 FF 21 4B 46 7A 44 CD F8 00 A0 8A F2 B8 FE 28 46 83 F2 1F FC 1B 4E 05 46 7E 44 30 68 58 B3 88 F2 20 F9 04 46 00 68 81 68 20 46 88 47 01 21 30 68 CD E9 02 51 02 A9 01 F0 C3 FC 20 68 C1 68 20 46 88 47 02 AC FF 21 20 46 D8 F7 BC EB 0E 4A 20 46 FF 21 4B 46 7A 44 CD E9 00 A8 8A F2 90 FE 6C F2 B2 FB 05 46 4A F6 09 40 B8 F2 7F F9 01 46 28 46 22 46 73 F2 46 F9 42 B0 BD E8 00 07 F0 BD 64 1A 32 00 32 0E 3C 00", "F0 B5 03 AF 2D E9 00 0F 89 B0 43 F2 34 7A 47 F2 3A 4B 4A F2 F4 75 42 F6 28 26 46 F2 DC 64 4E F2 23 28 43 F6 43 59 C7 F6 4B 5A C3 F6 E6 35 03 46 C0 F6 94 2B C5 F6 FF 46 C6 F6 80 44 C9 F6 AE 08 CC F2 F8 59 AA 45 00 91 CD F8 14 A0 01 90 04 DA CA 45 09 DA C2 45 19 D1", "F0 B5 03 AF 2D E9 00 0F 87 B0 4A F6 02 65 00 91 CB F2 3E 55 04 95 04 98 45 F6 86 76 4D F6 BF 34 47 F2 14 78 4D F6 E0 6B 40 F6 D5 59 45 F2 02 0A CB F6 0F 4B C6 F2 F6 16 CA F2 69 54 CB F2 E8 58 CC F6 52 39 CD F6 5F 2A", "00 F0 4B BC 00 F0 82 BC 00 F0 E0 BD 01 F0 E9 B8 F0 B5 03 AF 2D E9 00 0B 04 68 80 46 60 68 88 42 1D D2 01 F1 0F 00 0E 46 20 F0 03 00 D4 F8 00 90 5D F0 75 F9 05 46 C0 F8 00 90 08 30 00 21 00 F8 09 10 21 46 6E 60 51 F8 08 2B 62 F5 30 EB 09 48 C8 F8 00 50 78 44 84 42 18 BF 00 2C 02 D1 BD E8 00 0B F0 BD 20 46 BD E8 00 0B BD E8 F0 40 5D F0 6B B9"
				};
				List<string> replaceList = new List<string>();
				for (int j = 0; j < searchList.Count; j++)
				{
					replaceList.Add("00 00 A0 E3 1E FF 2F E1");
				}
				StringBuilder log = new StringBuilder();
				if (searchList.Count != replaceList.Count)
				{
					MessageBox.Show("searchList và replaceList phải cùng độ dài.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					new ToastMessage("Bypass Anticheat Failed").Show();
				}
				else
				{
					bool foundAny = false;
					this.Memory.SetProcess(new string[] { "HD-Player" });
					for (int i = 0; i < searchList.Count; i++)
					{
						try
						{
							IEnumerable<long> enumerable = null;
							try
							{
								IEnumerable<long> enumerable2 = await this.Memory.AoBScan(searchList[i]).ConfigureAwait(true);
								enumerable = enumerable2;
							}
							catch (Exception ex)
							{
								log.AppendLine(string.Format("⚠\ufe0f Pattern {0} : Scan Error - {1}", i + 1, ex.Message));
								goto IL_389;
							}
							if (enumerable != null && enumerable.Any<long>())
							{
								int num = 0;
								foreach (long address in enumerable)
								{
									try
									{
										if (this.Memory.AobReplace(address, replaceList[i]))
										{
											num++;
											log.AppendLine(string.Format("✅ Pattern {0} : Replaced Successful", i + 1));
										}
										else
										{
											log.AppendLine(string.Format("❌ Pattern {0} : Replace Failed", i + 1));
										}
									}
									catch (Exception ex2)
									{
										log.AppendLine(string.Format("⚠\ufe0f Pattern {0} : Replace Error - {1}", i + 1, ex2.Message));
									}
								}
								if (num > 0)
								{
									foundAny = true;
								}
							}
							else
							{
								log.AppendLine(string.Format("❌ Pattern {0} : Not found", i + 1));
							}
						}
						catch (Exception ex3)
						{
							log.AppendLine(string.Format("⚠\ufe0f Pattern {0} : Error - {1}", i + 1, ex3.Message));
						}
						IL_389:;
					}
					if (foundAny)
					{
						try
						{
							Console.Beep(1000, 150);
						}
						catch
						{
						}
						new ToastMessage("Bypass Anticheat Done").Show();
					}
					else
					{
						new ToastMessage("Bypass Anticheat Failed").Show();
					}
					MessageBox.Show(log.ToString(), "Replace Report", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					Console.WriteLine(log.ToString());
				}
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00018734 File Offset: 0x00016934
		private async void guna2ToggleSwitch2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch2.Checked)
			{
				List<string> searchList = new List<string> { "01 00 A0 E3 1C 00 85 E5 00 70 94 E5 C0 50 96 E5 00 00 57 E3", "00 00 57 E3 5D 00 00 0A DC 11 9F E5 54 01 87 E5 00 70 94 E5", "01 00 00 1A 00 00 A0 E3 BC 36 CD EB 38 51 87 E5 00 70 94 E5" };
				List<string> replaceList = new List<string> { "01 00 A0 E1 1C 00 85 E5 00 70 94 E5 C0 50 96 E5 00 00 57 E3", "00 00 57 E3 5D 00 00 0A DC 11 9F E5 25 01 87 E5 00 70 94 E5", "01 00 00 1A 00 00 A0 E3 BC 36 CD EB 38 51 87 05 00 70 94 E5" };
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
					new ToastMessage("Bypass Emulator Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Bypass Emulator Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel9_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001876C File Offset: 0x0001696C
		private async void guna2ToggleSwitch3_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch3.Checked)
			{
				List<string> searchList = new List<string>
				{
					"00 48 2D E9 0D B0 A0 E1 C0 D0 4D E2 40 15 9F E5", "00 48 2D E9 0D B0 A0 E1 60 D0 4D E2 E8 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 24 00 8D E5 20 10 8D E5 24 00 9D E5 50 00 C0 F2 28 10 4B E2 01 20 A0 E1 CD 0A 42 F4 CF 0A 42 F4 00 20 A0 E3 2A 20 4B E5 3D 28 06 E3 BC 22 4B E1 2C 20 4B E2", "00 48 2D E9 0D B0 A0 E1 28 D0 4D E2 84 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 14 00 8D E5 10 10 8D E5 14 00 9D E5 10 10 9D E5 10 20 4B E2 04 00 8D E5 02 00 A0 E1 00 20 8D E5", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 08 10 8D E5 04 00 1B E5 08 10 9D E5 00 10 80 E5 00 10 90 E5 04 00 8D E5 01 00 A0 E1 CF FF FF EB 04 10 9D E5 00 00 8D E5 01 00 A0 E1 0B D0 A0 E1 00 88 BD E8", "00 48 2D E9 0D B0 A0 E1 60 D0 4D E2 E8 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 24 00 8D E5 20 10 8D E5 24 00 9D E5 50 00 C0 F2 28 10 4B E2 01 20 A0 E1 CD 0A 42 F4 CF 0A 42 F4 00 20 A0 E3 2A 20 4B E5 3D 28 06 E3 BC 22 4B E1 2C 20 4B E2", "00 48 2D E9 0D B0 A0 E1 28 D0 4D E2 84 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 14 00 8D E5 10 10 8D E5 14 00 9D E5 10 10 9D E5 10 20 4B E2 04 00 8D E5 02 00 A0 E1 00 20 8D E5", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 08 10 8D E5 04 00 1B E5 08 10 9D E5 00 10 80 E5 00 10 90 E5 04 00 8D E5 01 00 A0 E1 CF FF FF EB 04 10 9D E5 00 00 8D E5 01 00 A0 E1 0B D0 A0 E1 00 88 BD E8", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 04 00 1B E5 00 10 90 E5 08 00 8D E5 01 00 A0 E1 BC FF FF EB FF FF FF EA 08 00 9D E5 0B D0 A0 E1 00 88 BD E8", "00 48 2D E9 0D B0 A0 E1 60 D0 4D E2 E8 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 24 00 8D E5 20 10 8D E5 24 00 9D E5 50 00 C0 F2 28 10 4B E2 01 20 A0 E1 CD 0A 42 F4 CF 0A 42 F4 00 20 A0 E3 2A 20 4B E5 3D 28 06 E3 BC 22 4B E1 2C 20 4B E2", "00 48 2D E9 0D B0 A0 E1 28 D0 4D E2 84 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 14 00 8D E5 10 10 8D E5 14 00 9D E5 10 10 9D E5 10 20 4B E2 04 00 8D E5 02 00 A0 E1 00 20 8D E5",
					"00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 08 10 8D E5 04 00 1B E5 08 10 9D E5 00 10 80 E5 00 10 90 E5 04 00 8D E5 01 00 A0 E1 CF FF FF EB 04 10 9D E5 00 00 8D E5 01 00 A0 E1 0B D0 A0 E1 00 88 BD E8", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 04 00 1B E5 00 10 90 E5 08 00 8D E5 01 00 A0 E1 BC FF FF EB FF FF FF EA 08 00 9D E5 0B D0 A0 E1 00 88 BD E8", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 08 10 8D E5 04 00 1B E5 08 10 9D E5 00 10 80 E5 00 10 90 E5 04 00 8D E5 01 00 A0 E1 CF FF FF EB 04 10 9D", "00 48 2D E9 0D B0 A0 E1 10 D0 4D E2 04 00 0B E5 04 00 1B E5 00 10 90 E5 08 00 8D E5 01 00 A0 E1 BC FF FF EB FF FF FF EA 08 00 9D E5 0B D0 A0 E1 00 88 BD E8 04 10 8D E5 85", "00 48 2D E9 0D B0 A0 E1 C0 D0 4D E2 40 15 9F E5 01 10 9F E7 00 10 91 E5 04 10 0B E5 58 00 8D E5 58 00", "00 48 2D E9 0D B0 A0 E1 28 D0 4D E2 84 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 14 00 8D", "00 48 2D E9 0D B0 A0 E1 60 D0 4D E2 E8 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 24 00 8D E5 20 10 8D E5 24 00", "00 48 2D E9 0D B0 A0 E1 28 D0 4D E2 84 20 9F E5 02 20 9F E7 00 20 92 E5 04 20 0B E5 14 00 8D E5 10 10 8D E5 14 00 9D E5 10 10 9D E5 10 20 4B E2 04 00 8D E5 02 00"
				};
				List<string> replaceList = new List<string>();
				for (int j = 0; j < searchList.Count; j++)
				{
					replaceList.Add("00 00 A0 E3 1E FF 2F E1");
				}
				StringBuilder log = new StringBuilder();
				if (searchList.Count != replaceList.Count)
				{
					MessageBox.Show("searchList và replaceList phải cùng độ dài.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					new ToastMessage("Bypass Anticheat Failed").Show();
				}
				else
				{
					bool foundAny = false;
					this.Memory.SetProcess(new string[] { "HD-Player" });
					for (int i = 0; i < searchList.Count; i++)
					{
						try
						{
							IEnumerable<long> enumerable = null;
							try
							{
								IEnumerable<long> enumerable2 = await this.Memory.AoBScan(searchList[i]).ConfigureAwait(true);
								enumerable = enumerable2;
							}
							catch (Exception ex)
							{
								log.AppendLine(string.Format("⚠\ufe0f Pattern {0} : Scan Error - {1}", i + 1, ex.Message));
								goto IL_3AA;
							}
							if (enumerable != null && enumerable.Any<long>())
							{
								int num = 0;
								foreach (long address in enumerable)
								{
									try
									{
										if (this.Memory.AobReplace(address, replaceList[i]))
										{
											num++;
											log.AppendLine(string.Format("✅ Pattern {0} : Replaced Successful", i + 1));
										}
										else
										{
											log.AppendLine(string.Format("❌ Pattern {0} : Replace Failed", i + 1));
										}
									}
									catch (Exception ex2)
									{
										log.AppendLine(string.Format("⚠\ufe0f Pattern {0} : Replace Error - {1}", i + 1, ex2.Message));
									}
								}
								if (num > 0)
								{
									foundAny = true;
								}
							}
							else
							{
								log.AppendLine(string.Format("❌ Pattern {0} : Not found", i + 1));
							}
						}
						catch (Exception ex3)
						{
							log.AppendLine(string.Format("⚠\ufe0f Pattern {0} : Error - {1}", i + 1, ex3.Message));
						}
						IL_3AA:;
					}
					if (foundAny)
					{
						try
						{
							Console.Beep(1000, 150);
						}
						catch
						{
						}
						new ToastMessage("Bypass Anticheat Done").Show();
					}
					else
					{
						new ToastMessage("Bypass Anticheat Failed").Show();
					}
					MessageBox.Show(log.ToString(), "Replace Report", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					Console.WriteLine(log.ToString());
				}
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00002B93 File Offset: 0x00000D93
		private void Form7_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel4_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000187A4 File Offset: 0x000169A4
		private async void guna2ToggleSwitch4_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch4.Checked)
			{
				List<string> searchList = new List<string> { "01 00 A0 E3 1C 00 85 E5 00 70 94 E5 C0 50 96 E5 00 00 57 E3" };
				List<string> replaceList = new List<string> { "01 00 A0 E1 1C 00 85 E5 00 70 94 E5 C0 50 96 E5 00 00 57 E3" };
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

		// Token: 0x0400033F RID: 831
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x04000340 RID: 832
		private const int HTCAPTION = 2;

		// Token: 0x04000341 RID: 833
		private CX Memory = new CX();
	}
}
