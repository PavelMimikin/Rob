using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct FieldDefinitionHandle : IEquatable<FieldDefinitionHandle>
	{
		private const uint tokenType = 67108864u;

		private const byte tokenTypeSmall = 4;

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

		private FieldDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static FieldDefinitionHandle FromRowId(int rowId)
		{
			return default(FieldDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(FieldDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(FieldDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator FieldDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(FieldDefinitionHandle);
		}

		public static explicit operator FieldDefinitionHandle(EntityHandle handle)
		{
			return default(FieldDefinitionHandle);
		}

		public static bool operator ==(FieldDefinitionHandle left, FieldDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(FieldDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(FieldDefinitionHandle left, FieldDefinitionHandle right)
		{
			return false;
		}
	}
}
