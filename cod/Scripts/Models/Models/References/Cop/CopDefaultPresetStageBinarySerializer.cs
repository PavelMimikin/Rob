using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Cop
{
	public static class CopDefaultPresetStageBinarySerializer
	{
		public static void WriteCopDefaultPresetStage(this IBinaryWriteStream stream0, CopDefaultPresetStage value)
		{
		}

		public static bool TryReadCopDefaultPresetStage(this IBinaryReadStream stream0, ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum, out CopDefaultPresetStage value0)
		{
			value0 = null;
			return false;
		}
	}
}
