using System;
using System.Windows.Forms;

namespace BRUTAL
{
	// Token: 0x02000061 RID: 97
	internal static class Program
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x0001B9F6 File Offset: 0x00019BF6
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form8());
		}
	}
}
