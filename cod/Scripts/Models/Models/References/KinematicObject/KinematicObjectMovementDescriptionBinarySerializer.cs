using Framework.Core.BinaryStream;

namespace Models.References.KinematicObject
{
	public static class KinematicObjectMovementDescriptionBinarySerializer
	{
		public static void WriteKinematicObjectMovementDescription(this IBinaryWriteStream stream0, KinematicObjectMovementDescription value)
		{
		}

		public static bool TryReadKinematicObjectMovementDescription(this IBinaryReadStream stream0, out KinematicObjectMovementDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
