using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeReferenceHandle : IEquatable<TypeReferenceHandle>
	{
		private const uint tokenType = 16777216u;

		private const byte tokenTypeSmall = 1;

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

		private TypeReferenceHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static TypeReferenceHandle FromRowId(int rowId)
		{
			return default(TypeReferenceHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(TypeReferenceHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(TypeReferenceHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator TypeReferenceHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(TypeReferenceHandle);
		}

		public static explicit operator TypeReferenceHandle(EntityHandle handle)
		{
			return default(TypeReferenceHandle);
		}

		public static bool operator ==(TypeReferenceHandle left, TypeReferenceHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(TypeReferenceHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(TypeReferenceHandle left, TypeReferenceHandle right)
		{
			return false;
		}
	}
}
