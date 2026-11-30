using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Damage;

namespace Models.References.Grenade
{
	public static class GrenadeDescriptionBinarySerializer
	{
		public static void WriteGrenadeDescription(this IBinaryWriteStream stream0, GrenadeDescription value)
		{
		}

		public static bool TryReadGrenadeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DamageTypeDescription> DamageTypeDescriptionEnum, out GrenadeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
