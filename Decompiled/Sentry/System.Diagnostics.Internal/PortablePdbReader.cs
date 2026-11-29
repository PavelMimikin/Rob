using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;

namespace System.Diagnostics.Internal;

internal class PortablePdbReader : IDisposable
{
	private readonly Dictionary<string, MetadataReaderProvider> _cache;

	public void PopulateStackFrame(StackFrame frameInfo, MethodBase method, int IlOffset, out string fileName, out int row, out int column)
	{
		fileName = null;
		row = default;
		column = default;
	}

	private MetadataReader GetMetadataReader(string assemblyPath)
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
