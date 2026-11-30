using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MemberReferenceHandle : IEquatable<MemberReferenceHandle>
	{
		private const uint tokenType = 167772160u;

		private const byte tokenTypeSmall = 10;

		private readonly int _rowId;

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		internal int RowId
		{
			get
			{
				return 0;
			}
		}

		private MemberReferenceHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static MemberReferenceHandle FromRowId(int rowId)
		{
			return default(MemberReferenceHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(MemberReferenceHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(MemberReferenceHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator MemberReferenceHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(MemberReferenceHandle);
		}

		public static explicit operator MemberReferenceHandle(EntityHandle handle)
		{
			return default(MemberReferenceHandle);
		}

		public static bool operator ==(MemberReferenceHandle left, MemberReferenceHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(MemberReferenceHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(MemberReferenceHandle left, MemberReferenceHandle right)
		{
			return false;
		}
	}
}
