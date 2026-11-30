using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeLayout
	{
		private readonly int _size;

		private readonly int _packingSize;

		public int Size
		{
			get
			{
				return 0;
			}
		}

		public int PackingSize
		{
			get
			{
				return 0;
			}
		}

		public bool IsDefault
		{
			get
			{
				return false;
			}
		}

		public TypeLayout(int size, int packingSize)
		{
			_size = 0;
			_packingSize = 0;
		}
	}
}
