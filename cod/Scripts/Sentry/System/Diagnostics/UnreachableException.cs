using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Diagnostics
{
	[NullableContext(2)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class UnreachableException : Exception
	{
		public UnreachableException()
		{
		}

		public UnreachableException(string message)
		{
		}

		public UnreachableException(string message, Exception innerException)
		{
		}
	}
}
