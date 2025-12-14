using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Costura
{
	// Token: 0x02000064 RID: 100
	[CompilerGenerated]
	internal static class AssemblyLoader
	{
		// Token: 0x060001CD RID: 461 RVA: 0x0001BA7D File Offset: 0x00019C7D
		private static string CultureToString(CultureInfo culture)
		{
			if (culture == null)
			{
				return string.Empty;
			}
			return culture.Name;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001BA90 File Offset: 0x00019C90
		private static Assembly ReadExistingAssembly(AssemblyName name)
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			Assembly[] assemblies = currentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				AssemblyName name2 = assembly.GetName();
				if (string.Equals(name2.Name, name.Name, StringComparison.InvariantCultureIgnoreCase) && string.Equals(AssemblyLoader.CultureToString(name2.CultureInfo), AssemblyLoader.CultureToString(name.CultureInfo), StringComparison.InvariantCultureIgnoreCase))
				{
					return assembly;
				}
			}
			return null;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0001BB00 File Offset: 0x00019D00
		private static string GetAssemblyResourceName(AssemblyName requestedAssemblyName)
		{
			string text = requestedAssemblyName.Name.ToLowerInvariant();
			if (requestedAssemblyName.CultureInfo != null && !string.IsNullOrEmpty(requestedAssemblyName.CultureInfo.Name))
			{
				text = (AssemblyLoader.CultureToString(requestedAssemblyName.CultureInfo) + "." + text).ToLowerInvariant();
			}
			return text;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0001BB50 File Offset: 0x00019D50
		private static void CopyTo(Stream source, Stream destination)
		{
			byte[] array = new byte[81920];
			int count;
			while ((count = source.Read(array, 0, array.Length)) != 0)
			{
				destination.Write(array, 0, count);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0001BB84 File Offset: 0x00019D84
		private static Stream LoadStream(string fullName)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (fullName.EndsWith(".compressed"))
			{
				using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(fullName))
				{
					using (DeflateStream deflateStream = new DeflateStream(manifestResourceStream, CompressionMode.Decompress))
					{
						MemoryStream memoryStream = new MemoryStream();
						AssemblyLoader.CopyTo(deflateStream, memoryStream);
						memoryStream.Position = 0L;
						return memoryStream;
					}
				}
			}
			return executingAssembly.GetManifestResourceStream(fullName);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001BC08 File Offset: 0x00019E08
		private static Stream LoadStream(Dictionary<string, string> resourceNames, string name)
		{
			string fullName;
			if (resourceNames.TryGetValue(name, out fullName))
			{
				return AssemblyLoader.LoadStream(fullName);
			}
			return null;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001BC28 File Offset: 0x00019E28
		private static byte[] ReadStream(Stream stream)
		{
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			return array;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0001BC50 File Offset: 0x00019E50
		private static Assembly ReadFromEmbeddedResources(Dictionary<string, string> assemblyNames, Dictionary<string, string> symbolNames, AssemblyName requestedAssemblyName)
		{
			string assemblyResourceName = AssemblyLoader.GetAssemblyResourceName(requestedAssemblyName);
			byte[] rawAssembly;
			using (Stream stream = AssemblyLoader.LoadStream(assemblyNames, assemblyResourceName))
			{
				if (stream == null)
				{
					return null;
				}
				rawAssembly = AssemblyLoader.ReadStream(stream);
			}
			using (Stream stream2 = AssemblyLoader.LoadStream(symbolNames, assemblyResourceName))
			{
				if (stream2 != null)
				{
					byte[] rawSymbolStore = AssemblyLoader.ReadStream(stream2);
					return Assembly.Load(rawAssembly, rawSymbolStore);
				}
			}
			return Assembly.Load(rawAssembly);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0001BCDC File Offset: 0x00019EDC
		public static Assembly ResolveAssembly(object sender, ResolveEventArgs e)
		{
			string name = e.Name;
			AssemblyName assemblyName = new AssemblyName(name);
			object obj = AssemblyLoader.nullCacheLock;
			lock (obj)
			{
				if (AssemblyLoader.nullCache.ContainsKey(name))
				{
					return null;
				}
			}
			Assembly assembly = AssemblyLoader.ReadExistingAssembly(assemblyName);
			if (assembly != null)
			{
				return assembly;
			}
			assembly = AssemblyLoader.ReadFromEmbeddedResources(AssemblyLoader.assemblyNames, AssemblyLoader.symbolNames, assemblyName);
			if (assembly == null)
			{
				object obj2 = AssemblyLoader.nullCacheLock;
				lock (obj2)
				{
					AssemblyLoader.nullCache[name] = true;
				}
				if ((assemblyName.Flags & AssemblyNameFlags.Retargetable) != AssemblyNameFlags.None)
				{
					assembly = Assembly.Load(assemblyName);
				}
			}
			return assembly;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001BDAC File Offset: 0x00019FAC
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyLoader()
		{
			AssemblyLoader.assemblyNames.Add("aqua", "costura.aqua.dll.compressed");
			AssemblyLoader.assemblyNames.Add("aqua.newtonsoft.json", "costura.aqua.newtonsoft.json.dll.compressed");
			AssemblyLoader.assemblyNames.Add("costura", "costura.costura.dll.compressed");
			AssemblyLoader.symbolNames.Add("costura", "costura.costura.pdb.compressed");
			AssemblyLoader.assemblyNames.Add("guna.ui2", "costura.guna.ui2.dll.compressed");
			AssemblyLoader.assemblyNames.Add("microsoft.bcl.asyncinterfaces", "costura.microsoft.bcl.asyncinterfaces.dll.compressed");
			AssemblyLoader.assemblyNames.Add("newtonsoft.json", "costura.newtonsoft.json.dll.compressed");
			AssemblyLoader.assemblyNames.Add("remote.linq", "costura.remote.linq.dll.compressed");
			AssemblyLoader.assemblyNames.Add("remote.linq.newtonsoft.json", "costura.remote.linq.newtonsoft.json.dll.compressed");
			AssemblyLoader.assemblyNames.Add("system.numerics.vectors", "costura.system.numerics.vectors.dll.compressed");
			AssemblyLoader.assemblyNames.Add("system.runtime.compilerservices.unsafe", "costura.system.runtime.compilerservices.unsafe.dll.compressed");
			AssemblyLoader.assemblyNames.Add("system.threading.tasks.extensions", "costura.system.threading.tasks.extensions.dll.compressed");
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001BED4 File Offset: 0x0001A0D4
		public static void Attach(bool subscribe)
		{
			if (Interlocked.Exchange(ref AssemblyLoader.isAttached, 1) == 1)
			{
				return;
			}
			if (subscribe)
			{
				AppDomain currentDomain = AppDomain.CurrentDomain;
				AppDomain appDomain = currentDomain;
				ResolveEventHandler value;
				if ((value = AssemblyLoader.<>O.<0>__ResolveAssembly) == null)
				{
					value = (AssemblyLoader.<>O.<0>__ResolveAssembly = new ResolveEventHandler(AssemblyLoader.ResolveAssembly));
				}
				appDomain.AssemblyResolve += value;
			}
		}

		// Token: 0x04000391 RID: 913
		private static object nullCacheLock = new object();

		// Token: 0x04000392 RID: 914
		private static Dictionary<string, bool> nullCache = new Dictionary<string, bool>();

		// Token: 0x04000393 RID: 915
		private static Dictionary<string, string> assemblyNames = new Dictionary<string, string>();

		// Token: 0x04000394 RID: 916
		private static Dictionary<string, string> symbolNames = new Dictionary<string, string>();

		// Token: 0x04000395 RID: 917
		private static int isAttached;

		// Token: 0x02000065 RID: 101
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000396 RID: 918
			public static ResolveEventHandler <0>__ResolveAssembly;
		}
	}
}
