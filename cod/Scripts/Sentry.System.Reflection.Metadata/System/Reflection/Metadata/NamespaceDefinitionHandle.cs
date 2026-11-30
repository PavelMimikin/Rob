using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct NamespaceDefinitionHandle : IEquatable<NamespaceDefinitionHandle>
	{
		private readonly uint _value;

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		internal bool IsVirtual
		{
			get
			{
				return false;
			}
		}

		internal bool HasFullName
		{
			get
			{
				return false;
			}
		}

		private NamespaceDefinitionHandle(uint value)
		{
			_value = 0u;
		}

		internal static NamespaceDefinitionHandle FromFullNameOffset(int stringHeapOffset)
		{
			return default(NamespaceDefinitionHandle);
		}

		internal static NamespaceDefinitionHandle FromVirtualIndex(uint virtualIndex)
		{
			return default(NamespaceDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(NamespaceDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static explicit operator NamespaceDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(NamespaceDefinitionHandle);
		}

		internal int GetHeapOffset()
		{
			return 0;
		}

		internal StringHandle GetFullName()
		{
			return default(StringHandle);
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(NamespaceDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(NamespaceDefinitionHandle left, NamespaceDefinitionHandle right)
		{
			return false;
		}

		public static bool operator !=(NamespaceDefinitionHandle left, NamespaceDefinitionHandle right)
		{
			return false;
		}
	}
}
