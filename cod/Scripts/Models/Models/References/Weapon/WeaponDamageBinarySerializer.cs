using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponDamageBinarySerializer
	{
		public static void WriteWeaponDamage(this IBinaryWriteStream stream0, WeaponDamage value)
		{
		}

		public static bool TryReadWeaponDamage(this IBinaryReadStream stream0, out WeaponDamage value0)
		{
			value0 = null;
			return false;
		}
	}
}
