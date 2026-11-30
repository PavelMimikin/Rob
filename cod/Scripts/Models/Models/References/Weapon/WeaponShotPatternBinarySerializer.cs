using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponShotPatternBinarySerializer
	{
		public static void WriteWeaponShotPattern(this IBinaryWriteStream stream0, WeaponShotPattern value)
		{
		}

		public static bool TryReadWeaponShotPattern(this IBinaryReadStream stream0, out WeaponShotPattern value0)
		{
			value0 = null;
			return false;
		}
	}
}
