using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class IWeaponDamageBinarySerializer
	{
		public static void WriteIWeaponDamage(this IBinaryWriteStream stream, IWeaponDamage value)
		{
		}

		public static bool TryReadIWeaponDamage(this IBinaryReadStream stream, out IWeaponDamage value)
		{
			value = null;
			return false;
		}
	}
}
