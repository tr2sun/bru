using System;

namespace BRUTAL
{
	// Token: 0x02000035 RID: 53
	public class AuthResponse
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00006296 File Offset: 0x00004496
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000629E File Offset: 0x0000449E
		public bool success { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000062A7 File Offset: 0x000044A7
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000062AF File Offset: 0x000044AF
		public string message { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000062B8 File Offset: 0x000044B8
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x000062C0 File Offset: 0x000044C0
		public string plan { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000062C9 File Offset: 0x000044C9
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000062D1 File Offset: 0x000044D1
		public string expires_at { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000062DA File Offset: 0x000044DA
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000062E2 File Offset: 0x000044E2
		public bool lifetime { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000062EB File Offset: 0x000044EB
		// (set) Token: 0x060000CC RID: 204 RVA: 0x000062F3 File Offset: 0x000044F3
		public string note { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000062FC File Offset: 0x000044FC
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00006304 File Offset: 0x00004504
		public string license_key { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000630D File Offset: 0x0000450D
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00006315 File Offset: 0x00004515
		public string device_id { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000631E File Offset: 0x0000451E
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00006326 File Offset: 0x00004526
		public string device_name { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000632F File Offset: 0x0000452F
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00006337 File Offset: 0x00004537
		public string activated_at { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00006340 File Offset: 0x00004540
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006348 File Offset: 0x00004548
		public string app_id { get; set; }
	}
}
