using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponSpreadDescriptionBinarySerializer
	{
		public static void WriteWeaponSpreadDescription(this IBinaryWriteStream stream0, WeaponSpreadDescription value)
		{
		}

		public static bool TryReadWeaponSpreadDescription(this IBinaryReadStream stream0, out WeaponSpreadDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
