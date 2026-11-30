using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[IsReadOnly]
	internal struct SectionLocation
	{
		[CompilerGenerated]
		private readonly int _003CRelativeVirtualAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPointerToRawData_003Ek__BackingField;

		public int RelativeVirtualAddress
		{
			[CompilerGenerated]
			get
			{
				return _003CRelativeVirtualAddress_003Ek__BackingField;
			}
		}

		public int PointerToRawData
		{
			[CompilerGenerated]
			get
			{
				return _003CPointerToRawData_003Ek__BackingField;
			}
		}

		public SectionLocation(int relativeVirtualAddress, int pointerToRawData)
		{
			_003CRelativeVirtualAddress_003Ek__BackingField = 0;
			_003CPointerToRawData_003Ek__BackingField = 0;
		}
	}
}
