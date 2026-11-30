using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct SectionHeader
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CVirtualSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CVirtualAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSizeOfRawData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPointerToRawData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPointerToRelocations_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPointerToLineNumbers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CNumberOfRelocations_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CNumberOfLineNumbers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.SectionCharacteristics _003CSectionCharacteristics_003Ek__BackingField;

		internal const int NameSize = 8;

		internal const int Size = 40;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public int VirtualSize
		{
			[CompilerGenerated]
			get
			{
				return _003CVirtualSize_003Ek__BackingField;
			}
		}

		public int VirtualAddress
		{
			[CompilerGenerated]
			get
			{
				return _003CVirtualAddress_003Ek__BackingField;
			}
		}

		public int SizeOfRawData
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfRawData_003Ek__BackingField;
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

		public int PointerToRelocations
		{
			[CompilerGenerated]
			get
			{
				return _003CPointerToRelocations_003Ek__BackingField;
			}
		}

		public int PointerToLineNumbers
		{
			[CompilerGenerated]
			get
			{
				return _003CPointerToLineNumbers_003Ek__BackingField;
			}
		}

		public ushort NumberOfRelocations
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberOfRelocations_003Ek__BackingField;
			}
		}

		public ushort NumberOfLineNumbers
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberOfLineNumbers_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.SectionCharacteristics SectionCharacteristics
		{
			[CompilerGenerated]
			get
			{
				return _003CSectionCharacteristics_003Ek__BackingField;
			}
		}

		internal SectionHeader(ref System.Reflection.PortableExecutable.PEBinaryReader reader)
		{
			_003CName_003Ek__BackingField = null;
			_003CVirtualSize_003Ek__BackingField = 0;
			_003CVirtualAddress_003Ek__BackingField = 0;
			_003CSizeOfRawData_003Ek__BackingField = 0;
			_003CPointerToRawData_003Ek__BackingField = 0;
			_003CPointerToRelocations_003Ek__BackingField = 0;
			_003CPointerToLineNumbers_003Ek__BackingField = 0;
			_003CNumberOfRelocations_003Ek__BackingField = 0;
			_003CNumberOfLineNumbers_003Ek__BackingField = 0;
			_003CSectionCharacteristics_003Ek__BackingField = System.Reflection.PortableExecutable.SectionCharacteristics.TypeReg;
		}
	}
}
