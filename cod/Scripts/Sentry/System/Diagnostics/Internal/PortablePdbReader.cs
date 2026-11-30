using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class PortablePdbReader : IDisposable
	{
		private readonly Dictionary<string, System.Reflection.Metadata.MetadataReaderProvider> _cache;

		public void PopulateStackFrame(StackFrame frameInfo, MethodBase method, int IlOffset, out string fileName, out int row, out int column)
		{
			fileName = null;
			row = default(int);
			column = default(int);
		}

		private System.Reflection.Metadata.MetadataReader GetMetadataReader(string assemblyPath)
		{
			return null;
		}

		private static string GetPdbPath(string assemblyPath)
		{
			return null;
		}

		private static bool IsPortable(string pdbPath)
		{
			return false;
		}

		public void Dispose()
		{
		}
	}
}
