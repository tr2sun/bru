using System;

namespace CXMem
{
	// Token: 0x02000020 RID: 32
	[Flags]
	public enum ThreadAccess
	{
		// Token: 0x040000AB RID: 171
		TERMINATE = 1,
		// Token: 0x040000AC RID: 172
		SUSPEND_RESUME = 2,
		// Token: 0x040000AD RID: 173
		GET_CONTEXT = 8,
		// Token: 0x040000AE RID: 174
		SET_CONTEXT = 16,
		// Token: 0x040000AF RID: 175
		SET_INFORMATION = 32,
		// Token: 0x040000B0 RID: 176
		QUERY_INFORMATION = 64,
		// Token: 0x040000B1 RID: 177
		SET_THREAD_TOKEN = 128,
		// Token: 0x040000B2 RID: 178
		IMPERSONATE = 256,
		// Token: 0x040000B3 RID: 179
		DIRECT_IMPERSONATION = 512
	}
}
