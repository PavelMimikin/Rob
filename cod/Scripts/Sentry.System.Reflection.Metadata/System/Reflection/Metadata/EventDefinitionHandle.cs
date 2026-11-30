using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct EventDefinitionHandle : IEquatable<EventDefinitionHandle>
	{
		private const uint tokenType = 335544320u;

		private const byte tokenTypeSmall = 20;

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

		private EventDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static EventDefinitionHandle FromRowId(int rowId)
		{
			return default(EventDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(EventDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(EventDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator EventDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(EventDefinitionHandle);
		}

		public static explicit operator EventDefinitionHandle(EntityHandle handle)
		{
			return default(EventDefinitionHandle);
		}

		public static bool operator ==(EventDefinitionHandle left, EventDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(EventDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(EventDefinitionHandle left, EventDefinitionHandle right)
		{
			return false;
		}
	}
}
