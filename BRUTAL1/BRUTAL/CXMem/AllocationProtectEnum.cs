using System;

namespace CXMem
{
	// Token: 0x02000021 RID: 33
	public enum AllocationProtectEnum : uint
	{
		// Token: 0x040000B5 RID: 181
		PAGE_EXECUTE = 16U,
		// Token: 0x040000B6 RID: 182
		PAGE_EXECUTE_READ = 32U,
		// Token: 0x040000B7 RID: 183
		PAGE_EXECUTE_READWRITE = 64U,
		// Token: 0x040000B8 RID: 184
		PAGE_EXECUTE_WRITECOPY = 128U,
		// Token: 0x040000B9 RID: 185
		PAGE_NOACCESS = 1U,
		// Token: 0x040000BA RID: 186
		PAGE_READONLY,
		// Token: 0x040000BB RID: 187
		PAGE_READWRITE = 4U,
		// Token: 0x040000BC RID: 188
		PAGE_WRITECOPY = 8U,
		// Token: 0x040000BD RID: 189
		PAGE_GUARD = 256U,
		// Token: 0x040000BE RID: 190
		PAGE_NOCACHE = 512U,
		// Token: 0x040000BF RID: 191
		PAGE_WRITECOMBINE = 1024U
	}
}
