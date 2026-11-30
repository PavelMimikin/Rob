using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.KinematicObject;

namespace Models.References
{
	public static class SafeDoorDescriptionBinarySerializer
	{
		public static void WriteSafeDoorDescription(this IBinaryWriteStream stream0, SafeDoorDescription value)
		{
		}

		public static bool TryReadSafeDoorDescription(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, out SafeDoorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
