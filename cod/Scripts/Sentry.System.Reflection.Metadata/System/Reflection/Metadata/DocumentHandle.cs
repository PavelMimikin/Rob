using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct DocumentHandle : IEquatable<System.Reflection.Metadata.DocumentHandle>
	{
		private const uint tokenType = 805306368u;

		private const byte tokenTypeSmall = 48;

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

		private DocumentHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static System.Reflection.Metadata.DocumentHandle FromRowId(int rowId)
		{
			return default(System.Reflection.Metadata.DocumentHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator System.Reflection.Metadata.DocumentHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(System.Reflection.Metadata.DocumentHandle);
		}

		public static explicit operator System.Reflection.Metadata.DocumentHandle(EntityHandle handle)
		{
			return default(System.Reflection.Metadata.DocumentHandle);
		}

		public static bool operator ==(System.Reflection.Metadata.DocumentHandle left, System.Reflection.Metadata.DocumentHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.DocumentHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(System.Reflection.Metadata.DocumentHandle left, System.Reflection.Metadata.DocumentHandle right)
		{
			return false;
		}
	}
}
