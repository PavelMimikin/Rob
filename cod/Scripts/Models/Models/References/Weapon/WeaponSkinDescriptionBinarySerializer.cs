using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Weapon
{
	public static class WeaponSkinDescriptionBinarySerializer
	{
		public static void WriteWeaponSkinDescription(this IBinaryWriteStream stream0, WeaponSkinDescription value)
		{
		}

		public static bool TryReadWeaponSkinDescription(this IBinaryReadStream stream0, ReadOnlyEnum<WeaponBaseDescription> WeaponBaseDescriptionEnum, out WeaponSkinDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
