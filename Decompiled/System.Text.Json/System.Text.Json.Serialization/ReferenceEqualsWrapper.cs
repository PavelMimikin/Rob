using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization;

internal readonly struct ReferenceEqualsWrapper(object obj) : IEquatable<ReferenceEqualsWrapper>
{
	private readonly object _object = null;

	public override bool Equals([NotNullWhen(true)] object obj)
	{
		return false;
	}

	public bool Equals(ReferenceEqualsWrapper obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
