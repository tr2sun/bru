using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MagıcMemory;

namespace BRUTAL
{
	// Token: 0x02000056 RID: 86
	public partial class Form5 : Form
	{
		// Token: 0x06000178 RID: 376
		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		// Token: 0x06000179 RID: 377
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		// Token: 0x0600017A RID: 378 RVA: 0x0001460C File Offset: 0x0001280C
		public Form5()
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

		// Token: 0x0600017B RID: 379 RVA: 0x00014704 File Offset: 0x00012904
		private void Form_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Form5.ReleaseCapture();
				Form5.SendMessage(base.Handle, 161, 2, 0);
			}
		}

		// Token: 0x0600017C RID: 380
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

		// Token: 0x0600017D RID: 381
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

		// Token: 0x0600017E RID: 382
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetModuleHandle(string lpModuleName);

		// Token: 0x0600017F RID: 383
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flAllocationType, uint flProtect);

		// Token: 0x06000180 RID: 384
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

		// Token: 0x06000181 RID: 385
		[DllImport("kernel32.dll")]
		private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttribute, IntPtr dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

		// Token: 0x06000182 RID: 386 RVA: 0x0001472C File Offset: 0x0001292C
		private static void ExtractEmbeddedResource(string resourceName, string outputPath)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(resourceName))
			{
				if (manifestResourceStream == null)
				{
					throw new ArgumentException("Resource '" + resourceName + "' not found.");
				}
				using (FileStream fileStream = new FileStream(outputPath, FileMode.Create))
				{
					byte[] array = new byte[manifestResourceStream.Length];
					manifestResourceStream.Read(array, 0, array.Length);
					fileStream.Write(array, 0, array.Length);
				}
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000147C0 File Offset: 0x000129C0
		private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
		{
			string text = "HD-Player";
			string resourceName = "BRUTAL.DinhNamVN.dll";
			string text2 = Path.Combine(Path.GetTempPath(), "DinhNamVN.dll");
			Form5.ExtractEmbeddedResource(resourceName, text2);
			Console.WriteLine("DLL extracted successfully to: " + text2);
			Process[] processesByName = Process.GetProcessesByName(text);
			if (processesByName.Length == 0)
			{
				Console.WriteLine("Waiting for " + text + ".exe...");
				return;
			}
			Process process = processesByName[0];
			IntPtr hProcess = Form5.OpenProcess(1082U, false, process.Id);
			IntPtr procAddress = Form5.GetProcAddress(Form5.GetModuleHandle("kernel32.dll"), "LoadLibraryA");
			IntPtr intPtr = Form5.VirtualAllocEx(hProcess, IntPtr.Zero, (IntPtr)text2.Length, 4096U, 4U);
			IntPtr intPtr2;
			Form5.WriteProcessMemory(hProcess, intPtr, Encoding.ASCII.GetBytes(text2), (uint)text2.Length, out intPtr2);
			Form5.CreateRemoteThread(hProcess, IntPtr.Zero, IntPtr.Zero, procAddress, intPtr, 0U, IntPtr.Zero);
			Console.Beep(240, 300);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000148B8 File Offset: 0x00012AB8
		private void guna2ToggleSwitch2_CheckedChanged(object sender, EventArgs e)
		{
			string text = "HD-Player";
			string resourceName = "BRUTAL.DinhNamVN.dll";
			string text2 = Path.Combine(Path.GetTempPath(), "DinhNamVN.dll");
			Form5.ExtractEmbeddedResource(resourceName, text2);
			Console.WriteLine("DLL extracted successfully to: " + text2);
			Process[] processesByName = Process.GetProcessesByName(text);
			if (processesByName.Length == 0)
			{
				Console.WriteLine("Waiting for " + text + ".exe...");
				return;
			}
			Process process = processesByName[0];
			IntPtr hProcess = Form5.OpenProcess(1082U, false, process.Id);
			IntPtr procAddress = Form5.GetProcAddress(Form5.GetModuleHandle("kernel32.dll"), "LoadLibraryA");
			IntPtr intPtr = Form5.VirtualAllocEx(hProcess, IntPtr.Zero, (IntPtr)text2.Length, 4096U, 4U);
			IntPtr intPtr2;
			Form5.WriteProcessMemory(hProcess, intPtr, Encoding.ASCII.GetBytes(text2), (uint)text2.Length, out intPtr2);
			Form5.CreateRemoteThread(hProcess, IntPtr.Zero, IntPtr.Zero, procAddress, intPtr, 0U, IntPtr.Zero);
			Console.Beep(240, 300);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002B93 File Offset: 0x00000D93
		private void Form5_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000149B0 File Offset: 0x00012BB0
		private async void guna2ToggleSwitch3_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch3.Checked)
			{
				List<string> searchList = new List<string> { "02 2B 07 3D 02 2B 07 3D 02 2B 07 3D 00 00 00 00 9B 6C" };
				List<string> replaceList = new List<string> { "E3 A5 9B 3C E3 A5 9B 3C 02 2B 07 3D 00 00 00 00 9B 6C" };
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
					new ToastMessage("Guest Reset Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Guest Reset Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label10_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002B93 File Offset: 0x00000D93
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002B93 File Offset: 0x00000D93
		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000149E8 File Offset: 0x00012BE8
		private async void guna2ToggleSwitch5_CheckedChanged(object sender, EventArgs e)
		{
			if (this.guna2ToggleSwitch5.Checked)
			{
				List<string> searchList = new List<string> { "f0 8c 99 33 00 00 80 3f" };
				List<string> replaceList = new List<string> { "f0 8c 99 33 00 80 8d 43" };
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
					new ToastMessage("Cham Antena Done").Show();
				}
				else
				{
					Console.Beep(240, 300);
					new ToastMessage("Cham Antena Failed").Show();
				}
				searchList = null;
				replaceList = null;
			}
		}

		// Token: 0x040002D9 RID: 729
		private const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x040002DA RID: 730
		private const int HTCAPTION = 2;

		// Token: 0x040002DB RID: 731
		private MagıcMemory31 Memory = new MagıcMemory31();

		// Token: 0x040002DC RID: 732
		private const uint PROCESS_CREATE_THREAD = 2U;

		// Token: 0x040002DD RID: 733
		private const uint PROCESS_QUERY_INFORMATION = 1024U;

		// Token: 0x040002DE RID: 734
		private const uint PROCESS_VM_OPERATION = 8U;

		// Token: 0x040002DF RID: 735
		private const uint PROCESS_VM_WRITE = 32U;

		// Token: 0x040002E0 RID: 736
		private const uint PROCESS_VM_READ = 16U;

		// Token: 0x040002E1 RID: 737
		private const uint MEM_COMMIT = 4096U;

		// Token: 0x040002E2 RID: 738
		private const uint PAGE_READWRITE = 4U;
	}
}
