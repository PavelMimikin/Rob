using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Weapon
{
	public static class WeaponBaseDescriptionBinarySerializer
	{
		public static void WriteWeaponBaseDescription(this IBinaryWriteStream stream0, WeaponBaseDescription value)
		{
		}

		public static bool TryReadWeaponBaseDescription(this IBinaryReadStream stream0, ReadOnlyEnum<WeaponDescription> WeaponDescriptionEnum, out WeaponBaseDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<WeaponDescription> WeaponDescriptionEnum, out Lazy<IReadOnlyList<WeaponDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
