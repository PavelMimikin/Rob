using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal struct StreamHeader
	{
		internal uint Offset;

		internal int Size;

		[Nullable(1)]
		internal string Name;
	}
}
