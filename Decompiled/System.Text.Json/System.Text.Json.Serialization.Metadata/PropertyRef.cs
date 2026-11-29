using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata;

internal readonly struct PropertyRef(ulong key, JsonPropertyInfo info, byte[] utf8PropertyName) : IEquatable<PropertyRef>
{
	public readonly ulong Key = 0uL;

	public readonly JsonPropertyInfo Info = null;

	public readonly byte[] Utf8PropertyName = null;

	public bool Equals(PropertyRef other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(ReadOnlySpan<byte> propertyName, ulong key)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ulong GetKey(ReadOnlySpan<byte> name)
	{
		return 0uL;
	}
}
