using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.VigilantNpc
{
	public static class VigilantNpcDescriptionBinarySerializer
	{
		public static void WriteVigilantNpcDescription(this IBinaryWriteStream stream0, VigilantNpcDescription value)
		{
		}

		public static bool TryReadVigilantNpcDescription(this IBinaryReadStream stream0, ReadOnlyEnum<PhysicsCapsuleDescription> PhysicsCapsuleDescriptionEnum, out VigilantNpcDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
