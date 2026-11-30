using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class BattleModeDescriptionBinarySerializer
	{
		public static void WriteBattleModeDescription(this IBinaryWriteStream stream0, BattleModeDescription value)
		{
		}

		public static bool TryReadBattleModeDescription(this IBinaryReadStream stream0, out BattleModeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
