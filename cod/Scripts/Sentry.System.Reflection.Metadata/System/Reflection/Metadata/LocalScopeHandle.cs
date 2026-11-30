using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalScopeHandle : IEquatable<LocalScopeHandle>
	{
		private const uint tokenType = 838860800u;

		private const byte tokenTypeSmall = 50;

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

		private LocalScopeHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static LocalScopeHandle FromRowId(int rowId)
		{
			return default(LocalScopeHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(LocalScopeHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(LocalScopeHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator LocalScopeHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(LocalScopeHandle);
		}

		public static explicit operator LocalScopeHandle(EntityHandle handle)
		{
			return default(LocalScopeHandle);
		}

		public static bool operator ==(LocalScopeHandle left, LocalScopeHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(LocalScopeHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(LocalScopeHandle left, LocalScopeHandle right)
		{
			return false;
		}
	}
}
