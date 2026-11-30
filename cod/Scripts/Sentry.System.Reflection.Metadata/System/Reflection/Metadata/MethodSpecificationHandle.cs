using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodSpecificationHandle : IEquatable<MethodSpecificationHandle>
	{
		private const uint tokenType = 721420288u;

		private const byte tokenTypeSmall = 43;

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

		private MethodSpecificationHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static MethodSpecificationHandle FromRowId(int rowId)
		{
			return default(MethodSpecificationHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(MethodSpecificationHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(MethodSpecificationHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator MethodSpecificationHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(MethodSpecificationHandle);
		}

		public static explicit operator MethodSpecificationHandle(EntityHandle handle)
		{
			return default(MethodSpecificationHandle);
		}

		public static bool operator ==(MethodSpecificationHandle left, MethodSpecificationHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(MethodSpecificationHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(MethodSpecificationHandle left, MethodSpecificationHandle right)
		{
			return false;
		}
	}
}
