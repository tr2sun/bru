using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace BRUTAL.Properties
{
	// Token: 0x02000062 RID: 98
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x000043F6 File Offset: 0x000025F6
		internal Resources()
		{
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0001BA10 File Offset: 0x00019C10
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					ResourceManager resourceManager = new ResourceManager("BRUTAL.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0001BA49 File Offset: 0x00019C49
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0001BA50 File Offset: 0x00019C50
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x0400038E RID: 910
		private static ResourceManager resourceMan;

		// Token: 0x0400038F RID: 911
		private static CultureInfo resourceCulture;
	}
}
