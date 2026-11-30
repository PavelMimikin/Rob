using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	internal sealed class DebugMetadataHeader
	{
		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<byte> _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.Metadata.MethodDefinitionHandle _003CEntryPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIdStartOffset_003Ek__BackingField;

		public System.Collections.Immutable.ImmutableArray<byte> Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public System.Reflection.Metadata.MethodDefinitionHandle EntryPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CEntryPoint_003Ek__BackingField;
			}
		}

		public int IdStartOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CIdStartOffset_003Ek__BackingField;
			}
		}

		internal DebugMetadataHeader(System.Collections.Immutable.ImmutableArray<byte> id, System.Reflection.Metadata.MethodDefinitionHandle entryPoint, int idStartOffset)
		{
		}
	}
}
