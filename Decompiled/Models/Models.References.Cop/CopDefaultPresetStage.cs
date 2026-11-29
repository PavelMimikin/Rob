using System;
using References.Attributes;

namespace Models.References.Cop;

[BinarySerializable]
public class CopDefaultPresetStage
{
	public long StartOffset { get; }

	public Func<CopPresetDescription> PresetFunc { get; }

	public CopPresetDescription Preset => null;

	public CopDefaultPresetStage(long startOffset, Func<CopPresetDescription> presetFunc)
	{
	}

	public static CopDefaultPresetStage New(long startOffset, CopPresetDescription preset)
	{
		return null;
	}
}
