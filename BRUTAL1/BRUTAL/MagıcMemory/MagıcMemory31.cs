using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagıcMemory
{
	// Token: 0x02000024 RID: 36
	public class MagıcMemory31
	{
		// Token: 0x06000087 RID: 135
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr OpenProcess(MagıcMemory31.ProcessAccessFlags dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);

		// Token: 0x06000088 RID: 136
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

		// Token: 0x06000089 RID: 137
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern int VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress, out MagıcMemory31.MEMORY_BASIC_INFORMATION lpBuffer, uint dwLength);

		// Token: 0x0600008A RID: 138
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, IntPtr nSize, out IntPtr lpNumberOfBytesRead);

		// Token: 0x0600008B RID: 139
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, IntPtr nSize, IntPtr lpNumberOfBytesWritten);

		// Token: 0x0600008C RID: 140
		[DllImport("kernel32.dll")]
		public static extern IntPtr OpenThread(MagıcMemory31.ThreadAccess dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

		// Token: 0x0600008D RID: 141
		[DllImport("kernel32.dll")]
		public static extern int ResumeThread(IntPtr hThread);

		// Token: 0x0600008E RID: 142
		[DllImport("kernel32.dll")]
		public static extern int CloseHandle(IntPtr hObject);

		// Token: 0x0600008F RID: 143
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

		// Token: 0x06000090 RID: 144
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetModuleHandle(string lpModuleName);

		// Token: 0x06000091 RID: 145
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

		// Token: 0x06000092 RID: 146
		[DllImport("kernel32.dll")]
		public static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

		// Token: 0x06000093 RID: 147 RVA: 0x000055F0 File Offset: 0x000037F0
		public bool SetProcess(string[] processNames)
		{
			this.processId = 0;
			Process[] processes = Process.GetProcesses();
			Process[] array = processes;
			for (int i = 0; i < array.Length; i++)
			{
				Process process = array[i];
				string processName = process.ProcessName;
				if (Array.Exists<string>(processNames, (string name) => name.Equals(processName, StringComparison.CurrentCultureIgnoreCase)))
				{
					this.processId = process.Id;
					break;
				}
			}
			if (this.processId <= 0)
			{
				MessageBox.Show("Proses bulunamadı.");
				return false;
			}
			this._processHandle = MagıcMemory31.OpenProcess(MagıcMemory31.ProcessAccessFlags.AllAccess, false, this.processId);
			if (this._processHandle == IntPtr.Zero)
			{
				MessageBox.Show("Proses açılamadı.");
				return false;
			}
			return true;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000056A4 File Offset: 0x000038A4
		public void CheckProcess()
		{
			if (!this._enableCheck)
			{
				return;
			}
			foreach (object obj in Process.GetProcessById(this.processId).Threads)
			{
				ProcessThread processThread = (ProcessThread)obj;
				IntPtr intPtr = MagıcMemory31.OpenThread(MagıcMemory31.ThreadAccess.SUSPEND_RESUME, false, (uint)processThread.Id);
				if (intPtr != IntPtr.Zero)
				{
					int num;
					do
					{
						num = MagıcMemory31.ResumeThread(intPtr);
					}
					while (num > 0);
					MagıcMemory31.CloseHandle(intPtr);
				}
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000573C File Offset: 0x0000393C
		public byte ReadByte(long address)
		{
			byte[] array = new byte[1];
			IntPtr intPtr;
			MagıcMemory31.ReadProcessMemory(this._processHandle, (IntPtr)address, array, (IntPtr)array.Length, out intPtr);
			return array[0];
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005770 File Offset: 0x00003970
		public async Task<IEnumerable<long>> AoBScan(string bytePattern)
		{
			IEnumerable<long> result;
			try
			{
				IEnumerable<long> enumerable = await this.AobScan(bytePattern);
				IEnumerable<long> enumerable2 = enumerable;
				enumerable2.Any<long>();
				result = enumerable2;
			}
			catch (Exception ex)
			{
				MessageBox.Show("AoBScan Error: " + ex.Message);
				result = Enumerable.Empty<long>();
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000057BC File Offset: 0x000039BC
		private async Task<IEnumerable<long>> AobScan(string pattern)
		{
			MagıcMemory31.PatternData patternData = this.GetPatternDataFromPattern(pattern);
			List<long> addressRet = new List<long>();
			await Task.Run(delegate()
			{
				List<MagıcMemory31.MemoryPage> list = new List<MagıcMemory31.MemoryPage>();
				IntPtr intPtr = IntPtr.Zero;
				MagıcMemory31.MEMORY_BASIC_INFORMATION memory_BASIC_INFORMATION;
				while ((long)MagıcMemory31.VirtualQueryEx(this._processHandle, intPtr, out memory_BASIC_INFORMATION, (uint)Marshal.SizeOf(typeof(MagıcMemory31.MEMORY_BASIC_INFORMATION))) == (long)((ulong)Marshal.SizeOf(typeof(MagıcMemory31.MEMORY_BASIC_INFORMATION))))
				{
					if (this.CanReadPage(memory_BASIC_INFORMATION))
					{
						list.Add(new MagıcMemory31.MemoryPage(intPtr, (int)memory_BASIC_INFORMATION.RegionSize.ToUInt64()));
					}
					intPtr = (IntPtr)((long)memory_BASIC_INFORMATION.BaseAddress + (long)(ulong)memory_BASIC_INFORMATION.RegionSize);
				}
				int patternLength = patternData.pattern.Length;
				Parallel.ForEach<MagıcMemory31.MemoryPage>(list, delegate(MagıcMemory31.MemoryPage addresss)
				{
					byte[] array = new byte[addresss.Size];
					IntPtr value;
					if (MagıcMemory31.ReadProcessMemory(this._processHandle, addresss.Start, array, (IntPtr)addresss.Size, out value))
					{
						int num = -patternLength;
						do
						{
							num = this.FindPattern(array, patternData.pattern, patternData.mask, num + patternLength);
							if (num >= 0)
							{
								List<long> addressRet = addressRet;
								lock (addressRet)
								{
									addressRet.Add((long)addresss.Start + (long)num);
								}
							}
						}
						while (num != -1);
					}
					Array.Resize<byte>(ref array, (int)value);
				});
			});
			return addressRet.OrderBy((long c) => c).AsEnumerable<long>();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005807 File Offset: 0x00003A07
		public bool CanReadPage(MagıcMemory31.MEMORY_BASIC_INFORMATION page)
		{
			return page.State == 4096U && page.Type == 131072U && page.Protect == 4U;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005830 File Offset: 0x00003A30
		private MagıcMemory31.PatternData GetPatternDataFromPattern(string pattern)
		{
			string[] source = pattern.Split(new char[] { ' ' });
			MagıcMemory31.PatternData result = default(MagıcMemory31.PatternData);
			result.pattern = source.Select(delegate(string s)
			{
				if (!s.Contains("??"))
				{
					return byte.Parse(s, NumberStyles.HexNumber);
				}
				return 0;
			}).ToArray<byte>();
			result.mask = source.Select(delegate(string s)
			{
				if (!s.Contains("??"))
				{
					return byte.MaxValue;
				}
				return 0;
			}).ToArray<byte>();
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000058BC File Offset: 0x00003ABC
		public bool AobReplace(long address, string bytePattern)
		{
			bool result;
			try
			{
				byte[] array = this.StringToByteArray(bytePattern);
				result = MagıcMemory31.WriteProcessMemory(this._processHandle, (IntPtr)address, array, (IntPtr)array.Length, IntPtr.Zero);
			}
			catch (Exception ex)
			{
				MessageBox.Show("AobReplace Error: " + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005920 File Offset: 0x00003B20
		public bool AobReplace(long address, int bytePattern)
		{
			byte[] bytes = BitConverter.GetBytes(bytePattern);
			return MagıcMemory31.WriteProcessMemory(this._processHandle, (IntPtr)address, bytes, (IntPtr)bytes.Length, IntPtr.Zero);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005954 File Offset: 0x00003B54
		public async Task<int> ReadIntAsync(long addressToRead)
		{
			return await Task.Run<int>(() => this.ReadInt(addressToRead));
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000059A0 File Offset: 0x00003BA0
		public int ReadInt(long addressToRead)
		{
			byte[] array = new byte[4];
			IntPtr intPtr;
			if (MagıcMemory31.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return BitConverter.ToInt32(array, 0);
			}
			return 0;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000059DC File Offset: 0x00003BDC
		public float ReadFloat(long addressToRead)
		{
			byte[] array = new byte[4];
			IntPtr intPtr;
			if (MagıcMemory31.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return BitConverter.ToSingle(array, 0);
			}
			return 0f;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005A1C File Offset: 0x00003C1C
		public byte ReadHexByte(long addressToRead)
		{
			byte[] array = new byte[1];
			IntPtr intPtr;
			if (MagıcMemory31.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return array[0];
			}
			return 0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005A54 File Offset: 0x00003C54
		public short ReadInt16(long addressToRead)
		{
			byte[] array = new byte[2];
			IntPtr intPtr;
			if (MagıcMemory31.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return BitConverter.ToInt16(array, 0);
			}
			return 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005A90 File Offset: 0x00003C90
		public string ReadString(long addressToRead, int size)
		{
			byte[] array = new byte[size];
			IntPtr intPtr;
			bool flag = MagıcMemory31.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)size, out intPtr);
			if (flag && intPtr.ToInt64() == (long)size)
			{
				return BitConverter.ToString(array).Replace("-", " ");
			}
			return "";
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005AE8 File Offset: 0x00003CE8
		private byte[] StringToByteArray(string hexString)
		{
			return (from hex in hexString.Split(new char[] { ' ' })
				select byte.Parse(hex, NumberStyles.HexNumber)).ToArray<byte>();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005B24 File Offset: 0x00003D24
		private int FindPattern(byte[] body, byte[] pattern, byte[] masks, int start = 0)
		{
			int result = -1;
			if (body.Length == 0 || pattern.Length == 0 || start > body.Length - pattern.Length || pattern.Length > body.Length)
			{
				return result;
			}
			for (int i = start; i <= body.Length - pattern.Length; i++)
			{
				if ((body[i] & masks[0]) == (pattern[0] & masks[0]))
				{
					bool flag = true;
					for (int j = pattern.Length - 1; j >= 1; j--)
					{
						if ((body[i + j] & masks[j]) != (pattern[j] & masks[j]))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						result = i;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005BA4 File Offset: 0x00003DA4
		public T ReadMemory<T>(string address, string moduleName = "") where T : struct
		{
			IntPtr hProcess = (string.IsNullOrEmpty(moduleName) ? this._processHandle : Process.GetProcessesByName(moduleName)[0].Handle);
			IntPtr lpBaseAddress = (IntPtr)Convert.ToInt64(address, 16);
			byte[] array = new byte[Marshal.SizeOf(typeof(T))];
			IntPtr intPtr;
			MagıcMemory31.ReadProcessMemory(hProcess, lpBaseAddress, array, (IntPtr)array.Length, out intPtr);
			return this.ByteArrayToStructure<T>(array);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005C0C File Offset: 0x00003E0C
		private T ByteArrayToStructure<T>(byte[] bytes) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
			T result = (T)((object)Marshal.PtrToStructure(gchandle.AddrOfPinnedObject(), typeof(T)));
			gchandle.Free();
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005C48 File Offset: 0x00003E48
		public void WriteMemory<T>(string address, string type, string value, string moduleName = "", Encoding encoding = null, bool isModuleRelative = false) where T : struct
		{
			IntPtr hProcess = (string.IsNullOrEmpty(moduleName) ? this._processHandle : Process.GetProcessesByName(moduleName)[0].Handle);
			IntPtr lpBaseAddress = (IntPtr)Convert.ToInt64(address, 16);
			byte[] bytes;
			if (typeof(T) == typeof(int))
			{
				bytes = BitConverter.GetBytes(Convert.ToInt32(value));
			}
			else
			{
				if (!(typeof(T) == typeof(float)))
				{
					throw new NotImplementedException(string.Format("Type {0} not supported.", typeof(T)));
				}
				bytes = BitConverter.GetBytes(Convert.ToSingle(value));
			}
			MagıcMemory31.WriteProcessMemory(hProcess, lpBaseAddress, bytes, (IntPtr)bytes.Length, IntPtr.Zero);
		}

		// Token: 0x040000C8 RID: 200
		public bool isPrivate;

		// Token: 0x040000C9 RID: 201
		public int processId;

		// Token: 0x040000CA RID: 202
		public IntPtr _processHandle;

		// Token: 0x040000CB RID: 203
		private bool _enableCheck = true;

		// Token: 0x040000CC RID: 204
		public const uint MEM_COMMIT = 4096U;

		// Token: 0x040000CD RID: 205
		public const uint MEM_PRIVATE = 131072U;

		// Token: 0x040000CE RID: 206
		public const uint PAGE_READWRITE = 4U;

		// Token: 0x02000025 RID: 37
		[Flags]
		public enum ProcessAccessFlags
		{
			// Token: 0x040000D0 RID: 208
			AllAccess = 2035711,
			// Token: 0x040000D1 RID: 209
			CreateProcess = 128,
			// Token: 0x040000D2 RID: 210
			CreateThread = 2,
			// Token: 0x040000D3 RID: 211
			DupHandle = 64,
			// Token: 0x040000D4 RID: 212
			QueryInformation = 1024,
			// Token: 0x040000D5 RID: 213
			QueryLimitedInformation = 4096,
			// Token: 0x040000D6 RID: 214
			SetInformation = 512,
			// Token: 0x040000D7 RID: 215
			SetQuota = 256,
			// Token: 0x040000D8 RID: 216
			SuspendResume = 2048,
			// Token: 0x040000D9 RID: 217
			Terminate = 1,
			// Token: 0x040000DA RID: 218
			VmOperation = 8,
			// Token: 0x040000DB RID: 219
			VmRead = 16,
			// Token: 0x040000DC RID: 220
			VmWrite = 32,
			// Token: 0x040000DD RID: 221
			Synchronize = 1048576
		}

		// Token: 0x02000026 RID: 38
		public enum ThreadAccess
		{
			// Token: 0x040000DF RID: 223
			TERMINATE = 1,
			// Token: 0x040000E0 RID: 224
			SUSPEND_RESUME,
			// Token: 0x040000E1 RID: 225
			GET_CONTEXT = 8,
			// Token: 0x040000E2 RID: 226
			SET_CONTEXT = 16,
			// Token: 0x040000E3 RID: 227
			SET_INFORMATION = 32,
			// Token: 0x040000E4 RID: 228
			QUERY_INFORMATION = 64,
			// Token: 0x040000E5 RID: 229
			SET_THREAD_TOKEN = 128,
			// Token: 0x040000E6 RID: 230
			IMPERSONATE = 256,
			// Token: 0x040000E7 RID: 231
			DIRECT_IMPERSONATION = 512
		}

		// Token: 0x02000027 RID: 39
		public enum AllocationProtectEnum : uint
		{
			// Token: 0x040000E9 RID: 233
			PAGE_EXECUTE = 16U,
			// Token: 0x040000EA RID: 234
			PAGE_EXECUTE_READ = 32U,
			// Token: 0x040000EB RID: 235
			PAGE_EXECUTE_READWRITE = 64U,
			// Token: 0x040000EC RID: 236
			PAGE_EXECUTE_WRITECOPY = 128U,
			// Token: 0x040000ED RID: 237
			PAGE_NOACCESS = 1U,
			// Token: 0x040000EE RID: 238
			PAGE_READONLY,
			// Token: 0x040000EF RID: 239
			PAGE_READWRITE = 4U,
			// Token: 0x040000F0 RID: 240
			PAGE_WRITECOPY = 8U,
			// Token: 0x040000F1 RID: 241
			PAGE_GUARD = 256U,
			// Token: 0x040000F2 RID: 242
			PAGE_NOCACHE = 512U,
			// Token: 0x040000F3 RID: 243
			PAGE_WRITECOMBINE = 1024U
		}

		// Token: 0x02000028 RID: 40
		public enum StateEnum : uint
		{
			// Token: 0x040000F5 RID: 245
			MEM_COMMIT = 4096U,
			// Token: 0x040000F6 RID: 246
			MEM_FREE = 65536U,
			// Token: 0x040000F7 RID: 247
			MEM_RESERVE = 8192U
		}

		// Token: 0x02000029 RID: 41
		public enum TypeEnum : uint
		{
			// Token: 0x040000F9 RID: 249
			MEM_IMAGE = 16777216U,
			// Token: 0x040000FA RID: 250
			MEM_MAPPED = 262144U,
			// Token: 0x040000FB RID: 251
			MEM_PRIVATE = 131072U
		}

		// Token: 0x0200002A RID: 42
		public struct PatternData
		{
			// Token: 0x17000007 RID: 7
			// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005D14 File Offset: 0x00003F14
			// (set) Token: 0x060000A9 RID: 169 RVA: 0x00005D1C File Offset: 0x00003F1C
			public byte[] pattern { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x060000AA RID: 170 RVA: 0x00005D25 File Offset: 0x00003F25
			// (set) Token: 0x060000AB RID: 171 RVA: 0x00005D2D File Offset: 0x00003F2D
			public byte[] mask { get; set; }
		}

		// Token: 0x0200002B RID: 43
		public struct MemoryPage
		{
			// Token: 0x060000AC RID: 172 RVA: 0x00005D36 File Offset: 0x00003F36
			public MemoryPage(IntPtr start, int size)
			{
				this.Start = start;
				this.Size = size;
			}

			// Token: 0x040000FE RID: 254
			public IntPtr Start;

			// Token: 0x040000FF RID: 255
			public int Size;
		}

		// Token: 0x0200002C RID: 44
		public struct MEMORY_BASIC_INFORMATION
		{
			// Token: 0x04000100 RID: 256
			public IntPtr BaseAddress;

			// Token: 0x04000101 RID: 257
			public IntPtr AllocationBase;

			// Token: 0x04000102 RID: 258
			public uint AllocationProtect;

			// Token: 0x04000103 RID: 259
			public UIntPtr RegionSize;

			// Token: 0x04000104 RID: 260
			public uint State;

			// Token: 0x04000105 RID: 261
			public uint Protect;

			// Token: 0x04000106 RID: 262
			public uint Type;
		}
	}
}
