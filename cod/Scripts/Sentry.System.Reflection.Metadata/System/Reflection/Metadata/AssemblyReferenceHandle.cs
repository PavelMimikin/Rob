using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct AssemblyReferenceHandle : IEquatable<AssemblyReferenceHandle>
	{
		internal enum VirtualIndex
		{
			System_Runtime = 0,
			System_Runtime_InteropServices_WindowsRuntime = 1,
			System_ObjectModel = 2,
			System_Runtime_WindowsRuntime = 3,
			System_Runtime_WindowsRuntime_UI_Xaml = 4,
			System_Numerics_Vectors = 5,
			Count = 6
		}

		private const uint tokenType = 587202560u;

		private const byte tokenTypeSmall = 35;

		private readonly uint _value;

		internal uint Value
		{
			get
			{
				return 0u;
			}
		}

		private uint VToken
		{
			get
			{
				return 0u;
			}
		}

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

		internal int RowId
		{
			get
			{
				return 0;
			}
		}

		private AssemblyReferenceHandle(uint value)
		{
			_value = 0u;
		}

		internal static AssemblyReferenceHandle FromRowId(int rowId)
		{
			return default(AssemblyReferenceHandle);
		}

		internal static AssemblyReferenceHandle FromVirtualIndex(VirtualIndex virtualIndex)
		{
			return default(AssemblyReferenceHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(AssemblyReferenceHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(AssemblyReferenceHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator AssemblyReferenceHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(AssemblyReferenceHandle);
		}

		public static explicit operator AssemblyReferenceHandle(EntityHandle handle)
		{
			return default(AssemblyReferenceHandle);
		}

		public static bool operator ==(AssemblyReferenceHandle left, AssemblyReferenceHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(AssemblyReferenceHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(AssemblyReferenceHandle left, AssemblyReferenceHandle right)
		{
			return false;
		}
	}
}
