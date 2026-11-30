using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeSpecificationHandle : IEquatable<TypeSpecificationHandle>
	{
		private const uint tokenType = 452984832u;

		private const byte tokenTypeSmall = 27;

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

		private TypeSpecificationHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static TypeSpecificationHandle FromRowId(int rowId)
		{
			return default(TypeSpecificationHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(TypeSpecificationHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(TypeSpecificationHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator TypeSpecificationHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(TypeSpecificationHandle);
		}

		public static explicit operator TypeSpecificationHandle(EntityHandle handle)
		{
			return default(TypeSpecificationHandle);
		}

		public static bool operator ==(TypeSpecificationHandle left, TypeSpecificationHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(TypeSpecificationHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(TypeSpecificationHandle left, TypeSpecificationHandle right)
		{
			return false;
		}
	}
}
