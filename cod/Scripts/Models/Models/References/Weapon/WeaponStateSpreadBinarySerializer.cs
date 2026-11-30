using Framework.Core.BinaryStream;

namespace Models.References.Weapon
{
	public static class WeaponStateSpreadBinarySerializer
	{
		public static void WriteWeaponStateSpread(this IBinaryWriteStream stream0, WeaponStateSpread value)
		{
		}

		public static bool TryReadWeaponStateSpread(this IBinaryReadStream stream0, out WeaponStateSpread value0)
		{
			value0 = null;
			return false;
		}
	}
}
