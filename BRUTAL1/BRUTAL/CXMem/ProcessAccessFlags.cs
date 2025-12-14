using System;

namespace CXMem
{
	// Token: 0x0200001F RID: 31
	[Flags]
	public enum ProcessAccessFlags
	{
		// Token: 0x0400009C RID: 156
		AllAccess = 2035711,
		// Token: 0x0400009D RID: 157
		CreateProcess = 128,
		// Token: 0x0400009E RID: 158
		CreateThread = 2,
		// Token: 0x0400009F RID: 159
		DupHandle = 64,
		// Token: 0x040000A0 RID: 160
		QueryInformation = 1024,
		// Token: 0x040000A1 RID: 161
		QueryLimitedInformation = 4096,
		// Token: 0x040000A2 RID: 162
		SetInformation = 512,
		// Token: 0x040000A3 RID: 163
		SetQuota = 256,
		// Token: 0x040000A4 RID: 164
		SuspendResume = 2048,
		// Token: 0x040000A5 RID: 165
		Terminate = 1,
		// Token: 0x040000A6 RID: 166
		VmOperation = 8,
		// Token: 0x040000A7 RID: 167
		VmRead = 16,
		// Token: 0x040000A8 RID: 168
		VmWrite = 32,
		// Token: 0x040000A9 RID: 169
		Synchronize = 1048576
	}
}
