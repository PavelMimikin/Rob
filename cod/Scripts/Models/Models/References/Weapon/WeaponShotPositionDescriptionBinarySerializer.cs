using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponShotPositionDescriptionBinarySerializer
	{
		public static void WriteWeaponShotPositionDescription(this IBinaryWriteStream stream0, WeaponShotPositionDescription value)
		{
		}

		public static bool TryReadWeaponShotPositionDescription(this IBinaryReadStream stream0, out WeaponShotPositionDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
