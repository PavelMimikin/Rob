using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct BlobContentId : IEquatable<BlobContentId>
{
	private const int Size = 20;

	public Guid Guid { get; } = default;

	public uint Stamp { get; } = 0u;

	public bool IsDefault => false;

	public BlobContentId(Guid guid, uint stamp)
	{
	}

	public BlobContentId(ImmutableArray<byte> id)
	{
	}

	public BlobContentId(byte[] id)
	{
	}

	public static BlobContentId FromHash(ImmutableArray<byte> hashCode)
	{
		return default;
	}

	public static BlobContentId FromHash(byte[] hashCode)
	{
		return default;
	}

	public static Func<IEnumerable<Blob>, BlobContentId> GetTimeBasedProvider()
	{
		return null;
	}

	public bool Equals(BlobContentId other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(BlobContentId left, BlobContentId right)
	{
		return false;
	}

	public static bool operator !=(BlobContentId left, BlobContentId right)
	{
		return false;
	}
}
