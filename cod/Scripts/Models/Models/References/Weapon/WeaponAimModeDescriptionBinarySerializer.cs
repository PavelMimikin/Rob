using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Weapon
{
	public static class WeaponAimModeDescriptionBinarySerializer
	{
		public static void WriteWeaponAimModeDescription(this IBinaryWriteStream stream0, WeaponAimModeDescription value)
		{
		}

		public static bool TryReadWeaponAimModeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<WeaponAimCameraDescription> WeaponAimCameraDescriptionEnum, out WeaponAimModeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
