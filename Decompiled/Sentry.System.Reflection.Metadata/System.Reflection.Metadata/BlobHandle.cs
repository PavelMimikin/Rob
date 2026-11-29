namespace System.Reflection.Metadata;

internal readonly struct BlobHandle : IEquatable<BlobHandle>
{
	internal enum VirtualIndex : byte
	{
		Nil,
		ContractPublicKeyToken,
		ContractPublicKey,
		AttributeUsage_AllowSingle,
		AttributeUsage_AllowMultiple,
		Count
	}

	private readonly uint _value = 0u;

	internal const int TemplateParameterOffset_AttributeUsageTarget = 2;

	internal uint RawValue => 0u;

	public bool IsNil => false;

	internal bool IsVirtual => false;

	private ushort VirtualValue => 0;

	private BlobHandle(uint value)
	{
	}

	internal static BlobHandle FromOffset(int heapOffset)
	{
		return default;
	}

	internal static BlobHandle FromVirtualIndex(VirtualIndex virtualIndex, ushort virtualValue)
	{
		return default;
	}

	internal void SubstituteTemplateParameters(byte[] blob)
	{
	}

	public static implicit operator Handle(BlobHandle handle)
	{
		return default;
	}

	public static explicit operator BlobHandle(Handle handle)
	{
		return default;
	}

	internal int GetHeapOffset()
	{
		return 0;
	}

	internal VirtualIndex GetVirtualIndex()
	{
		return VirtualIndex.Nil;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(BlobHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(BlobHandle left, BlobHandle right)
	{
		return false;
	}

	public static bool operator !=(BlobHandle left, BlobHandle right)
	{
		return false;
	}
}
