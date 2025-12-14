using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace BRUTAL.Properties
{
	// Token: 0x02000063 RID: 99
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.14.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0001BA58 File Offset: 0x00019C58
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x04000390 RID: 912
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
