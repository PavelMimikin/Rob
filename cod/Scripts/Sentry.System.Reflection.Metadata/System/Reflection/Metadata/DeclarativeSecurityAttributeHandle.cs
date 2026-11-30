using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct DeclarativeSecurityAttributeHandle : IEquatable<DeclarativeSecurityAttributeHandle>
	{
		private const uint tokenType = 234881024u;

		private const byte tokenTypeSmall = 14;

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

		private DeclarativeSecurityAttributeHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static DeclarativeSecurityAttributeHandle FromRowId(int rowId)
		{
			return default(DeclarativeSecurityAttributeHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(DeclarativeSecurityAttributeHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(DeclarativeSecurityAttributeHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator DeclarativeSecurityAttributeHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(DeclarativeSecurityAttributeHandle);
		}

		public static explicit operator DeclarativeSecurityAttributeHandle(EntityHandle handle)
		{
			return default(DeclarativeSecurityAttributeHandle);
		}

		public static bool operator ==(DeclarativeSecurityAttributeHandle left, DeclarativeSecurityAttributeHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(DeclarativeSecurityAttributeHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(DeclarativeSecurityAttributeHandle left, DeclarativeSecurityAttributeHandle right)
		{
			return false;
		}
	}
}
