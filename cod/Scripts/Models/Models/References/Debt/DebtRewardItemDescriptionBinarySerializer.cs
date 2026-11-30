using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.References.Debt
{
	public static class DebtRewardItemDescriptionBinarySerializer
	{
		public static void WriteDebtRewardItemDescription(this IBinaryWriteStream stream0, DebtRewardItemDescription value)
		{
		}

		public static bool TryReadDebtRewardItemDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, out DebtRewardItemDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
