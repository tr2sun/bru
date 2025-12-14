using System;

namespace NAZMUL
{
	// Token: 0x02000012 RID: 18
	internal struct MemoryRegionResult
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00004ACE File Offset: 0x00002CCE
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00004AD6 File Offset: 0x00002CD6
		public UIntPtr CurrentBaseAddress { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00004ADF File Offset: 0x00002CDF
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00004AE7 File Offset: 0x00002CE7
		public long RegionSize { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00004AF0 File Offset: 0x00002CF0
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00004AF8 File Offset: 0x00002CF8
		public UIntPtr RegionBase { get; set; }
	}
}
