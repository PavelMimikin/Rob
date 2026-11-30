using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct DocumentNameBlobHandle : IEquatable<System.Reflection.Metadata.DocumentNameBlobHandle>
	{
		private readonly int _heapOffset;

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		private DocumentNameBlobHandle(int heapOffset)
		{
			_heapOffset = 0;
		}

		internal static System.Reflection.Metadata.DocumentNameBlobHandle FromOffset(int heapOffset)
		{
			return default(System.Reflection.Metadata.DocumentNameBlobHandle);
		}

		public static implicit operator System.Reflection.Metadata.BlobHandle(System.Reflection.Metadata.DocumentNameBlobHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		public static explicit operator System.Reflection.Metadata.DocumentNameBlobHandle(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Metadata.DocumentNameBlobHandle);
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.DocumentNameBlobHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(System.Reflection.Metadata.DocumentNameBlobHandle left, System.Reflection.Metadata.DocumentNameBlobHandle right)
		{
			return false;
		}

		public static bool operator !=(System.Reflection.Metadata.DocumentNameBlobHandle left, System.Reflection.Metadata.DocumentNameBlobHandle right)
		{
			return false;
		}
	}
}
