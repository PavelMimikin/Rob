using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct AssemblyFileHandle : IEquatable<AssemblyFileHandle>
	{
		private const uint tokenType = 637534208u;

		private const byte tokenTypeSmall = 38;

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

		private AssemblyFileHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static AssemblyFileHandle FromRowId(int rowId)
		{
			return default(AssemblyFileHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(AssemblyFileHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(AssemblyFileHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator AssemblyFileHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(AssemblyFileHandle);
		}

		public static explicit operator AssemblyFileHandle(EntityHandle handle)
		{
			return default(AssemblyFileHandle);
		}

		public static bool operator ==(AssemblyFileHandle left, AssemblyFileHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(AssemblyFileHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(AssemblyFileHandle left, AssemblyFileHandle right)
		{
			return false;
		}
	}
}
