using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[IsReadOnly]
	internal struct PropertyRef : IEquatable<PropertyRef>
	{
		public readonly ulong Key;

		public readonly JsonPropertyInfo Info;

		public readonly byte[] Utf8PropertyName;

		public PropertyRef(ulong key, JsonPropertyInfo info, byte[] utf8PropertyName)
		{
			Key = 0uL;
			Info = null;
			Utf8PropertyName = null;
		}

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
}
