using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Cop
{
	[BinarySerializable]
	public class CopDefaultPresetStage
	{
		[CompilerGenerated]
		private readonly long _003CStartOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CopPresetDescription> _003CPresetFunc_003Ek__BackingField;

		public long StartOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CStartOffset_003Ek__BackingField;
			}
		}

		public Func<CopPresetDescription> PresetFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPresetFunc_003Ek__BackingField;
			}
		}

		public CopPresetDescription Preset
		{
			get
			{
				return null;
			}
		}

		public CopDefaultPresetStage(long startOffset, Func<CopPresetDescription> presetFunc)
		{
		}

		public static CopDefaultPresetStage New(long startOffset, CopPresetDescription preset)
		{
			return null;
		}
	}
}
