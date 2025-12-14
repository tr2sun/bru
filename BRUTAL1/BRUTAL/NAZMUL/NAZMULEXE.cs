using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace NAZMUL
{
	// Token: 0x02000006 RID: 6
	public class NAZMULEXE
	{
		// Token: 0x0600001C RID: 28
		[DllImport("kernel32.dll")]
		private static extern void GetSystemInfo(out NAZMULEXE.SYSTEM_INFO lpSystemInfo);

		// Token: 0x0600001D RID: 29
		[DllImport("kernel32.dll")]
		public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

		// Token: 0x0600001E RID: 30
		[DllImport("kernel32")]
		public static extern bool IsWow64Process(IntPtr hProcess, out bool lpSystemInfo);

		// Token: 0x0600001F RID: 31
		[DllImport("kernel32.dll")]
		private static extern bool VirtualProtectEx(IntPtr hProcess, UIntPtr lpAddress, IntPtr dwSize, NAZMULEXE.MemoryProtection flNewProtect, out NAZMULEXE.MemoryProtection lpflOldProtect);

		// Token: 0x06000020 RID: 32
		[DllImport("kernel32.dll")]
		private static extern bool WriteProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, IntPtr lpNumberOfBytesWritten);

		// Token: 0x06000021 RID: 33
		[DllImport("kernel32.dll")]
		private static extern bool ReadProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, [Out] byte[] lpBuffer, UIntPtr nSize, IntPtr lpNumberOfBytesRead);

		// Token: 0x06000022 RID: 34
		[DllImport("kernel32.dll")]
		public static extern int CloseHandle(IntPtr hObject);

		// Token: 0x06000023 RID: 35
		[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx")]
		public static extern UIntPtr Native_VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out NAZMULEXE.MEMORY_BASIC_INFORMATION64 lpBuffer, UIntPtr dwLength);

		// Token: 0x06000024 RID: 36
		[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx")]
		public static extern UIntPtr Native_VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out NAZMULEXE.MEMORY_BASIC_INFORMATION32 lpBuffer, UIntPtr dwLength);

		// Token: 0x06000025 RID: 37
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);

		// Token: 0x06000026 RID: 38
		[DllImport("kernel32.dll")]
		private static extern bool ReadProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, [Out] IntPtr lpBuffer, UIntPtr nSize, out ulong lpNumberOfBytesRead);

		// Token: 0x06000027 RID: 39 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public string LoadCode(string name, string file)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			bool flag = file != "";
			if (flag)
			{
				uint privateProfileString = NAZMULEXE.GetPrivateProfileString("codes", name, "", stringBuilder, (uint)stringBuilder.Capacity, file);
			}
			else
			{
				stringBuilder.Append(name);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002E00 File Offset: 0x00001000
		public byte[] readMemory(string code, long length, string file = "")
		{
			byte[] array = new byte[length];
			UIntPtr code2 = this.GetCode(code, file, 8);
			bool flag = !NAZMULEXE.ReadProcessMemory(this.pHandle, code2, array, (UIntPtr)(checked((ulong)length)), IntPtr.Zero);
			byte[] result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = array;
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002E48 File Offset: 0x00001048
		public void SaveRepeatDictionary(string filePath)
		{
			using (StreamWriter streamWriter = new StreamWriter(filePath))
			{
				foreach (KeyValuePair<long, int> keyValuePair in this.repeat)
				{
					streamWriter.WriteLine(string.Format("{0:X},{1:X}", keyValuePair.Key, keyValuePair.Value));
				}
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002EDC File Offset: 0x000010DC
		public void LoadRepeatDictionary(string filePath)
		{
			if (File.Exists(filePath))
			{
				foreach (string text in File.ReadAllLines(filePath))
				{
					string[] array2 = text.Split(new char[] { ',' });
					long key = Convert.ToInt64(array2[0], 16);
					int value = Convert.ToInt32(array2[1], 16);
					this.repeat[key] = value;
				}
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002F44 File Offset: 0x00001144
		public Task<IEnumerable<long>> AoBScanMultithreadedWithTasks(long start, long end, string searchPattern, bool readable, bool writable, bool executable, string file = "")
		{
			NAZMULEXE.<>c__DisplayClass16_0 CS$<>8__locals1 = new NAZMULEXE.<>c__DisplayClass16_0();
			CS$<>8__locals1.file = file;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.searchPattern = searchPattern;
			CS$<>8__locals1.start = start;
			CS$<>8__locals1.end = end;
			CS$<>8__locals1.readable = readable;
			CS$<>8__locals1.writable = writable;
			CS$<>8__locals1.executable = executable;
			return Task.Run<IEnumerable<long>>(delegate()
			{
				NAZMULEXE.<>c__DisplayClass16_0.<<AoBScanMultithreadedWithTasks>b__0>d <<AoBScanMultithreadedWithTasks>b__0>d;
				<<AoBScanMultithreadedWithTasks>b__0>d.<>t__builder = AsyncTaskMethodBuilder<IEnumerable<long>>.Create();
				<<AoBScanMultithreadedWithTasks>b__0>d.<>4__this = CS$<>8__locals1;
				<<AoBScanMultithreadedWithTasks>b__0>d.<>1__state = -1;
				<<AoBScanMultithreadedWithTasks>b__0>d.<>t__builder.Start<NAZMULEXE.<>c__DisplayClass16_0.<<AoBScanMultithreadedWithTasks>b__0>d>(ref <<AoBScanMultithreadedWithTasks>b__0>d);
				return <<AoBScanMultithreadedWithTasks>b__0>d.<>t__builder.Task;
			});
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002FA4 File Offset: 0x000011A4
		public string MSize()
		{
			bool is64Bit = this.Is64Bit;
			string result;
			if (is64Bit)
			{
				result = "x16";
			}
			else
			{
				result = "x8";
			}
			return result;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002FCC File Offset: 0x000011CC
		public void CloseProcess()
		{
			IntPtr intPtr = this.pHandle;
			if (!false)
			{
				NAZMULEXE.CloseHandle(this.pHandle);
				this.theProc = null;
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002FF8 File Offset: 0x000011F8
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00003000 File Offset: 0x00001200
		public bool Is64Bit
		{
			get
			{
				return this._is64Bit;
			}
			private set
			{
				this._is64Bit = value;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000300C File Offset: 0x0000120C
		private unsafe long[] CompareScan(MemoryRegionResult item, byte[] aobPattern, byte[] mask)
		{
			bool flag = mask.Length != aobPattern.Length;
			if (flag)
			{
				throw new ArgumentException("aobPattern.Length != mask.Length");
			}
			IntPtr intPtr = Marshal.AllocHGlobal((int)item.RegionSize);
			ulong num;
			NAZMULEXE.ReadProcessMemory(this.pHandle, item.CurrentBaseAddress, intPtr, (UIntPtr)((ulong)item.RegionSize), out num);
			int num2 = 0 - aobPattern.Length;
			List<long> list = new List<long>();
			do
			{
				num2 = this.FindPattern((byte*)intPtr.ToPointer(), (int)num, aobPattern, mask, num2 + aobPattern.Length);
				bool flag2 = num2 >= 0;
				if (flag2)
				{
					list.Add((long)((ulong)item.CurrentBaseAddress + (ulong)((long)num2)));
				}
			}
			while (num2 != -1);
			Marshal.FreeHGlobal(intPtr);
			return list.ToArray();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000030BC File Offset: 0x000012BC
		private unsafe int FindPattern(byte* body, int bodyLength, byte[] pattern, byte[] masks, int start = 0)
		{
			int num = -1;
			bool flag = bodyLength <= 0 || pattern.Length == 0 || start > bodyLength - pattern.Length || pattern.Length > bodyLength;
			int result;
			if (flag)
			{
				result = num;
			}
			else
			{
				for (int i = start; i <= bodyLength - pattern.Length; i++)
				{
					bool flag2 = (body[i] & masks[0]) == (pattern[0] & masks[0]);
					if (flag2)
					{
						bool flag3 = true;
						for (int j = 1; j <= pattern.Length - 1; j++)
						{
							if ((body[i + j] & masks[j]) != (pattern[j] & masks[j]))
							{
								flag3 = false;
								break;
							}
						}
						if (flag3)
						{
							num = i;
							break;
						}
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003164 File Offset: 0x00001364
		public UIntPtr VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out NAZMULEXE.MEMORY_BASIC_INFORMATION lpBuffer)
		{
			bool flag = this.Is64Bit || IntPtr.Size == 8;
			UIntPtr result;
			if (flag)
			{
				NAZMULEXE.MEMORY_BASIC_INFORMATION64 memory_BASIC_INFORMATION = default(NAZMULEXE.MEMORY_BASIC_INFORMATION64);
				UIntPtr uintPtr = NAZMULEXE.Native_VirtualQueryEx(hProcess, lpAddress, out memory_BASIC_INFORMATION, new UIntPtr((uint)Marshal.SizeOf<NAZMULEXE.MEMORY_BASIC_INFORMATION64>(memory_BASIC_INFORMATION)));
				lpBuffer.BaseAddress = memory_BASIC_INFORMATION.BaseAddress;
				lpBuffer.AllocationBase = memory_BASIC_INFORMATION.AllocationBase;
				lpBuffer.AllocationProtect = memory_BASIC_INFORMATION.AllocationProtect;
				lpBuffer.RegionSize = (long)memory_BASIC_INFORMATION.RegionSize;
				lpBuffer.State = memory_BASIC_INFORMATION.State;
				lpBuffer.Protect = memory_BASIC_INFORMATION.Protect;
				lpBuffer.Type = memory_BASIC_INFORMATION.Type;
				result = uintPtr;
			}
			else
			{
				NAZMULEXE.MEMORY_BASIC_INFORMATION32 memory_BASIC_INFORMATION2 = default(NAZMULEXE.MEMORY_BASIC_INFORMATION32);
				UIntPtr uintPtr2 = NAZMULEXE.Native_VirtualQueryEx(hProcess, lpAddress, out memory_BASIC_INFORMATION2, new UIntPtr((uint)Marshal.SizeOf<NAZMULEXE.MEMORY_BASIC_INFORMATION32>(memory_BASIC_INFORMATION2)));
				lpBuffer.BaseAddress = memory_BASIC_INFORMATION2.BaseAddress;
				lpBuffer.AllocationBase = memory_BASIC_INFORMATION2.AllocationBase;
				lpBuffer.AllocationProtect = memory_BASIC_INFORMATION2.AllocationProtect;
				lpBuffer.RegionSize = (long)((ulong)memory_BASIC_INFORMATION2.RegionSize);
				lpBuffer.State = memory_BASIC_INFORMATION2.State;
				lpBuffer.Protect = memory_BASIC_INFORMATION2.Protect;
				lpBuffer.Type = memory_BASIC_INFORMATION2.Type;
				result = uintPtr2;
			}
			return result;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000327C File Offset: 0x0000147C
		public static void notify(string message)
		{
			Process.Start(new ProcessStartInfo("cmd.exe", "/c start cmd /C \"color b && title Error && echo " + message + " && timeout /t 5\"")
			{
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			});
			Environment.Exit(0);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000032CC File Offset: 0x000014CC
		public UIntPtr Get64BitCode(string name, string path = "", int size = 16)
		{
			bool flag = path != "";
			string text;
			if (flag)
			{
				text = this.LoadCode(name, path);
			}
			else
			{
				text = name;
			}
			bool flag2 = text == "";
			UIntPtr result;
			if (flag2)
			{
				result = UIntPtr.Zero;
			}
			else
			{
				bool flag3 = text.Contains(" ");
				if (flag3)
				{
					text.Replace(" ", string.Empty);
				}
				string text2 = text;
				bool flag4 = text.Contains("+");
				if (flag4)
				{
					text2 = text.Substring(text.IndexOf('+') + 1);
				}
				byte[] array = new byte[size];
				bool flag5 = !text.Contains("+") && !text.Contains(",");
				if (flag5)
				{
					result = new UIntPtr(Convert.ToUInt64(text, 16));
				}
				else
				{
					bool flag6 = text2.Contains(',');
					if (flag6)
					{
						List<long> list = new List<long>();
						string[] array2 = text2.Split(new char[] { ',' });
						foreach (string text3 in array2)
						{
							string text4 = text3;
							bool flag7 = text3.Contains("0x");
							if (flag7)
							{
								text4 = text3.Replace("0x", "");
							}
							bool flag8 = !text3.Contains("-");
							long num;
							if (flag8)
							{
								num = long.Parse(text4, NumberStyles.AllowHexSpecifier);
							}
							else
							{
								text4 = text4.Replace("-", "");
								num = long.Parse(text4, NumberStyles.AllowHexSpecifier);
								num *= -1L;
							}
							list.Add(num);
						}
						long[] array4 = list.ToArray();
						bool flag9 = text.Contains("base") || text.Contains("main");
						if (flag9)
						{
							NAZMULEXE.ReadProcessMemory(this.pHandle, (UIntPtr)((ulong)((long)this.mainModule.BaseAddress + array4[0])), array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
						}
						else
						{
							bool flag10 = !text.Contains("base") && !text.Contains("main") && text.Contains("+");
							if (flag10)
							{
								string[] array5 = text.Split(new char[] { '+' });
								IntPtr value = IntPtr.Zero;
								bool flag11 = !array5[0].ToLower().Contains(".dll") && !array5[0].ToLower().Contains(".exe") && !array5[0].ToLower().Contains(".bin");
								if (flag11)
								{
									value = (IntPtr)long.Parse(array5[0], NumberStyles.HexNumber);
								}
								else
								{
									try
									{
										value = this.modules[array5[0]];
									}
									catch
									{
										Debug.WriteLine("Module " + array5[0] + " was not found in module list!");
										Debug.WriteLine("Modules: " + string.Join<KeyValuePair<string, IntPtr>>(",", this.modules));
									}
								}
								NAZMULEXE.ReadProcessMemory(this.pHandle, (UIntPtr)((ulong)((long)value + array4[0])), array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
							}
							else
							{
								NAZMULEXE.ReadProcessMemory(this.pHandle, (UIntPtr)((ulong)array4[0]), array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
							}
						}
						long num2 = BitConverter.ToInt64(array, 0);
						UIntPtr uintPtr = (UIntPtr)0UL;
						for (int j = 1; j < array4.Length; j++)
						{
							uintPtr = new UIntPtr(Convert.ToUInt64(num2 + array4[j]));
							NAZMULEXE.ReadProcessMemory(this.pHandle, uintPtr, array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
							num2 = BitConverter.ToInt64(array, 0);
						}
						result = uintPtr;
					}
					else
					{
						long num3 = Convert.ToInt64(text2, 16);
						IntPtr value2 = IntPtr.Zero;
						bool flag12 = text.Contains("base") || text.Contains("main");
						if (flag12)
						{
							value2 = this.mainModule.BaseAddress;
						}
						else
						{
							bool flag13 = !text.Contains("base") && !text.Contains("main") && text.Contains("+");
							if (flag13)
							{
								string[] array6 = text.Split(new char[] { '+' });
								bool flag14 = !array6[0].ToLower().Contains(".dll") && !array6[0].ToLower().Contains(".exe") && !array6[0].ToLower().Contains(".bin");
								if (flag14)
								{
									string text5 = array6[0];
									bool flag15 = text5.Contains("0x");
									if (flag15)
									{
										text5 = text5.Replace("0x", "");
									}
									value2 = (IntPtr)long.Parse(text5, NumberStyles.HexNumber);
									goto IL_522;
								}
								try
								{
									value2 = this.modules[array6[0]];
									goto IL_522;
								}
								catch
								{
									Debug.WriteLine("Module " + array6[0] + " was not found in module list!");
									Debug.WriteLine("Modules: " + string.Join<KeyValuePair<string, IntPtr>>(",", this.modules));
									goto IL_522;
								}
							}
							value2 = this.modules[text.Split(new char[] { '+' })[0]];
						}
						IL_522:
						result = (UIntPtr)((ulong)((long)value2 + num3));
					}
				}
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003828 File Offset: 0x00001A28
		public UIntPtr GetCode(string name, string path = "", int size = 8)
		{
			bool is64Bit = this.Is64Bit;
			UIntPtr result;
			if (is64Bit)
			{
				bool flag = size == 8;
				if (flag)
				{
					size = 16;
				}
				result = this.Get64BitCode(name, path, size);
			}
			else
			{
				bool flag2 = path != "";
				string text;
				if (flag2)
				{
					text = this.LoadCode(name, path);
				}
				else
				{
					text = name;
				}
				bool flag3 = text == "";
				if (flag3)
				{
					result = UIntPtr.Zero;
				}
				else
				{
					bool flag4 = text.Contains(" ");
					if (flag4)
					{
						text.Replace(" ", string.Empty);
					}
					bool flag5 = !text.Contains("+") && !text.Contains(",");
					if (flag5)
					{
						result = new UIntPtr(Convert.ToUInt32(text, 16));
					}
					else
					{
						string text2 = text;
						bool flag6 = text.Contains("+");
						if (flag6)
						{
							text2 = text.Substring(text.IndexOf('+') + 1);
						}
						byte[] array = new byte[size];
						bool flag7 = text2.Contains(',');
						if (flag7)
						{
							List<int> list = new List<int>();
							string[] array2 = text2.Split(new char[] { ',' });
							foreach (string text3 in array2)
							{
								string text4 = text3;
								bool flag8 = text3.Contains("0x");
								if (flag8)
								{
									text4 = text3.Replace("0x", "");
								}
								bool flag9 = !text3.Contains("-");
								int num;
								if (flag9)
								{
									num = int.Parse(text4, NumberStyles.AllowHexSpecifier);
								}
								else
								{
									text4 = text4.Replace("-", "");
									num = int.Parse(text4, NumberStyles.AllowHexSpecifier);
									num *= -1;
								}
								list.Add(num);
							}
							int[] array4 = list.ToArray();
							bool flag10 = text.Contains("base") || text.Contains("main");
							if (flag10)
							{
								NAZMULEXE.ReadProcessMemory(this.pHandle, (UIntPtr)((ulong)((long)((int)this.mainModule.BaseAddress + array4[0]))), array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
							}
							else
							{
								bool flag11 = !text.Contains("base") && !text.Contains("main") && text.Contains("+");
								if (flag11)
								{
									string[] array5 = text.Split(new char[] { '+' });
									IntPtr value = IntPtr.Zero;
									bool flag12 = !array5[0].ToLower().Contains(".dll") && !array5[0].ToLower().Contains(".exe") && !array5[0].ToLower().Contains(".bin");
									if (flag12)
									{
										string text5 = array5[0];
										bool flag13 = text5.Contains("0x");
										if (flag13)
										{
											text5 = text5.Replace("0x", "");
										}
										value = (IntPtr)int.Parse(text5, NumberStyles.HexNumber);
									}
									else
									{
										try
										{
											value = this.modules[array5[0]];
										}
										catch
										{
											Debug.WriteLine("Module " + array5[0] + " was not found in module list!");
											Debug.WriteLine("Modules: " + string.Join<KeyValuePair<string, IntPtr>>(",", this.modules));
										}
									}
									NAZMULEXE.ReadProcessMemory(this.pHandle, (UIntPtr)((ulong)((long)((int)value + array4[0]))), array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
								}
								else
								{
									NAZMULEXE.ReadProcessMemory(this.pHandle, (UIntPtr)((ulong)((long)array4[0])), array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
								}
							}
							uint num2 = BitConverter.ToUInt32(array, 0);
							UIntPtr uintPtr = (UIntPtr)0UL;
							for (int j = 1; j < array4.Length; j++)
							{
								uintPtr = new UIntPtr(Convert.ToUInt32((long)((ulong)num2 + (ulong)((long)array4[j]))));
								NAZMULEXE.ReadProcessMemory(this.pHandle, uintPtr, array, (UIntPtr)((ulong)((long)size)), IntPtr.Zero);
								num2 = BitConverter.ToUInt32(array, 0);
							}
							result = uintPtr;
						}
						else
						{
							int num3 = Convert.ToInt32(text2, 16);
							IntPtr value2 = IntPtr.Zero;
							bool flag14 = text.ToLower().Contains("base") || text.ToLower().Contains("main");
							if (flag14)
							{
								value2 = this.mainModule.BaseAddress;
							}
							else
							{
								bool flag15 = !text.ToLower().Contains("base") && !text.ToLower().Contains("main") && text.Contains("+");
								if (flag15)
								{
									string[] array6 = text.Split(new char[] { '+' });
									bool flag16 = !array6[0].ToLower().Contains(".dll") && !array6[0].ToLower().Contains(".exe") && !array6[0].ToLower().Contains(".bin");
									if (flag16)
									{
										string text6 = array6[0];
										bool flag17 = text6.Contains("0x");
										if (flag17)
										{
											text6 = text6.Replace("0x", "");
										}
										value2 = (IntPtr)int.Parse(text6, NumberStyles.HexNumber);
										goto IL_5A3;
									}
									try
									{
										value2 = this.modules[array6[0]];
										goto IL_5A3;
									}
									catch
									{
										Debug.WriteLine("Module " + array6[0] + " was not found in module list!");
										Debug.WriteLine("Modules: " + string.Join<KeyValuePair<string, IntPtr>>(",", this.modules));
										goto IL_5A3;
									}
								}
								value2 = this.modules[text.Split(new char[] { '+' })[0]];
							}
							IL_5A3:
							result = (UIntPtr)((ulong)((long)((int)value2 + num3)));
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003E08 File Offset: 0x00002008
		public bool WriteMemory(string code, string type, string write, string file = "", Encoding stringEncoding = null)
		{
			byte[] array = new byte[4];
			int num = 4;
			UIntPtr code2 = this.GetCode(code, file, 8);
			bool flag = type.ToLower() == "float";
			if (flag)
			{
				array = BitConverter.GetBytes(Convert.ToSingle(write));
				num = 4;
			}
			else
			{
				bool flag2 = type.ToLower() == "int";
				if (flag2)
				{
					array = BitConverter.GetBytes(Convert.ToInt32(write));
					num = 4;
				}
				else
				{
					bool flag3 = type.ToLower() == "byte";
					if (flag3)
					{
						array = new byte[] { Convert.ToByte(write, 16) };
						num = 1;
					}
					else
					{
						bool flag4 = type.ToLower() == "2bytes";
						if (flag4)
						{
							array = new byte[]
							{
								(byte)(Convert.ToInt32(write) % 256),
								(byte)(Convert.ToInt32(write) / 256)
							};
							num = 2;
						}
						else
						{
							bool flag5 = type.ToLower() == "bytes";
							if (flag5)
							{
								bool flag6 = write.Contains(",") || write.Contains(" ");
								if (flag6)
								{
									bool flag7 = write.Contains(",");
									string[] array2;
									if (flag7)
									{
										array2 = write.Split(new char[] { ',' });
									}
									else
									{
										array2 = write.Split(new char[] { ' ' });
									}
									int num2 = array2.Count<string>();
									array = new byte[num2];
									for (int i = 0; i < num2; i++)
									{
										array[i] = Convert.ToByte(array2[i], 16);
									}
									num = array2.Count<string>();
								}
								else
								{
									array = new byte[] { Convert.ToByte(write, 16) };
									num = 1;
								}
							}
							else
							{
								bool flag8 = type.ToLower() == "double";
								if (flag8)
								{
									array = BitConverter.GetBytes(Convert.ToDouble(write));
									num = 8;
								}
								else
								{
									bool flag9 = type.ToLower() == "long";
									if (flag9)
									{
										array = BitConverter.GetBytes(Convert.ToInt64(write));
										num = 8;
									}
									else
									{
										bool flag10 = type.ToLower() == "string";
										if (flag10)
										{
											bool flag11 = stringEncoding == null;
											if (flag11)
											{
												array = Encoding.UTF8.GetBytes(write);
											}
											else
											{
												array = stringEncoding.GetBytes(write);
											}
											num = array.Length;
										}
									}
								}
							}
						}
					}
				}
			}
			return NAZMULEXE.WriteProcessMemory(this.pHandle, code2, array, (UIntPtr)((ulong)((long)num)), IntPtr.Zero);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004058 File Offset: 0x00002258
		public bool IsAdmin()
		{
			bool result;
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
				result = windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
			}
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000409C File Offset: 0x0000229C
		public bool OpenProcess(int pid)
		{
			bool flag = !this.IsAdmin();
			if (flag)
			{
				Debug.WriteLine("WARNING: You are NOT running this program as admin! Visit https://discord.gg/emmWnPRrYX");
				NAZMULEXE.notify("WARNING: You are NOT running this program as admin! For More Help Visit https://discord.gg/emmWnPRrYX");
			}
			bool flag2 = pid <= 0;
			bool result;
			if (flag2)
			{
				Debug.WriteLine("ERROR: OpenProcess given proc ID 0.");
				result = false;
			}
			else
			{
				bool flag3 = this.theProc != null && this.theProc.Id == pid;
				if (flag3)
				{
					result = true;
				}
				else
				{
					try
					{
						this.theProc = Process.GetProcessById(pid);
						bool flag4 = this.theProc != null && !this.theProc.Responding;
						if (flag4)
						{
							Debug.WriteLine("ERROR: OpenProcess: Process is not responding or null.");
							result = false;
						}
						else
						{
							this.pHandle = NAZMULEXE.OpenProcess(2035711U, true, pid);
							Process.EnterDebugMode();
							bool flag5 = this.pHandle == IntPtr.Zero;
							if (flag5)
							{
								Debug.WriteLine("ERROR: OpenProcess has failed opening a handle to the target process (GetLastWin32ErrorCode: " + Marshal.GetLastWin32Error().ToString() + ")");
								Process.LeaveDebugMode();
								this.theProc = null;
								result = false;
							}
							else
							{
								this.mainModule = this.theProc.MainModule;
								this.GetModules();
								bool flag6;
								this.Is64Bit = Environment.Is64BitOperatingSystem && NAZMULEXE.IsWow64Process(this.pHandle, out flag6) && !flag6;
								string str = "Program is operating at Administrative level. Process #";
								Process process = this.theProc;
								Debug.WriteLine(str + ((process != null) ? process.ToString() : null) + " is open and modules are stored.");
								result = true;
							}
						}
					}
					catch
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004238 File Offset: 0x00002438
		public void GetModules()
		{
			if (this.theProc != null)
			{
				this.modules.Clear();
				foreach (object obj in this.theProc.Modules)
				{
					ProcessModule processModule = (ProcessModule)obj;
					bool flag = !string.IsNullOrEmpty(processModule.ModuleName) && !this.modules.ContainsKey(processModule.ModuleName);
					if (flag)
					{
						this.modules.Add(processModule.ModuleName, processModule.BaseAddress);
					}
				}
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000042F0 File Offset: 0x000024F0
		public Task<IEnumerable<long>> AoBScan2(string search, bool writable = false, bool executable = false, string file = "")
		{
			return this.AoBScan(0L, long.MaxValue, search, writable, executable, file);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004308 File Offset: 0x00002508
		public Task<IEnumerable<long>> AoBScan(long start, long end, string search, bool writable, bool executable, string file = "")
		{
			return this.AoBScanMultithreadedWithTasks(start, end, search, true, writable, executable, file);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000431C File Offset: 0x0000251C
		public bool ChangeProtection(string code, NAZMULEXE.MemoryProtection newProtection, out NAZMULEXE.MemoryProtection oldProtection, string file = "")
		{
			UIntPtr code2 = this.GetCode(code, file, 8);
			bool flag = code2 == UIntPtr.Zero || this.pHandle == IntPtr.Zero;
			bool result;
			if (flag)
			{
				oldProtection = (NAZMULEXE.MemoryProtection)0U;
				result = false;
			}
			else
			{
				result = NAZMULEXE.VirtualProtectEx(this.pHandle, code2, (IntPtr)(this.Is64Bit ? 8 : 4), newProtection, out oldProtection);
			}
			return result;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004380 File Offset: 0x00002580
		internal Task<IEnumerable<long>> AoBScan(string v)
		{
			NAZMULEXE.<AoBScan>d__36 <AoBScan>d__;
			<AoBScan>d__.<>t__builder = AsyncTaskMethodBuilder<IEnumerable<long>>.Create();
			<AoBScan>d__.<>1__state = -1;
			<AoBScan>d__.<>t__builder.Start<NAZMULEXE.<AoBScan>d__36>(ref <AoBScan>d__);
			return <AoBScan>d__.<>t__builder.Task;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000043BB File Offset: 0x000025BB
		internal void AobReplace(long id, string v)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000043BB File Offset: 0x000025BB
		internal bool SetProcess(string[] processName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000012 RID: 18
		private Dictionary<long, int> repeat = new Dictionary<long, int>();

		// Token: 0x04000013 RID: 19
		private bool _is64Bit;

		// Token: 0x04000014 RID: 20
		private Dictionary<string, IntPtr> modules = new Dictionary<string, IntPtr>();

		// Token: 0x04000015 RID: 21
		private ProcessModule mainModule;

		// Token: 0x04000016 RID: 22
		public Process theProc;

		// Token: 0x04000017 RID: 23
		private uint MEM_PRIVATE = 131072U;

		// Token: 0x04000018 RID: 24
		private uint MEM_IMAGE = 16777216U;

		// Token: 0x04000019 RID: 25
		public IntPtr pHandle;

		// Token: 0x0400001A RID: 26
		private int x;

		// Token: 0x02000007 RID: 7
		[Flags]
		public enum ThreadAccess
		{
			// Token: 0x0400001C RID: 28
			TERMINATE = 1,
			// Token: 0x0400001D RID: 29
			SUSPEND_RESUME = 2,
			// Token: 0x0400001E RID: 30
			GET_CONTEXT = 8,
			// Token: 0x0400001F RID: 31
			SET_CONTEXT = 16,
			// Token: 0x04000020 RID: 32
			SET_INFORMATION = 32,
			// Token: 0x04000021 RID: 33
			QUERY_INFORMATION = 64,
			// Token: 0x04000022 RID: 34
			SET_THREAD_TOKEN = 128,
			// Token: 0x04000023 RID: 35
			IMPERSONATE = 256,
			// Token: 0x04000024 RID: 36
			DIRECT_IMPERSONATION = 512
		}

		// Token: 0x02000008 RID: 8
		public struct MEMORY_BASIC_INFORMATION32
		{
			// Token: 0x04000025 RID: 37
			public UIntPtr BaseAddress;

			// Token: 0x04000026 RID: 38
			public UIntPtr AllocationBase;

			// Token: 0x04000027 RID: 39
			public uint AllocationProtect;

			// Token: 0x04000028 RID: 40
			public uint RegionSize;

			// Token: 0x04000029 RID: 41
			public uint State;

			// Token: 0x0400002A RID: 42
			public uint Protect;

			// Token: 0x0400002B RID: 43
			public uint Type;
		}

		// Token: 0x02000009 RID: 9
		public struct MEMORY_BASIC_INFORMATION64
		{
			// Token: 0x0400002C RID: 44
			public UIntPtr BaseAddress;

			// Token: 0x0400002D RID: 45
			public UIntPtr AllocationBase;

			// Token: 0x0400002E RID: 46
			public uint AllocationProtect;

			// Token: 0x0400002F RID: 47
			public uint __alignment1;

			// Token: 0x04000030 RID: 48
			public ulong RegionSize;

			// Token: 0x04000031 RID: 49
			public uint State;

			// Token: 0x04000032 RID: 50
			public uint Protect;

			// Token: 0x04000033 RID: 51
			public uint Type;

			// Token: 0x04000034 RID: 52
			public uint __alignment2;
		}

		// Token: 0x0200000A RID: 10
		[Flags]
		public enum MemoryProtection : uint
		{
			// Token: 0x04000036 RID: 54
			Execute = 16U,
			// Token: 0x04000037 RID: 55
			ExecuteRead = 32U,
			// Token: 0x04000038 RID: 56
			ExecuteReadWrite = 64U,
			// Token: 0x04000039 RID: 57
			ExecuteWriteCopy = 128U,
			// Token: 0x0400003A RID: 58
			NoAccess = 1U,
			// Token: 0x0400003B RID: 59
			ReadOnly = 2U,
			// Token: 0x0400003C RID: 60
			ReadWrite = 4U,
			// Token: 0x0400003D RID: 61
			WriteCopy = 8U,
			// Token: 0x0400003E RID: 62
			GuardModifierflag = 256U,
			// Token: 0x0400003F RID: 63
			NoCacheModifierflag = 512U,
			// Token: 0x04000040 RID: 64
			WriteCombineModifierflag = 1024U
		}

		// Token: 0x0200000B RID: 11
		public struct SYSTEM_INFO
		{
			// Token: 0x04000041 RID: 65
			public ushort processorArchitecture;

			// Token: 0x04000042 RID: 66
			private ushort reserved;

			// Token: 0x04000043 RID: 67
			public uint pageSize;

			// Token: 0x04000044 RID: 68
			public UIntPtr minimumApplicationAddress;

			// Token: 0x04000045 RID: 69
			public UIntPtr maximumApplicationAddress;

			// Token: 0x04000046 RID: 70
			public IntPtr activeProcessorMask;

			// Token: 0x04000047 RID: 71
			public uint numberOfProcessors;

			// Token: 0x04000048 RID: 72
			public uint processorType;

			// Token: 0x04000049 RID: 73
			public uint allocationGranularity;

			// Token: 0x0400004A RID: 74
			public ushort processorLevel;

			// Token: 0x0400004B RID: 75
			public ushort processorRevision;
		}

		// Token: 0x0200000C RID: 12
		public struct MEMORY_BASIC_INFORMATION
		{
			// Token: 0x0400004C RID: 76
			public UIntPtr BaseAddress;

			// Token: 0x0400004D RID: 77
			public UIntPtr AllocationBase;

			// Token: 0x0400004E RID: 78
			public uint AllocationProtect;

			// Token: 0x0400004F RID: 79
			public long RegionSize;

			// Token: 0x04000050 RID: 80
			public uint State;

			// Token: 0x04000051 RID: 81
			public uint Protect;

			// Token: 0x04000052 RID: 82
			public uint Type;
		}
	}
}
