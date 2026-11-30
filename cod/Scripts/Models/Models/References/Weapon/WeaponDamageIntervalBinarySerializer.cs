using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponDamageIntervalBinarySerializer
	{
		public static void WriteWeaponDamageInterval(this IBinaryWriteStream stream0, WeaponDamageInterval value)
		{
		}

		public static bool TryReadWeaponDamageInterval(this IBinaryReadStream stream0, out WeaponDamageInterval value0)
		{
			value0 = null;
			return false;
		}
	}
}
