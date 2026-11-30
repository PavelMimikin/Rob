using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[IsReadOnly]
	internal struct DebugDirectoryEntry
	{
		internal const int Size = 28;

		[CompilerGenerated]
		private readonly uint _003CStamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMajorVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMinorVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DebugDirectoryEntryType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDataSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDataRelativeVirtualAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDataPointer_003Ek__BackingField;

		public uint Stamp
		{
			[CompilerGenerated]
			get
			{
				return _003CStamp_003Ek__BackingField;
			}
		}

		public ushort MajorVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMajorVersion_003Ek__BackingField;
			}
		}

		public ushort MinorVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMinorVersion_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DebugDirectoryEntryType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public int DataSize
		{
			[CompilerGenerated]
			get
			{
				return _003CDataSize_003Ek__BackingField;
			}
		}

		public int DataRelativeVirtualAddress
		{
			[CompilerGenerated]
			get
			{
				return _003CDataRelativeVirtualAddress_003Ek__BackingField;
			}
		}

		public int DataPointer
		{
			[CompilerGenerated]
			get
			{
				return _003CDataPointer_003Ek__BackingField;
			}
		}

		public bool IsPortableCodeView
		{
			get
			{
				return false;
			}
		}

		public DebugDirectoryEntry(uint stamp, ushort majorVersion, ushort minorVersion, System.Reflection.PortableExecutable.DebugDirectoryEntryType type, int dataSize, int dataRelativeVirtualAddress, int dataPointer)
		{
			_003CStamp_003Ek__BackingField = 0u;
			_003CMajorVersion_003Ek__BackingField = 0;
			_003CMinorVersion_003Ek__BackingField = 0;
			_003CType_003Ek__BackingField = System.Reflection.PortableExecutable.DebugDirectoryEntryType.Unknown;
			_003CDataSize_003Ek__BackingField = 0;
			_003CDataRelativeVirtualAddress_003Ek__BackingField = 0;
			_003CDataPointer_003Ek__BackingField = 0;
		}
	}
}
