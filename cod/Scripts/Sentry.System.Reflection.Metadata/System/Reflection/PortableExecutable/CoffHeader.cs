using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	internal sealed class CoffHeader
	{
		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Machine _003CMachine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly short _003CNumberOfSections_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTimeDateStamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPointerToSymbolTable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNumberOfSymbols_003Ek__BackingField;

		[CompilerGenerated]
		private readonly short _003CSizeOfOptionalHeader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Characteristics _003CCharacteristics_003Ek__BackingField;

		internal const int Size = 20;

		public System.Reflection.PortableExecutable.Machine Machine
		{
			[CompilerGenerated]
			get
			{
				return _003CMachine_003Ek__BackingField;
			}
		}

		public short NumberOfSections
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberOfSections_003Ek__BackingField;
			}
		}

		public int TimeDateStamp
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeDateStamp_003Ek__BackingField;
			}
		}

		public int PointerToSymbolTable
		{
			[CompilerGenerated]
			get
			{
				return _003CPointerToSymbolTable_003Ek__BackingField;
			}
		}

		public int NumberOfSymbols
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberOfSymbols_003Ek__BackingField;
			}
		}

		public short SizeOfOptionalHeader
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfOptionalHeader_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.Characteristics Characteristics
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacteristics_003Ek__BackingField;
			}
		}

		internal CoffHeader(ref System.Reflection.PortableExecutable.PEBinaryReader reader)
		{
		}
	}
}
