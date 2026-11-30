using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct AssemblyDefinitionHandle : IEquatable<AssemblyDefinitionHandle>
	{
		private const uint tokenType = 536870912u;

		private const byte tokenTypeSmall = 32;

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

		internal AssemblyDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static AssemblyDefinitionHandle FromRowId(int rowId)
		{
			return default(AssemblyDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(AssemblyDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(AssemblyDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator AssemblyDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(AssemblyDefinitionHandle);
		}

		public static explicit operator AssemblyDefinitionHandle(EntityHandle handle)
		{
			return default(AssemblyDefinitionHandle);
		}

		public static bool operator ==(AssemblyDefinitionHandle left, AssemblyDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(AssemblyDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(AssemblyDefinitionHandle left, AssemblyDefinitionHandle right)
		{
			return false;
		}
	}
}
