using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance;

[DebuggerDisplay("{ToString(),raw}")]
public sealed class Box<T> where T : struct
{
	private Box()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Box<T> GetFrom(object obj)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Box<T> DangerousGetFrom(object obj)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryGetFrom(object obj, [NotNullWhen(true)] out Box<T>? box)
	{
		box = null;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator T(Box<T> box)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Box<T>(T value)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static void ThrowInvalidCastExceptionForGetFrom()
	{
	}
}
