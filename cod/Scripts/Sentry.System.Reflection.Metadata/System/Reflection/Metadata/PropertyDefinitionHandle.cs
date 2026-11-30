using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct PropertyDefinitionHandle : IEquatable<PropertyDefinitionHandle>
	{
		private const uint tokenType = 385875968u;

		private const byte tokenTypeSmall = 23;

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

		private PropertyDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static PropertyDefinitionHandle FromRowId(int rowId)
		{
			return default(PropertyDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(PropertyDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(PropertyDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator PropertyDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(PropertyDefinitionHandle);
		}

		public static explicit operator PropertyDefinitionHandle(EntityHandle handle)
		{
			return default(PropertyDefinitionHandle);
		}

		public static bool operator ==(PropertyDefinitionHandle left, PropertyDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(PropertyDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(PropertyDefinitionHandle left, PropertyDefinitionHandle right)
		{
			return false;
		}
	}
}
