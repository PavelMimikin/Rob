using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct BlobHandle : IEquatable<System.Reflection.Metadata.BlobHandle>
	{
		internal enum VirtualIndex : byte
		{
			Nil = 0,
			ContractPublicKeyToken = 1,
			ContractPublicKey = 2,
			AttributeUsage_AllowSingle = 3,
			AttributeUsage_AllowMultiple = 4,
			Count = 5
		}

		private readonly uint _value;

		internal const int TemplateParameterOffset_AttributeUsageTarget = 2;

		internal uint RawValue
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

		private ushort VirtualValue
		{
			get
			{
				return 0;
			}
		}

		private BlobHandle(uint value)
		{
			_value = 0u;
		}

		internal static System.Reflection.Metadata.BlobHandle FromOffset(int heapOffset)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal static System.Reflection.Metadata.BlobHandle FromVirtualIndex(VirtualIndex virtualIndex, ushort virtualValue)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		[NullableContext(1)]
		internal void SubstituteTemplateParameters(byte[] blob)
		{
		}

		public static implicit operator System.Reflection.Metadata.Handle(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static explicit operator System.Reflection.Metadata.BlobHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal int GetHeapOffset()
		{
			return 0;
		}

		internal VirtualIndex GetVirtualIndex()
		{
			return VirtualIndex.Nil;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.BlobHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(System.Reflection.Metadata.BlobHandle left, System.Reflection.Metadata.BlobHandle right)
		{
			return false;
		}

		public static bool operator !=(System.Reflection.Metadata.BlobHandle left, System.Reflection.Metadata.BlobHandle right)
		{
			return false;
		}
	}
}
