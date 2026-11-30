using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct InterfaceImplementationHandle : IEquatable<InterfaceImplementationHandle>
	{
		private const uint tokenType = 150994944u;

		private const byte tokenTypeSmall = 9;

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

		internal InterfaceImplementationHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static InterfaceImplementationHandle FromRowId(int rowId)
		{
			return default(InterfaceImplementationHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(InterfaceImplementationHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(InterfaceImplementationHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator InterfaceImplementationHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(InterfaceImplementationHandle);
		}

		public static explicit operator InterfaceImplementationHandle(EntityHandle handle)
		{
			return default(InterfaceImplementationHandle);
		}

		public static bool operator ==(InterfaceImplementationHandle left, InterfaceImplementationHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(InterfaceImplementationHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(InterfaceImplementationHandle left, InterfaceImplementationHandle right)
		{
			return false;
		}
	}
}
