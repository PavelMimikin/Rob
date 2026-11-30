using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponSpreadBinarySerializer
	{
		public static void WriteWeaponSpread(this IBinaryWriteStream stream0, WeaponSpread value)
		{
		}

		public static bool TryReadWeaponSpread(this IBinaryReadStream stream0, out WeaponSpread value0)
		{
			value0 = null;
			return false;
		}
	}
}
