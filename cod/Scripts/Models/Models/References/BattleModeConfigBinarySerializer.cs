using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References
{
	public static class BattleModeConfigBinarySerializer
	{
		public static void WriteBattleModeConfig(this IBinaryWriteStream stream0, BattleModeConfig value)
		{
		}

		public static bool TryReadBattleModeConfig(this IBinaryReadStream stream0, ReadOnlyEnum<BattleModeDescription> BattleModeDescriptionEnum, out BattleModeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
