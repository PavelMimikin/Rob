using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct BlobContentId : IEquatable<System.Reflection.Metadata.BlobContentId>
	{
		private const int Size = 20;

		[CompilerGenerated]
		private readonly Guid _003CGuid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint _003CStamp_003Ek__BackingField;

		public Guid Guid
		{
			[CompilerGenerated]
			get
			{
				return _003CGuid_003Ek__BackingField;
			}
		}

		public uint Stamp
		{
			[CompilerGenerated]
			get
			{
				return _003CStamp_003Ek__BackingField;
			}
		}

		public bool IsDefault
		{
			get
			{
				return false;
			}
		}

		public BlobContentId(Guid guid, uint stamp)
		{
			_003CGuid_003Ek__BackingField = default(Guid);
			_003CStamp_003Ek__BackingField = 0u;
		}

		public BlobContentId(System.Collections.Immutable.ImmutableArray<byte> id)
		{
			_003CGuid_003Ek__BackingField = default(Guid);
			_003CStamp_003Ek__BackingField = 0u;
		}

		[NullableContext(1)]
		public BlobContentId(byte[] id)
		{
			_003CGuid_003Ek__BackingField = default(Guid);
			_003CStamp_003Ek__BackingField = 0u;
		}

		public static System.Reflection.Metadata.BlobContentId FromHash(System.Collections.Immutable.ImmutableArray<byte> hashCode)
		{
			return default(System.Reflection.Metadata.BlobContentId);
		}

		[NullableContext(1)]
		public static System.Reflection.Metadata.BlobContentId FromHash(byte[] hashCode)
		{
			return default(System.Reflection.Metadata.BlobContentId);
		}

		[NullableContext(1)]
		public static Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> GetTimeBasedProvider()
		{
			return null;
		}

		public bool Equals(System.Reflection.Metadata.BlobContentId other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(System.Reflection.Metadata.BlobContentId left, System.Reflection.Metadata.BlobContentId right)
		{
			return false;
		}

		public static bool operator !=(System.Reflection.Metadata.BlobContentId left, System.Reflection.Metadata.BlobContentId right)
		{
			return false;
		}
	}
}
