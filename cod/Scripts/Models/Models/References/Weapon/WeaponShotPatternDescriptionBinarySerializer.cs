using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponShotPatternDescriptionBinarySerializer
	{
		public static void WriteWeaponShotPatternDescription(this IBinaryWriteStream stream0, WeaponShotPatternDescription value)
		{
		}

		public static bool TryReadWeaponShotPatternDescription(this IBinaryReadStream stream0, out WeaponShotPatternDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
