using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.References.BattlePass
{
	public static class BattlePassDescriptionBinarySerializer
	{
		public static void WriteBattlePassDescription(this IBinaryWriteStream stream0, BattlePassDescription value)
		{
		}

		public static bool TryReadBattlePassDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItemDescriptionEnum, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out BattlePassDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
