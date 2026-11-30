using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GenericParameterConstraintHandle : IEquatable<GenericParameterConstraintHandle>
	{
		private const uint tokenType = 738197504u;

		private const byte tokenTypeSmall = 44;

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

		private GenericParameterConstraintHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static GenericParameterConstraintHandle FromRowId(int rowId)
		{
			return default(GenericParameterConstraintHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(GenericParameterConstraintHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(GenericParameterConstraintHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator GenericParameterConstraintHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(GenericParameterConstraintHandle);
		}

		public static explicit operator GenericParameterConstraintHandle(EntityHandle handle)
		{
			return default(GenericParameterConstraintHandle);
		}

		public static bool operator ==(GenericParameterConstraintHandle left, GenericParameterConstraintHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(GenericParameterConstraintHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(GenericParameterConstraintHandle left, GenericParameterConstraintHandle right)
		{
			return false;
		}
	}
}
