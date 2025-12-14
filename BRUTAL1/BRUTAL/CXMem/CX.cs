using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace CXMem
{
	// Token: 0x02000013 RID: 19
	public class CX
	{
		// Token: 0x06000050 RID: 80
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr OpenProcess(ProcessAccessFlags dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);

		// Token: 0x06000051 RID: 81
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

		// Token: 0x06000052 RID: 82
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern int VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress, out CX.MEMORY_BASIC_INFORMATION lpBuffer, uint dwLength);

		// Token: 0x06000053 RID: 83
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, IntPtr nSize, out IntPtr lpNumberOfBytesRead);

		// Token: 0x06000054 RID: 84
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, IntPtr nSize, IntPtr lpNumberOfBytesWritten);

		// Token: 0x06000055 RID: 85
		[DllImport("kernel32.dll")]
		public static extern IntPtr OpenThread(ThreadAccess dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

		// Token: 0x06000056 RID: 86
		[DllImport("kernel32.dll")]
		public static extern int ResumeThread(IntPtr hThread);

		// Token: 0x06000057 RID: 87
		[DllImport("kernel32.dll")]
		public static extern int CloseHandle(IntPtr hObject);

		// Token: 0x06000058 RID: 88
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

		// Token: 0x06000059 RID: 89
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetModuleHandle(string lpModuleName);

		// Token: 0x0600005A RID: 90
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

		// Token: 0x0600005B RID: 91
		[DllImport("kernel32.dll")]
		public static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

		// Token: 0x0600005C RID: 92 RVA: 0x00004B04 File Offset: 0x00002D04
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
				return false;
			}
			this._processHandle = CX.OpenProcess(ProcessAccessFlags.AllAccess, false, this.processId);
			return !(this._processHandle == IntPtr.Zero);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004BA0 File Offset: 0x00002DA0
		public void CheckProcess()
		{
			if (!this._enableCheck)
			{
				return;
			}
			foreach (object obj in Process.GetProcessById(this.processId).Threads)
			{
				ProcessThread processThread = (ProcessThread)obj;
				IntPtr intPtr = CX.OpenThread(ThreadAccess.SUSPEND_RESUME, false, (uint)processThread.Id);
				if (intPtr != IntPtr.Zero)
				{
					int num;
					do
					{
						num = CX.ResumeThread(intPtr);
					}
					while (num > 0);
					CX.CloseHandle(intPtr);
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004C38 File Offset: 0x00002E38
		public async Task<IEnumerable<long>> AoBScan(string bytePattern)
		{
			return await this.AobScan(bytePattern);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004C84 File Offset: 0x00002E84
		private async Task<IEnumerable<long>> AobScan(string pattern)
		{
			CX.PatternData patternData = this.GetPatternDataFromPattern(pattern);
			List<long> addressRet = new List<long>();
			await Task.Run(delegate()
			{
				List<CX.MemoryPage> list = new List<CX.MemoryPage>();
				IntPtr intPtr = IntPtr.Zero;
				CX.MEMORY_BASIC_INFORMATION memory_BASIC_INFORMATION;
				while ((long)CX.VirtualQueryEx(this._processHandle, intPtr, out memory_BASIC_INFORMATION, (uint)Marshal.SizeOf(typeof(CX.MEMORY_BASIC_INFORMATION))) == (long)((ulong)Marshal.SizeOf(typeof(CX.MEMORY_BASIC_INFORMATION))))
				{
					if (this.CanReadPage(memory_BASIC_INFORMATION))
					{
						list.Add(new CX.MemoryPage(intPtr, (int)memory_BASIC_INFORMATION.RegionSize.ToUInt64()));
					}
					intPtr = (IntPtr)((long)memory_BASIC_INFORMATION.BaseAddress + (long)(ulong)memory_BASIC_INFORMATION.RegionSize);
				}
				int patternLength = patternData.pattern.Length;
				Parallel.ForEach<CX.MemoryPage>(list, delegate(CX.MemoryPage addresss)
				{
					byte[] array = new byte[addresss.Size];
					IntPtr value;
					if (CX.ReadProcessMemory(this._processHandle, addresss.Start, array, (IntPtr)addresss.Size, out value))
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

		// Token: 0x06000060 RID: 96 RVA: 0x00004CCF File Offset: 0x00002ECF
		public bool CanReadPage(CX.MEMORY_BASIC_INFORMATION page)
		{
			return page.State == 4096U && page.Type == 131072U && page.Protect == 4U;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004CF8 File Offset: 0x00002EF8
		private CX.PatternData GetPatternDataFromPattern(string pattern)
		{
			string[] source = pattern.Split(new char[] { ' ' });
			CX.PatternData result = default(CX.PatternData);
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

		// Token: 0x06000062 RID: 98 RVA: 0x00004D84 File Offset: 0x00002F84
		public bool AobReplace(long address, string bytePattern)
		{
			try
			{
				byte[] array = this.StringToByteArray(bytePattern);
				return CX.WriteProcessMemory(this._processHandle, (IntPtr)address, array, (IntPtr)array.Length, IntPtr.Zero);
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public bool AobReplace(long address, int bytePattern)
		{
			byte[] bytes = BitConverter.GetBytes(bytePattern);
			return CX.WriteProcessMemory(this._processHandle, (IntPtr)address, bytes, (IntPtr)bytes.Length, IntPtr.Zero);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004E08 File Offset: 0x00003008
		public async Task<int> ReadIntAsync(long addressToRead)
		{
			return await Task.Run<int>(() => this.ReadInt(addressToRead));
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004E54 File Offset: 0x00003054
		public int ReadInt(long addressToRead)
		{
			byte[] array = new byte[4];
			IntPtr intPtr;
			if (CX.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return BitConverter.ToInt32(array, 0);
			}
			return 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004E90 File Offset: 0x00003090
		public float ReadFloat(long addressToRead)
		{
			byte[] array = new byte[4];
			IntPtr intPtr;
			if (CX.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return BitConverter.ToSingle(array, 0);
			}
			return 0f;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004ED0 File Offset: 0x000030D0
		public byte ReadHexByte(long addressToRead)
		{
			byte[] array = new byte[1];
			IntPtr intPtr;
			if (CX.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return array[0];
			}
			return 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004F08 File Offset: 0x00003108
		public short ReadInt16(long addressToRead)
		{
			byte[] array = new byte[2];
			IntPtr intPtr;
			if (CX.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)array.Length, out intPtr))
			{
				return BitConverter.ToInt16(array, 0);
			}
			return 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004F44 File Offset: 0x00003144
		public string ReadString(long addressToRead, int size)
		{
			byte[] array = new byte[size];
			IntPtr intPtr;
			bool flag = CX.ReadProcessMemory(this._processHandle, (IntPtr)addressToRead, array, (IntPtr)size, out intPtr);
			if (flag && intPtr.ToInt64() == (long)size)
			{
				return BitConverter.ToString(array).Replace("-", " ");
			}
			return "";
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004F9C File Offset: 0x0000319C
		private byte[] StringToByteArray(string hexString)
		{
			return (from hex in hexString.Split(new char[] { ' ' })
				select byte.Parse(hex, NumberStyles.HexNumber)).ToArray<byte>();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004FD8 File Offset: 0x000031D8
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

		// Token: 0x0600006C RID: 108 RVA: 0x000043BB File Offset: 0x000025BB
		internal static bool IM()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400006C RID: 108
		public bool isPrivate;

		// Token: 0x0400006D RID: 109
		public int processId;

		// Token: 0x0400006E RID: 110
		public IntPtr _processHandle;

		// Token: 0x0400006F RID: 111
		private bool _enableCheck = true;

		// Token: 0x04000070 RID: 112
		public const uint MEM_COMMIT = 4096U;

		// Token: 0x04000071 RID: 113
		public const uint MEM_PRIVATE = 131072U;

		// Token: 0x04000072 RID: 114
		public const uint PAGE_READWRITE = 4U;

		// Token: 0x02000014 RID: 20
		public struct PatternData
		{
			// Token: 0x17000005 RID: 5
			// (get) Token: 0x0600006E RID: 110 RVA: 0x00005066 File Offset: 0x00003266
			// (set) Token: 0x0600006F RID: 111 RVA: 0x0000506E File Offset: 0x0000326E
			public byte[] pattern { get; set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000070 RID: 112 RVA: 0x00005077 File Offset: 0x00003277
			// (set) Token: 0x06000071 RID: 113 RVA: 0x0000507F File Offset: 0x0000327F
			public byte[] mask { get; set; }
		}

		// Token: 0x02000015 RID: 21
		public struct MemoryPage
		{
			// Token: 0x06000072 RID: 114 RVA: 0x00005088 File Offset: 0x00003288
			public MemoryPage(IntPtr start, int size)
			{
				this.Start = start;
				this.Size = size;
			}

			// Token: 0x04000075 RID: 117
			public IntPtr Start;

			// Token: 0x04000076 RID: 118
			public int Size;
		}

		// Token: 0x02000016 RID: 22
		public struct MEMORY_BASIC_INFORMATION
		{
			// Token: 0x04000077 RID: 119
			public IntPtr BaseAddress;

			// Token: 0x04000078 RID: 120
			public IntPtr AllocationBase;

			// Token: 0x04000079 RID: 121
			public uint AllocationProtect;

			// Token: 0x0400007A RID: 122
			public UIntPtr RegionSize;

			// Token: 0x0400007B RID: 123
			public uint State;

			// Token: 0x0400007C RID: 124
			public uint Protect;

			// Token: 0x0400007D RID: 125
			public uint Type;
		}
	}
}
