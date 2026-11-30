using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.TimeEffect
{
	public static class TimeEffectDescriptionBinarySerializer
	{
		public static void WriteTimeEffectDescription(this IBinaryWriteStream stream0, TimeEffectDescription value)
		{
		}

		public static bool TryReadTimeEffectDescription(this IBinaryReadStream stream0, ReadOnlyEnum<TimeEffectTypeDescription> TimeEffectTypeDescriptionEnum, out TimeEffectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
