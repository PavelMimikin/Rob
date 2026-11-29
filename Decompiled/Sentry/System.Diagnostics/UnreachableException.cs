using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
internal sealed class UnreachableException : Exception
{
	public UnreachableException()
	{
	}

	public UnreachableException(string? message)
	{
	}

	public UnreachableException(string? message, Exception? innerException)
	{
	}
}
