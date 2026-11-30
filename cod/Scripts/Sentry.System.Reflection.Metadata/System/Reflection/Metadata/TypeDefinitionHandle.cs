using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeDefinitionHandle : IEquatable<TypeDefinitionHandle>
	{
		private const uint tokenType = 33554432u;

		private const byte tokenTypeSmall = 2;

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

		private TypeDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static TypeDefinitionHandle FromRowId(int rowId)
		{
			return default(TypeDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(TypeDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(TypeDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator TypeDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(TypeDefinitionHandle);
		}

		public static explicit operator TypeDefinitionHandle(EntityHandle handle)
		{
			return default(TypeDefinitionHandle);
		}

		public static bool operator ==(TypeDefinitionHandle left, TypeDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(TypeDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(TypeDefinitionHandle left, TypeDefinitionHandle right)
		{
			return false;
		}
	}
}
