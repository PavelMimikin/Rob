using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.References.Debt
{
	public static class DebtConfigBinarySerializer
	{
		public static void WriteDebtConfig(this IBinaryWriteStream stream0, DebtConfig value)
		{
		}

		public static bool TryReadDebtConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<TutorialStepDescription> TutorialStepDescriptionEnum, out DebtConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
