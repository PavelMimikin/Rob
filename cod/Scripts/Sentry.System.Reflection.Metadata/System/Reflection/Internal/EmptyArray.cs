using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal static class EmptyArray<T>
	{
		[Nullable(1)]
		internal static readonly T[] Instance;
	}
}
