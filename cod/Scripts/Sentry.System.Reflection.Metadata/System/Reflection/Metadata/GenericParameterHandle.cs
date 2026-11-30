using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GenericParameterHandle : IEquatable<GenericParameterHandle>
	{
		private const uint tokenType = 704643072u;

		private const byte tokenTypeSmall = 42;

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

		private GenericParameterHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static GenericParameterHandle FromRowId(int rowId)
		{
			return default(GenericParameterHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(GenericParameterHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(GenericParameterHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator GenericParameterHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(GenericParameterHandle);
		}

		public static explicit operator GenericParameterHandle(EntityHandle handle)
		{
			return default(GenericParameterHandle);
		}

		public static bool operator ==(GenericParameterHandle left, GenericParameterHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(GenericParameterHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(GenericParameterHandle left, GenericParameterHandle right)
		{
			return false;
		}
	}
}
