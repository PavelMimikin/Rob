using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponReloadTypeDescriptionBinarySerializer
	{
		public static void WriteWeaponReloadTypeDescription(this IBinaryWriteStream stream0, WeaponReloadTypeDescription value)
		{
		}

		public static bool TryReadWeaponReloadTypeDescription(this IBinaryReadStream stream0, out WeaponReloadTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
