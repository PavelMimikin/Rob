using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Character;
using Models.References.TimeEffect;

namespace Models.References.Inventory
{
	public static class UsableItemDescriptionBinarySerializer
	{
		public static void WriteUsableItemDescription(this IBinaryWriteStream stream0, UsableItemDescription value)
		{
		}

		public static bool TryReadUsableItemDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BattleCharacterAnimatorLayerDescription> BattleCharacterAnimatorLayerDescriptionEnum, ReadOnlyEnum<BattleCharacterAnimatorStateDescription> BattleCharacterAnimatorStateDescriptionEnum, ReadOnlyEnum<HealItemDescription> HealItemDescriptionEnum, ReadOnlyEnum<RestoreArmorDescription> RestoreArmorDescriptionEnum, ReadOnlyEnum<TimeEffectDescription> TimeEffectDescriptionEnum, ReadOnlyEnum<UsableItemTypeDescription> UsableItemTypeDescriptionEnum, out UsableItemDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
