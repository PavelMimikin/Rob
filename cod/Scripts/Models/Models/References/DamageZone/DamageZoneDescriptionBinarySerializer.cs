using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.DamageZone
{
	public static class DamageZoneDescriptionBinarySerializer
	{
		public static void WriteDamageZoneDescription(this IBinaryWriteStream stream0, DamageZoneDescription value)
		{
		}

		public static bool TryReadDamageZoneDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, out DamageZoneDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
