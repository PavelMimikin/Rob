using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Character;
using Models.References.Inventory;

namespace Models.References.Weapon
{
	public static class WeaponDescriptionBinarySerializer
	{
		public static void WriteWeaponDescription(this IBinaryWriteStream stream0, WeaponDescription value)
		{
		}

		public static bool TryReadWeaponDescription(this IBinaryReadStream stream0, ReadOnlyEnum<AmmoDescription> AmmoDescriptionEnum, ReadOnlyEnum<BattleCharacterAnimatorMaskDescription> BattleCharacterAnimatorMaskDescriptionEnum, ReadOnlyEnum<WeaponAimModeDescription> WeaponAimModeDescriptionEnum, ReadOnlyEnum<WeaponCharacterSpeedDescription> WeaponCharacterSpeedDescriptionEnum, ReadOnlyEnum<WeaponReloadTypeDescription> WeaponReloadTypeDescriptionEnum, ReadOnlyEnum<WeaponShotPatternDescription> WeaponShotPatternDescriptionEnum, ReadOnlyEnum<WeaponSpreadDescription> WeaponSpreadDescriptionEnum, out WeaponDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
